using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Diagnostics;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper;

namespace WindBot
{
    public class Program
    {
        private static readonly ThreadLocal<Random> _random = new ThreadLocal<Random>(() =>
        {
            byte[] seed = new byte[sizeof(int)];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
                rng.GetBytes(seed);
            return new Random(BitConverter.ToInt32(seed, 0) & int.MaxValue);
        });

        internal static Random Rand => _random.Value;

        internal static void Main(string[] args)
        {
            Logger.WriteLine("WindBot starting...");

            for (int i = 0; i < args.Length; ++i)
            {
                if (string.Equals(args[i], "serve", StringComparison.OrdinalIgnoreCase))
                    args[i] = "ServerMode=True";
            }
            Config.Init(args, ConfigurationManager.AppSettings);

            if (Config.Debug && !Config.DebugPrintToConsole && Config.DebugLogSave == DebugLogSaveMode.None && !(Config.ServerMode && Config.DebugLogCache))
                Logger.WriteLine("Warning: Debug is enabled, but console output, log saving and log caching are all disabled. Debug logging will add overhead without producing any output.");

            bool initDataSuccess = InitDatas(Config.DbPath);
            if (!initDataSuccess)
            {
                Logger.WriteErrorLine("Failed to initialize data.", null);
                Logger.WriteErrorLine("Can't find YGOPro cards database file.", null);
                Logger.WriteErrorLine("Please place cards.cdb next to WindBot.exe or configure DbPath correctly.", null);
                Logger.WriteLine("Exiting in 15 seconds. Press any key to quit now...");
                Environment.ExitCode = 1;
                try
                {
                    Stopwatch timer = Stopwatch.StartNew();
                    while (timer.ElapsedMilliseconds < 15000)
                    {
                        if (Console.KeyAvailable)
                        {
                            Console.ReadKey();
                            break;
                        }
                        Thread.Sleep(100);
                    }
                }
                catch (InvalidOperationException) { }
                catch (IOException) { }
                return;
            }

            if (Config.ServerMode)
            {
                if (Config.Debug && Config.DebugLogCache)
                    DuelLogCache.Start();
                Server.Run();
            }
            else
            {
                // Join the host specified on the command line.
                if (args.Length == 0)
                {
                    Logger.WriteErrorLine("=== WARN ===", null);
                    Logger.WriteLine("No input found, trying to connect to localhost YGOPro host.");
                    Logger.WriteLine("If it fails, the program will quit silently.");
                }
                Run(new WindBotInfo());
            }
        }

        public static bool InitDatas(string databasePath)
        {
            DecksManager.Init();
            foreach (string path in SplitPaths(databasePath))
            {
                if (!File.Exists(path))
                    continue;
                NamedCardsManager.Init(Path.GetFullPath(path));
                return true;
            }
            return false;
        }

        internal static void Run(object o)
        {
            // All errors should be caught instead of causing the program to crash.
            GameClient client = null;
            try
            {
                WindBotInfo Info = (WindBotInfo)o;
                if (Info.Seed != 0)
                    _random.Value = new Random(Info.Seed);
                client = new GameClient(Info);
                Logger.SetContext(client.GetLogContext);
                client.Start();
                Logger.DebugWriteLine(client.Username + " started.");
                while (client.Connection.IsConnected)
                {
                    try
                    {
                        client.Tick();
                        #if DEBUG
                            Thread.Sleep(1);
                        #else
                            Thread.Sleep(30);
                        #endif
                    }
                    catch (Exception ex)
                    {
                        if (Debugger.IsAttached)
                            throw;
                        client?.Log?.Event("error", new { code = "Tick", detail = ex.ToString() });
                        client?.Log?.AbortRequest();
                        Logger.WriteErrorLine("Tick Error", ex);
                    }
                }
                Logger.DebugWriteLine(client.Username + " end.");
            }
            catch (Exception ex)
            {
                if (Debugger.IsAttached)
                    throw;
                client?.Log?.Event("error", new { code = "Run", detail = ex.ToString() });
                Logger.WriteErrorLine("Run Error", ex);
            }
            finally
            {
                try
                {
                    client?.Behavior?.FinishDuel("disconnect");
                }
                finally
                {
                    (o as WindBotInfo)?.LogEntry?.FailIfPending();
                    Logger.ClearContext();
                }
            }
        }

        public static Stream ReadFile(string directory, string filename, string extension, bool allowPath = false)
        {
            string path = ResolveFilePath(directory, filename, extension, allowPath);
            if (path == null)
                throw new FileNotFoundException("Invalid or missing file in " + directory + ".", filename);
            return File.OpenRead(path);
        }

        internal static string ResolveFilePath(string directory, string filename, string extension, bool allowPath = false)
        {
            if (string.IsNullOrWhiteSpace(filename))
                return null;

            bool hasSeparator = filename.IndexOfAny(new[] { '/', '\\' }) >= 0;
            if (!allowPath && (hasSeparator || filename.Contains(":")))
                return null;

            if (!filename.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase))
                filename += "." + extension;

            if (allowPath)
            {
                if (Path.IsPathRooted(filename))
                    return filename;
                if (hasSeparator)
                    return filename.Replace('\\', Path.DirectorySeparatorChar);
                return Path.Combine(directory, filename);
            }

            string path = Path.Combine(directory, filename);
            return File.Exists(path) ? path : null;
        }

        private static IEnumerable<string> SplitPaths(string paths)
        {
            int i = 0;
            while (i < paths.Length)
            {
                if (char.IsWhiteSpace(paths[i]) || paths[i] == ';')
                {
                    i++;
                    continue;
                }

                string path;
                if (paths[i] == '"' || paths[i] == '\'')
                {
                    int end = paths.IndexOf(paths[i], i + 1);
                    if (end < 0)
                        throw new FormatException("Missing closing quote in path list: " + paths);
                    path = paths.Substring(i + 1, end - i - 1);
                    i = end + 1;
                    while (i < paths.Length && char.IsWhiteSpace(paths[i]))
                        i++;
                    if (i < paths.Length && paths[i] != ';')
                        throw new FormatException("Expected ';' after quoted path: " + paths);
                }
                else
                {
                    int start = i;
                    while (i < paths.Length && paths[i] != ';')
                        i++;
                    path = paths.Substring(start, i - start).TrimEnd();
                }

                if (path.Length > 0)
                    yield return path;
            }
        }
    }
}
