using System;
using YGOSharp.OCGWrapper;

namespace WindBot.Game.AI
{
    public class CardExecutor
    {
        public int CardId { get; private set; }
        public ExecutorType Type { get; private set; }
        public Func<bool> Func { get; private set; }

        public CardExecutor(ExecutorType type, int cardId, Func<bool> func)
        {
            CardId = NamedCard.GetNonAltartCode(cardId);
            Type = type;
            Func = func;
        }
    }
}