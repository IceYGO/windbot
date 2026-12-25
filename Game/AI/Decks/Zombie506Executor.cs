using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Zombie506", "AI_Zombie506")]
    class Zombie506Executor : Classic506Executor
    {
        private const int Kokki = 57281778;
        private const int Master = 17259470;
        private const int Rat = 97017120;
        private const int Turtle = 77044671;
        private const int Trooper = 85087012;
        private const int Jar = 33508719;
        private const int Vortex = 69162969;
        private const int Swap = 31036355;
        private const int Brain = 87910978;
        private const int Book = 2204140;
        private const int SafeReturn = 57953380;
        private const int Virus = 35027493;
        private const int Call = 97077563;
        private const int DiskCommander = 56570271;
        private ClientCard _brainControlTarget;

        public Zombie506Executor(GameAI ai, Duel duel) : base(ai, duel)
        {
            RegisterStandardCards();
            RegisterBeatdownCards();
            AddExecutor(ExecutorType.Activate, Virus, VirusActivate);
            AddExecutor(ExecutorType.Activate, SafeReturn, SafeReturnActivate);
            AddExecutor(ExecutorType.Activate, Turtle, TurtleActivate);
            AddExecutor(ExecutorType.Activate, Rat, RatActivate);
            AddExecutor(ExecutorType.Activate, Trooper, TrooperActivate);
            AddExecutor(ExecutorType.Activate, Master, MasterActivate);
            AddExecutor(ExecutorType.Activate, Kokki);
            AddExecutor(ExecutorType.Activate, Swap, SwapActivate);
            AddExecutor(ExecutorType.Activate, Vortex, VortexActivate);
            AddExecutor(ExecutorType.Activate, Brain, BrainActivate);
            AddExecutor(ExecutorType.Activate, Book, BookActivate);
            AddExecutor(ExecutorType.Activate, PrematureBurial, Revive);
            AddExecutor(ExecutorType.Activate, Call, Revive);
            AddExecutor(ExecutorType.Repos, () => Card.IsFacedown() && Card.IsCode(Jar, Master));
            AddExecutor(ExecutorType.Summon, Kokki, TributeSummon);
            AddExecutor(ExecutorType.Summon, Turtle, () => Bot.HasInHand(Swap) && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, Rat, () => Bot.HasInHand(Swap) && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, Sangan, () => Bot.HasInHand(Swap) && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, Breaker, () => Enemy.GetSpellCount() > 0);
            AddExecutor(ExecutorType.Summon, Master, () => Bot.Graveyard.Any(c => c.HasRace(CardRace.Zombie) && c.Level <= 4)
                && Bot.Hand.Any(c => c != Card && c.IsMonster()));
            AddExecutor(ExecutorType.Summon, Trooper);
            AddExecutor(ExecutorType.Summon, WarriorLady, () => !IsSanganRestricted(Card) && Util.GetBestPower(Enemy) >= 2400);
            AddExecutor(ExecutorType.Summon, Reaper, () => Enemy.GetMonsterCount() == 0 && !Util.IsTurn1OrMain2() && Enemy.Hand.Count > 0);
            AddExecutor(ExecutorType.MonsterSet, Reaper, () => Util.GetBestAttack(Enemy) >= 2400 && Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.Summon, Turtle, () => !Util.IsTurn1OrMain2() && Bot.HasInDeck(Kokki) &&
                (Enemy.GetMonsterCount() == 0 || Enemy.GetMonsters().Any(c => c.IsAttack() && c.Attack < 2400)));
            AddExecutor(ExecutorType.MonsterSet, Turtle, () => Util.GetBestAttack(Enemy) >= 1800 || Duel.Turn == 1);
            AddExecutor(ExecutorType.Summon, Master);
            AddExecutor(ExecutorType.Summon, Breaker);
            AddExecutor(ExecutorType.Summon, Rat, () => !Util.IsTurn1OrMain2() && Util.GetBestAttack(Enemy) < 2400);
            AddExecutor(ExecutorType.Summon, WarriorLady, () => !Util.IsTurn1OrMain2() && (!IsSanganRestricted(Card) || Util.GetBestPower(Enemy) < Card.Attack));
            AddExecutor(ExecutorType.Summon, Sangan, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, Jar, () => Bot.Hand.Count <= 4);
            AddExecutor(ExecutorType.MonsterSet, Turtle);
            AddExecutor(ExecutorType.MonsterSet, Rat);
            AddExecutor(ExecutorType.MonsterSet, Sangan);
            AddExecutor(ExecutorType.MonsterSet, Reaper);
            AddExecutor(ExecutorType.MonsterSet, WarriorLady);
            AddExecutor(ExecutorType.MonsterSet, Jar);
            AddExecutor(ExecutorType.Repos, Reposition);
            AddExecutor(ExecutorType.SpellSet, SetBackrow);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _brainControlTarget = null;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (card == _brainControlTarget)
                _brainControlTarget = null;
            // 强制转移获得的怪兽会留下，只有洗脑获得的怪兽需要在回合结束前用掉。
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (previousControler == 1 && currentControler == 0 && currentLocation == (int)CardLocation.MonsterZone &&
                info != null && info.ActivatePlayer == 0 && info.IsActivateCode(Brain))
                _brainControlTarget = card;
        }

        private bool VirusActivate()
        {
            return Util.IsChainTarget(Card) || Bot.GetMonsters().Any(c => c.IsCode(Kokki, Gorz) && Util.IsChainTarget(c)) ||
                Enemy.GetMonsters().Count(c => c.IsFaceup() && c.Attack <= 1500) >= 2 ||
                Duel.Player == 1 && Enemy.Hand.Count >= 4 && Bot.HasInHandOrInSpellZone(Book);
        }

        private bool SafeReturnActivate()
        {
            int pendingDraws = Duel.CurrentChainInfo.Count(info => info.ActivatePlayer == 0 && info.IsActivateCode(SafeReturn));
            if (Bot.Deck.Count <= 2 + pendingDraws)
                return false;
            if (Card.IsFaceup() || Bot.Hand.Count > 6)
                return true;

            return Bot.Graveyard.Any(c => c.IsMonster()) &&
                (Bot.HasInHandOrInSpellZone(new[] { Book, PrematureBurial, Call }) || Bot.HasInHandOrHasInMonstersZone(Master));
        }

        private bool TurtleActivate()
        {
            if (Duel.Player == 1 && Util.GetBestAttack(Enemy) > 2400 && Bot.HasInDeck(Reaper))
                AI.SelectCard(Reaper);
            else
                AI.SelectCard(Kokki, Master, Turtle, Reaper);
            return true;
        }

        private bool RatActivate()
        {
            AI.SelectCard(Turtle, Rat, Trooper, Jar);
            return true;
        }

        private bool TrooperActivate()
        {
            if (Card.Location == CardLocation.Grave)
                return true;
            if (Bot.Deck.Count <= 4)
                return false;
            AI.SelectNumber(3);
            return true;
        }

        private bool MasterActivate()
        {
            ClientCard cost = Bot.Hand.Where(c => c.IsMonster()).OrderByDescending(c => c.IsCode(Master))
                .ThenByDescending(c => c.IsCode(Kokki, Turtle, Reaper)).ThenBy(c => c.Attack).FirstOrDefault();
            if (cost == null || cost.IsCode(Gorz) && !Bot.HasInSpellZone(SafeReturn, true, true))
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(Master, Turtle, Reaper);
            return true;
        }

        private bool SwapActivate()
        {
            if (Util.IsTurn1OrMain2())
                return false;
            ClientCard gift = Bot.GetMonsters().Where(c => c.IsCode(Rat, Turtle, Sangan, Trooper, Jar))
                .OrderByDescending(c => c.IsCode(Turtle, Rat)).ThenBy(c => c.Attack).FirstOrDefault();
            if (gift == null || !Enemy.GetMonsters().All(c => c.IsAttack() && c.Attack > gift.GetDefensePower() ||
                Util.GetBestAttack(Bot) > gift.GetDefensePower() && (c.IsFacedown() || c.Attack > gift.Attack || c.IsMonsterInvincible())))
                return false;
            AI.SelectCard(gift);
            return true;
        }

        private bool VortexActivate()
        {
            if (Enemy.GetMonsters().Count(c => c.IsFaceup()) < 2 && Util.GetBestPower(Enemy) < 2300)
                return false;
            AI.SelectCard(Bot.Hand.Where(c => c != Card).OrderByDescending(c => c.IsCode(Kokki, Reaper, Turtle))
                .ThenByDescending(c => c.IsCode(SafeReturn, Swap, Jar)).ThenByDescending(c => Bot.Hand.Count(h => h.IsCode(c.Id)) > 1)
                .ThenBy(c => c.Attack).ToList());
            return true;
        }

        private bool BrainActivate()
        {
            if (Bot.LifePoints <= 800 || Util.IsTurn1OrMain2())
                return false;
            ClientCard target = Enemy.GetMonsters().Where(IsBrainControlTarget).OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || !Bot.HasInHand(Kokki) && target.Attack + Util.GetTotalAttackingMonsterAttack(0) < Enemy.LifePoints &&
                !Enemy.GetMonsters().Any(c => c != target && c.IsAttack() && c.Attack <= target.Attack))
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool BookActivate()
        {
            AI.SelectCard(Kokki, Master, Turtle, Reaper);
            AI.SelectNextCard(Enemy.GetGraveyardMonsters().OrderByDescending(c => c.IsCode(TreebornFrog, Malicious, DiskCommander))
                .ThenByDescending(c => c.Attack).ToList());
            return true;
        }

        private bool Revive()
        {
            if (Card.IsCode(PrematureBurial) && (Bot.LifePoints <= 800 || Util.IsTurn1OrMain2()))
                return false;
            if (Duel.Player == 1 && !Util.IsChainTarget(Card) && (Enemy.BattlingMonster == null || Bot.BattlingMonster != null ||
                Util.HasChainedTrap(0)))
                return false;
            if (Duel.Player == 0 && Card.IsCode(Call) && (Duel.Phase != DuelPhase.Main1 || Duel.LastChainPlayer != -1))
                return false;
            AI.SelectCard(Kokki, Gorz, CyberDragon, Master, Trooper, Turtle, Rat, Sangan, WarriorLady, Breaker, Reaper, Jar);
            return true;
        }

        private bool Reposition()
        {
            if (Card.IsCode(Rat, Turtle))
                return Card.IsDefense() && !Util.IsTurn1OrMain2() && Util.GetBestAttack(Enemy) < 2400;
            if (Card.IsCode(Reaper))
                return Card.IsAttack() ? Enemy.GetMonsterCount() > 0 : Enemy.GetMonsterCount() == 0 && !Util.IsTurn1OrMain2();
            return DefaultMonsterRepos();
        }

        private bool TributeSummon()
        {
            return Bot.GetMonsters().Any(c => c == _brainControlTarget || c.IsCode(Sangan) || c.IsCode(Jar) && c.IsFaceup() ||
                c.Attack < 1800 && !c.IsCode(Reaper) && Util.GetBestPower(Enemy) >= 1800 && Util.GetBestPower(Enemy) <= 2400);
        }

        public override IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min == 1 && max == 1 && cards.Count > 0)
                return cards.OrderByDescending(c => c == _brainControlTarget).ThenByDescending(c => c.IsCode(Sangan))
                    .ThenBy(c => c.IsCode(Reaper)).ThenBy(c => c.Attack).Take(1).ToList();
            return base.OnSelectTribute(cards, min, max, hint, cancelable);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(Sangan) &&
                hint == HintMsg.AddToHand && min == 1 && max == 1 && cards.Count > 0)
                return cards.OrderByDescending(c => c.IsCode(Turtle)).ThenByDescending(c => c.IsCode(Rat))
                    .ThenByDescending(c => c.IsCode(WarriorLady)).Take(1).ToList();
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // 战斗破坏后还能由牌组特召并继续攻击，转移给对方的招募怪也会在我方墓地发动。
            if (attacker.Owner == 0 && attacker.IsCode(Turtle, Rat) && defender.IsAttack() &&
                !IsSanganRestricted(attacker) && !DefaultCheckWhetherBotWillBeBanished(attacker) &&
                defender.Attack >= attacker.Attack && defender.Attack - attacker.Attack < Bot.LifePoints &&
                defender.Attack < 2400 && Bot.HasInDeck(Kokki) && (attacker.IsCode(Turtle) || Bot.HasInDeck(Turtle)) &&
                !defender.IsMonsterHasPreventActivationEffectInBattle())
                defender.RealPower = 0;
            return base.OnPreBattleBetween(attacker, defender);
        }

        protected override bool StopAttack()
        {
            ClientCard target = Bot.BattlingMonster;
            ClientCard attacker = Enemy.BattlingMonster;
            if (target != null && attacker != null && target.Owner == 0 && target.IsCode(Turtle, Rat) &&
                !IsSanganRestricted(target) && !DefaultCheckWhetherBotWillBeBanished(target) &&
                Bot.HasInDeck(Kokki) && (target.IsCode(Turtle) || Bot.HasInDeck(Turtle)) &&
                attacker.Attack < 2400 && !attacker.IsMonsterHasPreventActivationEffectInBattle() &&
                (target.IsDefense() || attacker.Attack - target.Attack < Bot.LifePoints))
                return false;
            return base.StopAttack();
        }
    }
}
