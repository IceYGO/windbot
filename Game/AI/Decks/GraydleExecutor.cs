using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Graydle", "AI_Graydle")]
    public class GraydleExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Eagle = 29834183;
            public const int Cobra = 93445074;
            public const int Alligator = 66451379;
            public const int Slime = 20056760;
            public const int Junior = 80250319;
            public const int Gameciel = 55063751;
            public const int MaxxC = 23434538;
            public const int Veiler = 97268402;
            public const int Impact = 2759860;
            public const int Salvage = 96947648;
            public const int Duster = 18144507;
            public const int DarkHole = 53129443;
            public const int Typhoon = 5318639;
            public const int Split = 75361204;
            public const int Parasite = 49966595;
            public const int Torrential = 53582587;
            public const int Strike = 40605147;
            public const int Dragon = 52145422;
            public const int Trishula = 52687916;
            public const int Scarlight = 80666118;
            public const int ScrapDragon = 76774528;
            public const int BlackRose = 73580471;
            public const int CoralDragon = 42566602;
            public const int Ametrix = 76359406;
            public const int Catastor = 26593852;
            public const int Hastorr = 70913714;
            public const int Grampulse = 85252081;
            public const int NightmareShark = 31320433;
            public const int BreakSword = 62709239;
            public const int Zenmaines = 78156759;
            public const int Toad = 90809975;
        }

        public GraydleExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Toad, () => Card.Location == CardLocation.Grave || Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, CardId.Veiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.Strike, DefaultSolemnStrike);
            AddExecutor(ExecutorType.Activate, CardId.Eagle);
            AddExecutor(ExecutorType.Activate, CardId.Alligator);
            AddExecutor(ExecutorType.Activate, CardId.Cobra);
            AddExecutor(ExecutorType.Activate, CardId.Dragon);
            AddExecutor(ExecutorType.Activate, CardId.Trishula);
            AddExecutor(ExecutorType.Activate, CardId.Scarlight, DefaultScarlightRedDragonArchfiendEffect);
            AddExecutor(ExecutorType.Activate, CardId.BlackRose, () => ActivateDescription != Util.GetStringId(CardId.BlackRose, 1) &&
                Enemy.GetFieldCount() >= Bot.GetFieldCount());
            AddExecutor(ExecutorType.Activate, CardId.Ametrix);
            AddExecutor(ExecutorType.Activate, CardId.Catastor);
            AddExecutor(ExecutorType.Activate, CardId.Hastorr);
            AddExecutor(ExecutorType.Activate, CardId.Zenmaines);
            AddExecutor(ExecutorType.Activate, CardId.CoralDragon, () => Card.Location == CardLocation.Grave || Util.GetProblematicEnemyCard(0, true) != null);
            AddExecutor(ExecutorType.Activate, CardId.ScrapDragon, DestroyPair);
            AddExecutor(ExecutorType.Activate, CardId.BreakSword, DestroyPair);
            AddExecutor(ExecutorType.Activate, CardId.Grampulse, () => ActivateDescription == Util.GetStringId(CardId.Grampulse, 0) &&
                Util.GetBestEnemySpell(canBeTarget: true) != null);
            AddExecutor(ExecutorType.Activate, CardId.NightmareShark, () => ActivateDescription == Util.GetStringId(CardId.NightmareShark, 1) &&
                Duel.MainPhase.CanBattlePhase && Enemy.GetMonsterCount() > 0 && Enemy.LifePoints <= Card.Attack);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, () => Enemy.GetMonsterCount() > 0 &&
                Enemy.GetMonsterCount() > Bot.GetMonsterCount() && DefaultTorrentialTribute());
            AddExecutor(ExecutorType.Activate, CardId.Split, SplitEffect);
            AddExecutor(ExecutorType.Activate, CardId.Parasite, () => Duel.Player == 1 && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Activate, CardId.Duster, DefaultHarpiesFeatherDusterFirst);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DefaultDarkHole);
            AddExecutor(ExecutorType.SpSummon, CardId.Gameciel, () => Duel.MainPhase.CanBattlePhase &&
                (Bot.HasInHand(Thieves) || Bot.GetMonsters().Any(c => c.IsCode(Thieves))) && DefaultKaijuSpsummon());
            AddExecutor(ExecutorType.Activate, CardId.Salvage);
            AddExecutor(ExecutorType.Activate, CardId.Junior);
            AddExecutor(ExecutorType.Activate, CardId.Slime, SlimeEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.Toad);
            AddExecutor(ExecutorType.SpSummon, CardId.NightmareShark, () => Duel.MainPhase.CanBattlePhase && Enemy.LifePoints <= 2000 && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, () => Enemy.GetFieldCount() > 0 && Enemy.Hand.Count + Enemy.Graveyard.Count > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Dragon);
            AddExecutor(ExecutorType.Activate, CardId.Impact, ImpactEffect);
            AddExecutor(ExecutorType.Summon, CardId.Junior, () => Bot.HasInGraveyard(CardId.Dragon) ||
                Bot.HasInGraveyard(CardId.Junior) && Bot.HasInExtra(CardId.Toad) ||
                Bot.HasInHand(Thieves) && Bot.Graveyard.Any(c => c.IsCode(Thieves)));
            AddExecutor(ExecutorType.Summon, CardId.Alligator, () => Bot.HasInSpellZone(CardId.Impact) && HasImpactTarget());
            AddExecutor(ExecutorType.Summon, CardId.Eagle, CanCrash);
            AddExecutor(ExecutorType.Summon, CardId.Cobra, CanCrash);
            AddExecutor(ExecutorType.Summon, CardId.Alligator, CanCrash);
            AddExecutor(ExecutorType.Summon, CardId.Cobra, () => Bot.HasInHandOrInSpellZone(CardId.Split));
            AddExecutor(ExecutorType.Summon, CardId.Junior, () => Bot.Graveyard.Any(c => c.IsCode(Thieves)));
            AddExecutor(ExecutorType.SpSummon, CardId.Scarlight, DefaultScarlightRedDragonArchfiendSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.ScrapDragon, () => Enemy.GetFieldCount() > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, () => Enemy.GetFieldCount() > Bot.GetFieldCount());
            AddExecutor(ExecutorType.SpSummon, CardId.CoralDragon, () => Bot.Hand.Count > 0 && Util.GetProblematicEnemyCard(0, true) != null);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, DefaultCatastorSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Ametrix, () => !CanStealByBattle());
            AddExecutor(ExecutorType.SpSummon, CardId.Hastorr, () => Util.GetBestPower(Enemy) > 2100);
            AddExecutor(ExecutorType.SpSummon, CardId.Grampulse, () => Util.GetBestEnemySpell(canBeTarget: true) != null && !CanStealByBattle());
            AddExecutor(ExecutorType.SpSummon, CardId.BreakSword, () => Util.GetProblematicEnemyCard(0, true) != null && !CanStealByBattle());
            AddExecutor(ExecutorType.SpSummon, CardId.Zenmaines, () => !Duel.MainPhase.CanBattlePhase && Bot.GetSpellCountWithoutField() >= 5);
            AddExecutor(ExecutorType.Summon, CardId.Eagle, () => Bot.HasInHandOrInSpellZone(CardId.Split) || Bot.HasInSpellZone(CardId.Impact) && Bot.HasInHandOrInGraveyard(CardId.Slime));
            AddExecutor(ExecutorType.Summon, CardId.Alligator, () => Bot.HasInHandOrInSpellZone(CardId.Split));
            AddExecutor(ExecutorType.Summon, () => Card.IsCode(Thieves) && Duel.MainPhase.CanBattlePhase && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, CardId.Eagle);
            AddExecutor(ExecutorType.MonsterSet, CardId.Alligator);
            AddExecutor(ExecutorType.MonsterSet, CardId.Cobra);
            AddExecutor(ExecutorType.MonsterSet, CardId.Junior);
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, () => Card.IsCode(Thieves) && (CanCrash() ||
                Duel.MainPhase.CanBattlePhase && Enemy.GetMonsterCount() == 0) ? Card.IsDefense() : DefaultMonsterRepos());
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        private static readonly int[] Thieves = { CardId.Eagle, CardId.Alligator, CardId.Cobra };

        public override bool OnSelectYesNo(int desc)
        {
            // 复活同名卡已经凑齐饼蛙素材，第三只留在手里支付无效代价。
            if (desc == Util.GetStringId(CardId.Junior, 1) && Bot.HasInExtra(CardId.Toad) &&
                Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Junior)) >= 2)
                return false;
            return base.OnSelectYesNo(desc);
        }

        private bool CanStealByBattle()
        {
            return Duel.MainPhase.CanBattlePhase && Bot.GetSpellCountWithoutField() < 5 &&
                Bot.GetFaceupMonsters().Any(c => c.IsCode(Thieves) && c.IsAttack() &&
                    Enemy.GetFaceupMonsters().Any(e => e.IsAttack() && e.Attack >= c.Attack && e.Attack - c.Attack < Bot.LifePoints));
        }

        private bool DestroyPair()
        {
            ClientCard target = Util.GetBestEnemyMonster(Enemy.GetMonsters().Where(c => !c.IsShouldNotBeMonsterTarget()), canBeTarget: true)
                ?? Util.GetBestEnemySpell(canBeTarget: true);
            if (target == null)
                return false;
            // 鹰被怪兽效果破坏后可以夺取另一只怪兽。缺少鹰时只用断碎剑自身换掉威胁。
            return Bot.HasInMonstersZone(CardId.Eagle, faceUp: true) ||
                Card.IsCode(CardId.BreakSword) && Util.GetProblematicEnemyCard(2000, true) != null;
        }

        private bool CanCrash()
        {
            return Duel.MainPhase.CanBattlePhase && Bot.GetSpellCountWithoutField() < 5 &&
                Enemy.GetMonsters().Any(c => c.IsAttack() && c.Attack >= Card.Attack && c.Attack - Card.Attack < Bot.LifePoints);
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            if (attacker.IsCode(Thieves) && Bot.GetSpellCountWithoutField() < 5)
            {
                foreach (ClientCard target in defenders.Where(c => c.IsAttack()).OrderBy(c => c.Attack))
                {
                    attacker.RealPower = attacker.GetAttackPower();
                    target.RealPower = target.GetDefensePower();
                    if (OnPreBattleBetween(attacker, target) && target.RealPower >= attacker.RealPower &&
                        target.RealPower - attacker.RealPower < Bot.LifePoints)
                        return AI.Attack(attacker, target);
                }
            }
            return base.OnSelectAttackTarget(attacker, defenders);
        }

        private bool ImpactEffect()
        {
            if (!Card.IsFaceup() || Card.Location == CardLocation.Hand)
                return !Bot.HasInSpellZone(CardId.Impact, faceUp: true);
            if (Duel.Phase == DuelPhase.End)
            {
                bool canRevive = Bot.HasInGraveyard(CardId.Junior) && Bot.HasInExtra(CardId.Toad) ||
                    Bot.HasInHand(Thieves) && Bot.Graveyard.Any(c => c.IsCode(Thieves));
                AI.SelectCard(canRevive ? CardId.Junior : CardId.Alligator,
                    CardId.Eagle, CardId.Cobra, CardId.Junior, CardId.Slime, CardId.Split, CardId.Parasite, CardId.Impact);
                return true;
            }
            return Bot.HasInMonstersZone(CardId.Alligator, faceUp: true) && HasImpactTarget();
        }

        private bool HasImpactTarget()
        {
            if (Enemy.GetMonsterCount() == 0)
                return false;
            return Util.GetBestEnemySpell(canBeTarget: true) != null || Enemy.GetMonsterCount() > 1 &&
                Enemy.GetMonsters().Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget());
        }

        private bool SplitEffect()
        {
            if (Card.IsFacedown())
            {
                ClientCard target = Bot.GetMonsters().Where(c => c.IsFaceup() && c.IsCode(Thieves))
                    .OrderByDescending(c => c.IsCode(CardId.Cobra)).FirstOrDefault();
                if (target == null)
                    return false;
                AI.SelectCard(target);
            }
            else
            {
                AI.SelectCard(CardId.Slime, CardId.Eagle, CardId.Alligator, CardId.Cobra, CardId.Junior);
                AI.SelectNextCard(CardId.Eagle, CardId.Alligator, CardId.Cobra, CardId.Junior, CardId.Slime);
            }
            return true;
        }

        private bool SlimeEffect()
        {
            if (Card.Location == CardLocation.MonsterZone)
            {
                AI.SelectCard(CardId.Eagle, CardId.Alligator, CardId.Cobra, CardId.Dragon, CardId.Junior);
                return true;
            }
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(Thieves));
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Toad))
            {
                if (hint == HintMsg.ToGrave)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Hand).ThenByDescending(c => c.IsCode(Thieves))
                        .ThenBy(c => c.IsCode(CardId.Toad)).ThenBy(c => c.Attack).Take(min).ToList();
                if (hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Junior) && !Bot.HasInHand(CardId.Junior))
                        .ThenByDescending(c => c.IsCode(CardId.Gameciel, CardId.Eagle)).ThenByDescending(c => c.IsCode(CardId.Toad)).Take(min).ToList();
            }
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Junior) && hint == HintMsg.SpSummon)
                return cards.OrderByDescending(c => c.IsCode(CardId.Dragon))
                    .ThenByDescending(c => c.IsCode(CardId.Junior) && Bot.HasInExtra(CardId.Toad))
                    .ThenByDescending(c => c.IsCode(Thieves))
                    .ThenByDescending(c => c.Attack).Take(min).ToList();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.NightmareShark) && hint == HintMsg.Faceup)
                return cards.OrderByDescending(c => c == source).Take(min).ToList();
            if (source != null && source.Controller == 0 && source.IsCode(Thieves) && hint == HintMsg.Equip)
            {
                ClientCard target = Util.GetBestEnemyMonster(cards, onlyFaceup: true);
                return cards.OrderByDescending(c => c == target).ThenByDescending(c => c.Attack).Take(min).ToList();
            }
            if (source != null && source.Controller == 0 && hint == HintMsg.Destroy)
            {
                if (source.IsCode(CardId.ScrapDragon, CardId.BreakSword, CardId.Zenmaines, CardId.Grampulse))
                    return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c == Util.GetBestEnemyCard(false, true))
                        .ThenByDescending(c => c.IsCode(CardId.Eagle) && c.Location == CardLocation.MonsterZone)
                        .ThenByDescending(c => c == source).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Impact))
                {
                    if (cards.All(c => c.Controller == 0))
                        return cards.OrderByDescending(c => c.IsCode(CardId.Alligator)).Take(min).ToList();
                    return cards.OrderByDescending(c => c == Util.GetBestEnemySpell(canBeTarget: true)).ThenBy(c => c.Attack).Take(min).ToList();
                }
                if (source.IsCode(CardId.Dragon))
                    return cards.OrderByDescending(c => c == Util.GetBestEnemyCard(false, true)).ThenByDescending(c => c.Attack).Take(max).ToList();
                if (source.IsCode(CardId.Slime))
                    return cards.OrderByDescending(c => c.IsCode(CardId.Eagle)).ThenByDescending(c => c.IsCode(Thieves)).ThenBy(c => c.EquipTarget != null).Take(min).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
