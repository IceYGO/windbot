using System;
using System.IO;
using YGOSharp.OCGWrapper;

namespace WindBot.Game.AI
{
    public class CardExecutor
    {
        public int CardId { get; private set; }
        public ExecutorType Type { get; private set; }
        public Func<bool> Func { get; private set; }
        public string Registration { get; private set; }

        public CardExecutor(ExecutorType type, int cardId, Func<bool> func, string file = "", int line = 0)
        {
            NamedCard card = NamedCard.Get(cardId);
            CardId = card != null && NamedCard.IsAltartAlias(card.Id, card.Alias) ? card.Alias : cardId;
            Type = type;
            Func = func;
            if (Config.Debug && line > 0)
                Registration = Path.GetFileName(file) + ":" + line;
        }
    }
}