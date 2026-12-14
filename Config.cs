using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace WindBot
{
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
            public const string Dialog = "default";
            public const string Host = "127.0.0.1";
            public const int Port = 7911;
            public const string HostInfo = "";
            public const int Version = 0x1362;
            public const int Hand = 0;
            public const bool Debug = false;
            public const bool Chat = true;
        }

        private static Dictionary<string, string> _fields;

        public static string ConfigFile { get; private set; }
        public static string DbPath { get; private set; }
        public static bool ServerMode { get; private set; }
        public static string ServerAddress { get; private set; }
        public static int ServerPort { get; private set; }
        public static bool UsePreErrataEffects { get; private set; }

        public static string Name { get; private set; }
        public static string Deck { get; private set; }
        public static string DeckFile { get; private set; }
        public static string Dialog { get; private set; }
        public static string Host { get; private set; }
        public static int Port { get; private set; }
        public static string HostInfo { get; private set; }
        public static int Version { get; private set; }
        public static int Hand { get; private set; }
        public static bool Debug { get; private set; }
        public static bool Chat { get; private set; }

        public static void Init(string[] args)
        {
            // Priority 1: Command-line arguments
            _fields = LoadArgs(args);

            // Priority 2: WindBot.user.conf, filename can be overridden by the command line
            string filename = GetString("Config");
            ConfigFile = filename ?? Defaults.ConfigFile;
            try
            {
                Dictionary<string, string> fileFields = LoadFile(ConfigFile);
                foreach (var pair in fileFields)
                {
                    if (!_fields.ContainsKey(pair.Key))
                        _fields.Add(pair.Key, pair.Value);
                }
            }
            catch (FileNotFoundException)
            {
                if (filename != null)
                    throw new Exception("Configuration file not found: " + filename);
            }

            // Priority 3: WindBot.exe.config (App.config)
            foreach (string key in ConfigurationManager.AppSettings)
            {
                string normalizedKey = key.ToUpper();
                if (!_fields.ContainsKey(normalizedKey))
                    _fields.Add(normalizedKey, ConfigurationManager.AppSettings[key]);
            }

            // Priority 4: Built-in defaults
            DbPath = GetString(nameof(DbPath), Defaults.DbPath);
            ServerMode = GetBool(nameof(ServerMode), Defaults.ServerMode);
            ServerAddress = GetString(nameof(ServerAddress), Defaults.ServerAddress);
            ServerPort = GetInt(nameof(ServerPort), Defaults.ServerPort);
            UsePreErrataEffects = GetBool(nameof(UsePreErrataEffects), Defaults.UsePreErrataEffects);

            // Per-bot settings are also loaded here, used as defaults for new WindBotInfo instances.
            Name = GetString(nameof(Name), Defaults.Name);
            Deck = GetString(nameof(Deck), Defaults.Deck);
            DeckFile = GetString(nameof(DeckFile), Defaults.DeckFile);
            Dialog = GetString(nameof(Dialog), Defaults.Dialog);
            Host = GetString(nameof(Host), Defaults.Host);
            Port = GetInt(nameof(Port), Defaults.Port);
            HostInfo = GetString(nameof(HostInfo), Defaults.HostInfo);
            Version = GetInt(nameof(Version), Defaults.Version);
            Hand = GetInt(nameof(Hand), Defaults.Hand);
            Debug = GetBool(nameof(Debug), Defaults.Debug);
            Chat = GetBool(nameof(Chat), Defaults.Chat);

            _fields = null;
        }

        private static Dictionary<string, string> LoadArgs(string[] args)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>();
            for (int i = 0; i < args.Length; ++i)
            {
                string option = args[i];

                int position = option.IndexOf('=');

                if (position == -1)
                    throw new Exception("Invalid argument '" + option + "': no key/value separator");

                string key = option.Substring(0, position).Trim().ToUpper();
                string value = option.Substring(position + 1).Trim();

                if (fields.ContainsKey(key))
                    throw new Exception("Invalid argument '" + option + "': duplicate key '" + key + "'");

                fields.Add(key, value);
            }
            return fields;
        }

        private static Dictionary<string, string> LoadFile(string filename)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>();
            using (StreamReader reader = new StreamReader(filename))
            {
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

                    string key = line.Substring(0, position).Trim().ToUpper();
                    string value = line.Substring(position + 1).Trim();

                    if (fields.ContainsKey(key))
                        throw new Exception("Invalid configuration file: duplicate key '" + key + "' line " + lineNumber);

                    fields.Add(key, value);
                }
            }
            return fields;
        }

        private static string GetString(string key, string defaultValue = null)
        {
            string value;
            return _fields.TryGetValue(key.ToUpper(), out value) ? value : defaultValue;
        }

        private static int GetInt(string key, int defaultValue)
        {
            string value = GetString(key);
            if (value == null)
                return defaultValue;
            return value.StartsWith("0x") ? Convert.ToInt32(value, 16) : Convert.ToInt32(value);
        }

        private static bool GetBool(string key, bool defaultValue)
        {
            string value = GetString(key);
            return value == null ? defaultValue : Convert.ToBoolean(value);
        }
    }
}
