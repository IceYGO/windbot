using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Inzektor", "AI_Inzektor")]
    class InzektorExecutor : DefaultExecutor
    {
        private const int TradeIn = 38120068;
        private const int GoldSarcophagus = 75500286;
        private const int Dragonfly = 68184115;
        private const int Centipede = 21790410;
        private const int Hornet = 69207766;
        private const int Ladybug = 2461031;
        private const int Mantis = 94573223;
        private const int DarkArmed = 65192027;
        private const int Cardcar = 45812361;
        private const int Duality = 98645731;
        private const int Foolish = 81439173;
        private const int Allure = 1475311;
        private const int Sword = 16550875;
        private const int Volcasaurus = 29669359;
        private const int Gaia = 91949988;
        private const int Tiras = 31386180;
        private const int Zenmaines = 78156759;
        private const int Leviair = 95992081;
        private const int Leviathan = 69610924;
        private const int Nightmare = 359563;
        private const int Brilliant = 47805931;
        private const int Utopia = 84013237;
        private const int ExaStag = 26211048;
        private const int Bounzer = 92661479;
        private const int Muzurhythm = 26563200;
        private const int Melomelody = 88942504;

        private bool revivedWithMantis;
        private readonly HashSet<ClientCard> usedCentipedes = new HashSet<ClientCard>();

        private bool HasEquip => Bot.HasInHandOrInGraveyard(Hornet) || Bot.HasInHandOrInGraveyard(Ladybug);

        private bool CanExtend => (Bot.HasInHandOrHasInMonstersZone(Dragonfly) ||
            Bot.HasInGraveyard(Dragonfly) && (Bot.HasInHand(_CardId.MonsterReborn) || Bot.HasInSpellZone(_CardId.CallOfTheHaunted))) &&
            (Bot.HasInHandOrInGraveyard(Ladybug) || Bot.HasInHandOrInGraveyard(Hornet) &&
                (Enemy.GetFieldCount() > 0 || Bot.HasInHandOrInSpellZone(_CardId.MysticalSpaceTyphoon) || Bot.HasInHand(Sword) || Bot.HasInHand(Mantis)));

        public InzektorExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, _CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, _CardId.SolemnWarning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, _CardId.SolemnJudgment, Judgment);
            AddExecutor(ExecutorType.Activate, _CardId.TorrentialTribute, () => Duel.LastSummonedCards.Any(c => c.Controller == 1) &&
                (Enemy.GetMonsterCount() >= 2 || Util.GetBestPower(Enemy) >= 2000 || Util.GetTotalAttackingMonsterAttack(1) >= Bot.LifePoints) && DefaultTorrentialTribute());
            AddExecutor(ExecutorType.Activate, _CardId.EffectVeiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, Bounzer, () => Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, _CardId.HeavyStorm, DefaultHeavyStorm);
            AddExecutor(ExecutorType.Activate, _CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, _CardId.DarkHole, () => DefaultDarkHole() &&
                (Enemy.GetMonsterCount() > 1 || !Bot.HasInHandOrInGraveyard(Hornet) || !CanExtend || Util.GetProblematicEnemyMonster() != null));
            AddExecutor(ExecutorType.SpSummon, DarkArmed);
            AddExecutor(ExecutorType.Activate, DarkArmed, Destroy);
            AddExecutor(ExecutorType.Activate, Foolish, FoolishEffect);
            AddExecutor(ExecutorType.Activate, Allure, AllureEffect);
            AddExecutor(ExecutorType.Activate, _CardId.CallOfTheHaunted, () => HasEquip && Bot.HasInGraveyard(Dragonfly) && Revive());
            AddExecutor(ExecutorType.Activate, Duality, () => !CanExtend && !Bot.HasInMonstersZone(Dragonfly) && DefaultCheckWhetherBotCanSearch());
            AddExecutor(ExecutorType.Activate, _CardId.MonsterReborn, () => HasEquip && Bot.HasInGraveyard(Dragonfly) && DefaultMonsterReborn(new[] { Dragonfly }));
            AddExecutor(ExecutorType.Activate, Sword, EquipBoost);
            AddExecutor(ExecutorType.Activate, Mantis, EquipBoost);
            AddExecutor(ExecutorType.SpSummon, Melomelody, SummonMelomelody);
            AddExecutor(ExecutorType.Activate, Melomelody, DoubleAttack);
            // 多只蜈蚣同时在场时，先让装备中的大黄蜂回墓，下一只才能继续使用。
            AddExecutor(ExecutorType.Activate, Hornet, () => Card.Location == CardLocation.SpellZone && Destroy());
            AddExecutor(ExecutorType.Activate, Ladybug, () => Card.Location == CardLocation.SpellZone && LadybugEffect());
            AddExecutor(ExecutorType.Activate, Hornet, () => Card.Location == CardLocation.MonsterZone && Bot.HasInGraveyard(Mantis));
            AddExecutor(ExecutorType.Activate, Dragonfly, InzektorEffect);
            AddExecutor(ExecutorType.Activate, Centipede, InzektorEffect);
            AddExecutor(ExecutorType.Activate, Hornet, () => Card.Location == CardLocation.MonsterZone && HasEquip);
            AddExecutor(ExecutorType.Activate, Ladybug, () => Card.Location == CardLocation.MonsterZone && HasEquip);
            AddExecutor(ExecutorType.Summon, Dragonfly, () => HasEquip && (CanExtend || !Bot.HasInHand(Cardcar)));
            AddExecutor(ExecutorType.Summon, Centipede, () => HasEquip);
            AddExecutor(ExecutorType.Activate, _CardId.MonsterReborn, () => DefaultMonsterReborn(HasEquip ? new[] { Dragonfly, Centipede } : null));
            AddExecutor(ExecutorType.Activate, _CardId.CallOfTheHaunted, Revive);
            AddExecutor(ExecutorType.Activate, _CardId.MysticalSpaceTyphoon, BreakEquip);
            AddExecutor(ExecutorType.SpSummon, Volcasaurus, () => EnemyTarget(false, true) != null);
            AddExecutor(ExecutorType.Activate, Volcasaurus, Destroy);
            AddExecutor(ExecutorType.SpSummon, Gaia, () => Bot.HasInMonstersZone(Volcasaurus));
            AddExecutor(ExecutorType.SpSummon, ExaStag, () => EnemyTarget(false, true) != null);
            AddExecutor(ExecutorType.Activate, ExaStag, Destroy);
            AddExecutor(ExecutorType.SpSummon, Tiras, () => Util.IsTurn1OrMain2() || Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.SpSummon, Bounzer);
            AddExecutor(ExecutorType.SpSummon, Nightmare, SummonNightmare);
            AddExecutor(ExecutorType.Activate, Nightmare);
            AddExecutor(ExecutorType.SpSummon, Utopia, () => !Bot.HasInExtra(Nightmare) || Util.GetBestPower(Enemy) >= 1600);
            AddExecutor(ExecutorType.SpSummon, Brilliant, SummonBrilliant);
            AddExecutor(ExecutorType.Activate, Brilliant);
            AddExecutor(ExecutorType.Activate, Utopia, () => Duel.Player == 1);
            AddExecutor(ExecutorType.SpSummon, Leviair, () => Bot.HasInBanished(Dragonfly) || Bot.HasInBanished(Centipede));
            AddExecutor(ExecutorType.Activate, Leviair, LeviairEffect);
            AddExecutor(ExecutorType.SpSummon, Leviathan, () => !Util.IsTurn1OrMain2() && Util.GetBestPower(Enemy) >= Util.GetBestAttack(Bot) && Util.GetBestPower(Enemy) < 2500);
            AddExecutor(ExecutorType.Activate, Leviathan, () => Card.Attack < 2500 || Util.GetBestPower(Enemy) >= 2500);
            AddExecutor(ExecutorType.SpSummon, Muzurhythm, () => !Util.IsTurn1OrMain2() && Enemy.GetFaceupMonsters().Any(c =>
                c.GetDefensePower() >= 2500 && c.GetDefensePower() < 3000 && !c.IsMonsterHasPreventActivationEffectInBattle()));
            AddExecutor(ExecutorType.Activate, Muzurhythm);
            AddExecutor(ExecutorType.SpSummon, Zenmaines, () => Util.GetBestPower(Enemy) >= 1800 && Util.GetBestPower(Enemy) >= Util.GetBestAttack(Bot) ||
                Util.IsTurn1OrMain2() && !Bot.HasInMonstersZone(Dragonfly));
            AddExecutor(ExecutorType.Activate, Zenmaines);
            AddExecutor(ExecutorType.Summon, Cardcar, () => DefaultCheckWhetherBotCanDraw() && Bot.Deck.Count > 2 &&
                (Util.IsTurn1OrMain2() || !Bot.HasAttackingMonster()));
            // 旋风当回合盖下就不能发动，优先给实坑留位，也给下一回合的装备留出空间。
            AddExecutor(ExecutorType.SpellSet, () => Card.IsTrap() && DefaultSpellSet());
            AddExecutor(ExecutorType.SpellSet, _CardId.MysticalSpaceTyphoon, () => Bot.GetSpellCountWithoutField() < 3);
            AddExecutor(ExecutorType.Activate, Cardcar);
            AddExecutor(ExecutorType.Summon, Centipede, () => !Util.IsTurn1OrMain2() || Bot.Hand.Count(c => c.IsCode(Centipede)) > 1);
            AddExecutor(ExecutorType.MonsterSet, Dragonfly, () => Util.GetBestPower(Enemy) >= Bot.LifePoints);
            AddExecutor(ExecutorType.MonsterSet, Hornet);
            AddExecutor(ExecutorType.MonsterSet, Ladybug);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.IsCode(Muzurhythm) && attacker.HasXyzMaterial() && !attacker.IsDisabled() && !defender.IsMonsterHasPreventActivationEffectInBattle())
                attacker.RealPower *= 2;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            revivedWithMantis = false;
            usedCentipedes.Clear();
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (previousLocation == (int)CardLocation.MonsterZone)
                usedCentipedes.Remove(card);
        }

        private bool Judgment()
        {
            if (!DefaultConservativeSolemnJudgment())
                return false;
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null)
                return !chain.IsCode(_CardId.UpstartGoblin, TradeIn, GoldSarcophagus, Duality, _CardId.ReinforcementOfTheArmy);
            return Duel.SummoningCards.Any(c => c.Controller == 1 && (c.IsExtraCard() || c.Attack >= 2000 || Enemy.Hand.Count <= 1));
        }

        private bool SummonNightmare()
        {
            if (!Util.IsTurn1OrMain2())
                return false;
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool SummonBrilliant()
        {
            int damage = Util.GetTotalAttackingMonsterAttack(0);
            if (Util.IsTurn1OrMain2() || Enemy.GetMonsterCount() != 0 || damage >= Enemy.LifePoints)
                return false;
            List<ClientCard> materials = Bot.GetFaceupMonsters().Where(c => c.Level == 3 && c.IsAttack()).OrderBy(c => c.Attack).Take(2).ToList();
            // 只在全场加攻足够斩杀时消耗两只下级，保留其余场合的下回合展开点。
            int attackers = Bot.GetFaceupMonsters().Count(c => c.IsAttack());
            if (materials.Count != 2 || damage - materials.Sum(c => c.Attack) + Card.Attack + 300 * (attackers - 1) < Enemy.LifePoints)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool SummonMelomelody()
        {
            // 螳螂苏生了唯一的大黄蜂时，用已展开过的蜈蚣叠管魔人，取除大黄蜂给另一只蜈蚣炸魔剑。
            if (Util.IsTurn1OrMain2() || Bot.HasInHandOrInGraveyard(Hornet) || !Bot.GetSpells().Any(c => c.IsCode(Sword) && c.EquipTarget?.IsCode(Dragonfly) == true))
                return false;
            IList<ClientCard> monsters = Bot.GetFaceupMonsters();
            ClientCard hornet = monsters.FirstOrDefault(c => c.IsCode(Hornet) && c.Level == 3);
            ClientCard spent = monsters.FirstOrDefault(c => c.IsCode(Centipede) && c.Level == 3 && usedCentipedes.Contains(c));
            if (hornet == null || spent == null || !monsters.Any(c => c.IsCode(Centipede) && !usedCentipedes.Contains(c)))
                return false;
            AI.SelectMaterials(new[] { hornet, spent });
            return true;
        }

        private bool DoubleAttack()
        {
            AI.SelectCard(Hornet, Centipede);
            AI.SelectNextCard(Card);
            return true;
        }

        private bool InzektorEffect()
        {
            // 豆娘和蜈蚣的诱发效果可能只有通用提示。真正的装备、特召和检索在处理时按 hint 区分。
            return ActivateDescription != Util.GetStringId(Card.Id, 0) || HasEquip || Bot.HasInHandOrInGraveyard(Mantis);
        }

        private bool LadybugEffect()
        {
            if (Card.EquipTarget == null)
                return false;
            AI.SelectCard(Card.EquipTarget);
            // 空场先用两只四星怪战斗，主要阶段二叠梦魇骑士。有怪需要处理时升五星出火山恐龙。
            bool rankFour = Bot.HasInExtra(Nightmare) && (Util.IsTurn1OrMain2() || Enemy.GetMonsterCount() == 0);
            AI.SelectOption(rankFour ? 0 : 1);
            return true;
        }

        private bool BreakEquip()
        {
            // 大黄蜂和瓢虫优先自行送墓。等本轮装备效果用完，再用旋风追加一次展开。
            if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 || Duel.CurrentChain.Count != 0 || Bot.GetMonsterCount() >= 5)
                return false;
            ClientCard equip = Bot.GetSpells().Where(c => c.EquipTarget != null && !c.EquipTarget.IsDisabled())
                .Where(c => c.EquipTarget.IsCode(Dragonfly) && Bot.HasInDeck(Centipede) ||
                    c.EquipTarget.IsCode(Centipede) && !Bot.HasInHand(Dragonfly) && Bot.HasInDeck(Dragonfly))
                .OrderByDescending(c => c.EquipTarget.IsCode(Dragonfly))
                .FirstOrDefault(c => c.IsCode(Hornet) ||
                    c.IsCode(Sword) && Bot.HasInGraveyard(new[] { Dragonfly, Centipede, Hornet, Ladybug, Mantis }) ||
                    c.IsCode(Mantis) && !revivedWithMantis && Bot.HasInGraveyard(new[] { Dragonfly, Centipede }));
            if (equip == null)
                return false;
            AI.SelectCard(equip);
            return true;
        }

        private bool EquipBoost()
        {
            if (Card.IsCode(Mantis) && Card.Location == CardLocation.Grave)
            {
                revivedWithMantis = true;
                AI.SelectCard(Dragonfly, Centipede, Hornet, Ladybug);
                return true;
            }
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c.IsCode(Dragonfly, Centipede, Ladybug, Hornet)).OrderByDescending(c => c.IsCode(Dragonfly)).ThenBy(c => c.Attack).FirstOrDefault();
            if (target != null && target.Level == 5 && Bot.GetFaceupMonsters().Count(c => c.Level == 5) >= 2 && EnemyTarget(false, true) != null)
                return false;
            if (target == null || Card.IsCode(Mantis) && target.EquipCards.Any(c => c.IsCode(Mantis)))
                return false;
            AI.SelectCard(target);
            return true;
        }

        private ClientCard EnemyTarget(bool spellEffect, bool faceupMonsterOnly = false, IList<ClientCard> candidates = null)
        {
            // 装备中的大黄蜂发动魔法效果，先排除对应抗性再比较威胁。
            System.Func<ClientCard, bool> eligible = c => (candidates == null || candidates.Contains(c)) && !c.IsShouldNotBeTarget() &&
                !(spellEffect ? c.IsShouldNotBeSpellTrapTarget() : c.IsShouldNotBeMonsterTarget());
            List<ClientCard> monsters = Enemy.GetMonsters().Where(eligible).ToList();
            if (faceupMonsterOnly)
                return Util.GetBestEnemyMonster(monsters, true);
            List<ClientCard> spells = Enemy.GetSpells().Where(eligible).ToList();
            return Util.GetProblematicEnemyCard(monsters, spells) ??
                spells.FirstOrDefault(c => c.IsFaceup() && (c.HasType(CardType.Continuous) || c.HasType(CardType.Field))) ??
                spells.FirstOrDefault() ?? Util.GetBestEnemyMonster(monsters);
        }

        private bool Destroy()
        {
            ClientCard target = EnemyTarget(Card.IsCode(Hornet), Card.IsCode(Volcasaurus, ExaStag));
            if (Card.IsCode(Hornet) && Bot.GetMonsterCount() <= 3 && (Bot.HasInDeck(Centipede) || Bot.HasInDeck(Hornet)))
            {
                // 魔剑回收大黄蜂，适合直接双触发。螳螂会把大黄蜂苏生，先让豆娘解场，再由蜈蚣炸豆娘的装备以同时检索。
                ClientCard boost = Bot.GetSpells().FirstOrDefault(c => c.EquipTarget?.IsCode(Dragonfly) == true &&
                    (c.IsCode(Sword) || c.IsCode(Mantis) && !revivedWithMantis && (target == null || Card.EquipTarget != c.EquipTarget)));
                if (boost != null)
                    target = boost;
            }
            // 蜈蚣炸自己的魔剑或螳螂可以触发两次检索，并回收或苏生大黄蜂。
            if (target == null && Card.IsCode(Hornet) && Card.EquipTarget?.IsCode(Centipede) == true)
                target = Bot.GetSpells().FirstOrDefault(c => c.EquipTarget == Card.EquipTarget &&
                    (c.IsCode(Sword) && !Bot.HasInHand(Dragonfly) || c.IsCode(Mantis) && !revivedWithMantis && Bot.GetMonsterCount() < 5));
            if (target == null && Card.IsCode(Hornet) && Card.EquipTarget?.IsCode(Dragonfly, Centipede) == true)
                target = Bot.GetSpells().FirstOrDefault(c => c.IsCode(_CardId.CallOfTheHaunted) && c.IsFaceup() && c.TargetCards.Count == 0);
            // 没有其他破坏对象时，用苏生重置豆娘的装备效果，蜈蚣同时检索螳螂。
            if (target == null && Card.IsCode(Hornet) && Card.EquipTarget?.IsCode(Centipede) == true &&
                Bot.HasInHand(_CardId.MonsterReborn) && Bot.HasInDeck(Mantis) && Bot.GetCardCountInDeck(Centipede) >= 2 && !Bot.HasInGraveyard(Dragonfly))
                target = Bot.GetFaceupMonsters().FirstOrDefault(c => c.IsCode(Dragonfly) && c.EquipCards.Count == 0);
            if (target == null)
                return false;
            if (Card.IsCode(DarkArmed))
            {
                AI.SelectCard(Mantis, Centipede, Dragonfly, Ladybug, Hornet);
                AI.SelectNextCard(target);
            }
            else if (Card.IsCode(Volcasaurus, ExaStag))
            {
                if (Bot.HasInHand(_CardId.MonsterReborn))
                    AI.SelectCard(Dragonfly, Centipede);
                else
                    AI.SelectCard(Centipede, Dragonfly);
                AI.SelectNextCard(target);
            }
            else
                AI.SelectCard(target);
            return true;
        }

        private bool LeviairEffect()
        {
            AI.SelectCard(Centipede, Dragonfly);
            AI.SelectNextCard(Dragonfly, Centipede);
            return true;
        }

        private bool FoolishEffect()
        {
            if (HasEquip && !Bot.HasInHandOrHasInMonstersZone(Dragonfly) && (Bot.HasInHandOrInSpellZone(_CardId.CallOfTheHaunted) || Bot.HasInHand(_CardId.MonsterReborn)))
                AI.SelectCard(Dragonfly, Centipede);
            else if (Bot.HasInHandOrInGraveyard(Hornet) && Bot.HasInHandOrInGraveyard(Ladybug))
                return false;
            else if (Bot.HasInHandOrInGraveyard(Hornet) || Enemy.GetFieldCount() == 0 && !Bot.HasInHandOrInGraveyard(Ladybug))
                AI.SelectCard(Ladybug, Hornet);
            else
                AI.SelectCard(Hornet, Ladybug);
            return true;
        }

        private bool AllureEffect()
        {
            if (CanExtend || Bot.HasInHand(Centipede) && HasEquip)
                return false;
            int dark = Bot.Hand.Count(c => c.HasAttribute(CardAttribute.Dark));
            return dark > 0 && DefaultCheckWhetherBotCanDraw() && Bot.Deck.Count > 3;
        }

        private bool Revive()
        {
            // 呼声只能攻击表示苏生。等到自己的主要阶段再拉展开点，避免在对手战斗中白送低攻怪。
            if (Duel.CurrentChain.Count > 0 || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1)
                return false;
            if (HasEquip && Bot.HasInGraveyard(new[] { Dragonfly, Centipede }))
            {
                AI.SelectCard(Dragonfly, Centipede);
                return true;
            }
            return Bot.GetGraveyardMonsters().Any(c => c.IsCanRevive() && c.Attack >= 2000) && DefaultCallOfTheHaunted();
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 0 && chain.IsCode(Sword) && hint == HintMsg.AddToHand && min == 1)
                return new[] { cards.OrderByDescending(c => c.IsCode(Mantis) && revivedWithMantis).ThenByDescending(c => c.IsCode(Dragonfly)).ThenByDescending(c => c.IsCode(Centipede)).First() };
            if (chain != null && chain.Controller == 0 && chain.IsCode(Tiras, Zenmaines) && hint == HintMsg.Destroy && min == 1)
            {
                ClientCard target = EnemyTarget(false, candidates: cards);
                if (target != null)
                    return new[] { target };
            }
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info == null || info.ActivatePlayer != 0 || min != 1)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            // 暗之诱惑先抽再除外，新抽到的同名卡和暂时不能出场的暗武龙都可作为代价。
            if (info.IsActivateCode(Allure) && hint == HintMsg.Remove)
            {
                ClientCard cost = cards.OrderByDescending(c => cards.Count(other => other.IsCode(c.Id)) > 1)
                    .ThenByDescending(c => c.IsCode(Mantis, DarkArmed) || Bot.HasInGraveyard(c.Id) && c.IsCode(Hornet, Ladybug))
                    .ThenBy(c => c.IsCode(Dragonfly)).ThenBy(c => c.IsCode(Hornet)).First();
                return new[] { cost };
            }
            int[] priority = null;
            if (info.IsActivateCode(Dragonfly, Centipede, Hornet, Ladybug) && hint == HintMsg.Equip)
            {
                if (info.IsActivateCode(Centipede))
                    usedCentipedes.Add(info.RelatedCard);
                if (info.IsActivateCode(Hornet) && Bot.HasInGraveyard(Mantis))
                    priority = new[] { Mantis, Hornet, Ladybug };
                else
                    priority = EnemyTarget(true) == null && !Bot.HasInSpellZone(Sword) && !Bot.HasInSpellZone(Mantis) ? new[] { Ladybug, Mantis, Hornet } : new[] { Hornet, Ladybug, Mantis };
            }
            else if (info.IsActivateCode(Dragonfly) && hint == HintMsg.SpSummon)
                priority = new[] { Centipede, Hornet, Mantis, Ladybug };
            else if (info.IsActivateCode(Duality) && hint == HintMsg.AddToHand)
            {
                List<int> picks = new List<int>();
                if (Bot.HasInHandOrHasInMonstersZone(new[] { Dragonfly, Centipede }) && !HasEquip)
                    picks.AddRange(new[] { Hornet, Foolish, Ladybug });
                if (!Bot.HasInHandOrHasInMonstersZone(Dragonfly))
                    picks.Add(Dragonfly);
                if (!Bot.HasInHandOrHasInMonstersZone(Centipede) && HasEquip)
                    picks.Add(Centipede);
                if (Bot.HasInGraveyard(Dragonfly))
                    picks.AddRange(new[] { _CardId.MonsterReborn, _CardId.CallOfTheHaunted });
                if (!Bot.HasInHand(Cardcar) && !Bot.HasInHandOrHasInMonstersZone(new[] { Dragonfly, Centipede }))
                    picks.Add(Cardcar);
                picks.AddRange(new[] { _CardId.MaxxC, _CardId.EffectVeiler, _CardId.TorrentialTribute, _CardId.SolemnWarning,
                    _CardId.SolemnJudgment, _CardId.HeavyStorm, _CardId.DarkHole, Centipede, Hornet, Ladybug, Sword });
                priority = picks.ToArray();
            }
            else if (info.IsActivateCode(Centipede) && hint == HintMsg.AddToHand)
            {
                bool extending = Bot.HasInMonstersZone(Dragonfly);
                bool reviveDragonfly = Bot.HasInHand(_CardId.MonsterReborn) && (Bot.HasInGraveyard(Dragonfly) ||
                    Bot.GetFaceupMonsters().Any(c => c.IsCode(Dragonfly) && c.Level == 5) && EnemyTarget(false, true) != null);
                bool needBoost = extending && !Util.IsTurn1OrMain2() && EnemyTarget(false, true) == null &&
                    (Bot.HasInHand(Centipede) || Util.GetTotalAttackingMonsterAttack(0) + 1400 >= Enemy.LifePoints);
                if (extending && Bot.HasInGraveyard(Mantis) && Bot.HasInDeck(Sword))
                    priority = new[] { Sword, Dragonfly };
                else if (Bot.HasInDeck(Mantis) && (needBoost || reviveDragonfly || extending && Bot.HasInHandOrInGraveyard(Hornet) &&
                    Bot.GetFaceupMonsters().Any(c => c.IsCode(Centipede) && !usedCentipedes.Contains(c))))
                    priority = new[] { Mantis, Dragonfly };
                else if (extending && Bot.HasInGraveyard(Mantis) && !Bot.HasInHand(Hornet) && Bot.HasInGraveyard(Sword))
                    priority = new[] { Hornet, Dragonfly };
                else if (!HasEquip && Bot.HasInHandOrHasInMonstersZone(new[] { Dragonfly, Centipede }))
                    priority = new[] { Hornet, Ladybug, Dragonfly, Centipede };
                else if (Bot.HasInHand(Dragonfly) && !Bot.HasInHandOrInGraveyard(Hornet))
                    priority = new[] { Hornet, Sword, Centipede };
                else if (Bot.HasInHand(Dragonfly))
                    priority = new[] { Sword, Mantis, Ladybug, Centipede };
                else
                    priority = new[] { Dragonfly, Centipede, Hornet, Ladybug };
            }
            if (priority != null)
            {
                foreach (int id in priority)
                {
                    ClientCard match = cards.Where(c => c.IsCode(id)).OrderByDescending(c => c.Location == CardLocation.Grave).FirstOrDefault();
                    if (match != null)
                        return new[] { match };
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
