using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("SixSamurai506", "AI_SixSamurai506")]
    class SixSamurai506Executor : Classic506Executor
    {
        private class CardId
        {
            public const int Shien = 63176202; // 大将军 紫炎
            public const int CyberDragon = 70095154; // 电子龙
            public const int Breaker = 71413901; // 魔导战士 破坏者
            public const int Zanji = 95519486; // 六武众-斩次
            public const int Irou = 27782503; // 六武众-伊郎
            public const int Yaichi = 64398890; // 六武众-矢一
            public const int ThunderKing = 71564252; // 雷王
            public const int WarriorLady = 7572887; // 异次元的女战士
            public const int GrandMole = 80344569; // 新空间侠·大地鼹鼠
            public const int United = 56747793; // 团结之力
            public const int HeavyStorm = 19613556; // 大风暴
            public const int SmashingGround = 97169186; // 地碎
            public const int Reinforcement = 32807846; // 增援
            public const int Typhoon = 5318639; // 旋风
            public const int Shrink = 55713623; // 收缩
            public const int Mask = 29549364; // 牲祭封印之假面
            public const int Oppression = 93016201; // 王宫的弹压
            public const int ZombieMaster = 17259470;
            public const int BookOfLife = 2204140;
            public const int GravekeepersSpy = 24317029;
            public const int FearMonger = 80744121;
            public const int LightAndDarknessDragon = 47297616;
            public const int Pulling = 34717238; // 叠返
            public const int Dustshoot = 64697231; // 滑槽
        }

        private List<ClientCard> setShrinks = new List<ClientCard>();

        public SixSamurai506Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Pulling, () => Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.Dustshoot);
            AddExecutor(ExecutorType.Activate, CardId.Mask, () => Duel.Player == 1 && !Bot.HasInSpellZone(CardId.Mask, true, true));
            AddExecutor(ExecutorType.Activate, CardId.GrandMole, BattleRemovalActivate);
            AddExecutor(ExecutorType.Activate, CardId.WarriorLady, BattleRemovalActivate);
            AddExecutor(ExecutorType.Activate, CardId.Oppression, Oppression);
            AddExecutor(ExecutorType.Activate, CardId.ThunderKing, () => Duel.SummoningCards.Any(c => c.Controller == 1 && (c.IsExtraCard() || c.Attack >= Card.Attack)));
            RegisterDefensiveTraps();
            AddExecutor(ExecutorType.Activate, CardId.Shrink, Shrink);
            AddExecutor(ExecutorType.Activate, CardId.Shien, ReplaceDestruction);
            AddExecutor(ExecutorType.Activate, CardId.Zanji, ReplaceDestruction);
            AddExecutor(ExecutorType.Activate, CardId.Irou, ReplaceDestruction);

            AddExecutor(ExecutorType.Activate, CardId.HeavyStorm, DefaultHeavyStorm);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.Activate, CardId.Breaker, BreakerActivate);
            AddExecutor(ExecutorType.Activate, CardId.Yaichi, Yaichi);
            AddExecutor(ExecutorType.SpSummon, CardId.Shien);
            AddExecutor(ExecutorType.Activate, CardId.Reinforcement, Reinforcement);
            AddExecutor(ExecutorType.Summon, CardId.Breaker, () => Util.GetBestEnemySpell(canBeTarget: true) != null && !HasPartner(CardId.Yaichi));
            AddExecutor(ExecutorType.Summon, CardId.Yaichi, () => HasPartner(CardId.Yaichi) && GetYaichiTarget() != null);
            AddExecutor(ExecutorType.Summon, CardId.Irou, () => HasPartner(CardId.Irou) && Enemy.GetMonsters().Any(c => c.IsFacedown()));
            AddExecutor(ExecutorType.Summon, CardId.WarriorLady, () => Util.GetBestPower(Enemy) >= 1900);
            AddExecutor(ExecutorType.Summon, CardId.GrandMole, () => Util.GetBestPower(Enemy) >= 2100 &&
                !Bot.HasInHand(CardId.SmashingGround) && !CanUseShrink());
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing, () => !Bot.HasInMonstersZone(CardId.ThunderKing));
            AddExecutor(ExecutorType.Summon, CardId.Zanji, () => HasPartner(CardId.Zanji));
            AddExecutor(ExecutorType.Summon, CardId.Irou, () => HasPartner(CardId.Irou) && Bot.HasInHand(CardId.Shien));
            AddExecutor(ExecutorType.Summon, CardId.Zanji);
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing);
            AddExecutor(ExecutorType.Summon, CardId.Irou);
            AddExecutor(ExecutorType.Summon, CardId.Breaker);
            AddExecutor(ExecutorType.Summon, CardId.Yaichi, () => HasPartner(CardId.Yaichi) || Enemy.GetMonsterCount() == 0 && Duel.Turn > 1);
            AddExecutor(ExecutorType.Summon, CardId.WarriorLady, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, CardId.WarriorLady);
            AddExecutor(ExecutorType.MonsterSet, CardId.Yaichi);
            AddExecutor(ExecutorType.Summon, CardId.GrandMole, () => Enemy.GetMonsterCount() > 0 || !Util.IsTurn1OrMain2());

            AddExecutor(ExecutorType.Activate, CardId.SmashingGround, DefaultSmashingGround);
            AddExecutor(ExecutorType.Activate, CardId.United, Equip);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, () =>
                !(Card.IsCode(CardId.Shrink) && Duel.MainPhase.CanBattlePhase && Bot.HasAttackingMonster() && !DefaultSpellMustSetFirst()) &&
                (!Card.IsCode(CardId.Oppression, CardId.Mask) || !Bot.HasInSpellZone(Card.Id)) && DefaultSpellSet());
        }

        private bool HasPartner(int id, ClientCard excluded = null)
        {
            return Bot.GetFaceupMonsters().Any(c => c != excluded && c.HasSetcode(0x103d) && !c.IsCode(id));
        }

        private bool Oppression()
        {
            if (Bot.LifePoints <= 800)
                return false;
            // 从盖放发动后，提示 94 询问是否同时使用效果，此时弹压自身已是最新连锁环节。
            int count = Duel.CurrentChainInfo.Count;
            if (ActivateDescription == 94 && count > 0 && Duel.CurrentChainInfo[count - 1].RelatedCard == Card)
                count--;
            if (count == 0)
                return Duel.SummoningCards.Any(c => c.Controller == 1);

            ChainInfo source = Duel.CurrentChainInfo[count - 1];
            if (source.ActivatePlayer != 1 || source.IsActivateCode(TreebornFrog))
                return false;
            if (ActivateDescription == 94 || Card.IsFaceup() || ActivateDescription == Util.GetStringId(CardId.Oppression, 0))
                return true;

            // 盖放时普通翻开也会成为候选，只有预计能无效特召的连锁才翻开。
            return source.IsSpell() && (source.HasType(CardType.Ritual) || source.RelatedCard.IsFusionSpell()) ||
                source.IsActivateCode(PrematureBurial, _CardId.MonsterReborn, _CardId.CallOfTheHaunted, _CardId.Scapegoat,
                    Malicious, CardId.ZombieMaster, CardId.BookOfLife, CardId.GravekeepersSpy, CardId.FearMonger) ||
                source.IsActivateCode(CardId.LightAndDarknessDragon) && source.ActivateLocation == CardLocation.Grave;
        }

        private bool Reinforcement()
        {
            if (!DefaultCheckWhetherBotCanSearch())
                return false;
            if (Bot.HasInHand(CardId.Shien) && HasPartner(CardId.Zanji) && !Bot.HasInHand(CardId.Zanji))
                AI.SelectCard(CardId.Zanji, CardId.Irou, CardId.Yaichi);
            else if (Util.GetBestPower(Enemy) >= 2200)
                AI.SelectCard(CardId.WarriorLady, CardId.Zanji, CardId.Irou);
            else if (GetYaichiTarget() != null && HasPartner(CardId.Yaichi))
                AI.SelectCard(CardId.Yaichi, CardId.Zanji, CardId.Irou);
            else if (Enemy.GetMonsters().Any(c => c.IsFacedown()) || Bot.HasInMonstersZone(CardId.Zanji) || Bot.HasInHand(CardId.Zanji))
                AI.SelectCard(CardId.Irou, CardId.Zanji, CardId.Yaichi);
            else
                AI.SelectCard(CardId.Zanji, CardId.Irou, CardId.Yaichi);
            return true;
        }

        protected override bool StopAttack()
        {
            return Enemy.BattlingMonster?.IsCode(CardId.GrandMole, CardId.WarriorLady) == true || base.StopAttack();
        }

        private ClientCard GetYaichiTarget()
        {
            return Enemy.GetSpells().FirstOrDefault(c => c.IsFacedown() && !c.IsShouldNotBeTarget());
        }

        private bool Yaichi()
        {
            if (ActivateDescription == 96)
                return ReplaceDestruction();
            ClientCard target = GetYaichiTarget();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool ReplaceDestruction()
        {
            if (ActivateDescription != 96)
                return true;

            // 斩次被战斗破坏后仍能发动效果，但伤害步骤结束时必须留有异名六武众。
            bool preservePartner = Duel.Player == 0 && Bot.BattlingMonster == Card && Card.IsCode(CardId.Zanji) &&
                Enemy.BattlingMonster != null && Enemy.BattlingMonster.IsAttack() && Enemy.BattlingMonster.Attack > Card.Attack;
            ClientCard substitute = Bot.GetFaceupMonsters()
                .Where(c => c != Card && c.HasSetcode(0x103d) && c.Attack < Card.Attack)
                .Where(c => !preservePartner || HasPartner(CardId.Zanji, c))
                .OrderBy(c => c.Attack).FirstOrDefault();
            if (substitute == null)
                return false;
            AI.SelectCard(substitute);
            return true;
        }

        private bool Equip()
        {
            if (Duel.Turn == 1 || Duel.Phase != DuelPhase.Main1)
                return false;
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c.IsAttack())
                .OrderByDescending(c => c.IsCode(CardId.Shien)).ThenByDescending(c => c.Attack).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            // 速攻魔法盖放当回合不能发动，战斗估值只计入回合开始时已经盖好的收缩。
            setShrinks = Bot.GetSpells().Where(c => c.IsCode(CardId.Shrink) && c.IsFacedown()).ToList();
        }

        private bool CanUseShrink()
        {
            return setShrinks.Any(c => c.Controller == 0 && c.Location == CardLocation.SpellZone && c.IsFacedown() && !DefaultSpellWillBeNegated(c)) ||
                Bot.Hand.Any(c => c.IsCode(CardId.Shrink) && !DefaultSpellMustSetFirst() && Bot.GetSpellCountWithoutField() < 5 && !DefaultSpellWillBeNegated(c));
        }

        private bool Shrink()
        {
            ClientCard enemy = Enemy.BattlingMonster;
            ClientCard own = Bot.BattlingMonster;
            // 攻击宣言时的连锁可能已让战斗怪兽离场，伤害步骤结束前仍会保留战斗引用。
            if (enemy == null || enemy.Controller != 1 || enemy.Location != CardLocation.MonsterZone || !enemy.IsFaceup() || !enemy.IsAttack() ||
                own != null && (own.Controller != 0 || own.Location != CardLocation.MonsterZone) ||
                enemy.Attack <= 0 || enemy.IsShouldNotBeTarget() || enemy.IsShouldNotBeSpellTrapTarget() ||
                Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0) || DefaultSpellWillBeNegated())
                return false;
            int damage = own == null ? enemy.Attack : own.IsAttack() ? enemy.Attack - own.Attack : 0;
            if (damage < Bot.LifePoints && (own == null || enemy.Attack < own.GetDefensePower() || enemy.Attack - enemy.BaseAttack / 2 > own.GetDefensePower()))
                return false;
            AI.SelectCard(enemy);
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.Dustshoot) && hint == HintMsg.ToDeck && min == 1 && max == 1 && cards.Count > 0)
                return cards.OrderByDescending(c => c.IsCode(Gorz)).ThenByDescending(c => c.IsMonsterDangerous()).ThenByDescending(c => c.Attack).Take(1).ToList();
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            if (defenders.Any(c => c.IsFacedown()) && HasPartner(CardId.Irou))
                return attackers.FirstOrDefault(c => c.IsCode(CardId.Irou) && !c.IsDisabled());
            return base.OnSelectAttacker(attackers, defenders);
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            if (!attacker.IsDisabled() && attacker.IsCode(CardId.Irou) && HasPartner(CardId.Irou))
                return base.OnSelectAttackTarget(attacker, defenders.OrderByDescending(c => c.IsFacedown()).ToList());
            return base.OnSelectAttackTarget(attacker, defenders);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // 斩次即使战斗破坏也能在伤害步骤结束时换掉大怪，须留足承受战伤的生命值。
            if (!attacker.IsDisabled() && attacker.IsCode(CardId.Zanji) && HasPartner(CardId.Zanji) && defender.RealPower - attacker.Attack < Bot.LifePoints &&
                (defender.IsDefense() || defender.Attack > Util.GetBestPower(Bot)))
                defender.RealPower = 0;
            if (!attacker.IsDisabled() && attacker.IsCode(CardId.Irou) && defender.IsFacedown() && HasPartner(CardId.Irou))
                defender.RealPower = 0;
            if (defender.IsAttack() && defender.RealPower >= attacker.RealPower && !defender.IsMonsterHasPreventActivationEffectInBattle() &&
                !defender.IsShouldNotBeTarget() && !defender.IsShouldNotBeSpellTrapTarget() && CanUseShrink())
                defender.RealPower -= defender.BaseAttack / 2;
            return base.OnPreBattleBetween(attacker, defender);
        }
    }
}
