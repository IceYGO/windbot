using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("GoodStuff506", "AI_GoodStuff506")]
    class GoodStuff506Executor : Classic506Executor
    {
        private const int ThunderKing = 71564252;
        private const int Doomcaliber = 78700060;
        private const int MaskOfRestrict = 29549364;
        private const int Stratos = 40044918;
        private const int NeosAlius = 69884162;
        private const int Banisher = 94853057;
        private const int Crow = 24508238;
        private const int Fissure = 66788016;
        private const int Reinforcement = 32807846;
        private const int Moon = 14087893;
        private const int Sheep = 73915051;
        private const int Dust = 60082869;
        private const int Compulsory = 94192409;
        private const int Dustshoot = 64697231;
        private const int Judgment = 41420027;
        private const int SoulExchange = 68005187;
        private const int ChargeOfTheLightBrigade = 94886282;

        public GoodStuff506Executor(GameAI ai, Duel duel) : base(ai, duel)
        {
            RegisterStandardCards();
            RegisterBeatdownCards();
            AddExecutor(ExecutorType.Activate, Dustshoot);
            AddExecutor(ExecutorType.Activate, ThunderKing, () => Duel.SummoningCards.Any(c =>
                c.Controller == 1 && (c.IsExtraCard() || c.Attack >= Card.Attack)));
            AddExecutor(ExecutorType.Activate, Crow, CrowActivate);
            AddExecutor(ExecutorType.Activate, CrushCardVirus, VirusActivate);
            AddExecutor(ExecutorType.Activate, Judgment, JudgmentActivate);
            AddExecutor(ExecutorType.Activate, Dust, DustActivate);
            AddExecutor(ExecutorType.Activate, Moon, MoonActivate);
            AddExecutor(ExecutorType.Activate, Compulsory, CompulsoryActivate);
            AddExecutor(ExecutorType.Activate, Sheep, () => Duel.Player == 1 && !Util.HasChainedTrap(0) &&
                (Util.IsChainTarget(Card) || Enemy.BattlingMonster != null && StopAttack()));
            AddExecutor(ExecutorType.Activate, Reinforcement, ReinforcementActivate);
            AddExecutor(ExecutorType.Activate, Stratos, StratosActivate);
            AddExecutor(ExecutorType.Activate, Mole, BattleRemovalActivate);
            AddExecutor(ExecutorType.Activate, SmashingGround, RemoveMonster);
            AddExecutor(ExecutorType.Activate, Fissure, RemoveMonster);
            AddExecutor(ExecutorType.Summon, Breaker, () => !DoomcaliberCanNegate && Enemy.GetSpellCount() > 0 && Util.GetBestAttack(Enemy) < 1900);
            AddExecutor(ExecutorType.Summon, Mole, () => !DoomcaliberCanNegate && !IsSanganRestricted(Card) && !Util.IsTurn1OrMain2() &&
                (Util.GetBestPower(Enemy) >= 1900 || Enemy.GetMonsters().Any(c => c.IsMonsterInvincible())));
            AddExecutor(ExecutorType.Summon, WarriorLady, () => !DoomcaliberCanNegate && !IsSanganRestricted(Card) && Util.GetBestPower(Enemy) >= 1900);
            AddExecutor(ExecutorType.Summon, Stratos, () => !DoomcaliberCanNegate && Bot.HasInDeck(NeosAlius) && DefaultCheckWhetherBotCanSearch());
            AddExecutor(ExecutorType.Summon, Banisher, () => Util.GetBestAttack(Enemy) < Card.Attack &&
                Enemy.GetGraveyardMonsters().Any(c => c.IsCode(TreebornFrog, Malicious)));
            AddExecutor(ExecutorType.Summon, ThunderKing);
            AddExecutor(ExecutorType.Summon, Doomcaliber);
            AddExecutor(ExecutorType.Summon, Banisher, () => Util.GetBestAttack(Enemy) < Card.Attack &&
                Bot.HasInHandOrInSpellZone(new[] { Armor, Bottomless, MirrorForce, Moon }));
            AddExecutor(ExecutorType.Summon, NeosAlius);
            AddExecutor(ExecutorType.Summon, Breaker, () => !DoomcaliberCanNegate);
            AddExecutor(ExecutorType.Summon, Stratos);
            AddExecutor(ExecutorType.Summon, Banisher);
            AddExecutor(ExecutorType.Summon, Reaper, ShouldPrepareDirectAttack);
            AddExecutor(ExecutorType.Summon, WarriorLady, () => !Util.IsTurn1OrMain2() && (Util.GetBestPower(Enemy) < Card.Attack || !DoomcaliberCanNegate && !IsSanganRestricted(Card)));
            AddExecutor(ExecutorType.Summon, Mole, () => !Util.IsTurn1OrMain2() && (Enemy.GetMonsterCount() == 0 || !DoomcaliberCanNegate && !IsSanganRestricted(Card)));
            AddExecutor(ExecutorType.Summon, Sangan, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.Summon, Crow, () => Bot.HasInHandOrInSpellZone(CrushCardVirus) && !Bot.HasInHandOrHasInMonstersZone(Sangan));
            AddExecutor(ExecutorType.MonsterSet, Sangan);
            AddExecutor(ExecutorType.MonsterSet, Marshmallon);
            AddExecutor(ExecutorType.MonsterSet, Reaper);
            AddExecutor(ExecutorType.MonsterSet, WarriorLady);
            AddExecutor(ExecutorType.Repos, Reposition);
            AddExecutor(ExecutorType.SpellSet, SetBackrow);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        // 死灵骑士强制连锁双方的怪兽效果，解放自身是代价。即使场上受技能抽取影响也能解放。
        private bool DoomcaliberCanNegate => Bot.HasInMonstersZone(Doomcaliber, faceUp: true) &&
            !Bot.HasInSpellZone(MaskOfRestrict, true, true) && !Enemy.HasInSpellZone(MaskOfRestrict, true, true);

        public override bool OnPreActivate(ClientCard card)
        {
            if (card.IsMonster() && !card.IsCode(Doomcaliber) && DoomcaliberCanNegate)
                return false;
            return base.OnPreActivate(card);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.IsCode(Mole, WarriorLady) && DoomcaliberCanNegate)
                return DefaultPreBattleBetween(attacker, defender, false);
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // 削魂的死灵直接攻击后必发。先让其他怪兽攻击，只在能斩杀时冒险直击。
            if (defenders.Count == 0 && attackers.Any(c => c.IsCode(Reaper)) && DoomcaliberCanNegate)
            {
                ClientCard other = attackers.LastOrDefault(c => !c.IsCode(Reaper));
                if (other != null)
                    return AI.Attack(other, null);
                if (Enemy.LifePoints > attackers[0].Attack)
                {
                    if (Duel.BattlePhase.CanMainPhaseTwo)
                        return AI.ToMainPhase2();
                    if (Duel.BattlePhase.CanEndPhase)
                        return AI.ToEndPhase();
                }
            }
            return base.OnBattle(attackers, defenders);
        }

        private bool Reposition()
        {
            if (!Card.IsCode(Marshmallon, Reaper))
                return DefaultMonsterRepos();
            if (Card.IsAttack())
                return Enemy.GetMonsterCount() > 0 || Duel.Phase == DuelPhase.Main2;
            return ShouldPrepareDirectAttack();
        }

        private bool ShouldPrepareDirectAttack()
        {
            if (Util.IsTurn1OrMain2() || Enemy.GetMonsterCount() > 0)
                return false;
            int attack = Card.Location == CardLocation.Hand ? Card.Data.Attack : Card.Attack;
            return Enemy.LifePoints <= attack + Util.GetTotalAttackingMonsterAttack(0) ||
                Card.IsCode(Reaper) && !DoomcaliberCanNegate && Enemy.Hand.Count > 0;
        }

        private bool CrowActivate()
        {
            ClientCard target = Duel.LastChainPlayer == 1
                ? Duel.LastChainTargets.FirstOrDefault(c => c.Controller == 1 && c.Location == CardLocation.Grave)
                : null;
            if (target == null && Duel.LastChainPlayer != 0)
                target = Enemy.Graveyard.FirstOrDefault(c => c.IsCode(TreebornFrog, Malicious));
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool VirusActivate()
        {
            bool targeted = Util.IsChainTarget(Card);
            if (UseNerfedCardEffects && Duel.Player == 0 && Duel.Phase < DuelPhase.Main2 && !targeted)
                return false;

            int hits = Enemy.GetMonsters().Count(c => c.IsFaceup() && c.Attack >= 1500);
            if (!targeted && hits == 0 && !(Duel.Player == 1 && Enemy.Hand.Count >= (UseNerfedCardEffects ? 4 : 2)))
                return false;

            List<ClientCard> monsters = Bot.GetMonsters();
            ClientCard sangan = monsters.FirstOrDefault(c => c.IsCode(Sangan));
            bool conflict = sangan != null && DoomcaliberCanNegate && !DefaultCheckWhetherBotWillBeBanished(sangan);
            // 三眼怪送墓会强制触发死灵骑士。若只能解放它，不为未知手牌或保住死毒而牺牲两只怪兽。
            if (conflict && hits < 2 && !monsters.Any(c => c != sangan && c.HasAttribute(CardAttribute.Dark) && c.Attack <= 1000))
            {
                ClientCard attacker = Enemy.BattlingMonster;
                ClientCard target = Bot.BattlingMonster;
                if (Duel.Player != 1 || attacker == null || attacker.Attack < 1500)
                    return false;
                bool lethal = target == null ? attacker.Attack >= Bot.LifePoints :
                    target.IsAttack() && attacker.Attack - target.Attack >= Bot.LifePoints;
                if (!lethal && !(target == sangan && attacker.Attack >= sangan.GetDefensePower()))
                    return false;
            }

            int sanganPriority = conflict ? -1 : 1;
            AI.SelectCard(monsters.OrderByDescending(c => c.IsCode(Sangan) ? sanganPriority : 0)
                .ThenByDescending(c => c.IsCode(Crow)).ThenByDescending(c => c.IsCode(Reaper)).ThenBy(c => c.Attack).ToList());
            return true;
        }

        private bool JudgmentActivate()
        {
            if (!DefaultConservativeSolemnJudgment())
                return false;
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null)
            {
                if (chain.IsCode(SoulExchange, ChargeOfTheLightBrigade))
                    return false;
                if (chain.IsCode(HeavyStorm))
                    return Bot.GetSpellCount() >= 3 || Bot.HasInSpellZone(new[] { MirrorForce, Torrential, Bottomless });
                return true;
            }
            return Duel.SummoningCards.Any(c => c.Controller == 1 &&
                (c.IsExtraCard() || c.Attack >= 2000 || c.IsMonsterDangerous() || c.Attack >= Bot.LifePoints));
        }

        private bool DustActivate()
        {
            if (Util.HasChainedTrap(0) || !DefaultMysticalSpaceTyphoon())
                return false;
            AI.SelectYesNo(false);
            return true;
        }

        protected override bool StopAttack()
        {
            ClientCard target = Bot.BattlingMonster;
            if (target != null && target.IsDefense() && target.HasType(CardType.Token) && target.Attack == 0 &&
                Enemy.BattlingMonster != null && Enemy.BattlingMonster.Attack < Bot.LifePoints)
                return false;
            return base.StopAttack();
        }

        private bool MoonActivate()
        {
            if (Util.HasChainedTrap(0) || Duel.LastChainPlayer == 0)
                return false;
            ClientCard target = Enemy.BattlingMonster;
            if (Duel.Player == 1 && (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2) &&
                Enemy.GetMonsters().Any(c => c.IsFaceup() && !c.IsTuner() && c.Level > 0))
                target = Enemy.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsTuner());
            else if (Duel.Player == 0 && Duel.Phase == DuelPhase.Main1)
                target = Enemy.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsAttack() &&
                    c.Attack >= Util.GetBestPower(Bot, true) && (Bot.HasInHand(Nobleman) || c.Defense < Util.GetBestPower(Bot, true)));
            else if (target == null || !StopAttack())
                return false;
            if (target == null || target.Location != CardLocation.MonsterZone || target.HasType(CardType.Link) || target.HasType(CardType.Token) ||
                target.IsShouldNotBeTarget() || target.IsShouldNotBeSpellTrapTarget())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool CompulsoryActivate()
        {
            if (Util.HasChainedTrap(0) || Duel.LastChainPlayer == 0)
                return false;
            ClientCard target = Enemy.BattlingMonster;
            if (target == null || !StopAttack() || target.IsShouldNotBeTarget() || target.IsShouldNotBeSpellTrapTarget())
                return DefaultCompulsoryEvacuationDevice();
            AI.SelectCard(target);
            return true;
        }

        private bool ReinforcementActivate()
        {
            if (Util.GetBestPower(Enemy) >= 1900)
                AI.SelectCard(WarriorLady, Stratos, NeosAlius);
            else
                AI.SelectCard(Stratos, NeosAlius, WarriorLady);
            return true;
        }

        private bool StratosActivate()
        {
            ClientCard target = Enemy.GetSpells().FirstOrDefault();
            if (Bot.HasInMonstersZone(NeosAlius, faceUp: true) && target != null)
            {
                AI.SelectOption(0);
                AI.SelectCard(target);
                return true;
            }
            if (!Bot.HasInDeck(NeosAlius) || !DefaultCheckWhetherBotCanSearch())
                return false;
            AI.SelectOption(1);
            AI.SelectCard(NeosAlius);
            return true;
        }

        private bool RemoveMonster()
        {
            return Enemy.GetMonsters().Any(c => c.IsFaceup() && (c.GetDefensePower() >= Util.GetBestPower(Bot, true) ||
                c.IsMonsterInvincible() || c.IsMonsterDangerous() || c.IsDefense() || c.Attack >= 1500));
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && min == 1 && max == 1 && cards.Count > 0)
            {
                if (info.IsActivateCode(Dustshoot) && hint == HintMsg.ToDeck)
                    return cards.OrderByDescending(c => c.IsCode(Gorz)).ThenByDescending(c => c.Attack).Take(1).ToList();
                if (info.IsActivateCode(Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(Mole, WarriorLady) && Util.GetBestPower(Enemy) >= 1900)
                        .ThenByDescending(c => c.IsCode(Marshmallon)).ThenByDescending(c => c.Attack).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
