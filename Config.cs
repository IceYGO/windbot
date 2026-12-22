using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace WindBot
{
    public enum DebugLogSaveMode
    {
        All,
        Error,
        Warning,
        None
    }

    public static class Config
    {
        public static class Defaults
        {
            public const string ConfigFile = "WindBot.user.conf";
            public const string DbPath = "cards.cdb";
            public const bool ServerMode = false;
            public const string ServerAddress = "127.0.0.1";
            public const int ServerPort = 2399;
            public const bool UsePreErrataEffects = false;

            public const string Name = "WindBot";
            public const string Deck = null;
            public const string DeckFile = null;
            public const string DeckCode = null;
            public const string Dialog = "default";
            public const string Host = "127.0.0.1";
            public const int Port = 7911;
            public const string HostInfo = "";
            public const int Version = 0x1362;
            public const int Hand = 0;
            public const int Seed = 0;
            public const bool GoFirst = false;
            public const bool Debug = false;
            public const bool Chat = true;
        }

        public static string ConfigFile { get; private set; }
        public static string DbPath { get; private set; }
        public static bool ServerMode { get; private set; }
        public static string ServerAddress { get; private set; }
        public static int ServerPort { get; private set; }

        public static bool UsePreErrataEffects { get; internal set; }

        public static string Name { get; private set; }
        public static string Deck { get; private set; }
        public static string DeckFile { get; private set; }
        public static string DeckCode { get; private set; }
        public static string Dialog { get; private set; }
        public static string Host { get; private set; }
        public static int Port { get; private set; }
        public static string HostInfo { get; private set; }
        public static int Version { get; private set; }
        public static int Hand { get; private set; }
        public static int Seed { get; private set; }
        public static bool GoFirst { get; private set; }

        public static bool Debug { get; internal set; }
        public static bool DebugPrintToConsole { get; private set; }
        public static DebugLogSaveMode DebugLogSave { get; private set; }
        public static bool DebugLogCache { get; private set; }
        public static int DebugLogCacheMaxMiB { get; private set; }
        public static int DebugLogCacheMaxCount { get; private set; }
        public static int DebugLogCacheLifetimeSeconds { get; private set; }
        public static int DebugLogCacheCleanupIntervalSeconds { get; private set; }
        public static int DebugLogSpillThresholdMiB { get; private set; }
        public static string DebugLogDirectory { get; private set; }
        public static bool Chat { get; internal set; }

        static Config()
        {
            // Initialization of the configuration with default settings.
            // The program entry point intentionally calls Config.Init a second time to apply external settings.
            Init(useExternalSettings: false);
        }

        public static void Init(string[] args = null, NameValueCollection appSettings = null, bool useExternalSettings = true)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            ConfigFile = null;
            if (useExternalSettings)
            {
                // Priority 1: Command-line arguments
                if (args != null)
                    fields.LoadArgs(args);

                // Priority 2: WindBot.user.conf, filename can be overridden by the command line
                string filename = fields.GetString("Config");
                ConfigFile = filename ?? Defaults.ConfigFile;
                if (File.Exists(ConfigFile))
                    fields.LoadFile(ConfigFile);
                else if (filename != null)
                    throw new Exception("Configuration file not found: " + filename);

                // Priority 3: Application settings supplied by the host (WindBot.exe.config)
                if (appSettings != null)
                {
                    foreach (string key in appSettings)
                    {
                        if (!fields.ContainsKey(key))
                            fields.Add(key, appSettings[key]);
                    }
                }
            }

            // Priority 4: Built-in defaults
            DbPath = fields.GetString(nameof(DbPath), Defaults.DbPath);
            ServerMode = fields.GetBool(nameof(ServerMode), Defaults.ServerMode);
            ServerAddress = fields.GetString(nameof(ServerAddress), Defaults.ServerAddress);
            ServerPort = fields.GetInt(nameof(ServerPort), Defaults.ServerPort);
            UsePreErrataEffects = fields.GetBool(nameof(UsePreErrataEffects), Defaults.UsePreErrataEffects);

            // Per-bot settings are also loaded here, used as defaults for new WindBotInfo instances.
            Name = fields.GetString(nameof(Name), Defaults.Name);
            Deck = fields.GetString(nameof(Deck), Defaults.Deck);
            DeckFile = fields.GetString(nameof(DeckFile), Defaults.DeckFile);
            DeckCode = fields.GetString(nameof(DeckCode), Defaults.DeckCode);
            Dialog = fields.GetString(nameof(Dialog), Defaults.Dialog);
            Host = fields.GetString(nameof(Host), Defaults.Host);
            Port = fields.GetInt(nameof(Port), Defaults.Port);
            HostInfo = fields.GetString(nameof(HostInfo), Defaults.HostInfo);
            Version = fields.GetInt(nameof(Version), Defaults.Version);
            Hand = fields.GetInt(nameof(Hand), Defaults.Hand);
            Seed = ServerMode ? Defaults.Seed : fields.GetInt(nameof(Seed), Defaults.Seed);
            GoFirst = fields.GetBool(nameof(GoFirst), Defaults.GoFirst);
            Debug = fields.GetBool(nameof(Debug), Defaults.Debug);
            DebugPrintToConsole = fields.GetBool(nameof(DebugPrintToConsole), true);
            string save = fields.GetString(nameof(DebugLogSave), nameof(DebugLogSaveMode.All));
            string mode = Array.Find(Enum.GetNames(typeof(DebugLogSaveMode)), name => string.Equals(name, save, StringComparison.OrdinalIgnoreCase));
            if (mode == null)
                throw new FormatException("Invalid DebugLogSave '" + save + "'. Expected All, Error, Warning or None.");
            DebugLogSave = (DebugLogSaveMode)Enum.Parse(typeof(DebugLogSaveMode), mode);
            DebugLogCache = fields.GetBool(nameof(DebugLogCache), false);
            DebugLogCacheMaxMiB = fields.GetPositiveInt(nameof(DebugLogCacheMaxMiB), 128);
            DebugLogCacheMaxCount = fields.GetPositiveInt(nameof(DebugLogCacheMaxCount), 2000);
            DebugLogCacheLifetimeSeconds = fields.GetPositiveInt(nameof(DebugLogCacheLifetimeSeconds), 600);
            DebugLogCacheCleanupIntervalSeconds = fields.GetPositiveInt(nameof(DebugLogCacheCleanupIntervalSeconds), 30, int.MaxValue / 1000);
            DebugLogSpillThresholdMiB = fields.GetPositiveInt(nameof(DebugLogSpillThresholdMiB), 2, 1024);
            DebugLogDirectory = fields.GetString(nameof(DebugLogDirectory), "Logs");
            Chat = fields.GetBool(nameof(Chat), Defaults.Chat);
        }

        private static void LoadArgs(this Dictionary<string, string> fields, string[] args)
        {
            for (int i = 0; i < args.Length; ++i)
            {
                string option = args[i];

                int position = option.IndexOf('=');

                if (position == -1)
                    throw new Exception("Invalid argument '" + option + "': no key/value separator");

                string key = option.Substring(0, position).Trim();
                string value = option.Substring(position + 1).Trim();

                if (fields.ContainsKey(key))
                    throw new Exception("Invalid argument '" + option + "': duplicate key '" + key + "'");

                fields.Add(key, value);
            }
        }

        private static void LoadFile(this Dictionary<string, string> fields, string filename)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                var fileKeys = new HashSet<string>(fields.Comparer);
                int lineNumber = 0;
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine().Trim();
                    ++lineNumber;

                    // Ignore blank lines and comments starting with '#'
                    if (line.Length == 0 || line[0] == '#')
                        continue;

                    // Configuration entries use the key=value format
                    int position = line.IndexOf('=');

                    if (position == -1)
                        throw new Exception("Invalid configuration file: no key/value separator line " + lineNumber);

                    string key = line.Substring(0, position).Trim();
                    string value = line.Substring(position + 1).Trim();

                    if (!fileKeys.Add(key))
                        throw new Exception("Invalid configuration file: duplicate key '" + key + "' line " + lineNumber);

                    if (!fields.ContainsKey(key))
                        fields.Add(key, value);
                }
            }
        }

        private static string GetString(this Dictionary<string, string> fields, string key, string defaultValue = null)
        {
            string value;
            return fields.TryGetValue(key, out value) ? value : defaultValue;
        }

        private static int GetInt(this Dictionary<string, string> fields, string key, int defaultValue)
        {
            string value = fields.GetString(key);
            if (value == null)
                return defaultValue;
            return value.StartsWith("0x") ? Convert.ToInt32(value, 16) : Convert.ToInt32(value);
        }

        private static int GetPositiveInt(this Dictionary<string, string> fields, string key, int defaultValue, int maximum = int.MaxValue)
        {
            int value = fields.GetInt(key, defaultValue);
            if (value < 1 || value > maximum)
                throw new FormatException("Invalid " + key + " '" + value + "'. Expected an integer between 1 and " + maximum + ".");
            return value;
        }

        private static bool GetBool(this Dictionary<string, string> fields, string key, bool defaultValue)
        {
            string value = fields.GetString(key);
            return value == null ? defaultValue : Convert.ToBoolean(value);
        }
    }
}
