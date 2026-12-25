using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("CyberDragon", "AI_CyberDragon")]
    public class CyberDragonExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Dragon = 70095154;
            public const int Core = 23893227;
            public const int Herz = 56364287;
            public const int Nachster = 1142880;
            public const int Soldier = 46659709;
            public const int Jizukiru = 63941210;
            public const int Drei = 59281922;
            public const int Emergency = 60600126;
            public const int Repair = 86686671;
            public const int Revsystem = 33041277;
            public const int Duplication = 63995093;
            public const int Overload = 3659803;
            public const int Bond = 37630732;
            public const int Duster = 18144506;
            public const int Reborn = 83764718;
            public const int Overflow = 82428674;
            public const int Hole = 53129443;
            public const int Nova = 58069384;
            public const int Infinity = 10443957;
            public const int Rampage = 84058253;
            public const int Fortress = 79229522;
            public const int Megafleet = 87116928;
            public const int Twin = 74157028;
            public const int End = 1546123;
        }

        public CyberDragonExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Infinity, InfinityEffect);
            AddExecutor(ExecutorType.Activate, CardId.Overflow, () => Card.Location == CardLocation.Grave || Enemy.GetFieldCount() > 0 && (Duel.Player == 0 || Enemy.GetMonsterCount() > 0));
            AddExecutor(ExecutorType.Activate, CardId.Duster, DefaultHarpiesFeatherDusterFirst);
            AddExecutor(ExecutorType.Activate, CardId.Hole, DefaultDarkHole);
            AddExecutor(ExecutorType.SpSummon, CardId.Jizukiru, () => (Bot.HasInHandOrHasInMonstersZone(new[] { CardId.Dragon, CardId.Core, CardId.Herz, CardId.Drei, CardId.Nachster }) ||
                Bot.HasInHand(CardId.Emergency) || Bot.HasInMonstersZone(CardId.Infinity)) && DefaultKaijuSpsummon());
            AddExecutor(ExecutorType.SpSummon, CardId.Dragon);
            AddExecutor(ExecutorType.Activate, CardId.Core, () => Card.Location == CardLocation.Grave);
            AddExecutor(ExecutorType.Activate, CardId.Emergency, () => Card.Location != CardLocation.Grave);
            AddExecutor(ExecutorType.Summon, CardId.Core);
            AddExecutor(ExecutorType.Activate, CardId.Herz);
            AddExecutor(ExecutorType.Activate, CardId.Drei, () =>
            {
                // Drei applies the restriction as a cost, even if the level change is negated.
                if (Card.Location == CardLocation.MonsterZone)
                    resolvedEffectIdList.Add(CardId.Drei);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Nachster, () => Card.Location == CardLocation.MonsterZone);
            AddExecutor(ExecutorType.Activate, CardId.Duplication);
            AddExecutor(ExecutorType.SpSummon, CardId.Megafleet, () => Enemy.GetMonstersExtraZoneCount() > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Fortress, () => Enemy.GetMonsters().Any(c => c.IsFaceup() && c.HasRace(CardRace.Machine)));
            AddExecutor(ExecutorType.Activate, CardId.Nova, () => Card.Location == CardLocation.Grave || ActivateDescription == Util.GetStringId(CardId.Nova, 0));
            AddExecutor(ExecutorType.SpSummon, CardId.Infinity);
            AddExecutor(ExecutorType.SpSummon, CardId.Nova);
            AddExecutor(ExecutorType.Activate, CardId.Repair);
            AddExecutor(ExecutorType.Activate, CardId.Soldier, SoldierEffect);
            AddExecutor(ExecutorType.Activate, CardId.Nachster, NachsterEffect);
            AddExecutor(ExecutorType.Activate, CardId.Revsystem);
            AddExecutor(ExecutorType.Summon, CardId.Nachster);
            AddExecutor(ExecutorType.Summon, CardId.Drei);
            AddExecutor(ExecutorType.Summon, CardId.Herz);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, () =>
            {
                int[] priority = { CardId.Infinity, CardId.Nova, CardId.Rampage, CardId.Dragon, CardId.Soldier };
                if (!resolvedEffectIdList.Any(id => id == CardId.Drei || id == CardId.Nachster || id == CardId.Herz))
                    return DefaultMonsterReborn(priority);
                List<ClientCard> machines = Bot.GetGraveyardMonsters().Concat(Enemy.GetGraveyardMonsters())
                    .Where(c => c.HasRace(CardRace.Machine) && c.IsCanRevive() && (c.IsCode(priority) || c.Attack >= 1800))
                    .OrderByDescending(c => c.IsCode(CardId.Infinity, CardId.Nova)).ThenByDescending(c => c.IsCode(CardId.Rampage))
                    .ThenByDescending(c => c.Attack).ToList();
                if (machines.Count == 0)
                    return false;
                AI.SelectCard(machines);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Rampage, () => Util.GetBestEnemySpell(canBeTarget: true) != null ||
                CurrentTiming == -1 && ActivateDescription == 0 && Duel.MainPhase.CanBattlePhase);
            AddExecutor(ExecutorType.Activate, CardId.Bond, () => Duel.MainPhase.CanBattlePhase && Bot.LifePoints > 2100);
            AddExecutor(ExecutorType.Activate, CardId.Overload, () => Bot.Graveyard.Count(c => c.IsCode(CardId.Dragon, CardId.Core, CardId.Herz, CardId.Nachster, CardId.Drei)) >= 2 ||
                !Bot.HasInMonstersZone(new[] { CardId.Infinity, CardId.Rampage }));
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override void OnChainSolved(int chainIndex)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.HasLocation(CardLocation.MonsterZone) &&
                info.IsActivateCode(CardId.Nachster, CardId.Herz) && !Duel.IsCurrentSolvingChainNegated())
                resolvedEffectIdList.Add(info.ActivateId);
            base.OnChainSolved(chainIndex);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            // 两只接触融合怪兽的印刷攻击力为零，出场后才按素材数量计算。
            if ((cardId == CardId.Megafleet || cardId == CardId.Fortress) && positions.Contains(CardPosition.FaceUpAttack))
                return CardPosition.FaceUpAttack;
            return base.OnSelectPosition(cardId, positions);
        }

        private bool InfinityEffect()
        {
            if (Duel.CurrentChain.Count > 0)
                return Duel.LastChainPlayer == 1;
            ClientCard target = Enemy.GetMonsters().Where(c => c.IsAttack() && c.IsFaceup() && !c.IsShouldNotBeTarget() &&
                !c.IsShouldNotBeMonsterTarget())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool SoldierEffect()
        {
            if (Card.Location == CardLocation.Hand)
                AI.SelectCard(CardId.Herz, CardId.Dragon, CardId.Drei, CardId.Jizukiru, CardId.Nachster, CardId.Core, CardId.Soldier);
            return true;
        }

        private bool NachsterEffect()
        {
            if (Card.Location != CardLocation.Hand || (!Bot.HasInHand(new[] { CardId.Herz, CardId.Dragon, CardId.Soldier }) &&
                !Bot.Graveyard.Any(c => c.Attack == 2100 || c.Defense == 2100) && !Bot.HasInHand(CardId.Duplication)))
                return false;
            AI.SelectCard(CardId.Herz, CardId.Dragon, CardId.Soldier, CardId.Drei, CardId.Jizukiru, CardId.Nachster, CardId.Core);
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Infinity) && hint == HintMsg.RemoveXyz)
                return cards.OrderByDescending(c => c.IsCode(CardId.Herz, CardId.Nova)).ThenByDescending(c => c.Controller == 0).Take(min).ToList();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Nachster) && hint == HintMsg.SpSummon)
                return cards.OrderByDescending(c => c.IsCode(CardId.Infinity, CardId.Nova)).ThenByDescending(c => c.IsCode(CardId.Rampage)).Take(min).ToList();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Rampage) && hint == HintMsg.Destroy)
                return cards.Where(c => c.Controller == 1).OrderByDescending(c => c.IsFacedown()).Take(max).ToList();

            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0)
            {
                if (info.IsActivateCode(CardId.Emergency, CardId.Repair) && hint == HintMsg.AddToHand)
                {
                    int search = info.IsActivateCode(CardId.Repair) ? (Bot.HasInHand(CardId.Soldier) ? CardId.Herz : CardId.Soldier) :
                        Bot.HasInHandOrHasInMonstersZone(CardId.Core) ? CardId.Herz : CardId.Core;
                    return cards.OrderByDescending(c => c.IsCode(search)).ThenByDescending(c => c.IsCode(CardId.Nachster))
                        .ThenByDescending(c => c.IsCode(CardId.Dragon)).Take(min).ToList();
                }
                if (info.IsActivateCode(CardId.Core) && hint == HintMsg.AddToHand)
                {
                    int search = Bot.HasInGraveyard(CardId.Herz) && !Bot.HasInHand(CardId.Soldier) ? CardId.Repair :
                        Bot.HasInHand(CardId.Emergency) || Bot.HasInHand(CardId.Duplication) ? CardId.Overflow : CardId.Emergency;
                    return cards.OrderByDescending(c => c.IsCode(search)).ThenByDescending(c => c.IsCode(CardId.Revsystem)).Take(min).ToList();
                }
                if (info.IsActivateCode(CardId.Duplication) && hint == HintMsg.SpSummon)
                    return cards.Take(max).ToList();
                if (info.IsActivateCode(CardId.Rampage) && hint == HintMsg.ToGrave)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Herz)).ThenByDescending(c => c.IsCode(CardId.Core)).Take(max).ToList();
                if (info.IsActivateCode(CardId.Overflow) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Grave).GroupBy(c => c.Level)
                        .Select(g => g.First()).Take(max).ToList();
                if (info.IsActivateCode(CardId.Overflow) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c == Util.GetBestEnemyCard()).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (info.IsActivateCode(CardId.Bond, CardId.Overload, CardId.Nova) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.IsCode(info.HasLocation(CardLocation.Grave) ? CardId.End : CardId.Rampage))
                        .ThenByDescending(c => c.Attack).Take(min).ToList();
                if (info.IsActivateCode(CardId.Bond, CardId.Overload) && hint == HintMsg.FusionMaterial)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Grave).ThenBy(c => c.Attack).Take(min).ToList();
            }
            if (info == null && source == null && hint == HintMsg.FusionMaterial)
                return cards.OrderByDescending(c => c.Controller).ThenBy(c => c.Attack).Take(min).ToList();
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
