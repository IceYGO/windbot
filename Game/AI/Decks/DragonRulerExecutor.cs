using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("DragonRuler", "AI_DragonRuler")]
    class DragonRulerExecutor : DefaultExecutor
    {
        private const int Emptiness = 5851097;
        private const int Tidal = 26400609;
        private const int Redox = 90411554;
        private const int Blaster = 53804307;
        private const int Tempest = 89399912;
        private const int Stream = 27415516;
        private const int Reactan = 91020571;
        private const int Burner = 53797637;
        private const int Lightning = 89185742;
        private const int Sarcophagus = 75500286;
        private const int SacredSword = 45725480;
        private const int Rejuvenation = 27770341;
        private const int Destruction = 72892473;
        private const int Dracossack = 22110647;
        private const int Token = 22110648;
        private const int BigEye = 80117527;
        private const int Blader = 80321197;
        private const int SparkDragon = 83994433;
        private const int BlackRose = 73580471;
        private const int ScrapDragon = 76774528;
        private const int Abyssgaios = 74371660;

        private readonly int[] rulers = { Redox, Tempest, Tidal, Blaster };
        private readonly int[] babies = { Reactan, Lightning, Stream, Burner };
        private readonly HashSet<int> used = new HashSet<int>();
        private int discarded;
        private int rejuvenations;

        public DragonRulerExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, Emptiness, () => Duel.Player == 1 && Duel.LastChainPlayer != 0 &&
                !Bot.HasInSpellZone(Emptiness, true, true) && !Enemy.HasInSpellZone(Emptiness, true, true) &&
                (Enemy.GetMonsterCount() == 0 || !Util.IsOneEnemyBetter()));
            AddExecutor(ExecutorType.Activate, _CardId.MaxxC, () => Bot.Deck.Count > 6 && !Bot.HasInSpellZone(Emptiness, true, true) && DefaultMaxxC());
            AddExecutor(ExecutorType.Activate, _CardId.EffectVeiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, _CardId.BreakthroughSkill, DefaultBreakthroughSkill);
            AddExecutor(ExecutorType.Activate, Abyssgaios, () => Duel.LastChainPlayer == 1 && Duel.GetCurrentChainCard()?.IsMonster() == true);
            AddExecutor(ExecutorType.Activate, _CardId.HeavyStorm, DefaultHeavyStorm);
            AddExecutor(ExecutorType.Activate, BigEye, Steal);
            AddExecutor(ExecutorType.Activate, Dracossack, DracossackEffect);
            AddExecutor(ExecutorType.Activate, ScrapDragon, ScrapEffect);
            AddExecutor(ExecutorType.Activate, SparkDragon, SparkEffect);
            AddExecutor(ExecutorType.Activate, BlackRose);
            AddExecutor(ExecutorType.Activate, SacredSword, SwordEffect);
            AddExecutor(ExecutorType.Activate, Sarcophagus, SarcophagusEffect);
            foreach (int id in babies)
                AddExecutor(ExecutorType.Activate, id, BabyEffect);
            AddExecutor(ExecutorType.Activate, Rejuvenation, RejuvenationEffect);
            AddExecutor(ExecutorType.Activate, Destruction, DestructionEffect);
            AddExecutor(ExecutorType.SpSummon, BigEye, () => Util.GetBestEnemyMonster(true, true)?.Attack >= 2000 && Bot.GetMonsterCount() < 5);
            AddExecutor(ExecutorType.SpSummon, BigEye, () => Enemy.GetMonsterCount() > 0 && !Bot.HasInMonstersZone(BigEye) && Bot.HasInMonstersZone(Dracossack));
            AddExecutor(ExecutorType.SpSummon, Abyssgaios, () => Util.IsTurn1OrMain2());
            AddExecutor(ExecutorType.SpSummon, Dracossack, () => Util.IsTurn1OrMain2() || Enemy.GetFieldCount() > 0 || used.Overlaps(babies));
            foreach (int id in new[] { Blaster, Tidal, Tempest, Redox })
                AddExecutor(ExecutorType.Activate, id, RulerEffect);
            // 两只幻兽机衍生物加遮蒙者可以在劣势时转黑蔷薇龙。
            AddExecutor(ExecutorType.Summon, _CardId.EffectVeiler, () => Bot.HasInExtra(BlackRose) &&
                Bot.GetFaceupMonsters().Count(c => c.IsCode(Token)) >= 2 && Enemy.GetFieldCount() > Bot.GetFieldCount() - 2);
            AddExecutor(ExecutorType.SpSummon, BlackRose, () => Enemy.GetFieldCount() > Bot.GetFieldCount() - 3);
            AddExecutor(ExecutorType.Summon, _CardId.EffectVeiler, () => Bot.GetFaceupMonsters().Any(c => c.Level == 7) && (Util.IsTurn1OrMain2() || Util.GetBestPower(Enemy) >= 2400));
            AddExecutor(ExecutorType.SpSummon, ScrapDragon, () => Bot.HasInMonstersZone(Token) && Enemy.GetFieldCount() > 0);
            AddExecutor(ExecutorType.SpSummon, SparkDragon, () => Util.IsTurn1OrMain2() && Bot.HasInHandOrInSpellZone(Emptiness));
            AddExecutor(ExecutorType.SpSummon, Blader);
            AddExecutor(ExecutorType.SpSummon, SparkDragon, () => Util.IsTurn1OrMain2());
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, () => !Card.IsCode(Rejuvenation) && (!Card.IsCode(Emptiness) || !Bot.HasInSpellZone(Emptiness)) && DefaultSpellSet());
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            used.Clear();
            discarded = 0;
            rejuvenations = 0;
        }

        public override void OnChaining(int player, ClientCard card)
        {
            base.OnChaining(player, card);
            if (player == 0 && (card.IsCode(rulers) || card.IsCode(babies)))
                used.Add(card.Id);
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(Rejuvenation) && !Duel.IsCurrentSolvingChainNegated())
                rejuvenations++;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (previousControler == 0 && previousLocation == (int)CardLocation.Hand && currentLocation == (int)CardLocation.Grave && card.HasRace(CardRace.Dragon))
                discarded++;
        }

        // 每张超再生能力都按结束阶段的最终弃龙数抽卡。已有抽卡足够补满手牌时，追加发动要多留一轮余量。
        private bool HasDeckReserve(int immediate, int extraDragons = 0, int? handAfterRejuvenation = null)
        {
            int dragons = discarded + extraDragons;
            int draws = rejuvenations * dragons;
            int reserve = 3;
            if (handAfterRejuvenation.HasValue)
            {
                if (rejuvenations > 0 && handAfterRejuvenation.Value + draws >= 6)
                    reserve = 6;
                draws += dragons;
            }
            return Bot.Deck.Count > immediate + draws + reserve;
        }

        private bool RejuvenationEffect()
        {
            // 等当前连锁处理完再计算，避免漏算正在处理的抽卡和弃牌。
            if (Duel.Player != 0 || Duel.CurrentChain.Count != 0 || !DefaultCheckWhetherBotCanDraw())
                return false;
            int hand = Bot.Hand.Count - (Card.Location == CardLocation.Hand ? 1 : 0);
            if (Bot.HasInHand(Destruction))
            {
                int dragons = Bot.Hand.Count(c => c.HasRace(CardRace.Dragon));
                int redraw = hand - 1;
                if (dragons >= 2 && Bot.Deck.Count > redraw + 5)
                    return HasDeckReserve(redraw, dragons, redraw);
            }
            return discarded > 0 && HasDeckReserve(0, handAfterRejuvenation: hand);
        }

        private bool DestructionEffect()
        {
            int dragons = Bot.Hand.Count(c => c.HasRace(CardRace.Dragon));
            int redraw = Bot.Hand.Count - (Card.Location == CardLocation.Hand ? 1 : 0);
            return dragons >= 2 && Bot.Deck.Count > redraw + 5 && HasDeckReserve(redraw, dragons) && DefaultCheckWhetherBotCanDraw();
        }

        private bool SwordEffect()
        {
            ClientCard cost = Bot.Hand.Where(c => c.IsCode(rulers) && !used.Contains(c.Id)).OrderBy(c => c.Attack).FirstOrDefault();
            if (cost == null || !HasDeckReserve(2) || !DefaultCheckWhetherBotCanDraw())
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool SarcophagusEffect()
        {
            if (!HasDeckReserve(1) || Bot.GetFaceupMonsters().Count(c => c.Level == 7) >= 2 || Bot.HasInMonstersZone(Dracossack) && Util.IsTurn1OrMain2())
                return false;
            for (int i = 0; i < rulers.Length; i++)
            {
                if (used.Contains(rulers[i]) || used.Contains(babies[i]) || !Bot.HasInDeck(babies[i]) || Bot.GetCardCountInDeck(rulers[i]) < 2 || Bot.HasInHand(babies[i]))
                    continue;
                AI.SelectCard(rulers[i]);
                return true;
            }
            return false;
        }

        private bool BabyEffect()
        {
            if (Bot.GetFaceupMonsters().Count(c => c.Level == 7) >= 2 || Util.IsTurn1OrMain2() && Bot.HasInMonstersZone(Dracossack))
                return false;
            ClientCard cost = Bot.Hand.Where(c => c != Card && c.HasRace(CardRace.Dragon))
                .OrderByDescending(c => c.IsCode(rulers) && !used.Contains(c.Id))
                .ThenByDescending(c => c.IsCode(Card.Id)).FirstOrDefault();
            // 即将做出七阶时才考虑交出同属性手坑，避免用增殖的G换一只孤立的征龙。
            if (cost == null && Bot.GetFaceupMonsters().Any(c => c.Level == 7))
                cost = Bot.Hand.FirstOrDefault(c => c != Card && c.IsMonster() && c.HasAttribute((CardAttribute)Card.Attribute));
            if (cost == null || !HasDeckReserve(1, cost.HasRace(CardRace.Dragon) ? 2 : 1))
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool RulerEffect()
        {
            if (Card.Location == CardLocation.Removed)
            {
                if (!HasDeckReserve(1))
                    return false;
                AI.SelectCard(babies.Where(id => !used.Contains(id) && !Bot.HasInHand(id)).Concat(rulers).ToList());
                return true;
            }
            if (ActivateDescription == Util.GetStringId(Card.Id, 2))
            {
                ClientCard target = Util.GetProblematicEnemyCard(2500, true);
                if (!Card.IsCode(Blaster) || target == null || !HasDeckReserve(0, 2))
                    return false;
                AI.SelectCard(Burner, Blaster);
                AI.SelectNextCard(target);
                return true;
            }
            if (Card.Location != CardLocation.Grave && Card.Location != CardLocation.Hand)
                return false;
            if (Util.IsTurn1OrMain2() && Bot.HasInMonstersZone(Dracossack) && Bot.GetMonsterCount() >= 3)
                return false;
            if (Bot.GetFaceupMonsters().Count(c => c.Level == 7) >= 2 || Bot.GetMonsterCount() >= 4 && Util.IsTurn1OrMain2())
                return false;
            // 尽量除外墓地尚能检索的不同名征龙，保留另一只可自苏生的征龙。
            List<ClientCard> costs = Bot.Graveyard.Concat(Bot.Hand)
                .Where(c => c != Card && (c.HasRace(CardRace.Dragon) || c.HasAttribute((CardAttribute)Card.Attribute)))
                .OrderByDescending(c => c.Location == CardLocation.Grave)
                .ThenByDescending(c => c.IsCode(rulers) && !used.Contains(c.Id) && !c.IsCode(Card.Id))
                .ThenBy(c => c.Attack).ToList();
            if (costs.Count < 2 || costs[1].Location == CardLocation.Hand && Bot.GetMonsterCount() == 0 && Util.IsTurn1OrMain2())
                return false;
            ClientCard second = costs.FirstOrDefault(c => c.Location == costs[1].Location && !c.IsCode(costs[0].Id)) ?? costs[1];
            AI.SelectCard(new[] { costs[0], second });
            return true;
        }

        private bool SparkEffect()
        {
            // 虚无空间的自毁不取对象，需要从连锁源识别。
            ClientCard chain = Duel.GetCurrentChainCard();
            ClientCard target = null;
            if (Duel.Player == 1 && chain != null && chain.Controller == 0 && chain.IsCode(Emptiness) && chain.IsFaceup() &&
                Duel.CurrentChainInfo.LastOrDefault()?.ActivateDescription == Util.GetStringId(Emptiness, 0))
                target = chain;
            else if (Duel.LastChainPlayer == 1)
                target = Duel.ChainTargetOnly.FirstOrDefault(c => c.Controller == 0 && c.IsFaceup() && c.IsOnField());
            if (target == null && Duel.Player == 1 && Enemy.BattlingMonster != null && Bot.BattlingMonster != null &&
                Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower())
                target = Bot.BattlingMonster;
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool ScrapEffect()
        {
            ClientCard target = Util.GetBestEnemyCard(false, true);
            if (target == null || !Bot.HasInMonstersZone(Token))
                return false;
            AI.SelectCard(Token);
            AI.SelectNextCard(target);
            return true;
        }

        private bool Steal()
        {
            ClientCard target = Util.GetBestEnemyMonster(false, true);
            if (target == null)
                return false;
            AI.SelectCard(Blaster, Tidal, Tempest, Redox);
            AI.SelectNextCard(target);
            return true;
        }

        private bool DracossackEffect()
        {
            if (ActivateDescription == Util.GetStringId(Dracossack, 0))
            {
                AI.SelectCard(Blaster, Tidal, Tempest, Redox);
                return true;
            }
            ClientCard target = Util.GetProblematicEnemyCard(2500, true) ?? Util.GetBestEnemySpell(false, true) ?? Util.GetBestEnemyMonster(false, true);
            if (target == null || !Bot.HasInMonstersZone(Token))
                return false;
            if (!Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints)
                return false;
            AI.SelectCard(Token);
            AI.SelectNextCard(target);
            return true;
        }
    }
}
