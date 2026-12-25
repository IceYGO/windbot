using System;
using System.Data;

namespace YGOSharp.OCGWrapper
{
    public class NamedCard : Card
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        internal NamedCard(IDataRecord reader) : base(reader)
        {
            Name = reader.GetString(10);
            Description = reader.GetString(11);
        }

        public static new NamedCard Get(int id)
        {
            return NamedCardsManager.GetCard(id);
        }

        // Alternate artworks share the original script. Distinct cards treated as having the same name by rule keep their own scripts.
        public int NonAltartCode => IsAltartAlias(Id, Alias) ? Alias : Id;

        public int OriginalCodeRule
        {
            get
            {
                if (Alias <= 0) return Id;
                // The original printing may itself have a rule-name alias, e.g. 59128242 -> 59128241 -> 41463181.
                if (NonAltartCode != Id)
                {
                    int ruleCode = Get(Alias)?.Alias ?? 0;
                    if (ruleCode > 0) return ruleCode;
                }
                return Alias;
            }
        }

        public static int GetNonAltartCode(int cardId)
        {
            return Get(cardId)?.NonAltartCode ?? cardId;
        }

        public static int GetOriginalCodeRule(int cardId)
        {
            return Get(cardId)?.OriginalCodeRule ?? cardId;
        }

        /// <summary>
        /// Returns whether a card ID and its alias represent alternate artwork.
        /// Aliases with an ID difference of 20 or more are rule-name aliases, not alternate artwork.
        /// </summary>
        public static bool IsAltartAlias(int cardId, int alias)
        {
            // YGOPro treats this normal-monster printing as a rule-name alias of the ritual monster.
            if (cardId == 5405695)
                return false;
            return cardId > 0 && alias > 0 && Math.Abs(cardId - alias) < 20;
        }
    }
}
