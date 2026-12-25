using System;
using System.Linq;
using WindBot.Game.AI.Enums;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI
{
    public static class CardExtension
    {
        private static class CardId
        {
            public const int WitchcrafterHaine = 84523092;
            public const int BlueEyesWhiteDragon = 89631139;
            public const int BlueEyesAlternativeWhiteDragon = 38517737;
            public const int TrueLight = 62089826;
            public const int SprightElf = 27381364;
            public const int DarkMagicianTheDragonKnight = 41721210;
            public const int XyzVeil = 96457619;
            public const int ZwTornadoBringer = 81471108;
            public const int MekkKnightCrusadiaAvramax = 21887175;
            public const int K9ZeroZeroLupus = 91025875;
            public const int EnhancedMetalmorph = 89812483;
            public const int LoThePrayersOfTheVoicelessVoice = 25801745;
            public const int BarrierOfTheVoicelessVoice = 98477480;
            public const int MudragonOfTheSwamp = 54757758;
        }

        /// <summary>
        /// Is this monster is invincible to battle?
        /// </summary>
        public static bool IsMonsterInvincible(this ClientCard card)
        {
            return !card.IsDisabled() &&
                (card.Controller == 0 && Enum.IsDefined(typeof(InvincibleBotMonster), card.Id) ||
                 card.Controller == 1 && Enum.IsDefined(typeof(InvincibleEnemyMonster), card.Id));
        }

        /// <summary>
        /// Is this monster is dangerous to attack?
        /// </summary>
        public static bool IsMonsterDangerous(this ClientCard card)
        {
            return !card.IsDisabled() &&
                (Enum.IsDefined(typeof(DangerousMonster), card.Id) || (card.HasSetcode(0x18d) && (card.HasType(CardType.Ritual) || card.EquipCards.Count > 0)));
        }

        /// <summary>
        /// Do this monster prevents activation of opponent's effect monsters in battle?
        /// </summary>
        public static bool IsMonsterHasPreventActivationEffectInBattle(this ClientCard card)
        {
            return !card.IsDisabled() && Enum.IsDefined(typeof(PreventActivationEffectInBattle), card.Id);
        }

        /// <summary>
        /// Can this monster attack while it is in face-up Defense Position?
        /// </summary>
        public static bool IsMonsterAttackWhileInDefPos(this ClientCard card)
        {
            return card.IsFaceup() && card.IsDefense() && !card.IsDisabled()
                && Enum.IsDefined(typeof(DefenseAttackMonster), card.Id);
        }

        /// <summary>
        /// Get the power this monster uses to attack in its current position.
        /// </summary>
        public static int GetAttackPower(this ClientCard card)
        {
            if (card.IsMonsterAttackWhileInDefPos()
                && !Enum.IsDefined(typeof(DefenseAttackWithAttackValueMonster), card.Id))
                return card.Defense;
            return card.Attack;
        }

        /// <summary>
        /// Should the bot avoid selecting this card as an effect target?
        /// </summary>
        public static bool IsShouldNotBeTarget(this ClientCard card)
        {
            if (card.Controller == 1 && card.Duel != null)
            {
                ClientField enemy = card.Duel.Fields[1];
                if (card.Location == CardLocation.SpellZone && enemy.HasInMonstersZone(CardId.DarkMagicianTheDragonKnight, notDisabled: true, faceUp: true))
                    return true;
                if (card.Location == CardLocation.MonsterZone)
                {
                    if (card.IsFaceup() && card.HasAttribute(CardAttribute.Light) &&
                        enemy.HasInSpellZone(CardId.BarrierOfTheVoicelessVoice, notDisabled: true, faceUp: true) &&
                        enemy.MonsterZone.Any(ritual => ritual != null && ritual.IsFaceup() && ritual.HasType(CardType.Ritual) && ritual.HasAttribute(CardAttribute.Light) &&
                            (enemy.HasInSpellZone(CardId.LoThePrayersOfTheVoicelessVoice, faceUp: true) ||
                             enemy.MonsterZone.Any(lo => lo != null && lo != ritual && lo.IsFaceup() && lo.IsCode(CardId.LoThePrayersOfTheVoicelessVoice)))))
                        return true;
                    if (card.IsFaceup() && (card.IsCode(CardId.BlueEyesWhiteDragon) ||
                        card.IsCode(CardId.BlueEyesAlternativeWhiteDragon) && !card.IsDisabled()) &&
                        enemy.HasInSpellZone(CardId.TrueLight, notDisabled: true, faceUp: true))
                        return true;
                    foreach (ClientCard protector in enemy.MonsterZone)
                    {
                        if (protector == null || protector == card || !protector.IsFaceup() || protector.IsDisabled())
                            continue;
                        if (protector.IsCode(CardId.WitchcrafterHaine) && card.IsFaceup() && card.HasRace(CardRace.SpellCaster))
                            return true;
                        if (protector.IsCode(CardId.SprightElf) && (protector.GetLinkedZones() & (1 << card.Sequence)) != 0)
                            return true;
                    }
                }
            }
            if (card.Location == CardLocation.MonsterZone && card.IsFaceup() && card.Duel != null &&
                card.Duel.Fields[1].MonsterZone.Any(c => c != null && c.IsCode(CardId.MudragonOfTheSwamp) &&
                    c.IsFaceup() && !c.IsDisabled() && (c == card || (c.Attribute & card.Attribute) != 0)))
                return true;
            if (card.Location == CardLocation.MonsterZone && card.HasXyzMaterial() && card.Duel != null &&
                card.Duel.Fields.Any(field => field.HasInSpellZone(CardId.XyzVeil, true, true)))
                return true;
            if (card.EquipCards.Any(e => e.Controller == 1 && e.IsCode(CardId.ZwTornadoBringer) && e.IsFaceup() && !e.IsDisabled()))
                return true;
            if (card.IsCode(CardId.MekkKnightCrusadiaAvramax) && card.Location == CardLocation.MonsterZone && card.LastLocation == CardLocation.Extra &&
                card.IsSpecialSummoned && card.IsFaceup() && !card.IsDisabled())
                return true;
            return card.IsFaceup() && !card.IsDisabled() && !card.HasType(CardType.Normal)
                && (Enum.IsDefined(typeof(ShouldNotBeTarget), card.Id) || card.Overlays.Any(code => code == CardId.K9ZeroZeroLupus));
        }

        /// <summary>
        /// Is this card shouldn't be tried to be selected as target of monster?
        /// </summary>
        public static bool IsShouldNotBeMonsterTarget(this ClientCard card)
        {
            return card.IsFaceup() && !card.IsDisabled() && Enum.IsDefined(typeof(ShouldNotBeMonsterTarget), card.Id)
                || card.EquipCards.Any(c => c.IsCode(CardId.EnhancedMetalmorph) && !c.IsDisabled());
        }

        /// <summary>
        /// Is this card shouldn't be tried to be selected as target of spell & trap?
        /// </summary>
        public static bool IsShouldNotBeSpellTrapTarget(this ClientCard card)
        {
            return card.IsFaceup() && !card.IsDisabled() && Enum.IsDefined(typeof(ShouldNotBeSpellTrapTarget), card.Id)
                || card.EquipCards.Any(c => c.IsCode(CardId.EnhancedMetalmorph) && !c.IsDisabled());
        }

        /// <summary>
        /// Is this monster should be disabled (with Breakthrough Skill) before it use effect and release or banish itself?
        /// </summary>
        public static bool IsMonsterShouldBeDisabledBeforeItUseEffect(this ClientCard card)
        {
            return !card.IsDisabled() && Enum.IsDefined(typeof(ShouldBeDisabledBeforeItUseEffectMonster), card.Id);
        }

        public static bool IsFloodgate(this ClientCard card)
        {
            return Enum.IsDefined(typeof(Floodgate), card.Id);
        }

        public static bool IsOneForXyz(this ClientCard card)
        {
            return Enum.IsDefined(typeof(OneForXyz), card.Id);
        }

        public static bool IsFusionSpell(this ClientCard card)
        {
            return Enum.IsDefined(typeof(FusionSpell), card.Id);
        }

        /// <summary>
        /// Is this monster not be synchro material?
        /// </summary>
        public static bool IsMonsterNotBeSynchroMaterial(this ClientCard card)
        {
            return Enum.IsDefined(typeof(NotBeSynchroMaterialMonster), card.Id);
        }

        /// <summary>
        /// Is this monster not be xyz material?
        /// </summary>
        public static bool IsMonsterNotBeXyzMaterial(this ClientCard card)
        {
            return Enum.IsDefined(typeof(NotBeXyzMaterialMonster), card.Id);
        }

        public static bool IsMonsterNotBeSummonTribute(this ClientCard card)
        {
            // 同名衍生物可能由不同卡片特殊召唤，附加的解放限制也可能不同，因此按 Id 判断，不能按 OriginalCodeRule 合并。
            return Enum.IsDefined(typeof(NotBeSummonTributeMonster), card.Id);
        }
    }
}
