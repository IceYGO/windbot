using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("LSixSamurai", "AI_LSixSamurai")]
    class LSixSamuraiExecutor : DefaultExecutor
    {
        private const int Enishi = 75116619;
        private const int Grandmaster = 83039729;
        private const int Kizan = 49721904;
        private const int Kageki = 2511717;
        private const int Kagemusha = 1498130;
        private const int Elder = 61737116;
        private const int Zanji = 95519486;
        private const int United = 72345736;
        private const int Signal = 54031490;
        private const int Gateway = 27970830;
        private const int Asceticism = 27821104;
        private const int Reinforcement = 32807846;
        private const int Trunade = 42703248;
        private const int Beast = 33198837;
        private const int Barkion = 2956282;
        private const int DoubleEdged = 21007444;
        private const int ShiEn = 29981921;
        private const int Trishula = 52687916;
        private const int Brionac = 50321796;
        private const int Catastor = 26593852;
        private const int BlackRose = 73580471;
        private const int Gaia = 97204936;

        private const int Yaichi = 64398890;
        private const int FiendishChain = 50078509;
        private const int ShockMaster = 54719828;
        private const int Roach = 37926346;
        private const int Pearl = 71594310;
        private const int Leviathan = 69610924;
        private const int Leviair = 95992081;

        private readonly HashSet<ClientCard> temporary = new HashSet<ClientCard>();

        public LSixSamuraiExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, FiendishChain, DefaultDisableMonster);
            AddExecutor(ExecutorType.Activate, _CardId.CompulsoryEvacuationDevice, DefaultCompulsoryEvacuationDevice);
            AddExecutor(ExecutorType.Activate, Roach, () => Duel.Player == 1);
            AddExecutor(ExecutorType.Activate, _CardId.Number39Utopia, () => Duel.Player == 1 && Enemy.BattlingMonster != null &&
                (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, Beast, () => Duel.LastChainPlayer == 1 && Bot.Deck.Count > 3);
            AddExecutor(ExecutorType.Activate, Barkion, () => Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, ShiEn, ShiEnEffect);
            AddExecutor(ExecutorType.Activate, _CardId.MirrorForce, () => Enemy.BattlingMonster != null);
            AddExecutor(ExecutorType.Activate, _CardId.SolemnWarning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, _CardId.SolemnJudgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, _CardId.BookOfMoon, BookOfMoonEffect);
            AddExecutor(ExecutorType.Activate, Trunade, () => DefaultGiantTrunade() ||
                Enemy.GetSpells().Any(c => c.IsFacedown()) && !Bot.GetSpells().Any(c => c.IsFacedown()) &&
                (Bot.HasInHand(Kageki) && Bot.HasInHand(Kagemusha) || Bot.HasInHand(Asceticism) && Bot.HasInHand(new[] { Kagemusha, Elder })));
            AddExecutor(ExecutorType.Activate, _CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, Yaichi, YaichiEffect);
            AddExecutor(ExecutorType.Activate, Enishi, EnishiEffect);
            AddExecutor(ExecutorType.Activate, Grandmaster, Search);
            AddExecutor(ExecutorType.Activate, Trishula);
            AddExecutor(ExecutorType.Activate, Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.Activate, BlackRose);
            AddExecutor(ExecutorType.Activate, Gateway, () => Card.Location == CardLocation.Hand || Card.IsFacedown());
            AddExecutor(ExecutorType.Activate, United, () => Card.Location == CardLocation.Hand || Card.IsFacedown());
            AddExecutor(ExecutorType.Activate, Gateway, () => ActivateDescription == Util.GetStringId(Gateway, 1) && Search());
            AddExecutor(ExecutorType.Activate, Gateway, GatewayEffect);
            AddExecutor(ExecutorType.Activate, Signal, Search);
            AddExecutor(ExecutorType.Activate, Reinforcement, Search);
            AddExecutor(ExecutorType.SpSummon, Elder, () => Bot.HasInHandOrInSpellZone(Asceticism) || Bot.HasInHand(new[] { Kagemusha, Kizan, Grandmaster, Enishi, Yaichi }));
            AddExecutor(ExecutorType.Activate, Asceticism, () => Bot.HasInMonstersZone(Elder, faceUp: true) && AsceticismEffect());
            AddExecutor(ExecutorType.Summon, Kageki, () => Bot.HasInHand(Kagemusha));
            AddExecutor(ExecutorType.Activate, Kageki, KagekiEffect);
            AddExecutor(ExecutorType.Summon, Elder, () => Bot.HasInHandOrInSpellZone(Asceticism) && Bot.HasInDeck(Kagemusha));
            AddExecutor(ExecutorType.Summon, Kagemusha, () => Bot.HasInHandOrInSpellZone(Asceticism) && Bot.HasInDeck(Elder) ||
                Bot.HasInMonstersZone(new[] { Kageki, Elder, Yaichi, Kizan, Zanji, Enishi, Grandmaster }) || Bot.HasInHand(new[] { Kizan, Grandmaster }));
            AddExecutor(ExecutorType.Summon, Kageki, () => Bot.HasInHand(new[] { Yaichi, Enishi, Elder, Zanji, Kizan }));
            // 对方有难以战破的怪兽时，先补四星，避免先出紫炎消耗掉三叉龙需要的调整。
            AddExecutor(ExecutorType.SpSummon, Kizan, () => Util.GetBestPower(Enemy) >= 2500 && Bot.HasInMonstersZone(Kagemusha) && Bot.HasInMonstersZone(new[] { Kageki, Elder }));
            AddExecutor(ExecutorType.SpSummon, Trishula, () => Enemy.GetMonsterCount() > 0 && !Bot.HasInMonstersZone(ShiEn));
            AddExecutor(ExecutorType.SpSummon, Beast, () => Bot.HasInMonstersZone(ShiEn));
            AddExecutor(ExecutorType.SpSummon, ShiEn);
            AddExecutor(ExecutorType.Activate, Asceticism, AsceticismEffect);
            AddExecutor(ExecutorType.SpSummon, Kizan, Extend);
            AddExecutor(ExecutorType.SpSummon, Grandmaster, Extend);
            AddExecutor(ExecutorType.Activate, United, DefaultCheckWhetherBotCanDraw);
            AddExecutor(ExecutorType.Activate, DoubleEdged, DoubleEdgedEffect);
            AddExecutor(ExecutorType.Activate, _CardId.MonsterReborn, () => (Duel.Turn > 1 || Bot.HasInGraveyard(ShiEn)) && DefaultMonsterReborn(new[] { ShiEn, Trishula, Bot.HasInMonstersZone(Kageki) ? Kagemusha : Kizan }));
            AddExecutor(ExecutorType.SpSummon, Brionac, () => Util.GetBestPower(Enemy) >= 2500 && Bot.Hand.Count > 0 && DefaultBrionacSummon());
            AddExecutor(ExecutorType.SpSummon, Barkion);
            AddExecutor(ExecutorType.SpSummon, Catastor, DefaultCatastorSummon);
            AddExecutor(ExecutorType.SpSummon, BlackRose, () => Enemy.GetMonsterCount() + Enemy.GetSpellCount() > Bot.GetMonsterCount() + Bot.GetSpellCount() && !Bot.HasInMonstersZone(ShiEn));
            AddExecutor(ExecutorType.SpSummon, Gaia, () => Util.GetBestPower(Enemy) >= 2300);
            AddExecutor(ExecutorType.Summon, Yaichi, () => Bot.HasInMonstersZone(new[] { Kagemusha, ShiEn, Kizan, Elder, Grandmaster }) || Bot.HasInHand(new[] { Kizan, Grandmaster }));
            AddExecutor(ExecutorType.Summon, Enishi, () => Bot.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, Zanji);
            AddExecutor(ExecutorType.Summon, Enishi);
            AddExecutor(ExecutorType.Summon, Kageki, () => Bot.GetMonsterCount() > 0 || Bot.HasInHand(Grandmaster));
            AddExecutor(ExecutorType.Summon, Elder, () => Bot.HasInHand(Grandmaster) || Bot.HasInHand(Kizan) && Bot.HasInSpellZone(new[] { United, Gateway }));
            AddExecutor(ExecutorType.Summon, Kizan, () => Duel.Turn > 1 || Bot.HasInHandOrInSpellZone(Asceticism) || Bot.HasInSpellZone(Gateway));
            AddExecutor(ExecutorType.SpSummon, Leviair, () => Bot.HasInBanished(Kagemusha) && RankSummon());
            AddExecutor(ExecutorType.Activate, Leviair, () =>
            {
                AI.SelectCard(Yaichi, Elder, Kageki);
                AI.SelectNextCard(Kagemusha, Enishi, Kizan);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, Leviathan, RankSummon);
            AddExecutor(ExecutorType.Activate, Leviathan, () => Card.Attack < 2500 || Util.GetBestPower(Enemy) >= 2500);
            AddExecutor(ExecutorType.SpSummon, ShockMaster, RankSummon);
            AddExecutor(ExecutorType.SpSummon, Roach, RankSummon);
            AddExecutor(ExecutorType.SpSummon, _CardId.Number39Utopia, RankSummon);
            AddExecutor(ExecutorType.SpSummon, Pearl, RankSummon);
            AddExecutor(ExecutorType.Activate, ShockMaster, () =>
            {
                if (!Util.IsTurn1OrMain2() || Card.IsDisabled())
                    return false;
                AI.SelectOption(Bot.HasInMonstersZone(new[] { ShiEn, Roach, Beast, Barkion }, true, faceUp: true) ? 1 : 0);
                return true;
            });
            AddExecutor(ExecutorType.MonsterSet, Kagemusha, () => !Bot.HasInHand(Kageki) && Util.GetTotalAttackingMonsterAttack(1) >= Bot.LifePoints);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            temporary.Clear();
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (currentControler == 0 && currentLocation == (int)CardLocation.MonsterZone && info != null && info.ActivatePlayer == 0 && info.IsActivateCode(DoubleEdged))
                temporary.Add(card);
            if (previousLocation == (int)CardLocation.MonsterZone)
                temporary.Remove(card);
        }

        private bool Extend()
        {
            // 紫炎已有代破对象且没有指示物收益时，把下一只特召点留给返场。
            return !Util.IsTurn1OrMain2() || !Bot.HasInMonstersZone(ShiEn, true, faceUp: true) ||
                Bot.GetMonsterCount() < 2 || Bot.HasInSpellZone(new[] { Gateway, United }, true, true);
        }

        private bool YaichiEffect()
        {
            if (ActivateDescription == 96 || Card.IsDisabled())
                return false;
            ClientCard target = Enemy.GetSpells().FirstOrDefault(c => c.IsFacedown() && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool RankSummon()
        {
            int count = Card.IsCode(ShockMaster) ? 3 : 2;
            List<ClientCard> materials = Bot.GetFaceupMonsters().Where(c => c.Level == (Card.IsCode(Leviathan, Leviair) ? 3 : 4) && c.HasSetcode(0x103d))
                .OrderByDescending(temporary.Contains).ThenBy(c => c.IsCode(Enishi)).ThenBy(c => c.Attack).Take(count).ToList();
            if (materials.Count < count)
                return false;
            int power = Util.GetBestPower(Enemy);
            bool end = Util.IsTurn1OrMain2();
            bool expires = materials.Any(temporary.Contains);
            int best = materials.Max(c => c.Attack);
            if (!end && !Card.IsCode(Leviair) && power < best)
                return false;
            if (Card.IsCode(ShockMaster) && (!end || power >= Card.Attack))
                return false;
            if (Card.IsCode(Roach) && (!end || !expires || power >= Card.Attack))
                return false;
            if (Card.IsCode(Pearl, _CardId.Number39Utopia) && (!expires && power < best || power >= Card.Attack && power < 2600))
                return false;
            if (Card.IsCode(Leviathan) && !expires && power < best && materials.Sum(c => c.Attack) > 2500)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        public override int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            // 门优先支付自己的指示物，保留六武众的团结抽卡。
            if (player == 0 && location == CardLocation.SpellZone)
            {
                if (cardId == Gateway)
                    return (available & Zones.z0) != 0 ? Zones.z0 : Zones.z1;
                if (cardId == United)
                    return (available & Zones.z4) != 0 ? Zones.z4 : Zones.z3;
            }
            return base.OnSelectPlace(cardId, player, location, available);
        }

        private bool BookOfMoonEffect()
        {
            if (Duel.Player == 1 && Duel.Phase == DuelPhase.Main1 && Duel.CurrentChain.Count == 0)
            {
                List<ClientCard> monsters = Enemy.GetFaceupMonsters().Where(c => c.Level > 0).ToList();
                ClientCard material = monsters.Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() &&
                    monsters.Any(other => other != c && (other.Level == c.Level || other.HasType(CardType.Tuner) != c.HasType(CardType.Tuner))))
                    .OrderByDescending(c => c.HasType(CardType.Tuner)).ThenByDescending(c => c.Attack).FirstOrDefault();
                if (material != null)
                {
                    AI.SelectCard(material);
                    return true;
                }
            }
            return DefaultBookOfMoon();
        }

        private bool EnishiEffect()
        {
            ClientCard target = Util.GetBestEnemyMonster(true, true);
            if (target == null || target.IsShouldNotBeMonsterTarget() || Duel.LastChainPlayer == 0)
                return false;
            if (Duel.Player == 1 && !target.IsExtraCard() && target.Attack < 2000 && !Bot.UnderAttack && !DefaultOnBecomeTarget())
                return false;
            AI.SelectCard(Yaichi, Zanji, Kizan, Elder, Kageki, Kagemusha);
            AI.SelectNextCard(target);
            return true;
        }

        private bool ShiEnEffect()
        {
            if (ActivateDescription != 96)
                return Duel.LastChainPlayer == 1;
            ClientCard replacement = Bot.GetFaceupMonsters().Where(c => c != Card && c.HasSetcode(0x103d)).OrderBy(c => c.Attack).FirstOrDefault();
            if (replacement == null || replacement.Attack >= Card.Attack)
                return false;
            AI.SelectCard(replacement);
            return true;
        }

        private bool Search()
        {
            if (!DefaultCheckWhetherBotCanSearch() && !Card.IsCode(Grandmaster))
                return false;
            bool asceticism = Bot.HasInHandOrInSpellZone(Asceticism);
            bool tuner = Bot.HasInHand(Kagemusha);
            bool starter = Bot.HasInHand(Kageki);
            if (Card.IsCode(Gateway, Grandmaster))
                AI.SelectCard(Kizan, Grandmaster, Kagemusha, Kageki, Elder);
            else if (Card.IsCode(Reinforcement) && (Bot.HasInMonstersZone(ShiEn) || starter && tuner))
                AI.SelectCard(Kizan, Enishi, Zanji);
            else if (Card.IsCode(Signal) && (starter && tuner || Bot.HasInMonstersZone(ShiEn)))
                return false;
            else if (asceticism && !tuner && !Bot.HasInHand(Elder) && !starter && Enemy.GetMonsterCount() > 0 && Bot.HasInDeck(Kagemusha))
                AI.SelectCard(Elder, Kagemusha);
            else if (!tuner && (starter || asceticism || Bot.HasInHand(Elder) && Enemy.GetMonsterCount() > 0))
                AI.SelectCard(Kagemusha, Kageki, Elder);
            else if (tuner && asceticism && !starter && Card.IsCode(Signal) && Bot.HasInDeck(Elder))
                return false;
            else if (tuner || Bot.HasInHand(Signal) && Card.IsCode(Reinforcement))
                AI.SelectCard(Kageki, Elder, Yaichi);
            else if (Card.IsCode(Reinforcement) && Bot.HasInHand(Kizan) && !asceticism)
                AI.SelectCard(Enishi, Zanji, Kageki);
            else if (Card.IsCode(Reinforcement))
                AI.SelectCard(Kizan, Zanji, Enishi);
            else if (Bot.HasInHand(Yaichi) || Bot.Hand.Count(c => c.IsCode(Signal)) > 1 || Bot.HasInHand(Reinforcement))
                AI.SelectCard(Kageki, Kagemusha);
            else if (Bot.HasInHand(new[] { Kizan, Grandmaster }) && Enemy.GetSpells().Any(c => c.IsFacedown()))
                AI.SelectCard(Yaichi, Kageki);
            else
                return false;
            return true;
        }

        private bool GatewayEffect()
        {
            if (ActivateDescription == Util.GetStringId(Gateway, 0))
            {
                ClientCard attacker = Bot.GetFaceupMonsters().Where(c => c.HasSetcode(0x103d) && c.IsAttack()).OrderByDescending(c => c.Attack).FirstOrDefault();
                int power = Util.GetBestPower(Enemy);
                if (attacker == null || Util.IsTurn1OrMain2() || power < attacker.Attack || power > attacker.Attack + 500)
                    return false;
                AI.SelectCard(attacker);
                return true;
            }
            if (ActivateDescription != Util.GetStringId(Gateway, 2))
                return false;
            AI.SelectCard(ShiEn);
            return true;
        }

        private bool KagekiEffect()
        {
            AI.SelectCard(Kagemusha, Yaichi, Enishi, Zanji, Elder, Kizan, Kageki);
            return true;
        }

        private bool AsceticismEffect()
        {
            if (CurrentTiming != -1 || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 && Duel.Phase != DuelPhase.Main2)
                return false;
            // 荒行按场上当前攻击力匹配。机山有两名同伴时从斩次线变为师范线。
            foreach (ClientCard target in Bot.GetFaceupMonsters().Where(c => c.HasSetcode(0x103d)).OrderBy(c => c.Level))
            {
                int partner;
                if (target.Attack == 400 && target.IsCode(Elder, Kagemusha))
                    partner = target.IsCode(Elder) ? Kagemusha : Elder;
                else if (target.Attack == 1800 && target.IsCode(Zanji, Kizan))
                    partner = target.IsCode(Zanji) ? Kizan : Zanji;
                else if (target.Attack == 2100 && target.IsCode(Kizan) && !Util.IsTurn1OrMain2())
                    partner = Grandmaster;
                else if (target.Attack == 1700 && target.IsCode(Kageki) && Bot.GetGraveyardMonsters().Count(c => c.HasSetcode(0x103d)) >= 2)
                    partner = Enishi;
                else
                    continue;
                if (!Bot.HasInDeck(partner) || temporary.Contains(target))
                    continue;
                AI.SelectCard(target);
                AI.SelectNextCard(partner);
                temporary.Add(target);
                return true;
            }
            return false;
        }

        private bool DoubleEdgedEffect()
        {
            if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 || CurrentTiming != -1)
                return false;
            List<ClientCard> grave = Bot.GetGraveyardMonsters().Where(c => c.HasSetcode(0x103d) && c.IsCanRevive()).ToList();
            ClientCard tuner = grave.FirstOrDefault(c => c.IsCode(Kagemusha));
            ClientCard three = grave.FirstOrDefault(c => c.IsCode(Kageki, Elder, Yaichi));
            List<ClientCard> four = grave.Where(c => c.Level == 4).OrderByDescending(c => c.IsCode(Enishi)).Take(2).ToList();
            if (tuner != null && three != null && (Bot.HasInExtra(ShiEn) || Bot.HasInExtra(Trishula) && Bot.GetFaceupMonsters().Any(c => c.Level == 4)))
                AI.SelectCard(new[] { tuner, three });
            else if (tuner != null && four.Count > 0 && (Bot.HasInExtra(Barkion) && four[0].IsCode(Kizan) || Bot.HasInExtra(Brionac) && Bot.Hand.Count > 0 && Util.GetBestPower(Enemy) >= 2500))
                AI.SelectCard(new[] { tuner, four[0] });
            else if (four.Count == 2 && (Bot.HasInExtra(Pearl) || Bot.HasInExtra(_CardId.Number39Utopia)))
                AI.SelectCard(four);
            else
                return false;
            return true;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // 斩次即使战破也能换掉大怪，伤害步骤结束时需要另一只不同名的六武众。
            if (attacker.IsCode(Zanji) && !attacker.IsDisabled() && !defender.IsMonsterHasPreventActivationEffectInBattle() &&
                defender.RealPower - attacker.Attack < Bot.LifePoints && (defender.IsDefense() || defender.Attack > Util.GetBestPower(Bot)) &&
                Bot.GetFaceupMonsters().Any(c => c.HasSetcode(0x103d) && c.CurrentCode != Zanji))
                defender.RealPower = 0;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(Trishula) && hint == HintMsg.Remove && min == 1)
            {
                ClientCard target = Util.GetBestEnemyCard();
                return new[] { cards.Contains(target) ? target : cards.OrderByDescending(c => c.Attack).First() };
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
