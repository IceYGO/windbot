namespace WindBot
{
    public class WindBotInfo
    {
        internal Game.DuelLogCache.Entry LogEntry { get; set; }
        public string Name { get; set; } = Config.Name;
        public string Deck { get; set; } = Config.Deck;
        public string DeckFile { get; set; } = Config.DeckFile;
        public string DeckCode { get; set; } = Config.DeckCode;
        public string Dialog { get; set; } = Config.Dialog;
        public string Host { get; set; } = Config.Host;
        public int Port { get; set; } = Config.Port;
        public string HostInfo { get; set; } = Config.HostInfo;
        public int Version { get; set; } = Config.Version;
        public int Hand { get; set; } = Config.Hand;
        public int Seed { get; set; } = Config.Seed;
        public bool GoFirst { get; set; } = Config.GoFirst;
        public bool Chat { get; set; } = Config.Chat;
    }
}
