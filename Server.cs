using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading;
using System.Web;
using WindBot.Game.AI;

namespace WindBot
{
    internal static class Server
    {
        [DataContract]
        private sealed class ApiResponse
        {
            public readonly HttpStatusCode Status;
            public readonly Stream Icon;

            [DataMember(Name = "success", Order = 0)]
            public readonly bool Success;

            [DataMember(Name = "message", Order = 1)]
            public readonly string Message;

            public ApiResponse(HttpStatusCode status, string message)
            {
                Status = status;
                Success = (int)status >= 200 && (int)status < 300;
                Message = message;
            }

            public ApiResponse(Stream icon) : this(HttpStatusCode.OK, null)
            {
                Icon = icon;
            }
        }

        public static void Run()
        {
            string address = Config.GetString("ServerAddress", "127.0.0.1");
            int port = Config.GetInt("ServerPort", 2399);
            string prefix = "http://" + address + ":" + port + "/";
            var serializer = new DataContractJsonSerializer(typeof(ApiResponse));
            using (HttpListener listener = new HttpListener())
            {
                listener.Prefixes.Add(prefix);
                listener.Start();
                Logger.WriteLine("WindBot listening on " + prefix);
                while (true)
                {
                    try
                    {
                        HttpListenerContext context = listener.GetContext();
                        using (HttpListenerResponse response = context.Response)
                        {
                            ApiResponse result;
                            try
                            {
                                result = Dispatch(context);
                            }
                            catch (Exception ex)
                            {
                                result = new ApiResponse(HttpStatusCode.InternalServerError, "Internal server error.");
                                Logger.WriteErrorLine("HTTP request failed", ex);
                            }

                            response.StatusCode = (int)result.Status;
                            if (result.Icon != null)
                            {
                                using (Stream icon = result.Icon)
                                {
                                    response.ContentType = "image/x-icon";
                                    response.ContentLength64 = icon.Length;
                                    if (context.Request.HttpMethod != "HEAD")
                                        icon.CopyTo(response.OutputStream);
                                }
                                continue;
                            }

                            response.ContentType = "application/json; charset=utf-8";
                            response.Headers["Cache-Control"] = "no-store";
                            using (var body = new MemoryStream())
                            {
                                serializer.WriteObject(body, result);
                                response.ContentLength64 = body.Length;
                                if (context.Request.HttpMethod != "HEAD")
                                    response.OutputStream.Write(body.GetBuffer(), 0, (int)body.Length);
                            }
                        }
                    }
                    catch (HttpListenerException ex)
                    {
                        Logger.WriteErrorLine("HTTP listener error", ex);
                    }
                    catch (IOException ex)
                    {
                        Logger.WriteErrorLine("HTTP response failed", ex);
                    }
                }
            }
        }

        private static ApiResponse Dispatch(HttpListenerContext context)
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
                case "/favicon.ico":
                    if (request.HttpMethod != "GET" && request.HttpMethod != "HEAD")
                    {
                        context.Response.Headers["Allow"] = "GET, HEAD";
                        return new ApiResponse(HttpStatusCode.MethodNotAllowed, "Use GET or HEAD for this endpoint.");
                    }
                    Stream icon = typeof(Server).Assembly.GetManifestResourceStream("WindBot.ico");
                    if (icon == null)
                    {
                        return new ApiResponse(HttpStatusCode.InternalServerError, "Favicon could not be loaded.");
                    }
                    return new ApiResponse(icon);
                default:
                    return new ApiResponse(HttpStatusCode.BadRequest, "Unknown endpoint.");
            }
        }

        private static ApiResponse RunBot(HttpListenerRequest request)
        {
            var query = HttpUtility.ParseQueryString(request.Url.Query);
            WindBotInfo info = new WindBotInfo
            {
                Name = query["name"],
                Host = query["host"],
                Deck = query["deck"]
            };

            if (string.IsNullOrWhiteSpace(info.Name))
                return new ApiResponse(HttpStatusCode.BadRequest, "`name` parameter is missing.");
            if (string.IsNullOrWhiteSpace(info.Host))
                return new ApiResponse(HttpStatusCode.BadRequest, "`host` parameter is missing.");
            int port;
            if (!int.TryParse(query["port"], out port) || port < 1 || port > 65535)
                return new ApiResponse(HttpStatusCode.BadRequest, "`port` parameter is missing or invalid. Port must be an integer from 1 to 65535.");
            if (query["deckfile"] != null)
                return new ApiResponse(HttpStatusCode.BadRequest, "`deckfile` parameter is not supported.");

            info.Port = port;
            info.Dialog = query["dialog"] ?? info.Dialog;
            info.HostInfo = query["password"] ?? info.HostInfo;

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
            if (query["debug"] != null)
            {
                bool debug;
                if (!bool.TryParse(query["debug"], out debug))
                    return new ApiResponse(HttpStatusCode.BadRequest, "`debug` parameter must be true or false.");
                info.Debug = debug;
            }
            if (query["chat"] != null)
            {
                bool chat;
                if (!bool.TryParse(query["chat"], out chat))
                    return new ApiResponse(HttpStatusCode.BadRequest, "`chat` parameter must be true or false.");
                info.Chat = chat;
            }

            if (info.Deck != null && !DecksManager.HasDeck(info.Deck))
                return new ApiResponse(HttpStatusCode.NotFound, "Deck not found.");

            new Thread(Program.Run).Start(info);
            return new ApiResponse(HttpStatusCode.OK, "Bot started.");
        }
    }
}
