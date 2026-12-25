using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game
{
    public class ChainInfo
    {
        public ClientCard RelatedCard { get; private set; }
        public int ActivatePlayer { get; private set; }

        /// <summary>
        /// The raw card ID (ClientCard.RawId) at activation.
        /// Use it to look up the exact printing, distinguish alternate artworks, and log the card.
        /// </summary>
        public int ActivateRawId { get; private set; }

        /// <summary>
        /// The card ID used for effect logic, script descriptions, and usage tracking.
        /// Alternate artworks share an ID, while distinct cards with the same name by rule retain their own IDs.
        /// </summary>
        public int ActivateId { get; private set; }

        /// <summary>
        /// The code for the original name at activation, as used by Called by the Grave.
        /// It resolves artwork and rule-name aliases and ignores name-changing effects.
        /// </summary>
        public int ActivateOriginalCodeRule { get; private set; }

        public int ActivateController { get; private set; }
        public int ActivatePosition { get; private set; }
        public int ActivateSequence { get; private set; }
        public CardLocation ActivateLocation { get; private set; }
        public int ActivateLevel { get; private set; }
        public int ActivateRank { get; private set; }
        public int ActivateType { get; private set; }
        public int ActivateRace { get; private set; }
        public int ActivateAttack { get; private set; }
        public int ActivateDefense { get; private set; }
        public bool IsSpecialSummoned { get; private set; }
        public int ActivateDescription { get; private set; }
        public IList<ClientCard> Targets { get; private set; }
        public IList<int> Announces { get; private set; }

        public ChainInfo(ClientCard card)
            : this(card, card.Controller, 0)
        {
        }

        public ChainInfo(ClientCard card, int player, int desc)
        {
            RelatedCard = card;
            ActivatePlayer = player;
            ActivateRawId = card.RawId;
            ActivateId = card.Id;
            ActivateOriginalCodeRule = card.OriginalCodeRule;
            ActivateController = card.Controller;
            ActivatePosition = card.Position;
            ActivateSequence = card.Sequence;
            ActivateLocation = card.Location;
            ActivateLevel = card.Level;
            ActivateRank = card.Rank;
            ActivateType = card.Type != 0 ? card.Type : (card.Data?.Type ?? 0);
            ActivateRace = card.Race;
            ActivateAttack = card.Attack;
            ActivateDefense = card.Defense;
            IsSpecialSummoned = card.IsSpecialSummoned;
            ActivateDescription = desc;
            Targets = new List<ClientCard>();
            Announces = new List<int>();
        }

        public bool HasPosition(CardPosition position)
        {
            return (ActivatePosition & (int)position) != 0;
        }

        public bool HasLocation(CardLocation location)
        {
            return ((int)ActivateLocation & (int)location) != 0;
        }

        public bool HasAnnounce(int desc)
        {
            return Announces != null && Announces.Contains(desc);
        }

        public bool HasAnnounce(params int[] descs)
        {
            if (descs == null)
                return false;
            foreach (int desc in descs)
            {
                if (HasAnnounce(desc))
                    return true;
            }
            return false;
        }

        public bool IsActivateCode(int id)
        {
            return ActivateId == id;
        }

        public bool IsActivateCode(IList<int> ids)
        {
            return ids != null && ids.Contains(ActivateId);
        }

        public bool IsActivateCode(params int[] ids)
        {
            return IsActivateCode((IList<int>)ids);
        }

        public bool IsCode(int id)
        {
            return RelatedCard != null && RelatedCard.IsCode(id);
        }

        public bool IsCode(IList<int> ids)
        {
            return RelatedCard != null && RelatedCard.IsCode(ids);
        }

        public bool IsCode(params int[] ids)
        {
            return RelatedCard != null && RelatedCard.IsCode(ids);
        }

        public bool HasType(CardType type)
        {
            return RelatedCard != null && RelatedCard.HasType(type);
        }
        public bool IsSpell()
        {
            return HasType(CardType.Spell);
        }

        public bool IsTrap()
        {
            return HasType(CardType.Trap);
        }
    }
}
