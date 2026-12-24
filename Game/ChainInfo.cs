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
        /// 发动时的原始卡号（ClientCard.RawId），用于查询对应版本的卡片数据、区分异画和记录日志。
        /// </summary>
        public int ActivateRawId { get; private set; }

        /// <summary>
        /// 发动卡对应的卡号，合并异画，保留规则同名卡各自的卡号。用于效果分支、脚本描述和效果使用记录。
        /// </summary>
        public int ActivateId { get; private set; }

        /// <summary>
        /// 发动时规则上的原本卡名对应的卡号，按数据库别名合并异画和规则同名卡，不受改名效果影响。主要用于墓穴的指名者等。
        /// </summary>
        public int ActivateOriginCode { get; private set; }

        /// <summary>
        /// 发动时的别名（ClientCard.Alias），可能反映改名效果。判断发动当时的卡名时取非零的 ActivateAlias，否则取 ActivateId。
        /// 例如电子龙核在场上视为电子龙时，ActivateAlias 是电子龙的卡号，ActivateOriginCode 仍是电子龙核的卡号。
        /// </summary>
        public int ActivateAlias { get; private set; }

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
            ActivateOriginCode = card.OriginCode;
            ActivateAlias = card.Alias;
            ActivateController = card.Controller;
            ActivatePosition = card.Position;
            ActivateSequence = card.Sequence;
            ActivateLocation = card.Location;
            ActivateLevel = card.Level;
            ActivateRank = card.Rank;
            ActivateType = card.Type;
            ActivateRace = card.Race;
            ActivateAttack = card.Attack;
            ActivateDefense = card.Defense;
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
            return ActivateId == id || ActivateRawId == id;
        }

        public bool IsActivateCode(IList<int> ids)
        {
            if (ids == null)
                return false;
            foreach (int id in ids)
            {
                if (IsActivateCode(id))
                    return true;
            }
            return false;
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
            return RelatedCard != null && (RelatedCard.Type & (int)type) != 0;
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
