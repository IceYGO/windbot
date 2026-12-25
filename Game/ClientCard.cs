using System.Collections.Generic;
using System.IO;
using System.Linq;
using YGOSharp.OCGWrapper;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game
{
    public class ClientCard
    {
        internal Duel Duel { get; set; }

        /// <summary>
        /// The raw ID used by the protocol and database, preserving the exact artwork.
        /// </summary>
        public int RawId { get; private set; }

        /// <summary>
        /// The ID used by the AI. Alternate artworks share the original ID, while distinct cards with the same name by rule retain their own IDs.
        /// </summary>
        public int Id { get; private set; }
        public NamedCard Data { get; private set; }
        public string Name { get; private set; }

        public int Position { get; set; }
        public int Sequence { get; set; }
        public CardLocation Location { get; set; }
        public CardLocation LastLocation { get; set; }
        private int Alias { get; set; }
        public int Level { get; private set; }
        public int Rank { get; private set; }
        public int Type { get; private set; }
        public int Attribute { get; private set; }
        public int Race { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int LScale { get; private set; }
        public int RScale { get; private set; }
        public int LinkCount { get; private set; }
        public int LinkMarker { get; private set; }
        public int BaseAttack { get; private set; }
        public int BaseDefense { get; private set; }
        public int RealPower { get; set; }

        // Reconstructing a ClientCard from a material index requires the original artwork-specific ID sent by the server.
        internal List<int> RawOverlays { get; private set; }
        public int OverlayCount => RawOverlays.Count;
        public IEnumerable<int> Overlays => RawOverlays.Select(NamedCard.GetNonAltartCode);

        public int Owner { get; internal set; }
        public int Controller { get; set; }
        public int Disabled { get; private set; }
        public int ProcCompleted { get; private set; }
        public int SelectSeq { get; set; }
        public int OpParam1 { get; set; }
        public int OpParam2 { get; set; }

        /// <summary>The code for the original name under the rules. It resolves artwork and rule-name aliases and ignores name-changing effects.</summary>
        public int OriginalCodeRule => Data?.OriginalCodeRule ?? Id;

        public int CurrentCode
        {
            get
            {
                int code = Alias != 0 ? Alias : Id;
                if (Location != CardLocation.Grave || code != Id)
                    return code;

                if (IsDisabled() && LastLocation != CardLocation.MonsterZone)
                    return code;

                // Workaround:
                // YGOPro queries the moved card before ocgcore re-enables effects and normally does not refresh the graveyard again.
                // A monster leaving the field can still report a field-only disable (e.g. Effect Veiler) until that same refresh.
                switch (Id)
                {
                    case 41721210: // Dark Magician the Dragon Knight
                    case 47963370: // Magician of Chaos
                    case 59400890: // Dark Magician of Destruction
                    case 88570003: // Dark Magician, the Pharaoh's Servant
                        return 46986414; // Dark Magician
                    case 38517737: // Blue-Eyes Alternative White Dragon
                        return 89631139; // Blue-Eyes White Dragon
                    case 25451383: // Albion the Shrouded Dragon
                    case 37683547: // Albaz the Ashen
                    case 45005708: // The Bystial Aluber
                        return 68468459; // Fallen of Albaz
                    case 1142880: // Cyber Dragon Nachster
                    case 23893227: // Cyber Dragon Core
                    case 56364287: // Cyber Dragon Herz
                    case 59281922: // Cyber Dragon Drei
                        return 70095154; // Cyber Dragon
                    case 17101624: // Harpie Lady the Seductive Dance
                        return 76812113; // Harpie Lady
                    case 84539520: // Amazoness Princess
                        return 15951532; // Amazoness Queen
                    case 80666118: // Scarlight Red Dragon Archfiend
                        return 70902743; // Red Dragon Archfiend
                    default:
                        return code;
                }
            }
        }

        public List<ClientCard> EquipCards { get; set; }
        public ClientCard EquipTarget;
        public List<ClientCard> OwnTargets { get; set; }
        public List<ClientCard> TargetCards { get; set; }

        public bool CanDirectAttack { get; set; }
        public bool Attacked { get; set; }
        public bool IsLastAttacker { get; set; }
        public bool IsSpecialSummoned { get; set; }

        public int[] ActionIndex { get; set; }

        public ClientCard(int id, CardLocation loc, int sequence)
            : this(id, loc, -1 , 0)
        {
        }

        public ClientCard(int id, CardLocation loc, int sequence, int position)
        {
            SetId(id);
            Owner = -1;
            Sequence = sequence;
            Position = position;
            RawOverlays = new List<int>();
            EquipCards = new List<ClientCard>();
            OwnTargets = new List<ClientCard>();
            TargetCards = new List<ClientCard>();
            ActionIndex = new int[16];
            Location = loc;
            LastLocation = 0;
        }

        public void SetId(int id)
        {
            if (RawId == id) return;
            RawId = id;
            Data = NamedCard.Get(id);
            Id = Data?.NonAltartCode ?? id;
            if (Data != null)
            {
                Name = Data.Name;
                Alias = Data.Alias != 0 ? Data.OriginalCodeRule : 0;
            } else {
                Name = null;
                Alias = 0;
            }
        }

        public void Update(BinaryReader packet, Duel duel)
        {
            int flag = packet.ReadInt32();
            if ((flag & (int)Query.Code) != 0)
                SetId(packet.ReadInt32());
            if ((flag & (int)Query.Position) != 0)
            {
                Controller = duel.GetLocalPlayer(packet.ReadByte());
                Location = (CardLocation)packet.ReadByte();
                Sequence = packet.ReadByte();
                Position = packet.ReadByte();
            }
            if ((flag & (int)Query.Alias) != 0)
                Alias = packet.ReadInt32();
            if ((flag & (int)Query.Type) != 0)
                Type = packet.ReadInt32();
            if ((flag & (int)Query.Level) != 0)
                Level = packet.ReadInt32();
            if ((flag & (int)Query.Rank) != 0)
                Rank = packet.ReadInt32();
            if ((flag & (int)Query.Attribute) != 0)
                Attribute = packet.ReadInt32();
            if ((flag & (int)Query.Race) != 0)
                Race = packet.ReadInt32();
            if ((flag & (int)Query.Attack) != 0)
                Attack = packet.ReadInt32();
            if ((flag & (int)Query.Defence) != 0)
                Defense = packet.ReadInt32();
            if ((flag & (int)Query.BaseAttack) != 0)
                BaseAttack = packet.ReadInt32();
            if ((flag & (int)Query.BaseDefence) != 0)
                BaseDefense = packet.ReadInt32();
            if ((flag & (int)Query.Reason) != 0)
                packet.ReadInt32();
            if ((flag & (int)Query.ReasonCard) != 0)
                packet.ReadInt32(); // Int8 * 4
            if ((flag & (int)Query.EquipCard) != 0)
            {
                int controller = duel.GetLocalPlayer(packet.ReadByte());
                int location = packet.ReadByte();
                int sequence = packet.ReadByte();
                int subSequence = packet.ReadByte();
                SetEquipTarget(duel.GetCard(controller, location, sequence, subSequence));
            }
            if ((flag & (int)Query.TargetCard) != 0)
            {
                ClearOutgoingCardTargets();
                int count = packet.ReadInt32();
                for (int i = 0; i < count; ++i)
                {
                    int controller = duel.GetLocalPlayer(packet.ReadByte());
                    int location = packet.ReadByte();
                    int sequence = packet.ReadByte();
                    int subSequence = packet.ReadByte();
                    AddCardTarget(duel.GetCard(controller, location, sequence, subSequence));
                }
            }
            if ((flag & (int)Query.OverlayCard) != 0)
            {
                RawOverlays.Clear();
                int count = packet.ReadInt32();
                for (int i = 0; i < count; ++i)
                    RawOverlays.Add(packet.ReadInt32());
            }
            if ((flag & (int)Query.Counters) != 0)
            {
                int count = packet.ReadInt32();
                for (int i = 0; i < count; ++i)
                    packet.ReadInt32(); // Int16 * 2
            }
            if ((flag & (int)Query.Owner) != 0)
                Owner = duel.GetLocalPlayer(packet.ReadInt32());
            if ((flag & (int)Query.Status) != 0) {
                int status = packet.ReadInt32();
                const int STATUS_DISABLED = 0x0001;
                const int STATUS_PROC_COMPLETE = 0x0008;
                Disabled = status & STATUS_DISABLED;
                ProcCompleted = status & STATUS_PROC_COMPLETE;
            }
            if ((flag & (int)Query.LScale) != 0)
                LScale = packet.ReadInt32();
            if ((flag & (int)Query.RScale) != 0)
                RScale = packet.ReadInt32();
            if ((flag & (int)Query.Link) != 0)
            {
                LinkCount = packet.ReadInt32();
                LinkMarker = packet.ReadInt32();
            }
        }

        /// <summary>
        /// Sets the monster equipped by this card and keeps both sides of the equip relation in sync.
        /// For example, call this method on an equip spell such as Axe of Despair with the equipped
        /// monster as <paramref name="target"/>; the spell stores the monster in <see cref="EquipTarget"/>,
        /// while the monster stores the spell in <see cref="EquipCards"/>.
        /// </summary>
        public void SetEquipTarget(ClientCard target)
        {
            if (EquipTarget == target)
            {
                if (target != null && !target.EquipCards.Contains(this))
                    target.EquipCards.Add(this);
                return;
            }

            if (EquipTarget != null)
                EquipTarget.EquipCards.RemoveAll(card => card == this);
            EquipTarget = target;
            if (target != null && !target.EquipCards.Contains(this))
                target.EquipCards.Add(this);
        }

        /// <summary>
        /// Clears every equip relation involving this card. On an equip spell such as Axe of Despair,
        /// this detaches it from its equipped monster; on that monster, it detaches every equip card.
        /// This is therefore broader than calling <see cref="SetEquipTarget"/> with a null target.
        /// </summary>
        public void ClearEquipRelations()
        {
            SetEquipTarget(null);
            foreach (ClientCard equipCard in EquipCards.ToList())
                equipCard.SetEquipTarget(null);
            EquipCards.Clear();
        }

        /// <summary>
        /// Adds an outgoing persistent card-target relation and keeps the target's incoming relation in sync.
        /// This is separate from an equip relation: after Axe of Despair resolves, its equipped monster is
        /// represented by <see cref="EquipTarget"/>, not by <see cref="TargetCards"/>.
        /// </summary>
        public void AddCardTarget(ClientCard target)
        {
            if (target == null) return;
            if (!TargetCards.Contains(target))
                TargetCards.Add(target);
            if (!target.OwnTargets.Contains(this))
                target.OwnTargets.Add(this);
        }

        /// <summary>
        /// Removes one outgoing persistent card-target relation from this card and the matching incoming
        /// relation from the target. It does not alter <see cref="EquipTarget"/> or <see cref="EquipCards"/>.
        /// </summary>
        public void RemoveCardTarget(ClientCard target)
        {
            if (target == null) return;
            TargetCards.RemoveAll(card => card == target);
            target.OwnTargets.RemoveAll(card => card == this);
        }

        /// <summary>
        /// Clears only the persistent targets owned by this card while preserving cards that target this card.
        /// Equip relations, such as Axe of Despair equipping a monster, are maintained separately.
        /// </summary>
        private void ClearOutgoingCardTargets()
        {
            foreach (ClientCard card in TargetCards.ToList())
                RemoveCardTarget(card);
            TargetCards.Clear();
        }

        /// <summary>
        /// Clears both outgoing and incoming persistent card-target relations involving this card.
        /// It does not clear equip relations: a monster's Axe of Despair remains in <see cref="EquipCards"/>
        /// until <see cref="ClearEquipRelations"/> is called.
        /// </summary>
        public void ClearCardTargets()
        {
            ClearOutgoingCardTargets();
            foreach (ClientCard card in OwnTargets.ToList())
                card.RemoveCardTarget(this);
            OwnTargets.Clear();
        }

        public bool HasLinkMarker(int dir)
        {
            return (LinkMarker & dir) != 0;
        }

        public bool HasLinkMarker(CardLinkMarker dir)
        {
            return (LinkMarker & (int)dir) != 0;
        }

        public int GetLinkedZones()
        {
            if (!HasType(CardType.Link) || Location != CardLocation.MonsterZone)
                return 0;
            int zones = 0;
            if (Sequence > 0 && Sequence <= 4 && HasLinkMarker(CardLinkMarker.Left))
                zones |= 1 << (Sequence - 1);
            if (Sequence <= 3 && HasLinkMarker(CardLinkMarker.Right))
                zones |= 1 << (Sequence + 1);
            if (Sequence == 0 && HasLinkMarker(CardLinkMarker.TopRight)
                || Sequence == 1 && HasLinkMarker(CardLinkMarker.Top)
                || Sequence == 2 && HasLinkMarker(CardLinkMarker.TopLeft))
                zones |= (1 << 5) | (1 << (16 + 6));
            if (Sequence == 2 && HasLinkMarker(CardLinkMarker.TopRight)
                || Sequence == 3 && HasLinkMarker(CardLinkMarker.Top)
                || Sequence == 4 && HasLinkMarker(CardLinkMarker.TopLeft))
                zones |= (1 << 6) | (1 << (16 + 5));
            if (Sequence == 5)
            {
                if (HasLinkMarker(CardLinkMarker.BottomLeft))
                    zones |= 1 << 0;
                if (HasLinkMarker(CardLinkMarker.Bottom))
                    zones |= 1 << 1;
                if (HasLinkMarker(CardLinkMarker.BottomRight))
                    zones |= 1 << 2;
                if (HasLinkMarker(CardLinkMarker.TopLeft))
                    zones |= 1 << (16 + 4);
                if (HasLinkMarker(CardLinkMarker.Top))
                    zones |= 1 << (16 + 3);
                if (HasLinkMarker(CardLinkMarker.TopRight))
                    zones |= 1 << (16 + 2);
            }
            if (Sequence == 6)
            {
                if (HasLinkMarker(CardLinkMarker.BottomLeft))
                    zones |= 1 << 2;
                if (HasLinkMarker(CardLinkMarker.Bottom))
                    zones |= 1 << 3;
                if (HasLinkMarker(CardLinkMarker.BottomRight))
                    zones |= 1 << 4;
                if (HasLinkMarker(CardLinkMarker.TopLeft))
                    zones |= 1 << (16 + 2);
                if (HasLinkMarker(CardLinkMarker.Top))
                    zones |= 1 << (16 + 1);
                if (HasLinkMarker(CardLinkMarker.TopRight))
                    zones |= 1 << (16 + 0);
            }
            return zones;
        }

        public bool HasType(CardType type)
        {
            int cardType = Type != 0 ? Type : (Data?.Type ?? 0);
            return (cardType & (int)type) != 0;
        }

        public bool HasOriginalType(CardType type)
        {
            return Data?.HasType(type) == true;
        }

        public bool HasPosition(CardPosition position)
        {
            return (Position & (int)position) != 0;
        }

        public bool HasAttribute(CardAttribute attribute)
        {
            return (Attribute & (int)attribute) != 0;
        }

        public bool HasRace(CardRace race)
        {
            return (Race & (int)race) != 0;
        }

        public bool HasSetcode(int setcode)
        {
            if (Data == null) return false;
            long setcodes = Data.Setcode;
            int settype = setcode & 0xfff;
            int setsubtype = setcode & 0xf000;
            while (setcodes > 0)
            {
                long check_setcode = setcodes & 0xffff;
                setcodes >>= 16;
                if ((check_setcode & 0xfff) == settype && (check_setcode & 0xf000 & setsubtype) == setsubtype) return true;
            }
            return false;
        }

        public bool IsMonster()
        {
            return HasType(CardType.Monster);
        }

        public bool IsTuner()
        {
            return HasType(CardType.Tuner);
        }

        public bool IsSpell()
        {
            return HasType(CardType.Spell);
        }

        public bool IsTrap()
        {
            return HasType(CardType.Trap);
        }

        public bool IsExtraCard()
        {
            return HasType(CardType.Fusion) || HasType(CardType.Synchro) || HasType(CardType.Xyz) || HasType(CardType.Link);
        }

        public bool IsFaceup()
        {
            return HasPosition(CardPosition.FaceUp);
        }

        public bool IsFacedown()
        {
            return HasPosition(CardPosition.FaceDown);
        }

        public bool IsAttack()
        {
            return HasPosition(CardPosition.Attack);
        }

        public bool IsDefense()
        {
            return HasPosition(CardPosition.Defence);
        }

        public bool IsDisabled()
        {
            return Disabled != 0;
        }

        public bool IsCanRevive()
        {
            return ProcCompleted != 0 || !(IsExtraCard() || HasType(CardType.Ritual) || HasType(CardType.SpSummon));
        }

        /// <summary>
        /// Matches Id and, for tokens only, OriginalCodeRule. Tokens from different sources can share a name.
        /// Compare Id directly to distinguish token sources. Temporary name changes never affect this check.
        /// </summary>
        public bool IsCode(int id)
        {
            return Id == id || (HasOriginalType(CardType.Token) && OriginalCodeRule == id);
        }

        public bool IsCode(IList<int> ids)
        {
            return ids.Contains(Id) || (HasOriginalType(CardType.Token) && ids.Contains(OriginalCodeRule));
        }

        public bool IsCode(params int[] ids)
        {
            return IsCode((IList<int>)ids);
        }

        public bool IsOnField()
        {
            return Location == CardLocation.MonsterZone || Location == CardLocation.SpellZone || Location == CardLocation.PendulumZone || Location == CardLocation.FieldZone;
        }

        public bool HasXyzMaterial()
        {
            return OverlayCount > 0;
        }

        public bool HasXyzMaterial(int count)
        {
            return OverlayCount >= count;
        }

        public bool HasXyzMaterial(int count, int cardid)
        {
            return OverlayCount >= count && Overlays.Contains(NamedCard.GetNonAltartCode(cardid));
        }

        public int GetDefensePower()
        {
            return IsAttack() ? Attack : Defense;
        }

        public bool Equals(ClientCard card)
        {
            return ReferenceEquals(this, card);
        }
    }
}
