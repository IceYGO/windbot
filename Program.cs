using System;
using System.Collections.Generic;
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
        private static int _randomSeed = Environment.TickCount;
        private static readonly ThreadLocal<Random> _random = new ThreadLocal<Random>(
            () => new Random(Interlocked.Increment(ref _randomSeed)));

        internal static Random Rand => _random.Value;
        internal static bool ServerMode;

        internal static void Main(string[] args)
        {
            Logger.WriteLine("WindBot starting...");

            for (int i = 0; i < args.Length; ++i)
            {
                if (string.Equals(args[i], "serve", StringComparison.OrdinalIgnoreCase))
                    args[i] = "ServerMode=True";
            }
            Config.Load(args);

            string databasePath = Config.GetString("DbPath", "cards.cdb");

            InitDatas(databasePath);

            ServerMode = Config.GetBool("ServerMode", false);

            if (ServerMode)
            {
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
                RunFromArgs();
            }
        }

        public static void InitDatas(string databasePath)
        {
            DecksManager.Init();
            foreach (string path in SplitPaths(databasePath))
            {
                if (!File.Exists(path))
                    continue;
                NamedCardsManager.Init(Path.GetFullPath(path));
                return;
            }
            Logger.WriteErrorLine("Can't find YGOPro cards database file.", null);
            Logger.WriteErrorLine("Please place cards.cdb next to WindBot.exe or configure DbPath correctly.", null);
            Logger.WriteLine("Press any key to quit...");
            Console.ReadKey();
            Environment.Exit(1);
        }

        private static void RunFromArgs()
        {
            WindBotInfo Info = new WindBotInfo();
            Info.Name = Config.GetString("Name", Info.Name);
            Info.Deck = Config.GetString("Deck", Info.Deck);
            Info.DeckFile = Config.GetString("DeckFile", Info.DeckFile);
            Info.Dialog = Config.GetString("Dialog", Info.Dialog);
            Info.Host = Config.GetString("Host", Info.Host);
            Info.Port = Config.GetInt("Port", Info.Port);
            Info.HostInfo = Config.GetString("HostInfo", Info.HostInfo);
            Info.Version = Config.GetInt("Version", Info.Version);
            Info.Hand = Config.GetInt("Hand", Info.Hand);
            Info.Debug = Config.GetBool("Debug", Info.Debug);
            Info.Chat = Config.GetBool("Chat", Info.Chat);
            Run(Info);
        }

        internal static void Run(object o)
        {
            // All errors should be caught instead of causing the program to crash.
            GameClient client = null;
            try
            {
                WindBotInfo Info = (WindBotInfo)o;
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
                        Logger.WriteErrorLine("Tick Error", ex);
                    }
                }
                Logger.DebugWriteLine(client.Username + " end.");
            }
            catch (Exception ex)
            {
                if (Debugger.IsAttached)
                    throw;
                Logger.WriteErrorLine("Run Error", ex);
            }
            finally
            {
                Logger.ClearContext();
            }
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

        public static FileStream ReadFile(string directory, string filename, string extension)
        {
            if (!filename.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase))
                filename += "." + extension;

            return File.OpenRead(Path.Combine(directory, filename));
        }
    }
}
