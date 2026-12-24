using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot
{
    internal static class Server
    {
        private const string JsonContentType = "application/json; charset=utf-8";
        private const string LogsPrefix = "/logs/";
        private const string SaveSuffix = "/save";
        private const int RequestConcurrency = 8;
        private static readonly TimeSpan _sendTimeout = TimeSpan.FromSeconds(30);
        private static readonly Lazy<byte[]> _defaultBotsJson = new Lazy<byte[]>(GetDefaultBotsJSON);

        [DataContract]
        private sealed class BotList
        {
            [DataMember(Name = "windbots")]
            public readonly List<BotEntry> Bots = new List<BotEntry>();
        }

        [DataContract]
        private sealed class BotEntry
        {
            [DataMember(Name = "name", Order = 0)]
            public string Name;
            [DataMember(Name = "deck", Order = 1)]
            public string Deck;
            [DataMember(Name = "dialog", Order = 2)]
            public string Dialog;
        }

        private abstract class ServerResponse
        {
            public readonly HttpStatusCode Status;
            public readonly string ContentType;
            public readonly Stream Body;

            protected ServerResponse(HttpStatusCode status, string contentType, Stream body)
            {
                Status = status;
                ContentType = contentType;
                Body = body;
            }
        }

        private sealed class StreamResponse : ServerResponse
        {
            public StreamResponse(Stream body, string contentType)
                : base(HttpStatusCode.OK, contentType, body)
            {
            }
        }

        private sealed class ApiResponse : ServerResponse
        {
            [DataContract]
            private sealed class ApiResult
            {
                [DataMember(Name = "success", Order = 0)]
                public bool Success;

                [DataMember(Name = "message", Order = 1)]
                public string Message;
            }

            public ApiResponse(HttpStatusCode status, string message)
                : base(status, JsonContentType, new MemoryStream())
            {
                var result = new ApiResult
                {
                    Success = status == HttpStatusCode.OK,
                    Message = message
                };
                new DataContractJsonSerializer(typeof(ApiResult)).WriteObject(Body, result);
                Body.Position = 0;
            }
        }

        public static void Run()
        {
            string prefix = "http://" + Config.ServerAddress + ":" + Config.ServerPort + "/";
            using (HttpListener listener = new HttpListener())
            {
                listener.Prefixes.Add(prefix);
                listener.Start();
                Logger.WriteLine("WindBot listening on " + prefix);
                var workers = new Task[RequestConcurrency];
                for (int i = 0; i < workers.Length; i++)
                    workers[i] = ProcessRequestsAsync(listener);
                Task.WhenAll(workers).GetAwaiter().GetResult();
            }
        }

        private static async Task ProcessRequestsAsync(HttpListener listener)
        {
            // Start all workers even if requests are already queued and complete synchronously.
            await Task.Yield();
            while (listener.IsListening)
            {
                HttpListenerContext context = null;
                try
                {
                    context = await listener.GetContextAsync();
                    using (HttpListenerResponse response = context.Response)
                    {
                        ServerResponse result;
                        try
                        {
                            result = Dispatch(context);
                        }
                        catch (Exception ex)
                        {
                            result = new ApiResponse(HttpStatusCode.InternalServerError, "Internal server error.");
                            Logger.WriteErrorLine("HTTP request failed", ex);
                        }

                        using (Stream body = result.Body)
                        {
                            response.StatusCode = (int)result.Status;
                            response.ContentType = result.ContentType;
                            if (result.ContentType == JsonContentType)
                                response.Headers["Cache-Control"] = "no-store";
                            response.ContentLength64 = body.Length;
                            if (context.Request.HttpMethod == "HEAD")
                                continue;

                            // A cancellation token alone may not interrupt an outstanding HTTP write.
                            using (var timeout = new CancellationTokenSource(_sendTimeout))
                            using (timeout.Token.Register(response.Abort))
                                await body.CopyToAsync(response.OutputStream, 81920, timeout.Token);
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!listener.IsListening)
                        return;
                    Logger.WriteErrorLine(context == null ? "HTTP listener error" : "HTTP response failed", ex);
                    if (context == null)
                        await Task.Delay(100);
                }
            }
        }

        private static ServerResponse Dispatch(HttpListenerContext context)
        {
            HttpListenerRequest request = context.Request;
            switch (request.Url.AbsolutePath)
            {
                case "/":
                case "/runbot":
                    if (request.HttpMethod != "GET")
                    {
                        context.Response.Headers["Allow"] = "GET";
                        return new ApiResponse(HttpStatusCode.MethodNotAllowed, "Use GET for this endpoint.");
                    }
                    if (request.Url.Query.Length == 0)
                    {
                        return new ApiResponse(HttpStatusCode.BadRequest, "WindBot server is running. Please provide query parameters.");
                    }
                    return RunBot(request);
                default:
                    if (request.Url.AbsolutePath.StartsWith(LogsPrefix, StringComparison.Ordinal))
                    {
                        string path = request.Url.AbsolutePath.Substring(LogsPrefix.Length);
                        bool save = path.EndsWith(SaveSuffix, StringComparison.Ordinal);
                        string method = save ? "POST" : "DELETE";
                        if (request.HttpMethod != method)
                        {
                            context.Response.Headers["Allow"] = method;
                            return new ApiResponse(HttpStatusCode.MethodNotAllowed, "Use " + method + " for this endpoint.");
                        }
                        string id = save ? path.Substring(0, path.Length - SaveSuffix.Length) : path;
                        ApiResponse error = ValidateLogId(ref id);
                        if (error != null) return error;
                        if (!save)
                            return DuelLogCache.Release(id)
                                ? new ApiResponse(HttpStatusCode.OK, "Log cache released.")
                                : new ApiResponse(HttpStatusCode.Conflict, "Log is being saved.");

                        switch (DuelLogCache.Save(id))
                        {
                            case DuelLogCache.SaveResult.Saved:
                                return new ApiResponse(HttpStatusCode.OK, "Log saved.");
                            case DuelLogCache.SaveResult.AlreadySaved:
                                return new ApiResponse(HttpStatusCode.OK, "Log already saved.");
                            case DuelLogCache.SaveResult.Busy:
                                return new ApiResponse(HttpStatusCode.Accepted, "Log is not ready.");
                            case DuelLogCache.SaveResult.Missing:
                                return new ApiResponse(HttpStatusCode.NotFound, "Log is unavailable.");
                            case DuelLogCache.SaveResult.GenerationFailed:
                                return new ApiResponse(HttpStatusCode.InternalServerError, "Log generation failed.");
                            default:
                                return new ApiResponse(HttpStatusCode.InternalServerError, "Log save failed.");
                        }
                    }
                    if (request.HttpMethod != "GET" && request.HttpMethod != "HEAD")
                    {
                        context.Response.Headers["Allow"] = "GET, HEAD";
                        return new ApiResponse(HttpStatusCode.MethodNotAllowed, "No API matches your request. Static files only support GET and HEAD.");
                    }
                    switch (request.Url.AbsolutePath)
                    {
                        case "/bots":
                        case "/bots.json":
                            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bots.json");
                            try
                            {
                                return new StreamResponse(new MemoryStream(File.ReadAllBytes(path), false), JsonContentType);
                            }
                            catch (FileNotFoundException)
                            {
                                return new StreamResponse(new MemoryStream(_defaultBotsJson.Value, false), JsonContentType);
                            }
                        case "/favicon.ico":
                            Stream icon = typeof(Server).Assembly.GetManifestResourceStream("WindBot.ico");
                            if (icon == null)
                            {
                                return new ApiResponse(HttpStatusCode.InternalServerError, "Favicon could not be loaded.");
                            }
                            return new StreamResponse(icon, "image/x-icon");
                        default:
                            return new ApiResponse(HttpStatusCode.BadRequest, "No API or static file matches your request.");
                    }
            }
        }

        private static byte[] GetDefaultBotsJSON()
        {
            var list = new BotList();
            foreach (string deck in DecksManager.NormalDeckNames)
            {
                list.Bots.Add(new BotEntry
                {
                    Name = Config.Name,
                    Deck = deck,
                    Dialog = Config.Dialog
                });
            }
            using (var body = new MemoryStream())
            {
                new DataContractJsonSerializer(typeof(BotList)).WriteObject(body, list);
                return body.ToArray();
            }
        }

        private static ApiResponse ValidateLogId(ref string id)
        {
            Guid guid;
            if (id.Length != 32 || !Guid.TryParseExact(id, "N", out guid))
                return new ApiResponse(HttpStatusCode.BadRequest, "Invalid logid. Expected 32 hexadecimal digits.");
            id = guid.ToString("N");
            if (!Config.Debug)
                return new ApiResponse(HttpStatusCode.Conflict, "Debug is disabled.");
            if (!Config.DebugLogCache)
                return new ApiResponse(HttpStatusCode.Conflict, "DebugLogCache is disabled.");
            return null;
        }

        private static ApiResponse RunBot(HttpListenerRequest request)
        {
            var query = HttpUtility.ParseQueryString(request.Url.Query);

            if (query["deckfile"] != null)
                return new ApiResponse(HttpStatusCode.BadRequest, "`deckfile` parameter is not supported.");

            WindBotInfo info = new WindBotInfo
            {
                Name = query["name"],
                Host = query["host"],
                Deck = query["deck"],
                HostInfo = query["password"],
                DeckFile = null,
                DeckCode = query["deckcode"]?.Replace(' ', '+'),
            };

            if (string.IsNullOrWhiteSpace(info.Name))
                return new ApiResponse(HttpStatusCode.BadRequest, "`name` parameter is missing.");
            if (string.IsNullOrWhiteSpace(info.Host))
                return new ApiResponse(HttpStatusCode.BadRequest, "`host` parameter is missing.");
            if (string.IsNullOrWhiteSpace(info.Deck))
                return new ApiResponse(HttpStatusCode.BadRequest, "`deck` parameter is missing.");
            if (string.IsNullOrWhiteSpace(info.HostInfo)) // empty password is legal for normal bot, but not allowed in server mode
                return new ApiResponse(HttpStatusCode.BadRequest, "`password` parameter is missing.");

            int port;
            if (!int.TryParse(query["port"], out port) || port < 1 || port > 65535)
                return new ApiResponse(HttpStatusCode.BadRequest, "`port` parameter is missing or invalid.");
            info.Port = port;

            if (query["version"] != null)
            {
                short version;
                if (!short.TryParse(query["version"], out version))
                    return new ApiResponse(HttpStatusCode.BadRequest, "`version` parameter is invalid.");
                info.Version = version;
            }
            if (query["hand"] != null)
            {
                int hand;
                if (!int.TryParse(query["hand"], out hand) || hand < 0 || hand > 3)
                    return new ApiResponse(HttpStatusCode.BadRequest, "`hand` parameter must be an integer from 0 to 3.");
                info.Hand = hand;
            }
            if (query["seed"] != null)
            {
                int seed;
                if (!int.TryParse(query["seed"], out seed) || seed <= 0)
                    return new ApiResponse(HttpStatusCode.BadRequest, "`seed` parameter must be an integer from 1 to 2147483647.");
                info.Seed = seed;
            }
            if (query["gofirst"] != null)
            {
                bool goFirst;
                if (!bool.TryParse(query["gofirst"], out goFirst))
                    return new ApiResponse(HttpStatusCode.BadRequest, "`gofirst` parameter must be true or false.");
                info.GoFirst = goFirst;
            }
            if (query["chat"] != null)
            {
                bool chat;
                if (!bool.TryParse(query["chat"], out chat))
                    return new ApiResponse(HttpStatusCode.BadRequest, "`chat` parameter must be true or false.");
                info.Chat = chat;
            }

            if (query["dialog"] != null)
            {
                info.Dialog = query["dialog"];
                if (Program.ResolveFilePath("Dialogs", info.Dialog, "json") == null)
                    return new ApiResponse(HttpStatusCode.BadRequest, "`dialog` must name an existing JSON file in Dialogs.");
            }

            if (!DecksManager.HasDeck(info.Deck))
                return new ApiResponse(HttpStatusCode.NotFound, "Deck not found.");

            string id = query["logid"];
            // ParseQueryString groups parameters without '=' under the null key.
            string[] bareKeys = query.GetValues(null);
            if (bareKeys != null && Array.Exists(bareKeys, key => string.Equals(key, "logid", StringComparison.OrdinalIgnoreCase)))
                return new ApiResponse(HttpStatusCode.BadRequest, "Missing logid value.");
            if (id != null)
            {
                ApiResponse error = ValidateLogId(ref id);
                if (error != null) return error;
                info.LogEntry = DuelLogCache.Register(id);
                if (info.LogEntry == null)
                    return new ApiResponse(HttpStatusCode.Conflict, "Log ID is already in use.");
            }
            try
            {
                new Thread(Program.Run).Start(info);
            }
            catch
            {
                info.LogEntry?.CancelStart();
                throw;
            }
            return new ApiResponse(HttpStatusCode.OK, "Bot started.");
        }
    }
}
