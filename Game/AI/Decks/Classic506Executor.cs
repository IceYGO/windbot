using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    abstract class Classic506Executor : DefaultExecutor
    {
        protected const int Gorz = 44330098;
        protected const int CyberDragon = 70095154;
        protected const int Sangan = 26202165;
        protected const int Breaker = 71413901;
        protected const int WarriorLady = 7572887;
        protected const int Mole = 80344569;
        protected const int Reaper = 23205979;
        protected const int Marshmallon = 31305911;
        protected const int TreebornFrog = 12538374;
        protected const int Malicious = 9411399;
        protected const int HeavyStorm = 19613556;
        protected const int Typhoon = 5318639;
        protected const int Nobleman = 71044499;
        protected const int SmashingGround = 97169186;
        protected const int PrematureBurial = 70828912;
        protected const int MirrorForce = 44095762;
        protected const int Torrential = 53582587;
        protected const int Bottomless = 29401950;
        protected const int Armor = 56120475;
        protected const int CrushCardVirus = 57728570;

        protected bool UseNerfedCardEffects => !Config.UsePreErrataEffects;
        private int _sanganRestrictedCode;

        protected Classic506Executor(GameAI ai, Duel duel) : base(ai, duel)
        {
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _sanganRestrictedCode = 0;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (card == null || currentControler != 0 ||
                previousLocation != (int)CardLocation.Deck || currentLocation != (int)CardLocation.Hand)
                return;

            // 只有削弱版三眼怪在检索成功后才限制本回合同名卡的效果发动。
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (UseNerfedCardEffects && info != null && info.ActivatePlayer == 0 && info.IsActivateCode(Sangan))
                _sanganRestrictedCode = card.CurrentCode;
        }

        protected bool IsSanganRestricted(ClientCard card)
        {
            return _sanganRestrictedCode != 0 && card.CurrentCode == _sanganRestrictedCode;
        }

        protected bool IsBrainControlTarget(ClientCard card)
        {
            return card.IsFaceup() && !card.IsShouldNotBeTarget() && !card.IsShouldNotBeSpellTrapTarget() &&
                (!UseNerfedCardEffects || !card.IsExtraCard() && !card.HasType(CardType.Ritual | CardType.SpSummon | CardType.Token));
        }

        protected void RegisterStandardCards()
        {
            AddExecutor(ExecutorType.Activate, Gorz);
            RegisterDefensiveTraps();
            AddExecutor(ExecutorType.Activate, HeavyStorm, DefaultHeavyStorm);
            AddExecutor(ExecutorType.Activate, Typhoon, DefaultMysticalSpaceTyphoon);
        }

        protected void RegisterDefensiveTraps()
        {
            AddExecutor(ExecutorType.Activate, Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, Torrential, () => !Util.HasChainedTrap(0) &&
                Enemy.GetMonsterCount() > 0 && (Enemy.GetMonsterCount() > Bot.GetMonsterCount() ||
                Util.GetBestPower(Enemy) > Util.GetBestPower(Bot) && Enemy.GetMonsterCount() == Bot.GetMonsterCount()));
            AddExecutor(ExecutorType.Activate, MirrorForce, () => !Util.HasChainedTrap(0) &&
                (Enemy.GetMonsters().Count(c => c.IsAttack()) > 1 || StopAttack()));
            AddExecutor(ExecutorType.Activate, Armor, () => !Util.HasChainedTrap(0) && StopAttack());
        }

        protected void RegisterBeatdownCards()
        {
            AddExecutor(ExecutorType.SpSummon, CyberDragon);
            AddExecutor(ExecutorType.Activate, Nobleman, NoblemanActivate);
            AddExecutor(ExecutorType.Activate, Breaker, BreakerActivate);
            AddExecutor(ExecutorType.Activate, WarriorLady, BattleRemovalActivate);
            AddExecutor(ExecutorType.Activate, Reaper);
        }

        protected virtual bool StopAttack()
        {
            ClientCard attacker = Enemy.BattlingMonster;
            ClientCard target = Bot.BattlingMonster;
            if (attacker == null || attacker.Location != CardLocation.MonsterZone || !attacker.IsAttack())
                return false;
            if (target == null)
                return attacker.Attack >= 1400 || attacker.Attack >= Bot.LifePoints || attacker.IsCode(Reaper);
            if (target.IsAttack() && attacker.Attack - target.Attack >= Bot.LifePoints)
                return true;
            if (target.IsCode(Reaper, Marshmallon) && !target.IsDisabled() && target.IsDefense())
                return false;
            return !target.IsMonsterInvincible() && (attacker.Attack >= target.GetDefensePower() || attacker.IsMonsterDangerous());
        }

        private bool NoblemanActivate()
        {
            ClientCard target = Enemy.GetMonsters().FirstOrDefault(c => c.IsFacedown() && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget());
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        protected bool BattleRemovalActivate()
        {
            ClientCard target = Enemy.BattlingMonster;
            return target != null && (Card.IsCode(Mole) && target.IsFacedown() || target.GetDefensePower() >= Card.Attack ||
                target.IsMonsterInvincible() || target.IsMonsterDangerous());
        }

        protected bool BreakerActivate()
        {
            if (ActivateDescription == Util.GetStringId(Breaker, 0) ||
                ActivateDescription == -1 && Duel.LastSummonedCards.Contains(Card) && Card.Attack <= 1600)
                return true;
            ClientCard target = Util.GetBestEnemySpell(canBeTarget: true);
            if (target == null || target.IsShouldNotBeMonsterTarget() || target.IsShouldNotBeTarget())
                return false;
            AI.SelectCard(target);
            return true;
        }

        protected bool SetBackrow()
        {
            if (!Card.IsTrap() && !Card.HasType(CardType.QuickPlay))
                return false;
            if (Bot.Hand.Count > 6)
                return true;
            if (Bot.HasInHand(Gorz) && Bot.GetFieldCount() == 0)
                return false;
            return Bot.GetSpellCountWithoutField() < 3 && !Bot.HasInSpellZone(Card.Id);
        }

        public override bool OnSelectYesNo(int desc)
        {
            // 削弱版死毒允许受害方额外破坏自己牌组的怪兽。没有指定堆墓计划时拒绝，避免消耗前一环的检索预选。
            if (UseNerfedCardEffects && desc == Util.GetStringId(CrushCardVirus, 0))
                return false;
            return base.OnSelectYesNo(desc);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (IsSanganRestricted(attacker))
                return DefaultPreBattleBetween(attacker, defender, false);
            if (attacker.IsCode(Mole) && !attacker.IsDisabled() && !defender.IsMonsterHasPreventActivationEffectInBattle())
            {
                defender.RealPower = 0;
                return true;
            }
            if (attacker.IsCode(WarriorLady) && !attacker.IsDisabled() &&
                !defender.IsMonsterHasPreventActivationEffectInBattle() && defender.RealPower - attacker.Attack < Bot.LifePoints)
                defender.RealPower = 0;
            return DefaultPreBattleBetween(attacker, defender, attacker.IsCode(WarriorLady));
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (cardId == Reaper && Duel.Player == 1 && positions.Contains(CardPosition.FaceUpDefence))
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }
    }
}
