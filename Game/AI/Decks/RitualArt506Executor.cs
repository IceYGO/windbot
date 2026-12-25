using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("RitualArt506", "AI_RitualArt506")]
    class RitualArt506Executor : Classic506Executor
    {
        private const int MetalBug = 65957473;
        private const int InsectKnight = 35052053;
        private const int NeoBug = 16587243;
        private const int SonicBird = 57617178;
        private const int Senju = 23401839;
        private const int Manju = 95492061;
        private const int Demise = 72426662;
        private const int Dozer = 76039636;
        private const int Trunade = 42703248;
        private const int TradeIn = 38120068;
        private const int RitualArt = 46052429;
        private const int Contract = 69035382;
        private const int Megamorph = 22046459;

        private bool Ready
        {
            get { return Bot.HasInHand(Demise) && Bot.HasInHandOrInSpellZone(RitualArt); }
        }

        public RitualArt506Executor(GameAI ai, Duel duel) : base(ai, duel)
        {
            RegisterStandardCards();
            AddExecutor(ExecutorType.Activate, Trunade, () => Enemy.GetSpellCount() > 0 && !Util.IsTurn1OrMain2() &&
                (Ready || Bot.GetMonsterCount() > 0 || Bot.HasInHand(Dozer) || Enemy.GetSpellCount() >= 2));
            AddExecutor(ExecutorType.Activate, Demise, ClearField);
            AddExecutor(ExecutorType.Activate, RitualArt, () => Duel.Turn > 1);
            AddExecutor(ExecutorType.Activate, SmashingGround, () => Enemy.GetMonsters().Any(c =>
                c.IsFaceup() && (c.GetDefensePower() >= Util.GetBestAttack(Bot) || c.IsMonsterInvincible())));
            AddExecutor(ExecutorType.Summon, SonicBird, () => !IsSanganRestricted(Card) && !Bot.HasInHandOrInSpellZone(RitualArt) && Bot.HasInDeck(RitualArt));
            AddExecutor(ExecutorType.Summon, Senju, () => !IsSanganRestricted(Card) && !Bot.HasInHand(Demise) && Bot.HasInDeck(Demise));
            AddExecutor(ExecutorType.Summon, Manju, () => !IsSanganRestricted(Card) && !Ready);
            AddExecutor(ExecutorType.Activate, SonicBird, Search);
            AddExecutor(ExecutorType.Activate, Manju, Search);
            AddExecutor(ExecutorType.Activate, Senju, Search);
            AddExecutor(ExecutorType.Activate, TradeIn, TradeInActivate);
            AddExecutor(ExecutorType.Activate, Contract, () => Duel.Turn > 1);
            AddExecutor(ExecutorType.SpSummon, Dozer);
            AddExecutor(ExecutorType.Activate, PrematureBurial, Revive);
            AddExecutor(ExecutorType.Summon, InsectKnight);
            AddExecutor(ExecutorType.Summon, NeoBug);
            AddExecutor(ExecutorType.Summon, Manju);
            AddExecutor(ExecutorType.Summon, Senju);
            AddExecutor(ExecutorType.Summon, SonicBird);
            AddExecutor(ExecutorType.Summon, Sangan, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, Sangan);
            AddExecutor(ExecutorType.Activate, Megamorph, Equip);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, SetBackrow);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        private bool Search()
        {
            if (Bot.HasInHandOrInSpellZone(RitualArt) && !Bot.HasInHand(Demise))
                AI.SelectCard(Demise, RitualArt, Contract);
            else
                AI.SelectCard(RitualArt, Demise, Contract);
            return true;
        }

        private bool TradeInActivate()
        {
            ClientCard discard = Bot.Hand.Where(c => c.IsCode(MetalBug, Demise, Dozer))
                .OrderByDescending(c => c.IsCode(MetalBug))
                .ThenByDescending(c => Bot.Hand.Count(other => other.IsCode(c.Id)) > 1)
                .ThenByDescending(c => c.IsCode(Dozer)).FirstOrDefault();
            if (discard == null || Bot.Deck.Count < 3)
                return false;
            if (Bot.Hand.Count(c => c.IsCode(discard.Id)) == 1 &&
                (discard.IsCode(Demise) && (Ready || Bot.HasInHand(Contract)) ||
                discard.IsCode(Dozer) && (Ready || Bot.Graveyard.Count(c => c.HasRace(CardRace.Insect)) >= 2)))
                return false;
            AI.SelectCard(discard);
            return true;
        }

        private bool ClearField()
        {
            if (Bot.LifePoints <= 2000 || Util.IsTurn1OrMain2())
                return false;
            if (Enemy.GetFieldCount() == 0)
                return Bot.HasInHand(Megamorph) && Bot.LifePoints >= Enemy.LifePoints && Bot.LifePoints - 2000 < Enemy.LifePoints &&
                    Bot.HasInHand(Dozer) && Bot.Graveyard.Count(c => c.HasRace(CardRace.Insect)) >= 2 &&
                    Util.GetTotalAttackingMonsterAttack(0) + 2800 < Enemy.LifePoints && Enemy.LifePoints <= 8000;
            int otherAttack = Bot.GetMonsters().Where(c => c != Card && c.IsAttack()).Sum(c => c.Attack);
            if (otherAttack >= 2400 && Util.GetBestPower(Enemy) < Util.GetBestAttack(Bot))
                return false;
            return Enemy.GetFieldCount() >= Bot.GetFieldCount() ||
                Enemy.GetMonsters().Any(c => c.IsFacedown() || c.IsMonsterInvincible() || c.GetDefensePower() >= Card.Attack) ||
                Bot.HasInHand(Dozer) && otherAttack < 2000;
        }

        private bool Revive()
        {
            if (Bot.LifePoints <= 800 || Util.IsTurn1OrMain2())
                return false;
            AI.SelectCard(MetalBug, Dozer, Demise, Gorz, InsectKnight, NeoBug, Sangan, Manju, Senju, SonicBird);
            return true;
        }

        private bool Equip()
        {
            if (Util.IsTurn1OrMain2() || Bot.LifePoints == Enemy.LifePoints)
                return false;
            bool boost = Bot.LifePoints < Enemy.LifePoints;
            ClientCard target = (boost ? Bot : Enemy).GetMonsters().Where(c => c.IsAttack() && c.IsFaceup() &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget()).OrderByDescending(c => c.BaseAttack).FirstOrDefault();
            if (target == null || target.Attack < 1400 || !boost && (target.Attack < Util.GetBestAttack(Bot) ||
                Util.GetBestAttack(Bot) <= target.BaseAttack / 2))
                return false;
            AI.SelectCard(target);
            return true;
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // 空场时框架从低攻开始直击。先让巨大化的装备怪兽攻击，避免生命值反超后攻击力减半。
            if (defenders.Count == 0 && Bot.LifePoints < Enemy.LifePoints)
            {
                ClientCard boosted = attackers.FirstOrDefault(c => c.EquipCards.Any(e => e.IsCode(Megamorph)) && c.Attack > c.BaseAttack);
                if (boosted != null)
                    return AI.Attack(boosted, null);
            }
            return base.OnBattle(attackers, defenders);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && cards.Count > 0 && min <= 1 && max >= 1)
            {
                // 高等仪式术逐张选素材，优先送两只四星，给铲土虫留足两只昆虫。
                if (info.IsActivateCode(RitualArt) && hint == HintMsg.ToGrave)
                    return cards.OrderByDescending(c => c.IsCode(NeoBug, InsectKnight)).ThenByDescending(c => c.IsCode(NeoBug)).Take(1).ToList();
                if (info.IsActivateCode(Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(Manju))
                        .ThenByDescending(c => c.IsCode(Bot.HasInHand(Demise) ? SonicBird : Senju)).Take(1).ToList();
                if (info.IsActivateCode(Contract) && hint == HintMsg.Release)
                    return cards.OrderByDescending(c => c.IsCode(MetalBug)).ThenByDescending(c => c.Location == CardLocation.MonsterZone)
                        .ThenByDescending(c => c.IsCode(NeoBug, InsectKnight)).ThenBy(c => c.Attack).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
