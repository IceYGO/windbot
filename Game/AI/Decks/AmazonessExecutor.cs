using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper;
using YGOSharp.OCGWrapper.Enums;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI.Decks
{
    [Deck("Amazoness", "AI_Amazoness")]
    class AmazonessExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int NibiruThePrimalBeing = 27204311;
            public const int PrimalBeingToken = 27204312;
            public const int AmazonessWarChief = 50486289;
            public const int AmazonessFighterInstantKillDance = 44618916;
            public const int HarpieLadyAlluringDance = 17101624;
            public const int DominusteerRosepamela = 65302903;
            public const int AmazonessPrincess = 84539520;
            public const int AmazonessSpellcasterForbiddenSpellDance = 70612015;
            public const int AshBlossomJoyousSpring = 14558127;
            public const int GhostOgreSnowRabbit = 59438930;
            public const int GhostBelleHauntedMansion = 73642296;
            public const int MaxxC = 23434538;
            public const int DrollLockBird = 94145021;
            public const int EffectVeiler = 97268402;
            public const int ElegantTriMirror = 21899906;
            public const int ReinforcementOfTheArmy = 32807846;
            public const int HarpieAmazonessRakshasaFormation = 57283005;
            public const int AmazonessCall = 57312333;
            public const int MulcharmyFuwalos = 42141493;
            public const int AmazonessDramaticRescue = 5059914;
            public const int InfiniteImpermanence = 10045474;
            public const int DominusPurge = 97045737;
            public const int AmazonessAugusta = 23965033;
            public const int AmazonessSwordmaster = 90139089;
            public const int BaronneDeFleur = 84815190;
            public const int DragunityKnightLuin = 12496261;
            public const int ZapperShrimp = 92744676;
            public const int TornadoDragon = 6983839;
            public const int Number60DugaresTheTimeless = 66011101;
            public const int PerfectronHydradriveDragon = 13203964;
            public const int UnderworldGoddessOfTheClosedWorld = 98127546;
            public const int DragunityLordGeorgius = 70522875;
            public const int CrystronHalqifibraxPrism = 65400671;
            public const int PrismToken = 65400672;
            public const int SPLittleKnight = 29301450;
            public const int CrossSheep = 50277355;
            public const int CherubiniEbonAngelOfTheBurningAbyss = 58699500;
        }

        private const int Caster = CardId.AmazonessSpellcasterForbiddenSpellDance;
        private const int Chief = CardId.AmazonessWarChief;
        private const int Fighter = CardId.AmazonessFighterInstantKillDance;
        private const int Harpie = CardId.HarpieLadyAlluringDance;
        private const int Princess = CardId.AmazonessPrincess;
        private const int Sword = CardId.AmazonessSwordmaster;
        private const int Augusta = CardId.AmazonessAugusta;
        private const int Rescue = CardId.AmazonessDramaticRescue;
        private const int Mirror = CardId.ElegantTriMirror;
        private const int Formation = CardId.HarpieAmazonessRakshasaFormation;
        private const int Call = CardId.AmazonessCall;

        private readonly HashSet<int> _usedSearch = new HashSet<int>();
        private bool _normalUsed;
        private bool _chiefUsed;
        private bool _fighterUsed;
        private bool _harpieUsed;
        private bool _casterFusion;
        private bool _openingInterrupted;
        private bool _mirrorFusion;
        private bool _swordNegate;
        private bool _baronneNegateUsed;
        private bool _prismUsed;
        private bool _prismTokenUsed;
        private bool _fighterBattleUsed;
        private bool _luinReequipUsed;
        private bool _sheepUsed;
        private bool _casterSwap;
        private bool _amazonessAttackOnly;
        private bool _noDirectAttack;
        private bool _ownMaxxC;
        private bool _ownFuwalos;
        private bool _purgeHandLock;
        private bool _pendingHandPurge;
        private int _summonsIntoMaxxC;
        private int _summonsIntoFuwalos;
        private int _summonsIntoPurulia;
        private int _summonsIntoNyalus;
        private ClientCard _pendingPuruliaNormal;
        private ClientCard _callSweeper;
        private ClientCard _pendingCallSweeper;
        private bool _callAttackRestriction;
        private ClientCard _dugaresBoostTarget;
        private int _dugaresOption;
        private bool _callDump;
        private bool _openingDugares;
        private bool _cherubiniUsed;
        private int _currentFusionTarget;
        private int _currentFusionLink;
        private int _plannedExtraSummon;
        private IList<ClientCard> _plannedExtraMaterials;
        private IList<ClientCard> _shrimpMaterials;
        private ClientCard _rescueTarget;
        private ClientCard _swordNegateTarget;
        private ClientCard _tornadoTarget;
        private MainPhase _lastNonIdleMainPhase;
        private readonly HashSet<int> _coveredLinks = new HashSet<int>();
        private readonly HashSet<int> _handPurgeLinks = new HashSet<int>();

        public AmazonessExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // Prefer narrow negates to spending the once-per-face-up Baronne negate.
            AddExecutor(ExecutorType.Activate, CardId.DragunityLordGeorgius, GeorgiusEffect);
            AddExecutor(ExecutorType.Activate, CardId.UnderworldGoddessOfTheClosedWorld, GoddessEffect);
            AddExecutor(ExecutorType.Activate, CardId.DominusPurge, () => Card.Location != CardLocation.Hand && PurgeEffect());
            AddExecutor(ExecutorType.Activate, Sword, SwordEffect);
            AddExecutor(ExecutorType.Activate, CardId.AshBlossomJoyousSpring, () => FreshResponse() &&
                DefaultAshBlossomAndJoyousSpring() && CoverResponse());
            AddExecutor(ExecutorType.Activate, CardId.GhostBelleHauntedMansion, () => FreshResponse() &&
                DefaultGhostBelleAndHauntedMansion() && CoverResponse());
            // Search Purge before the opponent starts their plays. Other urgent
            // responses keep priority, and the normal Rosepamela handler remains below.
            AddExecutor(ExecutorType.Activate, CardId.DominusteerRosepamela, () => Card.Location == CardLocation.Hand &&
                Duel.CurrentChain.Count == 0 && (Duel.Phase == DuelPhase.Draw || Duel.Phase == DuelPhase.Standby) &&
                RosepamelaEffect());
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, () => !_ownFuwalos && DefaultMaxxC());
            AddExecutor(ExecutorType.Activate, CardId.MulcharmyFuwalos, FuwalosEffect);
            AddExecutor(ExecutorType.Activate, CardId.DrollLockBird, DrollEffect);
            AddExecutor(ExecutorType.Activate, CardId.InfiniteImpermanence, TargetedNegate);
            AddExecutor(ExecutorType.Activate, CardId.EffectVeiler, TargetedNegate);
            AddExecutor(ExecutorType.Activate, CardId.BaronneDeFleur, BaronneEffect);
            AddExecutor(ExecutorType.Activate, CardId.DominusPurge, () => Card.Location == CardLocation.Hand && PurgeEffect());
            AddExecutor(ExecutorType.Activate, CardId.SPLittleKnight, LittleKnightEffect);
            AddExecutor(ExecutorType.Activate, CardId.GhostOgreSnowRabbit, OgreEffect);
            AddExecutor(ExecutorType.Activate, CardId.NibiruThePrimalBeing, NibiruEffect);
            AddExecutor(ExecutorType.Activate, CardId.DominusteerRosepamela, RosepamelaEffect);

            // Summon triggers must never wait for an idle action.
            AddExecutor(ExecutorType.Activate, Augusta, () => !Card.IsDisabled() &&
                (!StopFeedingDraws() || Bot.GetMonsterCount() <= 1));
            AddExecutor(ExecutorType.Activate, CardId.DragunityKnightLuin, LuinEffect);
            AddExecutor(ExecutorType.Activate, CardId.CrystronHalqifibraxPrism, PrismEffect);
            AddExecutor(ExecutorType.Activate, CardId.CrossSheep, CrossSheepEffect);
            AddExecutor(ExecutorType.Activate, CardId.TornadoDragon, TornadoEffect);
            // Recheck removal after a response to Call, before any new material plays.
            AddExecutor(ExecutorType.Activate, Rescue, () => Card.Location == CardLocation.SpellZone &&
                CallNeedsRemoval() && RescueEnemyTarget(Enemy.GetMonsters()) != null && RescueEffect());
            AddExecutor(ExecutorType.Activate, Formation, () => CallNeedsRemoval() &&
                Bot.GetMonsters().Any(IsRescueEnabler) && FormationEffect());
            AddExecutor(ExecutorType.GoToBattlePhase, () => _callAttackRestriction &&
                _callSweeper != null && CanPlanBattle() && CanPlanAttack(_callSweeper));
            AddExecutor(ExecutorType.Activate, CardId.ZapperShrimp, ShrimpEffect);
            AddExecutor(ExecutorType.Activate, Fighter, FighterEffect);
            AddExecutor(ExecutorType.Activate, Princess, PrincessEffect);
            AddExecutor(ExecutorType.Activate, CardId.PerfectronHydradriveDragon,
                () => !Card.IsDisabled() && (ActivateDescription != 96 || Card.Attack >= 2000 || Bot.GetMonsterCount() == 1));
            AddExecutor(ExecutorType.Activate, Harpie,
                () => Card.Location == CardLocation.MonsterZone && !Card.IsDisabled() && !SearchLocked());
            AddExecutor(ExecutorType.Activate, Chief, () => Card.Location == CardLocation.MonsterZone && !Card.IsDisabled());
            AddExecutor(ExecutorType.SpellSet, Rescue, () => Enemy.GetMonsterCount() > 0 &&
                !Bot.HasInSpellZone(Rescue) && Bot.GetSpellCountWithoutField() < 5);
            AddExecutor(ExecutorType.Activate, Rescue, () => Card.Location == CardLocation.SpellZone &&
                OwnMain() && Enemy.GetMonsterCount() > 0 && RescueEffect());
            AddExecutor(ExecutorType.SpSummon, CardId.TornadoDragon, TornadoPrioritySummon);
            AddExecutor(ExecutorType.SpSummon, CardId.CrossSheep, CrossSheepSummon);
            AddExecutor(ExecutorType.Activate, Caster, CasterEffect);

            // Re-evaluate the available starters after each chain, including negated searches.
            AddExecutor(ExecutorType.Summon, Caster, () => (!_usedSearch.Contains(Caster) || !_casterFusion) &&
                !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.Activate, Chief, () => Card.Location == CardLocation.Hand && !_chiefUsed && !StopFeedingDraws(CardLocation.Hand));
            AddExecutor(ExecutorType.Activate, CardId.ReinforcementOfTheArmy, ReinforcementEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.Number60DugaresTheTimeless, OpeningDugaresSummon);
            AddExecutor(ExecutorType.Activate, CardId.Number60DugaresTheTimeless, DugaresEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.CherubiniEbonAngelOfTheBurningAbyss, OpeningCherubiniSummon);
            AddExecutor(ExecutorType.Activate, CardId.CherubiniEbonAngelOfTheBurningAbyss, CherubiniEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.DragunityLordGeorgius, PrismGeorgiusSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.CrystronHalqifibraxPrism, OpeningPrismSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BaronneDeFleur, OpeningBaronneSummon);
            AddExecutor(ExecutorType.Activate, Call, CallSearchEffect);
            AddExecutor(ExecutorType.Activate, Mirror, () => Card.Location != CardLocation.Grave && !SearchLocked());
            AddExecutor(ExecutorType.SpellSet, Rescue, () => !Bot.HasInSpellZone(Rescue) &&
                Bot.GetSpellCountWithoutField() < 5);
            AddExecutor(ExecutorType.Activate, Rescue, RescueEffect);
            AddExecutor(ExecutorType.Activate, Harpie, HarpieFromHand);
            // Keep Harpie in hand to dodge targeting or return Fighter after a failed Mirror.
            AddExecutor(ExecutorType.Summon, Fighter, () => OpeningLine() && Bot.HasInHand(Harpie) &&
                !_harpieUsed && !_usedSearch.Contains(Fighter) && !_usedSearch.Contains(Harpie) &&
                !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.Summon, Harpie, () => !_usedSearch.Contains(Harpie) && !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.Summon, Fighter, () => !_usedSearch.Contains(Fighter) && !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.Summon, Princess, () => !_usedSearch.Contains(Princess) && !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.Activate, Mirror, () => Card.Location == CardLocation.Grave && CanFuse() && !StopFeedingDraws());
            AddExecutor(ExecutorType.Activate, Formation, FormationEffect);
            AddExecutor(ExecutorType.Summon, CardId.DominusteerRosepamela,
                () => (Bot.HasInDeck(CardId.DominusPurge) || Bot.HasInGraveyard(CardId.DominusPurge)) &&
                    !StopFeedingDraws(CardLocation.Hand, true));
            AddExecutor(ExecutorType.SpSummon, CardId.UnderworldGoddessOfTheClosedWorld, GoddessSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.PerfectronHydradriveDragon, PerfectronSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BaronneDeFleur, BaronneSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.DragunityLordGeorgius, GeorgiusSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.CrystronHalqifibraxPrism, PrismSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.SPLittleKnight, LittleKnightSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.TornadoDragon, TornadoSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.ZapperShrimp, ShrimpSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Number60DugaresTheTimeless, DugaresSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.CherubiniEbonAngelOfTheBurningAbyss, CherubiniSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.SPLittleKnight, InterruptedOpeningLink);
            foreach (int id in new[] { CardId.DominusPurge, CardId.InfiniteImpermanence, Rescue, Formation,
                Call })
                AddExecutor(ExecutorType.SpellSet, id, DefensiveSet);
            AddExecutor(ExecutorType.SpSummon, CardId.TornadoDragon, TornadoFallbackSummon);
            AddExecutor(ExecutorType.MonsterSet, DefensiveMonsterSet);
            AddExecutor(ExecutorType.Repos, AmazonessRepos);
            // Evaluate the final board only after all summons, fusion effects and position changes.
            AddExecutor(ExecutorType.Activate, Call, CallMultiAttackEffect);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _usedSearch.Clear();
            _normalUsed = _chiefUsed = _fighterUsed = _harpieUsed = false;
            _openingInterrupted = false;
            _casterFusion = _mirrorFusion = _swordNegate = false;
            _prismUsed = _prismTokenUsed = _fighterBattleUsed = _sheepUsed = _luinReequipUsed = false;
            _openingDugares = _cherubiniUsed = false;
            _currentFusionTarget = _currentFusionLink = _plannedExtraSummon = 0;
            _plannedExtraMaterials = _shrimpMaterials = null;
            _rescueTarget = _swordNegateTarget = _tornadoTarget = null;
            _lastNonIdleMainPhase = Duel.MainPhase;
            _casterSwap = _amazonessAttackOnly = _noDirectAttack = _ownMaxxC = false;
            _ownFuwalos = false;
            _summonsIntoMaxxC = 0;
            _summonsIntoFuwalos = 0;
            _summonsIntoPurulia = _summonsIntoNyalus = 0;
            _pendingPuruliaNormal = _callSweeper = _pendingCallSweeper = _dugaresBoostTarget = null;
            _callAttackRestriction = false;
            _pendingHandPurge = false;
            _handPurgeLinks.Clear();
            if (Duel.Turn <= 1)
                _purgeHandLock = false;
        }

        public override void OnSummoning()
        {
            _lastNonIdleMainPhase = Duel.MainPhase;
            base.OnSummoning();
            if (Duel.LastSummonPlayer == 0)
            {
                _normalUsed = true;
                if (enemyResolvedEffectIdList.Contains(_CardId.MulcharmyPurulia))
                    _pendingPuruliaNormal = Duel.SummoningCards.FirstOrDefault(c => c != null && c.Controller == 0 &&
                        c.LastLocation == CardLocation.Hand);
            }
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation,
            int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (card == _callSweeper && (currentControler != 0 || currentLocation != (int)CardLocation.MonsterZone))
                _callSweeper = null;
            if (card == _pendingCallSweeper && (currentControler != 0 || currentLocation != (int)CardLocation.MonsterZone))
                _pendingCallSweeper = null;
        }

        // The core records a successful Normal Summon in LastSummonedCards but
        // has no separate Executor.OnSummoned callback. Count only an observed
        // success, not the summon attempt (which can still be negated).
        private void ConfirmPuruliaNormalSummon()
        {
            if (_pendingPuruliaNormal != null && Duel.LastSummonedCards.Contains(_pendingPuruliaNormal))
            {
                _summonsIntoPurulia++;
                _pendingPuruliaNormal = null;
            }
        }

        public override void OnChaining(int player, ClientCard card)
        {
            ConfirmPuruliaNormalSummon();
            _lastNonIdleMainPhase = Duel.MainPhase;
            base.OnChaining(player, card);
            if (player != 0 || card == null)
                return;

            if (card.IsCode(CardId.DominusPurge) && _pendingHandPurge)
            {
                _handPurgeLinks.Add(Duel.CurrentChain.Count + 1);
                _pendingHandPurge = false;
            }

            if (Duel.LastChainLocation == CardLocation.Hand)
            {
                _chiefUsed |= card.IsCode(Chief);
                _fighterUsed |= card.IsCode(Fighter);
                _harpieUsed |= card.IsCode(Harpie);
            }
            if (Duel.LastChainLocation == CardLocation.SpellZone)
                _usedSearch.Add(card.GetNonAltartCode());
            if (Duel.LastChainLocation == CardLocation.MonsterZone && card.IsCode(Chief, Harpie))
                _usedSearch.Add(card.GetNonAltartCode());
            if (Duel.LastChainLocation == CardLocation.MonsterZone && card.IsCode(CardId.DominusteerRosepamela))
                _usedSearch.Add(CardId.DominusteerRosepamela);
            if (Duel.LastChainLocation == CardLocation.Grave && card.IsCode(Mirror))
                _mirrorFusion = true;
            if (Duel.LastChainLocation == CardLocation.Grave && card.IsCode(CardId.DragunityKnightLuin))
                _luinReequipUsed = true;
            if (Duel.LastChainLocation == CardLocation.MonsterZone && card.IsCode(CardId.CrossSheep))
                _sheepUsed = true;
            if (Duel.LastChainLocation == CardLocation.MonsterZone && card.IsCode(CardId.CherubiniEbonAngelOfTheBurningAbyss))
                _cherubiniUsed = true;
        }

        public override void OnSpSummoned()
        {
            base.OnSpSummoned();
            if (Duel.LastSummonedCards.Any(c => c != null && c.Controller == 0 && c.IsCode(CardId.BaronneDeFleur)))
                _baronneNegateUsed = false;
            if (enemyResolvedEffectIdList.Contains(_CardId.MaxxC) && Duel.LastSummonedCards.Any(c => c != null && c.Controller == 0))
                _summonsIntoMaxxC++;
            if (enemyResolvedEffectIdList.Contains(_CardId.MulcharmyFuwalos) &&
                Duel.LastSummonedCards.Any(c => c != null && c.Controller == 0 &&
                    (c.LastLocation == CardLocation.Deck || c.LastLocation == CardLocation.Extra)))
                _summonsIntoFuwalos++;
            if (enemyResolvedEffectIdList.Contains(_CardId.MulcharmyPurulia) &&
                Duel.LastSummonedCards.Any(c => c != null && c.Controller == 0 && c.LastLocation == CardLocation.Hand))
                _summonsIntoPurulia++;
            if (enemyResolvedEffectIdList.Contains(_CardId.MulcharmyNyalus) &&
                Duel.LastSummonedCards.Any(c => c != null && c.Controller == 0 &&
                    (c.LastLocation == CardLocation.Grave || c.LastLocation == CardLocation.Removed)))
                _summonsIntoNyalus++;
        }

        public override void OnSpSummoning()
        {
            _lastNonIdleMainPhase = Duel.MainPhase;
            _pendingPuruliaNormal = null;
            _plannedExtraSummon = 0;
            _plannedExtraMaterials = null;
            base.OnSpSummoning();
        }

        public override void OnSelectChain(IList<ClientCard> cards)
        {
            ConfirmPuruliaNormalSummon();
            // MainPhase is replaced by the server's next idle prompt. It is stale
            // during free-chain windows, even when CurrentChain.Count is zero.
            _lastNonIdleMainPhase = Duel.MainPhase;
            base.OnSelectChain(cards);
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && !Duel.IsCurrentSolvingChainNegated())
            {
                _amazonessAttackOnly |= info.IsActivateCode(Chief) && info.ActivateLocation == CardLocation.MonsterZone;
                _ownMaxxC |= info.IsActivateCode(_CardId.MaxxC);
                _ownFuwalos |= info.IsActivateCode(CardId.MulcharmyFuwalos);
                if (info.IsActivateCode(CardId.DominusPurge) && _handPurgeLinks.Contains(chainIndex))
                    _purgeHandLock = true;
                if (info.IsActivateCode(Call) && info.ActivateLocation == CardLocation.Grave)
                {
                    _callAttackRestriction = true;
                    _callSweeper = _pendingCallSweeper != null && _pendingCallSweeper.Controller == 0 &&
                        _pendingCallSweeper.Location == CardLocation.MonsterZone ? _pendingCallSweeper : null;
                }
                // S:P's summon trigger targets one card. Its quick effect targets two.
                _noDirectAttack |= info.IsActivateCode(CardId.SPLittleKnight) &&
                    (info.ActivateDescription == Util.GetStringId(CardId.SPLittleKnight, 0) ||
                     info.ActivateDescription != Util.GetStringId(CardId.SPLittleKnight, 1) &&
                     info.Targets.Count == 1);
            }
        }

        public override void OnChainEnd()
        {
            // The client clears the chain immediately after this callback. A negated
            // search does not necessarily disable its monster or refund its use.
            if (Duel.Turn == 1 && Duel.Player == 0)
            {
                foreach (int link in Duel.NegatedChainIndexList)
                {
                    if (link < 1 || link > Duel.CurrentChainInfo.Count)
                        continue;
                    ChainInfo info = Duel.CurrentChainInfo[link - 1];
                    if (info.ActivatePlayer == 0 && info.IsActivateCode(Caster, Chief, Fighter, Princess,
                        Harpie, Mirror, Rescue, Call, Formation, CardId.ReinforcementOfTheArmy,
                        CardId.CrossSheep, CardId.CherubiniEbonAngelOfTheBurningAbyss))
                        _openingInterrupted = true;
                }
            }
            _coveredLinks.Clear();
            _handPurgeLinks.Clear();
            _pendingHandPurge = false;
            _currentFusionTarget = _currentFusionLink = _plannedExtraSummon = 0;
            _plannedExtraMaterials = _shrimpMaterials = null;
            _rescueTarget = _swordNegateTarget = _tornadoTarget = null;
            _pendingCallSweeper = _dugaresBoostTarget = null;
            base.OnChainEnd();
        }

        // The recorded first-turn routes share the same link engine. These predicates
        // describe available resources, not a fixed replay index or an expected draw.
        private bool OpeningLine()
        {
            return Duel.Turn == 1 && Duel.Player == 0 && Enemy.GetFieldCount() == 0 && !StopFeedingDraws();
        }

        private bool OpeningLinkEngine()
        {
            return OpeningLine() && !_purgeHandLock && Bot.HasInExtra(CardId.BaronneDeFleur) &&
                !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.MonsterZone) &&
                Bot.HasInExtra(CardId.DragunityLordGeorgius) &&
                Bot.HasInExtra(CardId.DragunityKnightLuin) &&
                Bot.HasInExtra(CardId.ZapperShrimp) &&
                Bot.HasInExtra(CardId.CrystronHalqifibraxPrism) &&
                (Bot.HasInExtra(CardId.CrossSheep) || Bot.HasInMonstersZone(CardId.CrossSheep));
        }

        private bool UnusedSpell(int id)
        {
            return !_usedSearch.Contains(id) && Bot.HasInHandOrInSpellZone(id);
        }

        private bool FreshIdleDecision()
        {
            return OwnMain() && Duel.MainPhase != null && Duel.MainPhase != _lastNonIdleMainPhase;
        }

        // Only use MainPhase candidates from a current idle decision.
        private bool IdleCanActivate(int id, CardLocation location)
        {
            return FreshIdleDecision() &&
                Duel.MainPhase.ActivableCards.Any(c => c.IsCode(id) && c.Location == location);
        }

        private bool IdleCanSummonExtra(int id)
        {
            return FreshIdleDecision() &&
                Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(id));
        }

        private static readonly int[] CherubiniTuners =
        {
            CardId.GhostOgreSnowRabbit, CardId.AshBlossomJoyousSpring, CardId.GhostBelleHauntedMansion
        };

        private bool IsRevivalTuner(ClientCard card)
        {
            // A hand trap sent directly from hand may not have received a field query.
            // Use its original data outside the field; Sheep only revives Level 4 or lower.
            int level = card.Data != null ? card.Data.Level : card.Level;
            return level >= 1 && level <= 4 && card.IsCanRevive() &&
                (card.HasType(CardType.Tuner) || card.Data != null && card.Data.HasType(CardType.Tuner));
        }

        private int TunerPriority(ClientCard card)
        {
            int level = card.Data != null ? card.Data.Level : card.Level;
            if (level < 2)
                return 10; // Need an additional level-bearing material to summon Shrimp through Prism.
            if (card.IsCode(CardId.GhostOgreSnowRabbit)) return 0;
            if (card.IsCode(CardId.AshBlossomJoyousSpring)) return 1;
            if (card.IsCode(CardId.GhostBelleHauntedMansion)) return 2;
            return 3;
        }

        private bool HasRevivalTuner()
        {
            return Bot.Graveyard.Any(IsRevivalTuner);
        }

        private bool CanPrepareTuner()
        {
            return HasRevivalTuner() || !_cherubiniUsed && Bot.HasInDeck(CherubiniTuners);
        }

        private bool CanRecoverFighter()
        {
            return !_fighterUsed && Bot.HasInGraveyard(Rescue) && Bot.HasInGraveyard(Fighter);
        }

        private bool CanAccessFormation()
        {
            return Bot.HasInHand(Formation) && !_usedSearch.Contains(Formation) ||
                UnusedSpell(Formation) && IdleCanActivate(Formation, CardLocation.SpellZone);
        }

        private bool CanSearchFighterForSheep()
        {
            return !_fighterUsed && !SearchLocked() && Bot.HasInDeck(Fighter) &&
                !_usedSearch.Contains(Call) && (Bot.HasInHand(Call) || IdleCanActivate(Call, CardLocation.SpellZone));
        }

        private bool CanTriggerSheep()
        {
            return CanAccessFormation() || CanRecoverFighter() || CanSearchFighterForSheep();
        }

        private bool CanLoadMirrorWithDugares()
        {
            return !_mirrorFusion && Bot.HasInHand(Mirror) && !Bot.HasInDeck(Harpie);
        }

        private bool OpeningAugustaAvailable()
        {
            return OpeningLinkEngine() && !_mirrorFusion && Bot.HasInGraveyard(Mirror) && Bot.HasInExtra(Augusta) &&
                CanPrepareTuner() &&
                CanBuildThreeStarPair() &&
                Bot.HasInMonstersZone(Sword) && CanTriggerSheep() &&
                Bot.Hand.Concat(Bot.GetMonsters()).Any(c => c.IsCode(Fighter, Chief));
        }

        private bool CanBuildThreeStarPair()
        {
            // On a multi-starter hand, Princess and Caster can already be present
            // before Augusta resolves. We do not need another same-name copy.
            return (Bot.HasInMonstersZone(Caster) || Bot.HasInDeck(Caster)) &&
                (Bot.HasInMonstersZone(Princess) || Bot.HasInDeck(Princess)) &&
                (Bot.HasInMonstersZone(Caster) || Bot.HasInMonstersZone(Princess));
        }

        private bool ShouldWaitToFuse()
        {
            if (!OpeningLine() || !OwnMain())
                return false;
            if (!_chiefUsed && Bot.HasInHand(Chief) && IdleCanActivate(Chief, CardLocation.Hand))
                return true;
            if (Bot.HasInMonstersZone(Chief) && !_usedSearch.Contains(Rescue) &&
                (IdleCanActivate(Rescue, CardLocation.SpellZone) ||
                 Bot.HasInHand(Rescue) && Duel.MainPhase != null && Duel.MainPhase.SpellSetableCards.Any(c => c.IsCode(Rescue))) &&
                Bot.GetMonstersInMainZone().Count < 5 &&
                (!Bot.HasInMonstersZone(Fighter) && Bot.HasInDeck(Fighter) ||
                 !Bot.HasInMonstersZone(Princess) && Bot.HasInDeck(Princess) ||
                 !Bot.HasInMonstersZone(Fighter) && Bot.HasInHand(Fighter)))
                return true;
            return !_harpieUsed && !SearchLocked() && Bot.HasInDeck(Harpie) &&
                !_usedSearch.Contains(Mirror) &&
                (IdleCanActivate(Mirror, CardLocation.SpellZone) || IdleCanActivate(Mirror, CardLocation.Hand));
        }

        private bool ShouldReserveFighter()
        {
            // An add-to-hand trigger cannot be deferred to the next idle command.
            if (_openingInterrupted && !Bot.HasInGraveyard(Rescue) &&
                !Bot.HasInHandOrInSpellZone(Rescue) && !Bot.GetMonsters().Any(c => c.IsCode(Sword, Augusta)))
                return false;
            if (!OpeningLine() || _casterFusion || _fighterUsed || Bot.HasInMonstersZone(Sword) ||
                !OpeningLinkEngine() || !CanPrepareTuner())
                return false;
            bool rescueWillRecover = Bot.HasInGraveyard(Rescue);
            // Fighter normal summon -> Mirror -> Harpie returns Fighter. Harpie's
            // search may be Chain 1 right now, before Rescue has reached our hand.
            // Save the returned Fighter as fusion material and recover it later.
            if (_harpieUsed && Bot.HasInMonstersZone(Harpie, true) && !_usedSearch.Contains(Rescue) &&
                (Bot.HasInGraveyard(Mirror) || Bot.HasInHandOrInSpellZone(Mirror)) &&
                (Bot.HasInMonstersZone(Caster, true) || Bot.HasInDeck(Caster)))
            {
                bool harpieSearchPending = Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    c.IsActivateCode(Harpie) && c.ActivateLocation == CardLocation.MonsterZone);
                if (Bot.HasInHandOrInSpellZone(Rescue) || Bot.HasInDeck(Rescue) &&
                    (!_usedSearch.Contains(Harpie) || harpieSearchPending))
                    return true;
            }
            if (!Bot.HasInMonstersZone(Caster, true))
                return false;
            if (_harpieUsed && Bot.HasInMonstersZone(Harpie, true) && rescueWillRecover &&
                Bot.HasInGraveyard(Mirror) && !Bot.HasInMonstersZone(Fighter))
                return true;
            if (_harpieUsed || !Bot.HasInHand(Harpie))
                return false;
            bool chiefWillSetRescue = !_chiefUsed && Bot.HasInHand(Chief) &&
                Bot.GetMonsters().All(c => c.HasSetcode(0x4)) && !_usedSearch.Contains(Rescue) &&
                (Bot.HasInHandOrInSpellZone(Rescue) || Bot.HasInDeck(Rescue));
            // On the Harpie route, skipping this optional trigger keeps Fighter in hand
            // for the Caster fusion. The next trigger is a NEW addition from the GY,
            // not an attempt to reactivate this window. Extra starters must not spend it.
            if (rescueWillRecover && (_usedSearch.Contains(Harpie) ||
                Bot.HasInHandOrInSpellZone(Mirror) || Bot.HasInGraveyard(Mirror)))
                return true;
            // Chief can still fetch/set Rescue and summon Fighter by that effect without
            // consuming Fighter's own once-per-turn hand trigger.
            return chiefWillSetRescue;
        }

        private bool OwnMain()
        {
            return Duel.Player == 0 && Duel.CurrentChain.Count == 0 &&
                (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2);
        }

        private bool OpponentResponse()
        {
            return Duel.LastChainPlayer == 1 && Duel.GetCurrentChainCard() != null;
        }

        private bool FreshResponse()
        {
            return OpponentResponse() && !_coveredLinks.Contains(Duel.CurrentChain.Count);
        }

        private bool CoverResponse()
        {
            _coveredLinks.Add(Duel.CurrentChain.Count);
            return true;
        }

        private ClientCard ActivatingEnemyMonster()
        {
            if (!FreshResponse())
                return null;
            ChainInfo info = Duel.CurrentChainInfo.LastOrDefault();
            ClientCard source = Duel.GetCurrentChainCard();
            return info != null && info.ActivatePlayer == 1 && info.ActivateLocation == CardLocation.MonsterZone &&
                source.Controller == 1 && source.Location == CardLocation.MonsterZone &&
                source.IsFaceup() && !source.IsDisabled() ? source : null;
        }

        private bool SearchLocked()
        {
            return resolvedEffectIdList.Contains(_CardId.LockBird);
        }

        private bool StopFeedingDraws()
        {
            return StopFeedingDraws(true);
        }

        private bool StopFeedingDraws(bool countsForFuwalos)
        {
            return StopFeedingDraws(countsForFuwalos ? CardLocation.Deck | CardLocation.Extra :
                CardLocation.Hand | CardLocation.Grave | CardLocation.Removed);
        }

        private bool StopFeedingDraws(CardLocation sources, bool normalSummon = false)
        {
            if (Duel.Player != 0)
                return false;
            ConfirmPuruliaNormalSummon();
            bool liveSword = Bot.HasInMonstersZone(Sword, true) && !_swordNegate;
            bool liveTrap = Bot.HasInSpellZone(Rescue) && Bot.GetMonsters().Any(IsRescueEnabler) ||
                Bot.HasInSpellZone(CardId.InfiniteImpermanence) || Bot.HasInSpellZone(CardId.DominusPurge);
            bool established = liveSword || liveTrap || Bot.HasInMonstersZone(CardId.BaronneDeFleur, true) && !_baronneNegateUsed ||
                Bot.GetMonsters().Any(c => c.IsCode(CardId.DragunityLordGeorgius) && !c.IsDisabled() && c.EquipCards.Count > 0);
            bool notBehind = Bot.GetMonsterCount() >= Enemy.GetMonsterCount() &&
                Enemy.GetMonsters().Count(IsThreat) <= Bot.GetMonsters().Count(c => c.IsExtraCard() && !c.IsDisabled());
            if (!normalSummon && enemyResolvedEffectIdList.Contains(_CardId.MaxxC) && _summonsIntoMaxxC > 0 &&
                (established && notBehind || _summonsIntoMaxxC >= 2 && notBehind))
                return true;
            if (!notBehind)
                return false;
            // Count each actual summon event, not each summoned monster. Never
            // apply one Mulcharmy's budget to a different summon source.
            if ((sources & CardLocation.Hand) != 0 && enemyResolvedEffectIdList.Contains(_CardId.MulcharmyPurulia) &&
                (_summonsIntoPurulia >= 2 || _summonsIntoPurulia > 0 && established))
                return true;
            if (normalSummon)
                return false;
            if ((sources & (CardLocation.Deck | CardLocation.Extra)) != 0 && enemyResolvedEffectIdList.Contains(_CardId.MulcharmyFuwalos) &&
                (_summonsIntoFuwalos >= 2 || _summonsIntoFuwalos > 0 && established))
                return true;
            return (sources & (CardLocation.Grave | CardLocation.Removed)) != 0 &&
                enemyResolvedEffectIdList.Contains(_CardId.MulcharmyNyalus) &&
                (_summonsIntoNyalus >= 2 || _summonsIntoNyalus > 0 && established);
        }

        private bool IsRescueEnabler(ClientCard c)
        {
            return c.IsFaceup() && (c.HasSetcode(0x4) || c.IsCode(Harpie));
        }

        private bool IsThreat(ClientCard c)
        {
            return c.IsFaceup() && (c.IsFloodgate() || c.IsMonsterDangerous() ||
                c.IsExtraCard() && !c.IsDisabled() || c.Attack >= 2500);
        }

        private bool DrollEffect()
        {
            return Duel.Player == 1 && !SearchLocked() && !_ownMaxxC && !_ownFuwalos &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool FuwalosEffect()
        {
            // Use before the opponent commits their Deck/Extra Deck summons.
            // Do not stack a second resolved copy; a negated first copy can be replaced.
            return Duel.Player == 1 && Bot.GetFieldCount() == 0 && !_ownFuwalos &&
                !_ownMaxxC && !SearchLocked() &&
                (Duel.Phase == DuelPhase.Draw || Duel.Phase == DuelPhase.Standby || Duel.Phase == DuelPhase.Main1) &&
                !Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    (c.IsActivateCode(_CardId.MaxxC) || c.IsActivateCode(CardId.MulcharmyFuwalos))) &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool PurgeEffect()
        {
            if (!FreshResponse() || DefaultCheckWhetherCardIsNegated(Card))
                return false;
            // The server only offers Purge for a negatable draw/search effect.
            // Disrupt now even if the hand restriction costs the full link line.
            // Ash and other narrow responses have higher priority than hand Purge.
            if (Card.Location == CardLocation.Hand)
                _pendingHandPurge = true;
            return CoverResponse();
        }

        private bool TargetedNegate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            bool imperm = Card.IsCode(CardId.InfiniteImpermanence);
            ClientCard target = ActivatingEnemyMonster();
            if (target == null && (imperm && OwnMain() || Duel.CurrentChain.Count == 0 && Duel.Player == 1))
                target = EnemyTarget(!imperm, Enemy.GetMonsters().Where(c => c.IsFaceup() &&
                    !c.IsDisabled() && c.HasType(CardType.Effect) &&
                    (c.IsFloodgate() || c.IsMonsterShouldBeDisabledBeforeItUseEffect())));
            if (target == null || target.IsShouldNotBeTarget() ||
                (imperm ? target.IsShouldNotBeSpellTrapTarget() : target.IsShouldNotBeMonsterTarget()))
                return false;
            AI.SelectCard(target);
            return OpponentResponse() ? CoverResponse() : true;
        }

        private bool OgreEffect()
        {
            if (!FreshResponse() || !DefaultGhostOgreAndSnowRabbit())
                return false;
            ClientCard source = Duel.GetCurrentChainCard();
            return source != null && source.Controller == 1 && !Util.IsChainTarget(source) &&
                (source.Location == CardLocation.MonsterZone && IsThreat(source) ||
                 source.Location == CardLocation.SpellZone && IsUsefulBackrowTarget(source));
        }

        private bool NibiruEffect()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            var enemy = Enemy.GetMonsters().Where(c => c.IsFaceup()).ToList();
            var own = Bot.GetMonsters().Where(c => c.IsFaceup()).ToList();
            bool urgent = Duel.CurrentChainInfo.Any(info => info.ActivatePlayer == 1 &&
                info.Targets.Any(c => own.Contains(c) && c.IsCode(Sword, Augusta, CardId.BaronneDeFleur)));
            bool window = Duel.CurrentChain.Count == 0 || urgent || Duel.Phase == DuelPhase.Main2;
            int advantage = enemy.Count + enemy.Count(IsThreat) - own.Count -
                own.Count(c => !c.IsDisabled() && (c.IsCode(Augusta) ||
                    c.IsCode(Sword) && !_swordNegate || c.IsCode(CardId.BaronneDeFleur) && !_baronneNegateUsed ||
                    c.IsCode(CardId.DragunityLordGeorgius) && c.EquipCards.Count > 0));
            if (Duel.Player == 0)
                return window && enemy.Count >= 3 && enemy.Count(IsThreat) >= 2 && advantage >= 4;
            return window && enemy.Count >= 2 && (advantage >= 2 || urgent && advantage > 0);
        }

        private bool RosepamelaEffect()
        {
            if (Card.Location != CardLocation.Hand)
                return !Card.IsDisabled() && (Bot.HasInDeck(CardId.DominusPurge) ||
                    Bot.HasInGraveyard(CardId.DominusPurge));
            return Duel.Player == 1 && !SearchLocked() && !Bot.HasInHandOrInSpellZone(CardId.DominusPurge) &&
                Bot.HasInDeck(CardId.DominusPurge) && !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool IsUsefulBackrowTarget(ClientCard card)
        {
            return card.IsFacedown() || card.HasType(CardType.Continuous | CardType.Field |
                CardType.Equip | CardType.Pendulum) || card.IsFloodgate();
        }

        private ClientCard EnemyTarget(bool monsterEffect, IEnumerable<ClientCard> candidates)
        {
            return candidates.Where(c => c.Controller == 1 && !Util.IsChainTarget(c) &&
                    !c.IsShouldNotBeTarget() && !(monsterEffect && c.IsShouldNotBeMonsterTarget()) &&
                    !(!monsterEffect && c.IsShouldNotBeSpellTrapTarget()))
                .OrderByDescending(c => c.IsFaceup() && c.IsFloodgate() && !c.IsDisabled())
                .ThenByDescending(c => c == Duel.GetCurrentChainCard()).ThenByDescending(IsThreat)
                .ThenByDescending(c => c.IsFacedown()).ThenByDescending(c => c.GetDefensePower()).FirstOrDefault();
        }

        private bool BaronneEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(CardId.BaronneDeFleur, 1))
            {
                if (!FreshResponse())
                    return false;
                _baronneNegateUsed = true;
                return CoverResponse();
            }
            if (Duel.Phase == DuelPhase.Standby)
            {
                if (!_baronneNegateUsed || StopFeedingDraws(CardLocation.Grave))
                    return false;
                var candidates = Bot.Graveyard.Where(c => c.IsCanRevive() && !Bot.HasInMonstersZone(c.Id)).ToList();
                ClientCard revive = BaronneReviveTarget(candidates);
                if (revive == null)
                    return false;
                AI.SelectCard(revive);
                return true;
            }
            var worthwhile = Enemy.GetMonsters().Where(c => IsThreat(c) || c.IsFacedown())
                .Concat(Enemy.GetSpells().Where(IsUsefulBackrowTarget));
            ClientCard target = OwnMain() ? EnemyTarget(true, worthwhile) : null;
            // Do not waste the destruction on an ordinary Spell/Trap already activated
            // or a harmless monster when combat can remove it.
            if (target == null && OwnMain() && Enemy.GetMonsters().Count > 0 && !CanPlanBattle())
                target = EnemyTarget(true, Enemy.GetMonsters().Where(c => c.IsFaceup() && c.Attack >= 1500));
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private ClientCard BaronneReviveTarget(IList<ClientCard> legal)
        {
            if (legal.Count == 0)
                return null;
            // Sword has an immediate interruption if another body remains to pay it.
            // Caster restarts our next turn when there is no better deployed engine.
            bool spareBody = Bot.GetMonsters().Any(c => c.IsFaceup() && !c.IsCode(CardId.BaronneDeFleur, Augusta, Sword));
            if (spareBody && !_swordNegate)
            {
                ClientCard sword = Pick(legal, Sword);
                if (sword != null)
                    return sword;
            }
            int[] order = Duel.Player == 0
                ? new[] { Caster, Princess, Chief, Fighter, Harpie, Sword }
                : new[] { Princess, Caster, Chief, Fighter, Harpie, Sword };
            return Pick(legal.Where(c => !_usedSearch.Contains(c.Id)), order) ?? Pick(legal, order);
        }

        private bool GeorgiusEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription != Util.GetStringId(CardId.DragunityLordGeorgius, 1))
                return Bot.HasInExtra(CardId.DragunityKnightLuin) && !StopFeedingDraws(CardLocation.Extra) ||
                    Bot.Graveyard.Any(c => c.IsCode(CardId.DragunityKnightLuin) && c.IsCanRevive()) && !StopFeedingDraws(CardLocation.Grave);
            if (!FreshResponse())
                return false;
            // Luin can re-equip in a new chain after paying this cost. Reuse it
            // first while that independent once-per-turn effect remains available.
            var equips = Bot.GetSpells().Where(c => c.IsFaceup() && c.EquipTarget != null)
                .OrderBy(c => c.IsCode(CardId.DragunityKnightLuin) ? (_luinReequipUsed ? 2 : 0) : 1).ToList();
            if (equips.Count == 0)
                return false;
            AI.SelectCard(equips);
            return CoverResponse();
        }

        private bool TornadoEffect()
        {
            if (Card.IsDisabled())
                return false;
            var targets = TornadoTargets(Enemy.GetSpells()).ToList();
            ClientCard target = null;
            if (FreshResponse())
            {
                ClientCard source = Duel.GetCurrentChainCard();
                // Removing a persistent card can prevent its effect from applying;
                // destroying a normal Spell/Trap in its activation chain generally cannot.
                target = targets.FirstOrDefault(c => c == source && c.IsFaceup());
                if (target == null && DefaultOnBecomeTarget(Card))
                    target = targets.FirstOrDefault();
            }
            if (target == null && (OwnMain() || Duel.Player == 1 && Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0))
                target = targets.FirstOrDefault();
            if (target == null && (Duel.CurrentChain.Count == 0 || FreshResponse()))
                target = targets.FirstOrDefault(c => c.IsFaceup() && c.IsFloodgate() && !c.IsDisabled());
            if (target == null)
                return false;
            _tornadoTarget = target;
            return true;
        }

        private IEnumerable<ClientCard> TornadoTargets(IEnumerable<ClientCard> cards)
        {
            return cards.Where(c => c.Controller == 1 && !Util.IsChainTarget(c) &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget() &&
                (c.IsFacedown() || c.IsFaceup() && !c.IsDisabled() && IsUsefulBackrowTarget(c)))
                .OrderByDescending(c => c.IsFaceup() && c.IsFloodgate())
                .ThenByDescending(c => c.IsFacedown())
                .ThenByDescending(c => c.HasType(CardType.Field | CardType.Continuous));
        }

        private bool ShrimpEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(CardId.ZapperShrimp, 1))
            {
                if (Duel.Player != 1 || !Bot.HasInExtra(CardId.BaronneDeFleur))
                    return false;
                var materials = SynchroGroups(10, Card, 6).FirstOrDefault(g => CanSpendMaterialGroup(g) &&
                    (Duel.CurrentChain.Count == 0 || OpponentResponse() && g.Any(c => DefaultOnBecomeTarget(c))));
                if (materials == null)
                    return false;
                // Resolve-time selection must use the new legal list, not a queue
                // shared with effects that may be inserted before this Synchro.
                _shrimpMaterials = materials.ToList();
                return true;
            }
            ClientCard target = EnemyTarget(true, Enemy.GetSpells().Where(IsUsefulBackrowTarget));
            ClientCard cost = LowValueCost(Card);
            if (target == null || cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private ClientCard LowValueCost(ClientCard source)
        {
            bool needsMainZone = Bot.GetMonstersInMainZone().Count >= 5 && source.IsCode(Princess);
            var field = Bot.GetMonstersInMainZone().Where(c => c != source && c != _callSweeper && !c.IsCode(Sword, Augusta,
                CardId.BaronneDeFleur, CardId.DragunityLordGeorgius, CardId.SPLittleKnight));
            ClientCard expendable = field.Where(c => c.IsDisabled() || _usedSearch.Contains(c.Id) &&
                (!c.IsCode(Caster) || _casterFusion)).OrderBy(c => c.Attack).FirstOrDefault();
            if (needsMainZone)
                return expendable;
            return Bot.Hand.FirstOrDefault(c => c != source && Bot.Hand.Any(h => h != c && h.CurrentCode == c.CurrentCode))
                ?? Bot.Hand.FirstOrDefault(c => c != source &&
                    (c.IsCode(CardId.MulcharmyFuwalos) && Bot.GetFieldCount() > 0 ||
                     _purgeHandLock && c.IsCode(CardId.AshBlossomJoyousSpring)))
                ?? expendable ?? Bot.Hand.FirstOrDefault(c => c.IsCode(Mirror) && !_mirrorFusion &&
                    (SearchLocked() || !Bot.HasInDeck(Harpie)) && CanFuse() &&
                    Bot.Hand.Concat(Bot.GetMonsters()).Count(m => m.IsCode(Caster, Chief, Fighter, Princess)) >= 2);
        }

        private bool PrincessEffect()
        {
            if (Card.IsDisabled())
                return false;
            bool attacking = ActivateDescription == Util.GetStringId(Princess, 1) ||
                ActivateDescription == -1 && Bot.BattlingMonster == Card;
            if (!attacking)
            {
                if (SearchLocked())
                    return false;
                _usedSearch.Add(Princess);
                return true;
            }
            ClientCard cost = LowValueCost(Card);
            if (StopFeedingDraws(CardLocation.Deck) || cost == null || !(Bot.HasInDeck(Caster) && !_usedSearch.Contains(Caster) && !SearchLocked() ||
                Bot.HasInDeck(Fighter) && !_usedSearch.Contains(Fighter) ||
                Bot.HasInDeck(Chief) && !_usedSearch.Contains(Chief)))
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool LuinEffect()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (_luinReequipUsed)
                    return false;
                ClientCard georgius = Bot.GetMonsters().Where(c => c.IsFaceup() &&
                    c.IsCode(CardId.DragunityLordGeorgius)).OrderBy(c => c.IsDisabled()).FirstOrDefault();
                if (georgius == null)
                    return false;
                AI.SelectCard(georgius);
                return true;
            }
            if (Card.IsDisabled())
                return false;
            ClientCard target = Bot.Graveyard.FirstOrDefault(c => c.HasSetcode(0x29));
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool PrismEffect()
        {
            if (Card.IsDisabled())
                return false;
            bool tokenEffect = ActivateDescription == Util.GetStringId(CardId.CrystronHalqifibraxPrism, 1) ||
                ActivateDescription == -1 && Duel.Player == 1 &&
                (_prismUsed || Duel.LastSummonPlayer != 0 || !Duel.LastSummonedCards.Contains(Card));
            if (!tokenEffect)
            {
                if (_prismUsed || StopFeedingDraws(CardLocation.Extra))
                    return false;
                _prismUsed = true;
                return true;
            }
            // Cash out a threatened Prism, or leave blockers after the opponent has committed attackers.
            if (_prismTokenUsed || Duel.Player != 1 || !(OpponentResponse() && Util.IsChainTarget(Card) ||
                Duel.Phase == DuelPhase.BattleStart && Enemy.GetMonsters().Count(c => c.IsFaceup() && c.IsAttack()) >= 2))
                return false;
            _prismTokenUsed = true;
            return true;
        }

        private bool GoddessEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(CardId.UnderworldGoddessOfTheClosedWorld, 1))
                return FreshResponse() && CoverResponse();
            return Enemy.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Effect) && !c.IsDisabled());
        }

        private bool CherubiniEffect()
        {
            if (ActivateDescription == 96)
            {
                ClientCard cost = Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() && _usedSearch.Contains(c.Id) &&
                    c.IsCode(Formation, Call, Mirror)) ??
                    Bot.GetMonsters().FirstOrDefault(c => c != Card && c.IsDisabled() && !c.IsExtraCard());
                if (cost == null)
                    return false;
                AI.SelectCard(cost);
                return true;
            }
            if (Card.IsDisabled() || !OwnMain())
                return false;
            int send = 0;
            if (!HasRevivalTuner())
                send = Bot.HasInHand(CardId.DominusPurge) && Bot.HasInDeck(CardId.AshBlossomJoyousSpring)
                    ? CardId.AshBlossomJoyousSpring : CherubiniTuners.FirstOrDefault(id => Bot.HasInDeck(id));
            if (send == 0 && !OpeningLinkEngine())
                send = !Bot.HasInGraveyard(Caster) && Bot.HasInDeck(Caster) ? Caster :
                    !Bot.HasInGraveyard(Princess) && Bot.HasInDeck(Princess) ? Princess : 0;
            if (send == 0)
                return false;
            AI.SelectCard(send);
            AI.SelectNextCard(Card);
            return true;
        }

        private int DugaresMode(IList<ClientCard> materials = null)
        {
            var survivors = Bot.GetMonsters().Where(c => materials == null || !materials.Contains(c)).ToList();
            if (ChooseDugaresBoost(survivors) != null)
                return 2;
            if (!StopFeedingDraws(CardLocation.Grave) && survivors.Count < 5 && !survivors.Any(c => c.IsCode(Sword, CardId.BaronneDeFleur) && !c.IsDisabled()) &&
                Bot.Graveyard.Any(c => c.IsCode(Sword, CardId.BaronneDeFleur) && c.IsCanRevive()))
                return 1;
            // Only skip the next draw if we need new options now.
            return !SearchLocked() && Bot.Deck.Count >= 2 && Bot.Hand.Count <= 1 &&
                !Bot.Hand.Any(c => c.IsCode(Caster, Fighter, Chief, Harpie, Princess, Mirror, Call)) ? 0 : -1;
        }

        private bool DugaresEffect()
        {
            if (!OwnMain() || Card.IsDisabled())
                return false;
            int mode = _openingDugares && OpeningLine() && !SearchLocked() && Bot.Deck.Count >= 2 ? 0 : DugaresMode();
            if (mode < 0)
                return false;
            _dugaresOption = mode;
            _dugaresBoostTarget = mode == 2 ? ChooseDugaresBoost(Bot.GetMonsters()) : null;
            return true;
        }

        private ClientCard ChooseDugaresBoost(IEnumerable<ClientCard> monsters)
        {
            if (!CanPlanBattle())
                return null;
            var attackers = monsters.Where(CanPlanAttack).ToList();
            var defenders = Enemy.GetMonsters();
            // Do not claim a guaranteed kill through an unknown set monster.
            if (defenders.Any(c => c.IsFacedown()) || attackers.Count == 0)
                return null;
            BattleEstimate baseline = EstimateBattle(attackers, defenders, null, _callSweeper, true);
            if (baseline.Damage >= Enemy.LifePoints)
                return null;
            return attackers.OrderByDescending(c => c.Attack).FirstOrDefault(c =>
                EstimateBattle(attackers, defenders, c, _callSweeper, true).Damage >= Enemy.LifePoints);
        }

        private bool ShrimpSummon()
        {
            if (EnemyTarget(true, Enemy.GetSpells().Where(IsUsefulBackrowTarget)) == null ||
                LowValueCost(Card) == null)
                return false;
            return SynchroPair(2);
        }

        private bool DugaresSummon()
        {
            if (_purgeHandLock)
                return false;
            var materials = SpareMaterials().Where(c => c.Level == 4 && !c.HasType(CardType.Tuner)).Take(2).ToList();
            return materials.Count == 2 && DugaresMode(materials) >= 0 &&
                SelectExtraMaterials(materials, HintMsg.XyzMaterial);
        }

        private bool OpeningDugaresSummon()
        {
            if (!OpeningLinkEngine() || SearchLocked() || Bot.Deck.Count < 2 || !_casterFusion ||
                _mirrorFusion || !(Bot.HasInGraveyard(Mirror) || CanLoadMirrorWithDugares()) || !Bot.HasInGraveyard(Rescue) ||
                !Bot.HasInMonstersZone(Sword) || !Bot.HasInMonstersZone(Princess) ||
                !CanAccessFormation() || !Bot.HasInExtra(Augusta) ||
                !(CanPrepareTuner() || Bot.Hand.Any(IsRevivalTuner)))
                return false;
            ClientCard harpie = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(Harpie) && c.IsFaceup() && c.Level == 4);
            ClientCard fighter = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(Fighter) && c.IsFaceup() && c.Level == 4);
            if (harpie == null || fighter == null || !SelectExtraMaterials(new[] { harpie, fighter }, HintMsg.XyzMaterial))
                return false;
            _openingDugares = true;
            return true;
        }

        private bool OpeningCherubiniSummon()
        {
            if (!OpeningLinkEngine() || !Bot.HasInExtra(CardId.CherubiniEbonAngelOfTheBurningAbyss) ||
                HasRevivalTuner() || !CanPrepareTuner() || !(_casterFusion || !Bot.HasInMonstersZone(Caster, true)) ||
                !Bot.GetMonsters().Any(c => c.IsCode(Sword, Augusta)) ||
                !CanTriggerSheep())
                return false;
            ClientCard princess = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Princess) && c.Level == 3);
            ClientCard caster = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Caster) && c.Level == 3);
            return princess != null && caster != null && SelectExtraMaterials(new[] { princess, caster }, HintMsg.LinkMaterial);
        }

        private bool CherubiniSummon()
        {
            if (_purgeHandLock || HasRevivalTuner() || !Bot.HasInDeck(Caster, Princess) && !Bot.HasInDeck(CherubiniTuners) ||
                !Bot.HasInHandOrInSpellZone(Formation) && !CanPlanBattle())
                return false;
            if (OpeningLine() && !CanTriggerSheep())
                return false;
            return SelectExtraMaterials(SpareMaterials().Where(c => c.Level == 3 && !c.HasType(CardType.Tuner))
                .Take(2).ToList(), HintMsg.LinkMaterial);
        }

        private bool GoddessSummon()
        {
            var own = LinkFallbackPool().Where(c => c.HasType(CardType.Effect)).ToList();
            if (own.Count < 3)
                return false;
            int strongest = Bot.GetMonsters().Max(c => c.Attack);
            var threats = Enemy.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Effect) &&
                !Util.IsChainTarget(c) && (c.IsFloodgate() || c.IsMonsterDangerous() ||
                    c.GetDefensePower() >= Math.Max(2800, strongest) || c.IsShouldNotBeTarget()) &&
                !c.IsCode(CardId.UnderworldGoddessOfTheClosedWorld))
                .OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.GetDefensePower());
            foreach (ClientCard enemy in threats)
            {
                if (MaterialGroups(own.Concat(new[] { enemy }), 4, 5).Any(g => g.Contains(enemy) &&
                    LinkValueMatches(g, 5) && SelectExtraMaterials(g, HintMsg.LinkMaterial)))
                    return true;
            }
            return false;
        }

        private bool LittleKnightEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription != Util.GetStringId(CardId.SPLittleKnight, 1))
            {
                ClientCard banish = EnemyTarget(true, Enemy.GetMonsters().Where(c => IsThreat(c) || c.IsFacedown())
                    .Concat(Enemy.GetSpells().Where(IsUsefulBackrowTarget)));
                // The summon trigger can also remove a known, properly summoned
                // Extra Deck monster from the GY instead of an irrelevant field card.
                banish = banish ?? Enemy.Graveyard.Where(c => c.IsMonster() && c.IsExtraCard() &&
                    c.IsCanRevive() && !Util.IsChainTarget(c)).OrderByDescending(c => c.Attack).FirstOrDefault()
                    ?? EnemyTarget(true, Enemy.GetMonsters().Concat(Enemy.GetSpells()));
                if (banish == null || CanPlanBattle() && Enemy.GetMonsterCount() == 0 &&
                    Bot.GetMonsters().Where(CanPlanAttack).Sum(c => c.Attack) >= Enemy.LifePoints)
                    return false;
                AI.SelectCard(banish);
                return true;
            }
            if (!FreshResponse())
                return false;
            var threatened = Bot.GetMonsters().Where(c => c.IsFaceup() && DefaultOnBecomeTarget(c) &&
                (!Util.IsChainTarget(c) || Duel.CurrentChainInfo.Any(info => info.ActivatePlayer == 1 && info.Targets.Contains(c))))
                .OrderByDescending(c => c.IsCode(CardId.BaronneDeFleur, CardId.DragunityLordGeorgius, Augusta, Sword))
                .ThenByDescending(c => !c.IsDisabled()).ThenByDescending(c => c.Attack).ToList();
            ClientCard own = threatened.FirstOrDefault() ?? Card;
            ClientCard enemy = EnemyTarget(true, Enemy.GetMonsters().Where(c => c.IsFaceup() &&
                (c == Duel.GetCurrentChainCard() && IsThreat(c) || c.IsFloodgate() || threatened.Count > 0)));
            // Against a known board wipe or other removal, protect a second own
            // threatened monster instead of temporarily saving the opponent's card.
            ClientCard second = threatened.FirstOrDefault(c => c != own) ?? enemy;
            if (second == null && threatened.Count > 0)
                second = Bot.GetMonsters().Where(c => c != own && c.IsFaceup())
                    .OrderByDescending(c => c.IsCode(CardId.SPLittleKnight)).ThenBy(c => c.Attack).FirstOrDefault();
            if (second == null)
                return false;
            AI.SelectCard(own);
            AI.SelectNextCard(second);
            return true;
        }

        private IEnumerable<ClientCard> SpareMaterials()
        {
            return Bot.GetMonsters().Where(c => c.IsFaceup() &&
                !(c.IsCode(Sword) && !c.IsDisabled() && !_swordNegate) &&
                !c.IsCode(Augusta, CardId.BaronneDeFleur, CardId.DragunityLordGeorgius, CardId.SPLittleKnight,
                    CardId.CrystronHalqifibraxPrism, CardId.CrossSheep) &&
                !(c.IsCode(Caster) && !c.IsDisabled() && !_casterFusion) &&
                !(c.IsCode(CardId.TornadoDragon) && c.HasXyzMaterial()))
                .OrderByDescending(c => c.IsDisabled() || c.IsCode(CardId.DragunityKnightLuin))
                .ThenBy(c => c.Attack);
        }

        private bool SelectExtraMaterials(IList<ClientCard> materials, int hint)
        {
            if (!CanSpendMaterialGroup(materials))
                return false;
            AI.SelectMaterials(materials, hint);
            if (Type == ExecutorType.SpSummon)
            {
                _plannedExtraSummon = Card.GetNonAltartCode();
                _plannedExtraMaterials = materials.ToList();
            }
            return true;
        }

        private bool CanSpendMaterialGroup(IList<ClientCard> materials)
        {
            if (materials == null || materials.Count < 2 || StopFeedingDraws())
                return false;
            // Keep a Rescue enabler when the trap is already set and will otherwise be stranded.
            if (Bot.HasInSpellZone(Rescue) && !Bot.GetMonsters().Any(c => c.IsFaceup() &&
                !materials.Contains(c) && (c.HasSetcode(0x4) || c.IsCode(Harpie))))
                return false;
            return true;
        }

        private int MaterialCost(ClientCard card)
        {
            if (card.IsDisabled() || card.HasType(CardType.Token))
                return 0;
            int cost = 10 + Math.Max(0, card.Attack) / 200;
            if (card.IsCode(CardId.DragunityKnightLuin))
                cost -= 8;
            if (_usedSearch.Contains(card.Id))
                cost -= 5;
            if (card.IsCode(Fighter) && !_fighterUsed && Bot.HasInGraveyard(Rescue))
                cost += 18;
            if (card.IsCode(Caster) && !_casterFusion || card.IsCode(CardId.DominusteerRosepamela) &&
                Bot.GetSpells().Count(c => c.IsFacedown()) >= 2)
                cost += 20;
            if (card.IsExtraCard())
                cost += 8;
            return Math.Max(1, cost);
        }

        // At most seven visible monster zones (eight including an enemy material).
        // Enumerating subsets is cheap and avoids hard-coding a single combo pair.
        private IEnumerable<IList<ClientCard>> MaterialGroups(IEnumerable<ClientCard> pool, int min, int max)
        {
            var cards = pool.Where(c => c != null).Distinct().Take(8).ToList();
            var groups = new List<IList<ClientCard>>();
            for (int mask = 1; mask < (1 << cards.Count); mask++)
            {
                var group = cards.Where((c, i) => (mask & (1 << i)) != 0).ToList();
                if (group.Count >= min && group.Count <= max)
                    groups.Add(group);
            }
            return groups.OrderBy(g => g.Count).ThenBy(g => g.Sum(MaterialCost));
        }

        private IEnumerable<IList<ClientCard>> SynchroGroups(int level, ClientCard requiredTuner, int maxNonTuners)
        {
            var spare = SpareMaterials().Where(c => c.Level > 0 && !c.HasType(CardType.Link | CardType.Xyz)).ToList();
            return MaterialGroups(spare, 2, 1 + maxNonTuners).Where(g => g.Sum(c => c.Level) == level &&
                g.Count(c => c.HasType(CardType.Tuner)) == 1 && (requiredTuner == null || g.Contains(requiredTuner)));
        }

        private bool LinkValueMatches(IList<ClientCard> cards, int target)
        {
            var sums = new HashSet<int> { 0 };
            foreach (ClientCard c in cards)
            {
                var next = new HashSet<int>();
                foreach (int s in sums)
                {
                    if (s + 1 <= target) next.Add(s + 1);
                    if (c.HasType(CardType.Link) && c.LinkCount > 1 && s + c.LinkCount <= target)
                        next.Add(s + c.LinkCount);
                }
                sums = next;
            }
            return sums.Contains(target);
        }

        private IEnumerable<ClientCard> LinkFallbackPool()
        {
            return SpareMaterials().Concat(Bot.GetMonsters().Where(c => c.IsFaceup() &&
                (c.IsCode(CardId.CrossSheep) && (_sheepUsed || c.IsDisabled()) ||
                 c.IsCode(CardId.CrystronHalqifibraxPrism) && (_prismUsed || c.IsDisabled())))).Distinct();
        }

        private bool BaronneSummon()
        {
            return SynchroGroups(10, null, 6).Any(g => SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool OpeningBaronneSummon()
        {
            if (!OpeningLine() || !Bot.HasInMonstersZone(CardId.DragunityLordGeorgius))
                return false;
            ClientCard luin = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.DragunityKnightLuin) &&
                c.IsFaceup() && c.HasType(CardType.Tuner) && c.Level == 6);
            ClientCard fighter = SpareMaterials().FirstOrDefault(c => c.IsCode(Fighter) && c.Level == 4);
            return luin != null && fighter != null && SelectExtraMaterials(new[] { luin, fighter }, HintMsg.SynchroMaterial);
        }

        private bool SynchroPair(int level)
        {
            return SynchroGroups(level, null, 1).Any(g => SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool TornadoSummon()
        {
            var targets = TornadoTargets(Enemy.GetSpells()).ToList();
            if (targets.Count == 0)
                return false;
            // A lone unknown set card is not worth spending still-live starters.
            return SelectTornadoMaterials(targets.Count == 1 && !targets[0].IsFloodgate(), false);
        }

        private bool TornadoPrioritySummon()
        {
            var targets = TornadoTargets(Enemy.GetSpells()).ToList();
            bool floodgate = targets.Any(c => c.IsFaceup() && c.IsFloodgate());
            bool heavyBackrow = targets.Count >= 2 && !Enemy.GetMonsters().Any(IsThreat);
            // Early removal for a known lock or a backrow-heavy board. On the latter
            // route use exhausted materials so a fresh starter is not sacrificed.
            return (floodgate || heavyBackrow && Duel.Turn > 1) && SelectTornadoMaterials(!floodgate, false);
        }

        private bool TornadoFallbackSummon()
        {
            // Registered after all other summon/activation routes and defensive
            // sets: only make an extra interruption with truly unused bodies.
            if (Duel.Turn != 1 || Enemy.GetFieldCount() != 0 ||
                Bot.HasInMonstersZone(CardId.BaronneDeFleur, true) &&
                Bot.HasInMonstersZone(CardId.DragunityLordGeorgius, true))
                return false;
            return SelectTornadoMaterials(true, true);
        }

        private bool SelectTornadoMaterials(bool spentOnly, bool fallback)
        {
            if (!OwnMain() || Bot.HasInMonstersZone(CardId.TornadoDragon) || StopFeedingDraws())
                return false;
            // Tornado cannot destroy an already-resolved Skill Drain by itself.
            if (Enemy.HasInSpellZone(_CardId.SkillDrain, true, true) || Bot.HasInSpellZone(_CardId.SkillDrain, true, true))
                return false;
            // Xyz Summoning can use Tuners; Rosepamela is a Level 4 Tuner.
            var materials = SpareMaterials().Where(c => c.Level == 4 &&
                (!spentOnly || c.IsDisabled() || c.IsCode(CardId.DominusteerRosepamela) &&
                    _usedSearch.Contains(CardId.DominusteerRosepamela) ||
                    c.IsCode(Fighter, Harpie) && _usedSearch.Contains(c.Id) ||
                    !c.IsCode(CardId.DominusteerRosepamela, Fighter, Harpie)))
                .OrderBy(c => c.IsDisabled() ? 0 :
                    c.IsCode(CardId.DominusteerRosepamela) && _usedSearch.Contains(CardId.DominusteerRosepamela) ? 1 :
                    c.IsCode(Harpie) && _usedSearch.Contains(Harpie) ? 2 :
                    c.IsCode(Fighter) && _usedSearch.Contains(Fighter) ? 3 : 4)
                .ThenBy(c => c.HasType(CardType.Tuner) && !c.IsDisabled() &&
                    !(c.IsCode(CardId.DominusteerRosepamela) && _usedSearch.Contains(CardId.DominusteerRosepamela)))
                .ThenBy(c => c.Attack).ToList();
            for (int i = 0; i < materials.Count; i++)
                for (int j = i + 1; j < materials.Count; j++)
                {
                    var pair = new[] { materials[i], materials[j] };
                    var survivors = Bot.GetMonsters().Where(c => !pair.Contains(c)).ToList();
                    if (Bot.HasInHandOrInSpellZone(Rescue) && Bot.GetMonsters().Any(IsRescueEnabler) &&
                        !survivors.Any(IsRescueEnabler))
                        continue;
                    if (fallback && !_swordNegate)
                    {
                        ClientCard sword = Pick(survivors.Where(c => c.IsFaceup() && !c.IsDisabled()), Sword);
                        if (sword != null && SwordTributeTarget(survivors, sword) == sword)
                            continue;
                    }
                    if (SelectExtraMaterials(pair, HintMsg.XyzMaterial))
                        return true;
                }
            return false;
        }

        private bool InterruptedOpeningLink()
        {
            if (!_openingInterrupted || !FreshIdleDecision() || !OpeningLine() || _purgeHandLock ||
                Bot.GetMonsters().Any(c => c.IsCode(CardId.BaronneDeFleur, CardId.DragunityLordGeorgius, CardId.SPLittleKnight)))
                return false;

            // Only convert spent bodies after higher-priority combo lines decline.
            // Leave Swordmaster and its cheapest tribute, or a live Rescue target.
            var spare = SpareMaterials().Where(c => c.HasType(CardType.Effect) &&
                (c.IsDisabled() || c.IsCode(Chief, Princess, Caster, Fighter, Harpie) && _usedSearch.Contains(c.Id) ||
                 c.IsCode(CardId.CherubiniEbonAngelOfTheBurningAbyss) && _cherubiniUsed))
                .OrderBy(MaterialCost).ToList();
            if (spare.Count < 2 || spare.Count == 2 && Bot.GetMonsters().Any(c =>
                c.IsCode(Sword) && !c.IsDisabled() && !_swordNegate) && !Bot.HasInMonstersZone(Augusta))
                return false;
            return SelectExtraMaterials(spare.Take(2).ToList(), HintMsg.LinkMaterial);
        }

        private bool LittleKnightSummon()
        {
            if (_purgeHandLock)
                return false;
            if (EnemyTarget(true, Enemy.GetMonsters().Concat(Enemy.GetSpells())) == null)
                return false;
            var spare = SpareMaterials().Where(c => c.HasType(CardType.Effect)).ToList();
            ClientCard extra = spare.FirstOrDefault(c => c.IsExtraCard());
            ClientCard other = spare.FirstOrDefault(c => c != extra && !c.IsExtraCard());
            return extra != null && other != null && SelectExtraMaterials(new[] { extra, other }, HintMsg.LinkMaterial);
        }

        private bool PrismSummon()
        {
            if (_purgeHandLock || _prismUsed || !Bot.HasInExtra(CardId.DragunityKnightLuin) ||
                !Bot.HasInExtra(CardId.DragunityLordGeorgius))
                return false;
            // The original line is registered earlier. A different Link-2 or
            // three spare monsters can still supply a tuner for Georgius.
            return MaterialGroups(LinkFallbackPool(), 2, 3).Any(g =>
                g.Any(c => c.HasType(CardType.Tuner)) && LinkValueMatches(g, 3) &&
                g.Where(c => c.Data != null && !c.HasType(CardType.Link | CardType.Xyz)).Sum(c => c.Data.Level) >=
                    (Bot.HasInExtra(CardId.ZapperShrimp) ? 2 : 6) && SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool OpeningPrismSummon()
        {
            if (!OpeningLinkEngine() || _prismUsed)
                return false;
            ClientCard sheep = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.CrossSheep) &&
                c.IsFaceup() && c.LinkCount == 2);
            if (sheep == null)
                return false;
            var tuners = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Tuner))
                .OrderBy(TunerPriority).ToList();
            foreach (ClientCard tuner in tuners)
            {
                int level = tuner.Data != null ? tuner.Data.Level : tuner.Level;
                if (level >= 2 && SelectExtraMaterials(new[] { sheep, tuner }, HintMsg.LinkMaterial))
                    return true;
                // Link-2 Sheep can count as one material. A Level-1 Veiler needs
                // one more actual Level to make a Level-2 Shrimp available from Extra.
                ClientCard third = SpareMaterials().FirstOrDefault(c => c != tuner && c != sheep &&
                    !c.HasType(CardType.Link | CardType.Xyz) && c.Level > 0 &&
                    (c.Data != null ? c.Data.Level : c.Level) + level >= 2);
                if (third != null && SelectExtraMaterials(new[] { sheep, tuner, third }, HintMsg.LinkMaterial))
                    return true;
            }
            return false;
        }

        private bool PrismGeorgiusSummon()
        {
            ClientCard prism = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() &&
                c.IsCode(CardId.CrystronHalqifibraxPrism));
            ClientCard luin = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(CardId.DragunityKnightLuin));
            ClientCard shrimp = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(CardId.ZapperShrimp));
            ClientCard tuner = shrimp ?? luin;
            return prism != null && tuner != null && SelectExtraMaterials(new[] { prism, tuner }, HintMsg.LinkMaterial);
        }

        private bool GeorgiusSummon()
        {
            if (PrismGeorgiusSummon())
                return true;
            if (OpeningLinkEngine() && !_prismUsed && IdleCanSummonExtra(CardId.CrystronHalqifibraxPrism))
                return false;
            bool canRecoverLuin = Bot.HasInExtra(CardId.DragunityKnightLuin) ||
                Bot.Graveyard.Any(c => c.IsCode(CardId.DragunityKnightLuin) && c.IsCanRevive());
            return MaterialGroups(LinkFallbackPool(), 2, 4).Any(g => g.Any(c => c.HasType(CardType.Tuner)) &&
                LinkValueMatches(g, 4) && (canRecoverLuin || !_luinReequipUsed && g.Any(c => c.IsCode(CardId.DragunityKnightLuin))) &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool CrossSheepSummon()
        {
            if (_sheepUsed || Bot.HasInMonstersZone(CardId.CrossSheep))
                return false;
            ClientCard cherubini = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.CherubiniEbonAngelOfTheBurningAbyss) && c.IsFaceup());
            if (OpeningLinkEngine() && cherubini == null && HasRevivalTuner() &&
                (_casterFusion || !Bot.HasInMonstersZone(Caster, true)) &&
                CanTriggerSheep() &&
                Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Fusion) && c.Sequence < 5))
            {
                if (OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave) ||
                    !_openingDugares && IdleCanSummonExtra(CardId.Number60DugaresTheTimeless) &&
                    Bot.HasInMonstersZone(Harpie) && Bot.HasInMonstersZone(Fighter) &&
                    Bot.HasInGraveyard(Mirror) && !_mirrorFusion)
                    return false;
                // Existing tuner in GY: skip Cherubini entirely and combine the
                // two spent Level-3 Amazoness into Cross-Sheep directly.
                ClientCard princess = SpareMaterials().FirstOrDefault(c => c.IsCode(Princess) && c.Level == 3);
                ClientCard caster = SpareMaterials().FirstOrDefault(c => c.IsCode(Caster) && c.Level == 3);
                if (princess != null && caster != null &&
                    SelectExtraMaterials(new[] { princess, caster }, HintMsg.LinkMaterial))
                    return true;
                // Do not cannibalize the two Rank-4 materials or the next Augusta
                // material merely because a tuner already happens to be in GY.
                // If the opening was interrupted, two other exhausted distinct monsters
                // can also make Sheep, provided we preserve the Fusion monster.
                var bodies = SpareMaterials().Where(c => !c.HasType(CardType.Fusion | CardType.Tuner) &&
                    (!c.IsCode(Fighter) || CanAccessFormation() || CanRecoverFighter() || CanSearchFighterForSheep()))
                    .OrderBy(c => c.IsCode(Fighter)).ToList();
                foreach (ClientCard first in bodies)
                    foreach (ClientCard second in bodies.Where(c => c.CurrentCode != first.CurrentCode))
                        if (SelectExtraMaterials(new[] { first, second }, HintMsg.LinkMaterial))
                            return true;
            }
            if (OpeningLinkEngine() && cherubini != null && HasRevivalTuner())
            {
                ClientCard partner = Pick(SpareMaterials().Where(c => c != cherubini), CardId.Number60DugaresTheTimeless, Harpie);
                bool reviveFusion = CanAccessFormation() && Bot.Graveyard.Any(c => c.IsCode(Sword, Augusta) && c.IsCanRevive());
                if (partner == null && reviveFusion && CanRecoverFighter())
                    partner = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(Augusta) && c.IsFaceup());
                if (partner != null && CanTriggerSheep())
                {
                    bool retainedFusion = Bot.GetMonsters().Any(c => c != partner && c.IsFaceup() &&
                        c.HasType(CardType.Fusion) && c.Sequence < 5);
                    if ((retainedFusion || reviveFusion) &&
                        SelectExtraMaterials(new[] { cherubini, partner }, HintMsg.LinkMaterial))
                        return true;
                }
            }
            if (OpeningLinkEngine() && !HasRevivalTuner() && CanPrepareTuner() &&
                Bot.HasInExtra(CardId.CherubiniEbonAngelOfTheBurningAbyss))
                return false;
            if (!Bot.HasInExtra(Sword) || Bot.GetMonstersInExtraZone().Count != 0)
                return false;
            bool mirrorReady = !_mirrorFusion && Bot.HasInGraveyard(Mirror);
            bool casterReady = !_casterFusion && Bot.HasInMonstersZone(Caster, true);
            if (!mirrorReady && !casterReady)
                return false;
            var spare = SpareMaterials().Where(c => !c.HasType(CardType.Link)).ToList();
            foreach (ClientCard first in spare)
                foreach (ClientCard second in spare.Where(c => c.CurrentCode != first.CurrentCode))
                {
                    int remaining = Bot.Hand.Concat(Bot.GetMonsters()).Count(c =>
                        c != first && c != second && c.IsCode(Caster, Chief, Fighter, Princess));
                    bool reviveBody = first.Level > 0 && first.Level <= 4 && first.IsCanRevive() ||
                        second.Level > 0 && second.Level <= 4 && second.IsCanRevive();
                    if (remaining >= 2 && reviveBody &&
                        SelectExtraMaterials(new[] { first, second }, HintMsg.LinkMaterial))
                        return true;
                }
            return false;
        }

        private bool ReserveSheepRevival(int linkedZones)
        {
            if (Duel.Player != 0 || Duel.Turn <= 1 || StopFeedingDraws(CardLocation.Grave) ||
                Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Fusion) &&
                    (linkedZones & (1 << c.Sequence)) != 0))
                return false;
            bool mirrorLive = !_mirrorFusion && (Bot.HasInGraveyard(Mirror) ||
                UnusedSpell(Mirror) && !SearchLocked() && Bot.HasInDeck(Harpie) &&
                !DefaultCheckWhetherBotWillBeBanished(CardType.Spell, CardLocation.SpellZone));
            bool fusionSource = !_casterFusion && Bot.HasInMonstersZone(Caster, true, false, true) || mirrorLive;
            var amazoness = Bot.Hand.Concat(Bot.GetMonsters())
                .Where(c => c.IsMonster() && c.HasSetcode(0x4)).ToList();
            bool canMakeFusion = amazoness.Count >= 2 &&
                (Bot.HasInExtra(Sword) ||
                 Bot.HasInExtra(Augusta) && amazoness.Any(c => c.HasType(CardType.Fusion)));
            return fusionSource && CanFuse() && canMakeFusion &&
                Bot.Graveyard.Any(c => c.IsMonster() && c.IsCanRevive() && c.Data != null &&
                    c.Data.Level >= 1 && c.Data.Level <= 4);
        }

        private bool CrossSheepEffect()
        {
            if (Card.IsDisabled())
                return false;
            int linkedZones = Card.GetLinkedZones();
            if (ReserveSheepRevival(linkedZones) && (linkedZones & 0x1f) != 0 &&
                Enumerable.Range(0, 5).Any(i => (linkedZones & (1 << i)) != 0 && Bot.MonsterZone[i] == null))
                return false;
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Fusion) &&
                (linkedZones & (1 << c.Sequence)) != 0) && StopFeedingDraws(CardLocation.Grave))
                return false;
            return Bot.GetMonsters().Any(c => c.IsFaceup() &&
                (linkedZones & (1 << c.Sequence)) != 0 &&
                (c.HasType(CardType.Fusion) || c.HasType(CardType.Synchro) || c.HasType(CardType.Xyz)));
        }

        private bool PerfectronSummon()
        {
            // Break a developed field, not an empty board or one disposable body.
            // Its added FIRE/WATER attributes also conflict with hand Purge.
            var unresolved = Enemy.GetMonsters().Where(c => !Util.IsChainTarget(c)).ToList();
            if (_purgeHandLock || unresolved.Count < 2 ||
                unresolved.Count < 3 && !unresolved.Any(IsThreat))
                return false;
            var links = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Link) &&
                (c.IsDisabled() || c.IsCode(CardId.CrossSheep) && _sheepUsed ||
                    c.IsCode(CardId.CherubiniEbonAngelOfTheBurningAbyss) && _cherubiniUsed ||
                    c.IsCode(CardId.CrystronHalqifibraxPrism) && _prismUsed &&
                        !Bot.HasInMonstersZone(CardId.DragunityKnightLuin) ||
                    c.IsCode(CardId.DragunityLordGeorgius) && c.EquipCards.Count == 0 &&
                        !Bot.HasInExtra(CardId.DragunityKnightLuin) ||
                    c.IsCode(CardId.SPLittleKnight) && Enemy.GetMonsterCount() >= 3)).ToList();
            return MaterialGroups(links, 2, 5).Any(g => LinkValueMatches(g, 5) &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool CanFuse()
        {
            // Keep the live negate rather than trading the only Swordmaster for Augusta.
            return OpeningAugustaAvailable() || CanRecoverSwordAfterUpgrade() || !Bot.HasInMonstersZone(Sword) || _swordNegate ||
                Bot.GetMonsters().Any(c => c.IsCode(Sword) && c.IsDisabled()) ||
                Bot.Hand.Concat(Bot.GetMonsters()).Count(c => c.IsCode(Caster, Chief, Princess, Fighter)) >= 2
                    && Bot.ExtraDeck.Any(c => c.IsCode(Sword));
        }

        private bool CanRecoverSwordAfterUpgrade()
        {
            // Hand Purge rules out the dark/fire/water ladder. If Formation is
            // still live in hand, use Augusta plus a revived Sword as the fallback.
            return _purgeHandLock && Bot.HasInMonstersZone(Sword) && Bot.HasInExtra(Augusta) &&
                Bot.HasInHand(Formation) && !_usedSearch.Contains(Formation);
        }

        private bool CasterEffect()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (_casterSwap || !ProfitableSwap(Bot.BattlingMonster, Enemy.BattlingMonster))
                    return false;
                _casterSwap = true;
                return true;
            }
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(Caster, 1))
            {
                if (_casterFusion || !CanFuse() || StopFeedingDraws() || ShouldWaitToFuse())
                    return false;
                _casterFusion = true;
            }
            else if (!SearchLocked() && (ActivateDescription == Util.GetStringId(Caster, 0) || ActivateDescription == -1))
                _usedSearch.Add(Caster);
            else
                return false;
            return true;
        }

        private bool FighterEffect()
        {
            if (Card.Location == CardLocation.Hand)
            {
                if (ShouldReserveFighter())
                    return false;
                return !StopFeedingDraws(CardLocation.Hand);
            }
            if (Card.IsDisabled())
                return false;
            bool battleEffect = ActivateDescription == Util.GetStringId(Fighter, 2) ||
                ActivateDescription == -1 && Bot.BattlingMonster != null &&
                (Duel.LastSummonPlayer != 0 || !Duel.LastSummonedCards.Contains(Card));
            if (!battleEffect)
            {
                _usedSearch.Add(Fighter);
                return true;
            }
            if (_fighterBattleUsed || Bot.BattlingMonster == null || Enemy.BattlingMonster == null)
                return false;
            if (CanUseCasterSwap() && ProfitableSwap(Bot.BattlingMonster, Enemy.BattlingMonster))
                return false;
            bool protect = Duel.Player == 1 ? Enemy.BattlingMonster.GetAttackPower() >= Bot.BattlingMonster.GetDefensePower() :
                Bot.BattlingMonster.GetAttackPower() < Enemy.BattlingMonster.GetDefensePower() ||
                Bot.BattlingMonster.GetAttackPower() == Enemy.BattlingMonster.GetDefensePower() &&
                    Enemy.BattlingMonster.IsAttack();
            if (protect)
                _fighterBattleUsed = true;
            return protect;
        }

        private bool SwordEffect()
        {
            if (Card.IsDisabled())
                return false;
            // Generic effect-yes/no prompts can represent either optional trigger.
            // Never accept an unclassified free-chain negate without its cost and target.
            bool generic = ActivateDescription == -1 || ActivateDescription == 0 || ActivateDescription == 221;
            if (ActivateDescription == Util.GetStringId(Sword, 1) ||
                generic && Duel.Phase == DuelPhase.Damage && !OpponentResponse())
                return true;
            if (ActivateDescription == Util.GetStringId(Sword, 0) ||
                generic && Card.LastLocation == CardLocation.Extra &&
                Duel.LastSummonPlayer == 0 && Duel.LastSummonedCards.Contains(Card) &&
                !OpponentResponse() && !FreshIdleDecision())
                return !StopFeedingDraws() || Bot.GetMonsterCount() <= 1;
            if (!generic && ActivateDescription != Util.GetStringId(Sword, 2))
                return false;

            ClientCard target = ActivatingEnemyMonster();
            if (target == null && FreshIdleDecision() && Duel.CurrentChain.Count == 0)
                target = EnemyTarget(true, Enemy.GetMonsters().Where(c => c.IsFaceup() &&
                    c.HasType(CardType.Effect) && c.IsFloodgate() && !c.IsDisabled()));
            if (target == null || target.IsShouldNotBeMonsterTarget() ||
                target.IsShouldNotBeTarget() || Util.IsChainTarget(target))
                return false;
            if (_swordNegate)
                return false;
            ClientCard tribute = SwordTributeTarget(Bot.GetMonsters(), Card);
            if (tribute == null || tribute == _callSweeper && !OpponentResponse())
                return false;
            if (tribute == Card && !Util.IsChainTarget(Card))
            {
                // Trading Sword itself needs a reason. Keep the first starter
                // interrupt even against small monsters, and protect our field.
                ChainInfo link = Duel.CurrentChainInfo.LastOrDefault();
                bool threatensField = link != null && link.Targets.Any(c => c.Controller == 0 &&
                    (c.Location == CardLocation.MonsterZone || c.Location == CardLocation.SpellZone));
                if (!threatensField && !IsThreat(target) && !target.IsMonsterShouldBeDisabledBeforeItUseEffect() &&
                    Enemy.GetMonsters().Count(c => c.IsFaceup()) > 1 &&
                    Duel.Phase != DuelPhase.BattleStart && Bot.BattlingMonster == null &&
                    target.Attack < Bot.LifePoints)
                    return false;
            }
            // Release and target are two server requests; choose from each actual
            // legal list instead of committing an estimated tribute in the queue.
            _swordNegateTarget = target;
            _swordNegate = true;
            return OpponentResponse() ? CoverResponse() : true;
        }

        private ClientCard SwordTributeTarget(IEnumerable<ClientCard> legal, ClientCard sword)
        {
            // Prism's tokens cannot be released even for a non-summon cost.
            var own = legal.Where(c => c.Controller == 0 && c.Location == CardLocation.MonsterZone &&
                c.Id != CardId.PrismToken).ToList();
            ClientCard disposable = own.Where(c => c != sword && c != _callSweeper && !c.IsExtraCard() &&
                (c.HasType(CardType.Token) || c.IsDisabled() ||
                 c.IsCode(Caster, Chief, Fighter, Princess, Harpie) && _usedSearch.Contains(c.Id) &&
                    (!c.IsCode(Caster) || _casterFusion) ||
                 !c.IsCode(Caster, Chief, Fighter, Princess, Harpie, CardId.DominusteerRosepamela) &&
                    c.Attack < 1800))
                .OrderByDescending(c => Util.IsChainTarget(c)).ThenByDescending(c => c.HasType(CardType.Token))
                .ThenByDescending(c => c.IsDisabled())
                .ThenByDescending(c => c.IsCanRevive() && Bot.HasInHandOrInSpellZone(Formation) &&
                    !_usedSearch.Contains(Formation) && c.IsCode(Caster, Chief, Princess, Fighter, Harpie))
                .ThenBy(c => c.Attack).FirstOrDefault();
            // Never give up the other live bosses just to keep Sword on the board.
            return disposable ?? own.FirstOrDefault(c => c == sword) ?? Pick(own, Sword);
        }

        private ClientCard ReturnTarget(bool allowCaster = false)
        {
            return Bot.GetMonsters().Where(c => c.IsFaceup() && c.IsCode(Chief, Fighter, Princess, Harpie, Caster))
                .Where(c => !c.IsCode(Caster) || allowCaster || _casterFusion || c.IsDisabled())
                .OrderByDescending(c => c.IsDisabled()).ThenByDescending(c => c.IsCode(Chief))
                .ThenBy(c => c.Attack).FirstOrDefault();
        }

        private bool OpponentFighterTrapReady(bool freesBackrow = false)
        {
            return Duel.Player == 1 && !_fighterUsed && !_usedSearch.Contains(Fighter) &&
                !_usedSearch.Contains(Rescue) && !Bot.HasInSpellZone(Rescue) && Bot.HasInDeck(Rescue) &&
                Bot.GetMonstersInMainZone().Count < 5 && (freesBackrow || Bot.GetSpellCountWithoutField() < 5);
        }

        private bool OpponentRecoveryPending()
        {
            return Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                (c.IsActivateCode(Call) && c.ActivateLocation != CardLocation.Grave ||
                 c.IsActivateCode(Rescue) && c.ActivateLocation == CardLocation.Grave ||
                 c.IsActivateCode(Harpie) && c.ActivateLocation == CardLocation.Hand ||
                 c.IsActivateCode(Fighter)));
        }

        private ClientCard OpponentRecoveryTarget(IEnumerable<ClientCard> cards, bool freesBackrow = false)
        {
            var available = cards.ToList();
            ClientCard fighter = OpponentFighterTrapReady(freesBackrow) ? Pick(available, Fighter) : null;
            if (fighter != null)
                return fighter;
            return Pick(available.Where(c => !Bot.HasInHand(c.Id)), Caster, Chief, Fighter, Harpie, Princess,
                Rescue, Formation, Mirror) ?? Pick(available, Caster, Chief, Fighter, Harpie, Princess, Rescue, Formation, Mirror);
        }

        private bool RescueEffect()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (Duel.Player == 1)
                {
                    if (Duel.CurrentChain.Count != 0 && (!OpponentResponse() || OpponentRecoveryPending()))
                        return false;
                    var recoverable = Bot.Graveyard.Concat(Bot.Banished.Where(c => c.IsFaceup()))
                        .Where(c => c.IsCode(Caster, Chief, Fighter, Harpie, Princess)).ToList();
                    if (OpponentFighterTrapReady() && Enemy.GetMonsterCount() > 0 && recoverable.Any(c => c.IsCode(Fighter)))
                        return true;
                    return Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0 &&
                        recoverable.Any(c => !Bot.HasInHand(c.Id));
                }
                if (!OwnMain())
                    return false;
                // Recovery is a Quick Effect, so the core offers it before the next
                // idle prompt (e.g. immediately after Princess searches). That is
                // too early to decide that the upcoming Xyz/Fusion/Link line failed.
                if (OpeningLine() && !FreshIdleDecision())
                    return false;
                if (OpeningLinkEngine() && CanPrepareTuner() && !_sheepUsed &&
                    !Bot.HasInMonstersZone(CardId.CrossSheep) &&
                    !Bot.HasInMonstersZone(CardId.DragunityLordGeorgius))
                {
                    if (OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave))
                        return false;
                }
                if (OpeningLine() && Bot.HasInGraveyard(Fighter) && !Bot.HasInMonstersZone(Fighter))
                {
                    if (Bot.HasInMonstersZone(CardId.CrossSheep, true) && !_sheepUsed && CanAccessFormation() &&
                        !Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Fusion)))
                        return false;
                    if (_openingDugares || Bot.HasInMonstersZone(CardId.CrossSheep) ||
                        Bot.HasInMonstersZone(CardId.DragunityLordGeorgius))
                        return OwnMain();
                    // Preserve the later Special Summon for Sheep. If the line has lost
                    // its revival/Link pieces, recover normally rather than deadlock.
                    if (OpeningLinkEngine() && CanPrepareTuner() && !_fighterUsed &&
                        (CanAccessFormation() || UnusedSpell(Formation)) &&
                        (Bot.HasInMonstersZone(Sword) && Bot.HasInMonstersZone(Princess) &&
                         !Bot.HasInMonstersZone(Caster) && Bot.HasInGraveyard(Caster) &&
                         (IdleCanActivate(Formation, CardLocation.Hand) || IdleCanActivate(Formation, CardLocation.SpellZone)) ||
                         (!HasRevivalTuner() && IdleCanSummonExtra(CardId.CherubiniEbonAngelOfTheBurningAbyss) ||
                           HasRevivalTuner() && IdleCanSummonExtra(CardId.CrossSheep)) &&
                         Bot.HasInMonstersZone(Princess) && Bot.HasInMonstersZone(Caster) ||
                         Bot.HasInMonstersZone(CardId.CherubiniEbonAngelOfTheBurningAbyss) &&
                         (IdleCanActivate(CardId.CherubiniEbonAngelOfTheBurningAbyss, CardLocation.MonsterZone) ||
                          IdleCanSummonExtra(CardId.CrossSheep)) ||
                         OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave)))
                        return false;
                }
                return OwnMain() && (Bot.HasInGraveyard(Fighter) && !_fighterUsed ||
                    Bot.HasInGraveyard(Chief) && !_chiefUsed || !_normalUsed || Bot.HasInMonstersZone(Sword));
            }

            ClientCard target = RescueEnemyTarget(Enemy.GetMonsters());
            ClientCard threatened = OpponentResponse() ? Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() &&
                Util.IsChainTarget(c) && c.IsCode(Caster, Chief, Fighter, Princess, Harpie)) : null;
            if (Duel.Player == 1)
            {
                if (threatened != null && (threatened.IsCode(Caster, Princess) ||
                    target == null || !IsThreat(target)))
                    target = threatened;
                else if (target == null || !(target == Duel.GetCurrentChainCard() && FreshResponse() &&
                    (IsThreat(target) || target.IsExtraCard()) ||
                    target.IsFloodgate() && !target.IsDisabled() ||
                    OpponentResponse() && IsThreat(target) && Enemy.GetMonsters().Count(IsThreat) >= 2 ||
                    Duel.Phase == DuelPhase.BattleStart && target.IsAttack() && target.Attack >= 1800 ||
                    Duel.Phase == DuelPhase.End && (IsThreat(target) || !Bot.HasInMonstersZone(Sword, true))))
                    target = threatened;
            }
            else
            {
                if (!OwnMain())
                    target = threatened;
                else if (StopFeedingDraws(CardLocation.Deck) && !Enemy.GetMonsters().Any(IsThreat) &&
                    (StopFeedingDraws(CardLocation.Hand) || !Bot.Hand.Any(c => c.IsCode(Caster, Chief, Fighter, Princess, Harpie))))
                    return false;
                if (target == null)
                {
                    if (!OwnMain())
                        return false;
                    if (Bot.HasInMonstersZone(Sword) || Bot.HasInMonstersZone(Augusta))
                    {
                        bool missingCaster = OpeningLinkEngine() && Bot.HasInMonstersZone(Princess) &&
                            !Bot.HasInMonstersZone(Caster) && Bot.HasInDeck(Caster) &&
                            !(CanAccessFormation() && Bot.HasInGraveyard(Caster)) &&
                            !OpeningAugustaAvailable();
                        if (!missingCaster)
                            return false;
                        // A multi-starter route can still use an unspent Rescue to fetch
                        // the second Level 3 body. Do not bounce Princess or the Fusion boss.
                        target = Pick(Bot.GetMonsters().Where(c => c.IsFaceup()), Chief, Harpie, Fighter);
                        if (target == null)
                            return false;
                    }
                    // If the search was stopped, bounce the lone caster and set Mirror via Fighter.
                    bool stranded = Bot.Hand.Concat(Bot.GetMonsters()).Count(c => c.IsCode(Caster, Chief, Princess, Fighter)) == 1
                        && !_usedSearch.Contains(Fighter) && Bot.HasInDeck(Fighter) && Bot.HasInDeck(Mirror);
                    target = target ?? ReturnTarget(stranded);
                }
            }
            if (target == null)
                return false;
            _rescueTarget = target;
            return true;
        }

        private ClientCard RescueEnemyTarget(IEnumerable<ClientCard> cards)
        {
            ClientCard activating = FreshResponse() ? Duel.GetCurrentChainCard() : null;
            return cards.Where(c => c.Controller == 1 && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() &&
                    !Util.IsChainTarget(c))
                .OrderByDescending(c => c.IsFaceup() && c.IsFloodgate() && !c.IsDisabled())
                .ThenByDescending(c => c.IsFaceup() && c.IsExtraCard() && !c.IsDisabled())
                .ThenByDescending(c => c == activating && IsThreat(c))
                .ThenByDescending(IsThreat)
                .ThenByDescending(c => c.GetDefensePower()).FirstOrDefault();
        }

        private bool HarpieFromHand()
        {
            if (Card.Location != CardLocation.Hand || _harpieUsed)
                return false;
            ClientCard target = null;
            if (OpponentResponse())
                target = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && Util.IsChainTarget(c) &&
                    (c.HasAttribute(CardAttribute.Wind) || c.HasAttribute(CardAttribute.Earth)));
            if (Duel.Player == 1 && target == null && (Duel.CurrentChain.Count == 0 || OpponentResponse()) &&
                !OpponentRecoveryPending() && OpponentFighterTrapReady() && Enemy.GetMonsterCount() > 0)
                target = Pick(Bot.GetMonsters().Where(c => c.IsFaceup()), Fighter);
            if (Duel.Player == 0 && target == null && !OpponentResponse())
            {
                ChainInfo latest = Duel.GetCurrentChainCard() != null ? Duel.CurrentChainInfo.LastOrDefault() : null;
                if (OpeningLine() && _casterFusion && latest != null && latest.ActivatePlayer == 0 &&
                    latest.IsActivateCode(Caster) && latest.ActivateLocation == CardLocation.MonsterZone &&
                    latest.ActivateDescription == Util.GetStringId(Caster, 1) &&
                    latest.RelatedCard != null && latest.RelatedCard.Location == CardLocation.MonsterZone &&
                    latest.RelatedCard.Controller == 0 && latest.RelatedCard.IsFaceup() &&
                    Bot.Hand.Any(c => c.IsCode(Caster, Chief, Fighter, Princess)) && !StopFeedingDraws(CardLocation.Hand))
                {
                    // CL1 Caster fusion, CL2 Harpie returns Caster. Both fusion materials
                    // can now be used from hand and the two Level-4 bodies stay on field.
                    AI.SelectCard(latest.RelatedCard);
                    return true;
                }
                if (!OwnMain() || _usedSearch.Contains(Harpie))
                    return false;
                // A free-chain prompt after Mirror has no ignition-effect candidates.
                // Wait for a real idle decision, so Caster fusion can be CL1 and
                // Harpie can return Caster as CL2 instead of returning Fighter first.
                if (OpeningLine() && !FreshIdleDecision())
                    return false;
                if (StopFeedingDraws(CardLocation.Hand))
                    return false;
                bool pivot = _openingInterrupted && !SearchLocked() && !_usedSearch.Contains(Rescue) &&
                    Bot.HasInDeck(Rescue) && !Bot.GetMonsters().Any(c => c.IsCode(Sword, Augusta)) &&
                    !IdleCanActivate(Caster, CardLocation.MonsterZone);
                target = ReturnTarget(pivot);
            }
            if (target == null || !OpponentResponse() && StopFeedingDraws(CardLocation.Hand))
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool PendingRemoval(ClientCard monster)
        {
            // While resolving Formation, higher chain links have already finished.
            int count = Duel.SolvingChainIndex > 0 ? Duel.SolvingChainIndex - 1 : Duel.CurrentChainInfo.Count;
            for (int i = 0; i < count; i++)
            {
                ChainInfo link = Duel.CurrentChainInfo[i];
                if (link.ActivatePlayer != 0 || !link.Targets.Contains(monster) ||
                    Duel.NegatedChainIndexList.Contains(i + 1))
                    continue;
                if (link.IsActivateCode(CardId.SPLittleKnight) ||
                    link.IsActivateCode(Rescue) && link.ActivateLocation == CardLocation.SpellZone ||
                    link.IsActivateCode(CardId.BaronneDeFleur) &&
                    link.ActivateDescription == Util.GetStringId(CardId.BaronneDeFleur, 0))
                    return true;
            }
            return false;
        }

        private bool FormationEffect()
        {
            var revives = FormationRevives().ToList();
            if (revives.Count == 0)
                return false;
            int enablers = Bot.GetMonsters().Count(IsRescueEnabler);
            var remaining = Enemy.GetMonsters().Where(c => !PendingRemoval(c)).ToList();
            int threats = remaining.Count(IsThreat);
            bool canDisrupt = enablers >= 1 && threats >= 1 ||
                enablers >= 2 && remaining.Count >= 2;
            bool freshBody = revives.Any(c => !_usedSearch.Contains(c.Id) && !Bot.HasInMonstersZone(c.Id));
            if (Duel.Player == 0)
            {
                // Free-chain revival is always available again at the next idle
                // prompt. Do not spend it while waiting for a summon or planning
                // the next Link action from an outdated list of idle candidates.
                if (OpeningLine() && !FreshIdleDecision())
                    return false;
                if (OpeningLinkEngine() && OwnMain())
                {
                    if (Bot.HasInMonstersZone(CardId.CrossSheep, true))
                        return true;
                    if (_casterFusion && Bot.HasInMonstersZone(Sword) && Bot.HasInMonstersZone(Princess) &&
                        !Bot.HasInMonstersZone(Caster) && revives.Any(c => c.IsCode(Caster)) &&
                        (_mirrorFusion || !Bot.HasInGraveyard(Mirror)) && CanPrepareTuner())
                        return true;
                    // Do not spend the revival before Sheep if a route to it remains.
                    if (CanPrepareTuner() && (OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave) ||
                        Bot.HasInMonstersZone(Caster) && Bot.HasInMonstersZone(Princess) &&
                            (!HasRevivalTuner() && IdleCanSummonExtra(CardId.CherubiniEbonAngelOfTheBurningAbyss) ||
                             HasRevivalTuner() && IdleCanSummonExtra(CardId.CrossSheep)) ||
                        Bot.HasInMonstersZone(CardId.CherubiniEbonAngelOfTheBurningAbyss) &&
                            (IdleCanActivate(CardId.CherubiniEbonAngelOfTheBurningAbyss, CardLocation.MonsterZone) ||
                             IdleCanSummonExtra(CardId.CrossSheep))))
                        return false;
                }
                return OwnMain() && (!StopFeedingDraws(CardLocation.Grave | CardLocation.Removed) || canDisrupt) && (canDisrupt || freshBody);
            }
            bool threateningAttack = Duel.Phase == DuelPhase.BattleStart &&
                remaining.Any(c => c.IsAttack() && c.Attack >= 1800);
            bool developedBoard = threats >= 2 || enablers >= 2 && remaining.Count >= 3;
            bool importantSummon = Duel.LastSummonPlayer == 1 && remaining.Any(c =>
                Duel.LastSummonedCards.Contains(c) && c.IsFaceup() && !c.IsDisabled() &&
                (c.IsFloodgate() || c.IsMonsterDangerous() || c.IsExtraCard() && (c.Attack >= 1800 || c.LinkCount >= 2)));
            // Stealing a monster does not negate its current Chain Link. Prefer a
            // meaningful board change rather than spending the revival on a starter.
            return canDisrupt && (importantSummon || developedBoard && OpponentResponse() ||
                threats >= 1 && OpponentResponse() && remaining.Any(c => c.IsFloodgate() && !c.IsDisabled()) ||
                threateningAttack) || Duel.Phase == DuelPhase.End && (freshBody || canDisrupt);
        }

        private bool CanPlanBattle()
        {
            return OwnMain() && Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                (Duel.MainPhase == null || Duel.MainPhase.CanBattlePhase);
        }

        private bool CanPlanAttack(ClientCard card)
        {
            return card.IsFaceup() && card.IsAttack() && !card.Attacked &&
                (!_amazonessAttackOnly || card.HasSetcode(0x4)) &&
                (!_callAttackRestriction || _callSweeper == card);
        }

        private bool CallNeedsRemoval()
        {
            return _callSweeper != null && FreshIdleDecision() && CanPlanBattle() &&
                CanPlanAttack(_callSweeper) && Enemy.GetMonsters().Any(c =>
                    IsThreat(c) && !SafeBattle(_callSweeper, c, false));
        }

        private bool CallSearchEffect()
        {
            if (Card.Location == CardLocation.Grave)
                return false;
            if (Duel.Player == 1)
            {
                if (SearchLocked() || _usedSearch.Contains(Call) ||
                    Duel.CurrentChain.Count != 0 && (!OpponentResponse() || OpponentRecoveryPending()))
                    return false;
                bool rescueNow = OpponentFighterTrapReady(true) && Bot.HasInDeck(Fighter) && Enemy.GetMonsterCount() > 0;
                bool salvage = OpponentResponse() && DefaultOnBecomeTarget(Card);
                bool refill = Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0;
                if (!(rescueNow || salvage || refill) ||
                    !new[] { Caster, Chief, Fighter, Harpie, Princess, Rescue, Formation, Mirror }
                        .Any(id => Bot.HasInDeck(id) && (!Bot.HasInHand(id) || id == Fighter && rescueNow)))
                    return false;
                _callDump = false;
                return true;
            }
            if (!OwnMain())
                return false;
            if (OpeningLine() && !FreshIdleDecision())
                return false;
            if (OpeningLine() && !_casterFusion && Bot.HasInMonstersZone(Caster, true) &&
                (IdleCanActivate(Chief, CardLocation.Hand) ||
                 IdleCanActivate(Mirror, CardLocation.Hand) || IdleCanActivate(Mirror, CardLocation.SpellZone) ||
                 IdleCanActivate(Rescue, CardLocation.SpellZone)))
                return false;
            if (OpeningLinkEngine() && CanPrepareTuner() && CanAccessFormation() &&
                (OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave) ||
                 _openingDugares && Bot.HasInGraveyard(Fighter) && IdleCanActivate(Rescue, CardLocation.Grave) ||
                 Bot.HasInMonstersZone(Sword) && Bot.HasInMonstersZone(Princess) &&
                     Bot.HasInGraveyard(Caster) && !Bot.HasInMonstersZone(Caster) &&
                     (IdleCanActivate(Formation, CardLocation.Hand) || IdleCanActivate(Formation, CardLocation.SpellZone)) ||
                 Bot.HasInMonstersZone(CardId.CherubiniEbonAngelOfTheBurningAbyss) &&
                     IdleCanSummonExtra(CardId.CrossSheep) ||
                 Bot.HasInMonstersZone(CardId.CrossSheep) &&
                     (IdleCanActivate(Formation, CardLocation.Hand) || IdleCanActivate(Formation, CardLocation.SpellZone) ||
                      IdleCanActivate(Rescue, CardLocation.Grave))))
                return false;
            if (SearchLocked() && (!CanPlanBattle() || Bot.HasInGraveyard(Caster) ||
                !Bot.HasInDeck(Caster) || !Enemy.GetMonsters().Any(c =>
                    Bot.GetMonsters().Any(a => CanPlanAttack(a) && ProfitableSwap(a, c)))))
                return false;
            _callDump = SearchLocked();
            return true;
        }

        private bool CallMultiAttackEffect()
        {
            if (Card.Location != CardLocation.Grave || !FreshIdleDecision() || Duel.CurrentChain.Count != 0)
                return false;
            if (!CanPlanBattle() || _callAttackRestriction || Enemy.GetMonsterCount() < 2)
                return false;
            var attackers = Bot.GetMonsters().Where(CanPlanAttack).ToList();
            var defenders = Enemy.GetMonsters();
            if (defenders.Any(c => c.IsFacedown()))
                return false;
            BattleEstimate baseline = EstimateBattle(attackers, defenders, null, null, true);
            if (baseline.Damage >= Enemy.LifePoints)
                return false;
            BattleEstimate baselineRemoval = EstimateBattle(attackers, defenders, null, null, false);
            // A safe Perfectron battle already threatens a wipe. Do not lock it
            // out for a non-lethal sweep; do not count uncertain burn as lethal.
            bool dragonCanClear = attackers.Any(a => a.IsCode(CardId.PerfectronHydradriveDragon) &&
                !a.IsDisabled() && defenders.Any(d => !d.IsMonsterHasPreventActivationEffectInBattle() &&
                    SafeBattle(a, d, false)));
            ClientCard sweeper = null;
            BattleEstimate best = null;
            foreach (ClientCard candidate in attackers.Where(c => c.HasSetcode(0x4)))
            {
                // Call forbids every other monster from attacking. Compare a real
                // single-sweeper plan against the unrestricted group of attackers.
                BattleEstimate plan = EstimateBattle(new[] { candidate }, defenders, null, candidate, false);
                BattleEstimate damagePlan = EstimateBattle(new[] { candidate }, defenders, null, candidate, true);
                if (dragonCanClear && damagePlan.Damage < Enemy.LifePoints)
                    continue;
                if (damagePlan.Damage >= Enemy.LifePoints)
                    plan = damagePlan;
                if (plan.Removed < 2 || !(plan.Threats > baselineRemoval.Threats || plan.Removed > baselineRemoval.Removed ||
                    plan.Damage >= Enemy.LifePoints))
                    continue;
                if (best == null || BetterBattle(plan, best, false))
                {
                    best = plan;
                    sweeper = candidate;
                }
            }
            if (sweeper == null)
                return false;
            _pendingCallSweeper = sweeper;
            AI.SelectCard(sweeper);
            return true;
        }

        private bool ProfitableSwap(ClientCard own, ClientCard enemy)
        {
            if (own == null || enemy == null || !own.HasSetcode(0x4) || !enemy.IsFaceup() ||
                enemy.IsMonsterHasPreventActivationEffectInBattle() || enemy.Attack <= own.Attack)
                return false;
            if (Duel.Player == 0)
                return own.IsAttack() && (enemy.IsAttack() || enemy.Attack > enemy.Defense && own.Attack <= enemy.Defense);
            return enemy.IsAttack() && (own.IsAttack() || enemy.Attack > own.Defense && own.Attack <= own.Defense);
        }

        private bool CanUseCasterSwap()
        {
            return !_casterSwap && !resolvedEffectIdList.Contains(_CardId.ArtifactLancea) &&
                !Bot.HasInSpellZone(_CardId.ImperialIronWall, true, true) && !Enemy.HasInSpellZone(_CardId.ImperialIronWall, true, true) &&
                !Bot.HasInSpellZone((int)Enums.Floodgate.Necrovalley, true, true) &&
                !Enemy.HasInSpellZone((int)Enums.Floodgate.Necrovalley, true, true) &&
                Bot.Graveyard.Any(c => c.IsCode(Caster) && !DefaultCheckWhetherCardIsNegated(c));
        }

        private sealed class BattleEstimate
        {
            public int Damage;
            public int Removed;
            public int Threats;
            public ClientCard FirstAttacker;
            public ClientCard FirstDefender;
        }

        private bool BetterBattle(BattleEstimate a, BattleEstimate b, bool damageFirst)
        {
            if (damageFirst && a.Damage != b.Damage) return a.Damage > b.Damage;
            if (a.Threats != b.Threats) return a.Threats > b.Threats;
            if (a.Removed != b.Removed) return a.Removed > b.Removed;
            return a.Damage > b.Damage;
        }

        // DefaultExecutor evaluates battle modifiers through mutable RealPower fields.
        // Keep those changes local to this hypothetical battle, including early exits.
        private bool TryBattlePowers(ClientCard attacker, ClientCard defender, int attack,
            out int ownPower, out int enemyPower, bool includeSwap = false)
        {
            int oldAttack = attacker.RealPower, oldDefense = defender.RealPower;
            try
            {
                attacker.RealPower = attack;
                defender.RealPower = defender.GetDefensePower();
                bool allowed = includeSwap ? OnPreBattleBetween(attacker, defender) :
                    base.OnPreBattleBetween(attacker, defender);
                ownPower = attacker.RealPower;
                enemyPower = defender.RealPower;
                return allowed;
            }
            finally
            {
                attacker.RealPower = oldAttack;
                defender.RealPower = oldDefense;
            }
        }

        private BattleEstimate EstimateBattle(IList<ClientCard> attackers, IList<ClientCard> defenders,
            ClientCard doubled, ClientCard sweeper, bool damageFirst)
        {
            // Numerical, visible-board estimate only. No knowledge of set cards,
            // future responses or hypothetical resolution of protection effects.
            var own = attackers.Where(c => c.IsFaceup() && (!_amazonessAttackOnly || c.HasSetcode(0x4)) &&
                (sweeper == null || c == sweeper)).Take(7).ToList();
            var enemy = defenders.Take(7).ToList();
            var natural = new int[own.Count, enemy.Count];
            var swap = new int[own.Count, enemy.Count];
            var direct = own.Select(c => Math.Max(0, c.GetAttackPower()) * (c == doubled ? 2 : 1)).ToArray();
            bool maySwap = CanUseCasterSwap();
            for (int i = 0; i < own.Count; i++)
                for (int j = 0; j < enemy.Count; j++)
                {
                    ClientCard a = own[i], d = enemy[j];
                    natural[i,j] = swap[i,j] = -1;
                    if (!d.IsFaceup() || d.IsMonsterInvincible())
                        continue;
                    int power, opposing;
                    if (!TryBattlePowers(a, d, direct[i], out power, out opposing))
                        continue;
                    if (power > opposing)
                        natural[i,j] = d.IsAttack() ? power - opposing : 0;
                    else if (maySwap && ProfitableSwap(a, d) && d.Attack > power)
                    {
                        int ownPower = d.Attack;
                        int enemyPower = d.IsAttack() ? direct[i] : opposing;
                        if (ownPower > enemyPower)
                            swap[i,j] = d.IsAttack() ? ownPower - enemyPower : 0;
                    }
                }
            return SearchBattle(own, enemy, natural, swap, direct, (1 << own.Count) - 1,
                (1 << enemy.Count) - 1, maySwap, own.IndexOf(sweeper), false, -1, damageFirst,
                new Dictionary<int, BattleEstimate>());
        }

        private BattleEstimate SearchBattle(IList<ClientCard> own, IList<ClientCard> enemy,
            int[,] natural, int[,] swap, int[] direct, int attackers, int defenders, bool maySwap,
            int sweeper, bool sweepAttacked, int swapSource, bool damageFirst, Dictionary<int, BattleEstimate> memo)
        {
            // The same remaining defenders may be reached with different stolen ATK.
            int key = attackers | (defenders << 7) | (maySwap ? 1 << 14 : 0) |
                (sweepAttacked ? 1 << 15 : 0) | ((swapSource + 1) << 16);
            BattleEstimate cached;
            if (memo.TryGetValue(key, out cached))
                return cached;
            var best = new BattleEstimate();
            if (defenders == 0 && !_noDirectAttack)
            {
                for (int i = 0; i < own.Count; i++)
                    if ((attackers & (1 << i)) != 0 && !(i == sweeper && sweepAttacked))
                    {
                        best.Damage += direct[i];
                        if (best.FirstAttacker == null)
                            best.FirstAttacker = own[i];
                    }
            }
            else
            {
                for (int i = 0; i < own.Count; i++)
                {
                    if ((attackers & (1 << i)) == 0) continue;
                    for (int j = 0; j < enemy.Count; j++)
                    {
                        if ((defenders & (1 << j)) == 0) continue;
                        bool usesSwap = maySwap && natural[i,j] < 0;
                        int damage = usesSwap ? swap[i,j] : natural[i,j];
                        if (i == sweeper && swapSource >= 0)
                        {
                            ClientCard a = own[i], d = enemy[j];
                            if (!d.IsFaceup() || d.IsMonsterInvincible())
                                continue;
                            int power, opposing;
                            if (!TryBattlePowers(a, d, enemy[swapSource].Attack, out power, out opposing) ||
                                power <= opposing)
                                continue;
                            damage = d.IsAttack() ? power - opposing : 0;
                        }
                        if (damage < 0) continue;
                        BattleEstimate continuation = SearchBattle(own, enemy, natural, swap, direct,
                            i == sweeper ? attackers : attackers & ~(1 << i), defenders & ~(1 << j),
                            maySwap && !usesSwap, sweeper, sweepAttacked || i == sweeper,
                            usesSwap && i == sweeper ? j : swapSource, damageFirst, memo);
                        var candidate = new BattleEstimate
                        {
                            Damage = damage + continuation.Damage,
                            Removed = 1 + continuation.Removed,
                            Threats = (IsThreat(enemy[j]) ? 1 : 0) + continuation.Threats,
                            FirstAttacker = own[i], FirstDefender = enemy[j]
                        };
                        if (BetterBattle(candidate, best, damageFirst))
                            best = candidate;
                    }
                }
            }
            memo[key] = best;
            return best;
        }

        private bool SafeBattle(ClientCard attacker, ClientCard defender, bool allowTrade, int minimumDamage = 0)
        {
            int power, opposing;
            if (!TryBattlePowers(attacker, defender, attacker.GetAttackPower(), out power, out opposing, true))
                return false;
            if (minimumDamage > 0)
                return defender.IsAttack() && power - opposing >= minimumDamage;
            return power > opposing ||
                allowTrade && defender.IsAttack() && power == opposing &&
                    IsThreat(defender) && !attacker.IsCode(Sword, Augusta, CardId.BaronneDeFleur,
                        CardId.DragunityLordGeorgius, CardId.UnderworldGoddessOfTheClosedWorld);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (!base.OnPreBattleBetween(attacker, defender))
                return false;
            if (CanUseCasterSwap() && ProfitableSwap(attacker, defender))
            {
                attacker.RealPower = Math.Max(attacker.RealPower, defender.Attack);
                if (defender.IsAttack())
                    defender.RealPower = Math.Min(defender.RealPower, attacker.Attack);
            }
            return true;
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            if (defenders.Count == 0 && (_noDirectAttack || !attackers.Any(c => c.CanDirectAttack)))
            {
                if (Duel.BattlePhase.CanMainPhaseTwo)
                    return AI.ToMainPhase2();
                if (Duel.BattlePhase.CanEndPhase)
                    return AI.ToEndPhase();
            }
            if (defenders.Count == 0 && !_noDirectAttack)
            {
                ClientCard lethal = attackers.FirstOrDefault(c => c.CanDirectAttack && c.GetAttackPower() >= Enemy.LifePoints);
                if (lethal != null)
                    return AI.Attack(lethal, null);
            }
            if (defenders.Count > 0)
            {
                if (defenders.All(c => c.IsFaceup()))
                {
                    BattleEstimate lethal = EstimateBattle(attackers, defenders, null, _callSweeper, true);
                    if (lethal.Damage >= Enemy.LifePoints && lethal.FirstAttacker != null && lethal.FirstDefender != null)
                        return AI.Attack(lethal.FirstAttacker, lethal.FirstDefender);
                }
                ClientCard hydra = attackers.FirstOrDefault(c => c.IsCode(CardId.PerfectronHydradriveDragon) &&
                    !c.IsDisabled() && defenders.Count >= 2);
                if (hydra != null)
                {
                    ClientCard target = defenders.Where(c => SafeBattle(hydra, c, false))
                        .OrderBy(c => c.GetDefensePower()).FirstOrDefault();
                    if (target != null)
                        return AI.Attack(hydra, target);
                }
                foreach (ClientCard attacker in attackers)
                    foreach (ClientCard defender in defenders.Where(c => c.IsFaceup() && c.IsAttack() && !c.IsMonsterInvincible()))
                        if (SafeBattle(attacker, defender, false, Enemy.LifePoints))
                            return AI.Attack(attacker, defender);
                // A cheap Princess attack must not spend the only swap on the
                // smallest monster before the full-board plan gets a chance.
                BattleEstimate clear = defenders.All(c => c.IsFaceup())
                    ? EstimateBattle(attackers, defenders, null, _callSweeper, false) : null;
                if (clear != null && clear.FirstDefender != null && _callSweeper != null)
                    return AI.Attack(clear.FirstAttacker, clear.FirstDefender);
                ClientCard princess = attackers.FirstOrDefault(c => c.IsCode(Princess) && !c.IsDisabled() &&
                    LowValueCost(c) != null && Bot.HasInDeck(Caster, Fighter, Chief));
                if (princess != null)
                {
                    ClientCard target = defenders.Where(c => c.IsFaceup() && SafeBattle(princess, c, false))
                        .OrderBy(c => c.GetDefensePower()).FirstOrDefault();
                    if (target == null && !_fighterBattleUsed && Bot.HasInMonstersZone(Fighter, true, false, true))
                        target = defenders.Where(c => c.IsFaceup() && !c.IsMonsterDangerous() && !c.IsMonsterInvincible() &&
                            !c.IsMonsterHasPreventActivationEffectInBattle())
                            .OrderBy(c => c.GetDefensePower()).FirstOrDefault();
                    if (target != null && clear != null && clear.FirstDefender != null &&
                        CanUseCasterSwap() && ProfitableSwap(princess, target))
                        return AI.Attack(clear.FirstAttacker, clear.FirstDefender);
                    if (target != null)
                        return AI.Attack(princess, target);
                }
                if (clear != null && clear.FirstDefender != null)
                    return AI.Attack(clear.FirstAttacker, clear.FirstDefender);
            }
            return null;
        }

        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // Use Princess's attack trigger when she can do so safely, otherwise clear threats first.
            return attackers.FirstOrDefault(c => c.IsCode(Princess) && !c.IsDisabled() && LowValueCost(c) != null &&
                defenders.Any(d => d.IsFaceup() && SafeBattle(c, d, false)));
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            foreach (ClientCard defender in defenders.OrderByDescending(IsThreat)
                .ThenByDescending(c => c.IsFaceup()).ThenByDescending(c => c.GetDefensePower()))
                if (SafeBattle(attacker, defender, true))
                    return AI.Attack(attacker, defender);
            return attacker.CanDirectAttack && !_noDirectAttack ? AI.Attack(attacker, null) : null;
        }

        public override bool OnSelectBattleReplay()
        {
            return Bot.BattlingMonster != null && Bot.BattlingMonster.Controller == 0 &&
                (Enemy.GetMonsterCount() == 0 ? !_noDirectAttack :
                    Enemy.GetMonsters().Any(c => SafeBattle(Bot.BattlingMonster, c, true)) ||
                    Bot.BattlingMonster.CanDirectAttack && !_noDirectAttack);
        }

        private bool AmazonessRepos()
        {
            if (!Card.IsFaceup() || Card.HasType(CardType.Link))
                return DefaultMonsterRepos();
            bool restricted = _amazonessAttackOnly && !Card.HasSetcode(0x4) ||
                _callAttackRestriction && Card != _callSweeper;
            if (restricted && Card.Attack <= Card.Defense)
                return Card.IsAttack();
            if (!restricted && CanPlanBattle() && !Card.Attacked && Card.HasSetcode(0x4))
            {
                var targets = Enemy.GetMonsters().Where(d => d.IsFaceup() && d.IsAttack() &&
                    d.Attack > Card.Attack && !d.IsMonsterInvincible() && !d.IsMonsterDangerous() &&
                    !d.IsMonsterHasPreventActivationEffectInBattle()).ToList();
                if (targets.Count > 0)
                {
                    if (Card.IsCode(Princess) && !Card.IsDisabled() && !_fighterBattleUsed &&
                        Bot.HasInMonstersZone(Fighter, true, false, true) && LowValueCost(Card) != null &&
                        Bot.HasInDeck(Caster, Fighter, Chief) && !StopFeedingDraws(CardLocation.Deck))
                        return Card.IsDefense();
                    if (CanUseCasterSwap())
                    {
                        if (Card.IsAttack())
                            return false;
                        if (!Bot.GetMonsters().Any(a => CanPlanAttack(a) && targets.Any(d => ProfitableSwap(a, d))))
                            return true;
                        if (!Enemy.GetMonsters().Any(d => d.IsFaceup() && Card.Attack > d.GetDefensePower()))
                            return false;
                    }
                }
            }
            return DefaultMonsterRepos();
        }

        private bool DefensiveSet()
        {
            int id = Card.IsCode(CardId.DominusPurge) ? CardId.DominusPurge :
                Card.IsCode(CardId.InfiniteImpermanence) ? CardId.InfiniteImpermanence : Card.Id;
            if (!(Card.IsCode(Rescue, Formation, Call,
                CardId.DominusPurge, CardId.InfiniteImpermanence)) || Bot.GetSpellCountWithoutField() >= 5)
                return false;
            if (Bot.HasInSpellZone(id) && !Card.IsCode(CardId.InfiniteImpermanence))
                return false;
            if (!OpeningLine() && Card.IsCode(CardId.InfiniteImpermanence) &&
                Bot.HasInSpellZone(id) && Bot.GetSpellCountWithoutField() >= 3)
                return false;
            if (Card.IsCode(CardId.InfiniteImpermanence) && OpeningLine() &&
                Bot.GetSpellCountWithoutField() == 4 && Bot.HasInHand(Formation) && !Bot.HasInSpellZone(Formation))
                return false;
            if (Card.IsCode(CardId.InfiniteImpermanence) && Bot.GetFieldCount() == 0 &&
                (Bot.Hand.All(c => c.IsCode(CardId.InfiniteImpermanence)) ||
                 Bot.Hand.Count(c => c.IsCode(CardId.InfiniteImpermanence)) >= 2 &&
                 !Bot.Hand.Any(c => c.IsCode(Rescue, Call, Formation, CardId.DominusPurge))))
                return false;
            return !Card.IsCode(Call) || Bot.GetSpellCountWithoutField() < 3;
        }

        private bool DefensiveMonsterSet()
        {
            return Bot.GetMonsterCount() == 0 && Bot.LifePoints <= 3200 && Enemy.GetMonsterCount() > 0 &&
                Card.IsCode(CardId.GhostOgreSnowRabbit, CardId.DominusteerRosepamela, Fighter, Chief);
        }

        private int[] NewSummonOrder()
        {
            return new[] { Caster, Fighter, Princess, Chief, Harpie }
                .OrderBy(id => _usedSearch.Contains(id) || Bot.HasInMonstersZone(id))
                .ThenByDescending(id => id == Princess && (_casterFusion || _mirrorFusion))
                .ThenBy(id => id == Caster && _casterFusion).ToArray();
        }

        private int[] SearchOrder()
        {
            var ids = new[] { Caster, Fighter, Chief, Harpie, Princess };
            return ids.OrderBy(id => Bot.HasInHand(id))
                .ThenBy(id => id == Fighter ? _fighterUsed : id == Chief ? _chiefUsed :
                    id == Harpie ? _harpieUsed || Bot.GetMonsterCount() == 0 : _normalUsed)
                .ThenBy(id => _usedSearch.Contains(id) || Bot.HasInMonstersZone(id))
                .ToArray();
        }

        private int[] ReinforcementOrder()
        {
            if (!_normalUsed && !_usedSearch.Contains(Caster) && !Bot.HasInHand(Caster) &&
                !Bot.HasInMonstersZone(Caster))
                return new[] { Caster, Fighter, Princess };
            return SearchOrder();
        }

        private bool ReinforcementEffect()
        {
            if (SearchLocked())
                return false;
            if (!OpeningLine())
                return true;
            if (!_normalUsed && !Bot.HasInHandOrHasInMonstersZone(Caster) && Bot.HasInDeck(Caster))
                return true;
            // Preserve this flexible search until after the available core actions.
            return !((Bot.HasInMonstersZone(Caster, true) && !_casterFusion &&
                (IdleCanActivate(Caster, CardLocation.MonsterZone) || IdleCanActivate(Chief, CardLocation.Hand) ||
                 IdleCanActivate(Mirror, CardLocation.Hand) || IdleCanActivate(Mirror, CardLocation.SpellZone))) ||
                OpeningAugustaAvailable() && IdleCanActivate(Mirror, CardLocation.Grave) ||
                OpeningLinkEngine() && (IdleCanSummonExtra(CardId.Number60DugaresTheTimeless) ||
                    Bot.HasInMonstersZone(Princess) && Bot.HasInMonstersZone(Caster) &&
                        (IdleCanSummonExtra(CardId.CherubiniEbonAngelOfTheBurningAbyss) || IdleCanSummonExtra(CardId.CrossSheep))));
        }

        private ClientCard DiscardChoice(IEnumerable<ClientCard> cards, bool rose)
        {
            bool fieldOccupied = Bot.GetFieldCount() > 0;
            bool loadMirror = !_mirrorFusion && !Bot.HasInGraveyard(Mirror) &&
                (SearchLocked() || !Bot.HasInDeck(Harpie)) &&
                !DefaultCheckWhetherBotWillBeBanished(CardType.Spell, CardLocation.Hand);
            bool recover = Bot.HasInGraveyard(Rescue) ||
                Bot.HasInHandOrInSpellZone(Formation) && !_usedSearch.Contains(Formation);
            return cards.OrderBy(c => rose && c.IsCode(CardId.DominusPurge))
                .ThenByDescending(c => _purgeHandLock && c.IsCode(CardId.AshBlossomJoyousSpring))
                .ThenByDescending(c => fieldOccupied && c.IsCode(CardId.MulcharmyFuwalos))
                .ThenByDescending(c => loadMirror && c.IsCode(Mirror))
                .ThenByDescending(c => rose && c.IsCode(CardId.DominusteerRosepamela))
                .ThenByDescending(c => Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode) > 1)
                .ThenByDescending(c => recover && c.IsCode(Fighter, Harpie) && !Bot.HasInGraveyard(c.Id))
                .ThenBy(c => c.IsCode(Caster, Chief, Call, Rescue)).FirstOrDefault();
        }

        private IEnumerable<ClientCard> FormationRevives()
        {
            return Bot.Graveyard.Concat(Bot.Banished).Where(c => c.IsCanRevive() &&
                (c.Location != CardLocation.Removed || c.IsFaceup()) &&
                c.IsCode(Caster, Chief, Fighter, Princess, Harpie, Sword, Augusta));
        }

        private int[] SpellOrder()
        {
            bool needCaster = !Bot.HasInMonstersZone(Caster, true) && !_usedSearch.Contains(Caster) && !_casterFusion &&
                (Bot.HasInDeck(Caster) || Bot.HasInHand(Caster));
            int[] spells = needCaster
                ? new[] { Rescue, Call, Mirror, Formation }
                : new[] { Call, Mirror, Formation, Rescue };
            // Preserve access to the starter unless we already have it or
            // cannot search with Call. Formation needs a worthwhile next board.
            if (Duel.Turn > 1 && (!needCaster || Bot.HasInHand(Caster) || SearchLocked()) &&
                Enemy.GetMonsters().Count(c => !PendingRemoval(c) && IsThreat(c)) >= 2 &&
                Bot.GetMonsters().Any(IsRescueEnabler) && Bot.GetMonstersInMainZone().Count < 5 &&
                FormationRevives().Any())
                spells = new[] { Formation, Call, Mirror, Rescue };
            return spells.OrderBy(id => _usedSearch.Contains(id) || Bot.HasInHandOrInSpellZone(id)).ToArray();
        }

        private ClientCard OpeningSpellChoice(ChainInfo info, IList<ClientCard> cards)
        {
            if (!OpeningLine() || !cards.All(c => c.Location == CardLocation.Deck))
                return null;
            if (info.IsActivateCode(Chief))
            {
                if (!_usedSearch.Contains(Rescue) && !Bot.HasInHandOrInSpellZone(Rescue))
                    return Pick(cards, Rescue);
                if (!Bot.HasInSpellZone(Formation))
                    return Pick(cards, Formation);
            }
            if (info.IsActivateCode(Fighter))
            {
                // Mirror is also the second Fusion effect, even when Harpie was drawn.
                if (!_mirrorFusion && !_sheepUsed && !Bot.HasInMonstersZone(CardId.CrossSheep) &&
                    !_usedSearch.Contains(Mirror) && !Bot.HasInHandOrInSpellZone(Mirror) &&
                    !Bot.HasInGraveyard(Mirror) && !SearchLocked() && Bot.HasInDeck(Harpie))
                    return Pick(cards, Mirror);
                if (!_usedSearch.Contains(Rescue) && !Bot.HasInHandOrInSpellZone(Rescue) &&
                    !Bot.HasInMonstersZone(Caster))
                    return Pick(cards, Rescue);
                if (!Bot.HasInSpellZone(Formation))
                    return Pick(cards, Formation);
            }
            if (info.IsActivateCode(Harpie))
            {
                if (!_usedSearch.Contains(Rescue) && !Bot.HasInHandOrInSpellZone(Rescue) &&
                    !Bot.HasInMonstersZone(Caster))
                    return Pick(cards, Rescue);
                if (!Bot.HasInHand(Formation) && !_usedSearch.Contains(Formation))
                    return Pick(cards, Formation);
                if (!_mirrorFusion && !_usedSearch.Contains(Mirror) && !Bot.HasInHandOrInSpellZone(Mirror) &&
                    !Bot.HasInGraveyard(Mirror) && Bot.HasInDeck(Harpie))
                    return Pick(cards, Mirror);
            }
            if (info.IsActivateCode(Princess))
            {
                // Chief may have Set a Quick-Play this turn. A hand copy is still needed.
                if (!Bot.HasInHand(Formation) && !_usedSearch.Contains(Formation))
                    return Pick(cards, Formation);
                if (!Bot.HasInHandOrInSpellZone(Call))
                    return Pick(cards, Call);
            }
            return null;
        }

        private ClientCard OpeningCasterSearch(IList<ClientCard> cards)
        {
            if (!OpeningLine())
                return null;
            // Harpie's actual backup entry already used Rescue. Merely drawing Harpie
            // alongside Caster is not a reason to abandon the Chief/Rescue main line.
            if (!_harpieUsed && Bot.HasInHand(Harpie) && !_fighterUsed && !Bot.HasInHandOrHasInMonstersZone(Fighter) &&
                Bot.HasInGraveyard(Rescue) && _usedSearch.Contains(Harpie))
                return Pick(cards, Fighter);
            if (!_chiefUsed && !Bot.HasInHandOrHasInMonstersZone(Chief) &&
                Bot.GetMonsters().All(c => c.HasSetcode(0x4)))
                return Pick(cards, Chief);
            if (!_fighterUsed && !Bot.HasInHandOrHasInMonstersZone(Fighter))
                return Pick(cards, Fighter);
            if (!_harpieUsed && !Bot.HasInHandOrHasInMonstersZone(Harpie) && !SearchLocked())
                return Pick(cards, Harpie);
            return null;
        }

        private ClientCard FormationTarget(IList<ClientCard> cards)
        {
            if (OpeningLinkEngine())
            {
                if (Bot.HasInMonstersZone(CardId.CrossSheep, true))
                {
                    if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Fusion)))
                        return Pick(cards, Fighter, Harpie, Caster, Princess, Chief);
                    return Pick(cards, Sword, Augusta);
                }
                if (Bot.HasInMonstersZone(Sword) && Bot.HasInMonstersZone(Princess) && !Bot.HasInMonstersZone(Caster))
                    return Pick(cards, Caster);
            }
            var fresh = cards.Where(c => !Bot.HasInMonstersZone(c.Id)).ToList();
            if (Duel.Player == 1)
            {
                // Augusta protects existing Amazoness resources, while Sword wants a
                // disposable tribute. Otherwise revive a fresh search/set trigger.
                if (Bot.GetMonsters().Count(IsRescueEnabler) >= 1)
                {
                    ClientCard boss = Pick(fresh, Augusta, Sword);
                    if (boss != null)
                        return boss;
                }
                return Pick(fresh.Where(c => !_usedSearch.Contains(c.Id)), Fighter, Princess, Caster, Chief, Harpie)
                    ?? Pick(fresh, Sword, Augusta) ?? Pick(cards, NewSummonOrder());
            }
            return Pick(fresh, Augusta, Sword) ?? Pick(cards, NewSummonOrder());
        }

        private ClientCard OpeningFusionTriggerTarget(IList<ClientCard> cards, bool augusta)
        {
            int preferred = augusta ? Caster : Princess;
            int alternate = augusta ? Princess : Caster;
            if (!Bot.HasInMonstersZone(preferred))
            {
                ClientCard target = Pick(cards, preferred);
                if (target != null)
                    return target;
            }
            if (!Bot.HasInMonstersZone(alternate))
            {
                ClientCard target = Pick(cards, alternate);
                if (target != null)
                    return target;
            }
            // Already have the two Level 3 Link materials; produce a missing body instead.
            return Pick(cards.Where(c => !Bot.HasInMonstersZone(c.Id)), Fighter, Chief, Harpie);
        }

        private static ClientCard Pick(IEnumerable<ClientCard> cards, params int[] order)
        {
            foreach (int id in order)
            {
                ClientCard match = cards.FirstOrDefault(c => c.IsCode(id));
                if (match != null)
                    return match;
            }
            return null;
        }

        public override IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (_swordNegateTarget != null && source != null && source.Controller == 0 &&
                source.IsCode(Sword) && min == 1 && max >= 1)
            {
                ClientCard tribute = SwordTributeTarget(cards, source);
                if (tribute != null)
                    return new List<ClientCard> { tribute };
            }
            return base.OnSelectTribute(cards, min, max, hint, cancelable);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.ZapperShrimp) &&
                _shrimpMaterials != null && (hint == HintMsg.SynchroMaterial || hint == 0) &&
                cards.All(c => c.Location == CardLocation.MonsterZone))
            {
                var remaining = _shrimpMaterials.Where(cards.Contains).Take(max).ToList();
                if (remaining.Count >= min && (remaining.Count != 0 || cancelable))
                    return remaining;
            }
            if (info == null && Duel.CurrentChain.Count == 0 && _plannedExtraMaterials != null &&
                (hint == HintMsg.LinkMaterial || hint == HintMsg.XyzMaterial || hint == HintMsg.SynchroMaterial || hint == 0) &&
                cards.All(c => c.Location == CardLocation.MonsterZone))
            {
                var remaining = _plannedExtraMaterials.Where(cards.Contains).Take(max).ToList();
                if (remaining.Count >= min && (remaining.Count != 0 || cancelable))
                    return remaining;
            }
            if (info != null && info.ActivatePlayer == 0 && _currentFusionLink == Duel.SolvingChainIndex &&
                _currentFusionTarget != 0 && (info.IsActivateCode(Caster) || info.IsActivateCode(Mirror)) &&
                (hint == HintMsg.FusionMaterial || hint == 0) &&
                cards.All(c => c.Location == CardLocation.Hand || c.Location == CardLocation.MonsterZone))
            {
                if (min == 0 && cancelable)
                    return new List<ClientCard>();
                return SelectFusionMaterials(cards, min, max);
            }
            if (cards.Count == 0 || min != 1 || max != 1 || hint == HintMsg.FusionMaterial)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            ClientCard selected = null;
            if (info == null)
            {
                ClientCard source = Duel.GetCurrentChainCard();
                if (source != null && source.Controller == 0 && source.IsCode(Sword) && _swordNegateTarget != null)
                {
                    if (hint == HintMsg.Disable)
                        selected = cards.Contains(_swordNegateTarget) ? _swordNegateTarget :
                            EnemyTarget(true, cards.Where(c => c.IsFaceup() && !c.IsDisabled()));
                    else if (hint == HintMsg.Release || hint == HintMsg.Tribute ||
                        hint == 0 && cards.All(c => c.Controller == 0 && c.Location == CardLocation.MonsterZone))
                        selected = SwordTributeTarget(cards, source);
                }
                else if (source != null && source.Controller == 0 && source.IsCode(Formation))
                    selected = FormationTarget(cards);
                else if (source != null && source.Controller == 0 && source.IsCode(Rescue) &&
                    hint == HintMsg.ReturnToHand)
                {
                    // The legal target list, not a preselection fallback, decides
                    // whether our intended opponent monster can actually be returned.
                    selected = cards.Contains(_rescueTarget) ? _rescueTarget : RescueEnemyTarget(cards) ??
                        cards.FirstOrDefault(c => c.Controller == 1) ??
                        Pick(cards.Where(c => c.Controller == 0), Chief, Harpie, Fighter, Caster, Princess);
                }
                else if (source != null && source.Controller == 0 && source.IsCode(CardId.TornadoDragon) && _tornadoTarget != null)
                {
                    if (hint == HintMsg.Destroy)
                        selected = cards.Contains(_tornadoTarget) ? _tornadoTarget :
                            TornadoTargets(cards).FirstOrDefault() ?? cards.FirstOrDefault(c => c.Controller == 1);
                    else if (hint == HintMsg.RemoveXyz || hint == HintMsg.DeattachFrom ||
                        cards.All(c => c.Location == CardLocation.Overlay))
                        selected = (!_fighterUsed && !Bot.HasInGraveyard(Fighter) && Bot.HasInGraveyard(Rescue) ? Pick(cards, Fighter) : null) ??
                            Pick(cards, Harpie, Fighter, CardId.DominusteerRosepamela) ?? cards.FirstOrDefault();
                }
            }
            else if (info.ActivatePlayer == 0)
            {
                if (info.IsActivateCode(Formation))
                    selected = cards.Where(c => c.Controller == 1)
                        .OrderBy(PendingRemoval)
                        .ThenByDescending(c => c.IsFaceup() && c.IsCode(Augusta) && !c.IsDisabled() &&
                            Enemy.GetMonsters().Any(m => m != c && m.IsFaceup() && m.HasSetcode(0x4)))
                        .ThenByDescending(c => c.IsFaceup() && c.IsFloodgate() && !c.IsDisabled())
                        .ThenByDescending(c => c.IsFaceup() && c.IsExtraCard() && !c.IsDisabled())
                        .ThenByDescending(IsThreat).ThenByDescending(c => c.Attack).FirstOrDefault();
                else if (info.IsActivateCode(Rescue))
                {
                    if (Duel.Player == 1 && info.ActivateLocation == CardLocation.Grave)
                        selected = OpponentRecoveryTarget(cards);
                    if (OpeningLine())
                    {
                        if (info.ActivateLocation == CardLocation.Grave)
                            selected = !_fighterUsed || _openingDugares || Bot.HasInMonstersZone(CardId.DragunityLordGeorgius)
                                ? Pick(cards, Fighter) : null;
                        else
                        {
                            if (!Bot.HasInMonstersZone(Caster, true))
                                selected = Pick(cards, Caster);
                            if (selected == null && !Bot.HasInMonstersZone(Fighter))
                                selected = Pick(cards, Fighter);
                            if (selected == null)
                                selected = Pick(cards.Where(c => !Bot.HasInMonstersZone(c.Id)), Princess, Chief, Harpie);
                        }
                    }
                    if (info.ActivateLocation != CardLocation.Grave)
                    {
                        var cheapSources = cards.Where(c => !StopFeedingDraws(c.Location)).ToList();
                        if (cheapSources.Count > 0 && (selected == null || !cheapSources.Contains(selected)))
                            selected = Pick(cheapSources.OrderByDescending(c => c.Location == CardLocation.Deck), NewSummonOrder());
                    }
                    selected = selected ?? Pick(cards.OrderByDescending(c => c.Location == CardLocation.Deck),
                        info.ActivateLocation == CardLocation.Grave ? SearchOrder() : NewSummonOrder());
                }
                else if (info.IsActivateCode(Sword) || info.IsActivateCode(Augusta))
                    selected = (OpeningLine() ? OpeningFusionTriggerTarget(cards, info.IsActivateCode(Augusta)) : null)
                        ?? Pick(cards, NewSummonOrder());
                else if (info.IsActivateCode(Chief) || info.IsActivateCode(Fighter) ||
                    info.IsActivateCode(Harpie) || info.IsActivateCode(Princess))
                    selected = (Duel.Player == 1 && info.IsActivateCode(Fighter) && !_usedSearch.Contains(Rescue) &&
                        !Bot.HasInSpellZone(Rescue) ? Pick(cards, Rescue) : null) ??
                        OpeningSpellChoice(info, cards) ?? Pick(cards, SpellOrder()) ?? Pick(cards, NewSummonOrder());
                else if (info.IsActivateCode(CardId.ReinforcementOfTheArmy))
                    selected = Pick(cards, ReinforcementOrder());
                else if (info.IsActivateCode(Call))
                    selected = _callDump ? Pick(cards, Caster) :
                        (Duel.Player == 1 ? OpponentRecoveryTarget(cards, true) : null) ??
                        (OpeningLine() && Bot.HasInMonstersZone(CardId.CrossSheep, true) && !_sheepUsed && !_fighterUsed
                            ? Pick(cards, Fighter) : null) ??
                        (OpeningLine() && (!Bot.HasInHand(Formation) && (Bot.HasInMonstersZone(Sword) ||
                            Bot.HasInMonstersZone(Augusta) || Bot.HasInMonstersZone(CardId.DragunityLordGeorgius)))
                            ? Pick(cards, Formation) : null) ?? Pick(cards, SearchOrder()) ?? Pick(cards, SpellOrder());
                else if (info.IsActivateCode(Caster) || info.IsActivateCode(Mirror))
                {
                    if (cards.All(c => c.Location == CardLocation.Extra))
                    {
                        bool spareSword = Bot.GetMonsters().Count(c => c.IsCode(Sword)) > 1 ||
                            Bot.GetMonsters().Any(c => c.IsCode(Sword) && c.IsDisabled()) || _swordNegate;
                        bool openingUpgrade = OpeningLinkEngine() && info.IsActivateCode(Mirror) &&
                            info.ActivateLocation == CardLocation.Grave && Bot.HasInMonstersZone(Sword) &&
                            CanBuildThreeStarPair();
                        selected = (spareSword || openingUpgrade || CanRecoverSwordAfterUpgrade()) && !Bot.HasInMonstersZone(Augusta)
                            ? Pick(cards, Augusta, Sword) : Pick(cards, Sword, Augusta);
                        if (selected != null)
                        {
                            _currentFusionTarget = selected.Id;
                            _currentFusionLink = Duel.SolvingChainIndex;
                        }
                    }
                    else if (cards.All(c => c.Location == CardLocation.Deck))
                        selected = (info.IsActivateCode(Caster) ? OpeningCasterSearch(cards) : null) ?? Pick(cards, SearchOrder());
                    else if (info.IsActivateCode(Mirror) && info.ActivateLocation != CardLocation.Grave)
                        selected = Pick(cards.Where(c => !StopFeedingDraws(c.Location))
                            .OrderByDescending(c => c.Location == CardLocation.Grave), Harpie, Fighter) ??
                            Pick(cards.OrderByDescending(c => c.Location == CardLocation.Grave), Harpie, Fighter);
                }
                else if (info.IsActivateCode(CardId.CrystronHalqifibraxPrism))
                    selected = (OpeningLine() && Bot.HasInExtra(CardId.DragunityLordGeorgius) &&
                        Bot.HasInExtra(CardId.DragunityKnightLuin) ||
                        Duel.Turn > 1 && Enemy.GetSpells().Count(IsUsefulBackrowTarget) >= 2 &&
                        EnemyTarget(true, Enemy.GetSpells().Where(IsUsefulBackrowTarget)) != null &&
                        cards.Any(c => c.IsCode(CardId.ZapperShrimp) && LowValueCost(c) != null))
                        ? Pick(cards, CardId.ZapperShrimp, CardId.DragunityKnightLuin)
                        : Pick(cards, CardId.DragunityKnightLuin, CardId.ZapperShrimp);
                else if (info.IsActivateCode(CardId.DragunityLordGeorgius))
                    selected = Pick(cards.Where(c => !StopFeedingDraws(c.Location)), CardId.DragunityKnightLuin) ??
                        Pick(cards, CardId.DragunityKnightLuin);
                else if (info.IsActivateCode(CardId.ZapperShrimp) && hint == HintMsg.SpSummon)
                {
                    selected = Pick(cards, CardId.BaronneDeFleur);
                    if (selected != null && info.RelatedCard != null)
                        _shrimpMaterials = SynchroGroups(10, info.RelatedCard, 6).FirstOrDefault(CanSpendMaterialGroup);
                }
                else if (info.IsActivateCode(CardId.Number60DugaresTheTimeless) && hint == HintMsg.SpSummon)
                    selected = Pick(cards, CardId.BaronneDeFleur, Sword, Augusta) ?? Pick(cards, NewSummonOrder());
                else if (info.IsActivateCode(CardId.Number60DugaresTheTimeless) && hint == HintMsg.Target)
                    selected = cards.Contains(_dugaresBoostTarget) ? _dugaresBoostTarget :
                        ChooseDugaresBoost(cards) ?? cards.Where(CanPlanAttack).OrderByDescending(c => c.Attack).FirstOrDefault();
                else if (hint == HintMsg.Discard && info.IsActivateCode(CardId.Number60DugaresTheTimeless))
                    selected = (OpeningLine() && _openingDugares && CanLoadMirrorWithDugares() ? Pick(cards, Mirror) : null)
                        ?? (OpeningLine() && _openingDugares && !HasRevivalTuner() &&
                        !Bot.HasInDeck(CherubiniTuners) ? cards.Where(IsRevivalTuner).OrderBy(TunerPriority).FirstOrDefault() : null)
                        ?? (_purgeHandLock ? Pick(cards, CardId.AshBlossomJoyousSpring) : null)
                        ?? (OpeningLine() && Bot.GetFieldCount() > 0 ? Pick(cards, CardId.MulcharmyFuwalos) : null)
                        ?? (OpeningLine() && _openingDugares && Bot.Hand.Count(c => c.IsCode(CardId.InfiniteImpermanence,
                            CardId.EffectVeiler)) >= 2 ? Pick(cards, CardId.NibiruThePrimalBeing) : null)
                        ?? DiscardChoice(cards, false);
                else if (info.IsActivateCode(CardId.CrossSheep) && hint == HintMsg.SpSummon)
                    selected = (OpeningLine() && Bot.HasInExtra(CardId.CrystronHalqifibraxPrism)
                        ? cards.Where(IsRevivalTuner).OrderBy(TunerPriority).FirstOrDefault() : null)
                        ?? Pick(cards, NewSummonOrder()) ?? Pick(cards, CardId.DominusteerRosepamela);
                else if (info.IsActivateCode(CardId.DominusteerRosepamela))
                {
                    if (info.ActivateLocation == CardLocation.Hand && hint == HintMsg.AddToHand)
                        selected = Pick(cards, CardId.DominusPurge);
                    else if (hint == HintMsg.Discard && cards.All(c => c.Location == CardLocation.Hand))
                        selected = DiscardChoice(cards, true);
                    else if (hint == HintMsg.Set)
                        selected = Pick(cards.OrderByDescending(c => c.Location == CardLocation.Grave), CardId.DominusPurge);
                }
            }
            if (selected != null)
                return new List<ClientCard> { selected };
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override IList<ClientCard> OnSelectFusionMaterial(IList<ClientCard> cards, int min, int max)
        {
            if (min < 1 || cards.Count < min)
                return base.OnSelectFusionMaterial(cards, min, max);
            return SelectFusionMaterials(cards, min, max);
        }

        public override IList<ClientCard> OnSelectSum(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, int hint, bool exactEqual)
        {
            if (hint == HintMsg.SynchroMaterial)
            {
                ChainInfo info = Duel.GetCurrentSolvingChainInfo();
                IList<ClientCard> plan = info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.ZapperShrimp)
                    ? _shrimpMaterials : info == null && Duel.CurrentChain.Count == 0 ? _plannedExtraMaterials : null;
                if (plan != null)
                {
                    // Use the core's OpParam values (including alternate levels),
                    // not the earlier estimate of each monster's printed Level.
                    var preferred = cards.Where(plan.Contains).ToList();
                    var result = AI.FindSumSelection(preferred, mandatoryCards, sum, min, max, exactEqual);
                    if (result != null)
                        return result;
                    var spare = SpareMaterials().ToList();
                    result = AI.FindSumSelection(cards.Where(spare.Contains).OrderBy(MaterialCost).ToList(),
                        mandatoryCards, sum, min, max, exactEqual);
                    if (result != null)
                        return result;
                }
            }
            return base.OnSelectSum(cards, mandatoryCards, sum, min, max, hint, exactEqual);
        }

        private IList<ClientCard> SelectFusionMaterials(IList<ClientCard> cards, int min, int max)
        {
            if (OpeningLine() && _currentFusionTarget == Sword)
                return cards.OrderBy(c => c.IsCode(Caster) ? 0 :
                    c.IsCode(Chief) && c.Location == CardLocation.Hand && _chiefUsed ? 1 :
                    c.IsCode(Fighter) && c.Location == CardLocation.Hand ? 2 :
                    c.IsCode(Chief, Fighter) ? 3 : 4)
                    .ThenBy(c => c.Location != CardLocation.Hand).ThenBy(c => c.IsCode(Princess)).Take(min).ToList();
            if (OpeningLine() && _currentFusionTarget == Augusta)
                return cards.OrderBy(c => c.IsCode(Sword) ? 0 :
                    c.IsCode(Fighter, Chief) ? 1 : c.IsCode(Caster) ? 2 : 3)
                    .ThenBy(c => c.Location != CardLocation.Hand).Take(min).ToList();
            return cards.OrderBy(c => c.IsCode(Augusta) ? 3 :
                    c.IsCode(Sword) ? c.IsDisabled() ? 0 : 2 : 1)
                .ThenByDescending(c => c.IsDisabled() || _usedSearch.Contains(c.Id))
                .ThenBy(c => c.Location == CardLocation.Hand).ThenBy(c => c.Attack).Take(min).ToList();
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (!AI.HaveSelectedPosition() && positions.Contains(CardPosition.FaceUpDefence) &&
                (cardId == CardId.PrimalBeingToken || (Duel.Turn == 1 || Duel.Player == 1) &&
                 (cardId == Caster || cardId == Harpie || cardId == Princess || cardId == Fighter ||
                  cardId == CardId.Number60DugaresTheTimeless || cardId == CardId.ZapperShrimp)))
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }

        public override int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            if (player == 0 && location == CardLocation.MonsterZone && OpeningLine())
            {
                // The Sheep arrows must point to a Fusion monster and one other free zone.
                // Its trigger can revive the tuner when Fighter (or another body) enters that free zone.
                ClientCard sheep = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.CrossSheep) && c.IsFaceup() && !c.IsDisabled());
                if (sheep != null && !_sheepUsed && (available & sheep.GetLinkedZones() & 0x1f) != 0)
                    return available & sheep.GetLinkedZones() & 0x1f;
                if (_plannedExtraSummon != 0 && (available & 0x60) != 0 &&
                    (_plannedExtraSummon == CardId.CrossSheep ||
                     _plannedExtraSummon == CardId.CherubiniEbonAngelOfTheBurningAbyss ||
                     _plannedExtraSummon == CardId.CrystronHalqifibraxPrism ||
                     _plannedExtraSummon == CardId.DragunityLordGeorgius))
                {
                    bool fusionLeft = Bot.GetMonsters().Any(c => c.IsFaceup() &&
                        c.HasType(CardType.Fusion) && c.Sequence == 0);
                    bool fusionRight = Bot.GetMonsters().Any(c => c.IsFaceup() &&
                        c.HasType(CardType.Fusion) && c.Sequence == 4);
                    int preferred = fusionRight && !fusionLeft ? 6 : 5;
                    if ((available & (1 << preferred)) != 0)
                        return 1 << preferred;
                    return available & 0x60;
                }
                int id = _currentFusionTarget != 0 ? _currentFusionTarget : cardId;
                int[] order = id == Sword || id == Augusta ? new[] { 0, 4, 2, 1, 3 } : new[] { 1, 3, 2, 0, 4 };
                foreach (int seq in order)
                    if ((available & (1 << seq)) != 0)
                        return 1 << seq;
            }
            if (player == 0 && location == CardLocation.SpellZone && (available & 0x1f) != 0)
            {
                NamedCard data = NamedCard.Get(cardId);
                bool imperm = cardId == CardId.InfiniteImpermanence || data != null && data.Alias == CardId.InfiniteImpermanence;
                // Prefer a live enemy column for Imperm; keep our Quick-Plays out of that column when possible.
                int column = Enumerable.Range(0, 5).Where(i => (available & (1 << i)) != 0)
                    .OrderBy(i => infiniteImpermanenceNegatedColumns.Contains(i))
                    .ThenByDescending(i => imperm ? Enemy.SpellZone[4 - i] != null : Enemy.SpellZone[4 - i] == null)
                    .ThenBy(i => Bot.GetColumnCount(i)).First();
                return 1 << column;
            }
            if (player == 0 && location == CardLocation.MonsterZone && !_sheepUsed &&
                (cardId == Sword || cardId == Augusta || NamedCard.Get(cardId)?.HasType(CardType.Synchro | CardType.Xyz) == true))
            {
                ClientCard sheep = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.CrossSheep) &&
                    c.IsFaceup() && !c.IsDisabled());
                if (sheep != null && (available & sheep.GetLinkedZones() & 0x1f) != 0)
                {
                    int other = available & ~sheep.GetLinkedZones() & 0x1f;
                    if (cardId != Sword && cardId != Augusta && other != 0 && ReserveSheepRevival(sheep.GetLinkedZones()))
                        return other;
                    return available & sheep.GetLinkedZones() & 0x1f;
                }
            }
            return base.OnSelectPlace(cardId, player, location, available);
        }

        public override int OnSelectOption(IList<int> options)
        {
            foreach (int offset in new[] { _dugaresOption, 0, 1, 2 }.Distinct())
            {
                int xyzOption = options.IndexOf(Util.GetStringId(CardId.Number60DugaresTheTimeless, offset));
                if (xyzOption >= 0)
                    return xyzOption;
            }
            if (options.Contains(1190) && options.Contains(1191))
                return options.IndexOf(_callDump ? 1191 : 1190);
            int skip = options.IndexOf(Util.GetStringId(Formation, 4));
            if (skip < 0)
                return base.OnSelectOption(options);
            var remaining = Enemy.GetMonsters().Where(c => !PendingRemoval(c)).ToList();
            if (Enemy.GetMonsterCount() > 0 && remaining.Count == 0)
                return skip;
            // Steal a key material instead of sending a small engine to the GY.
            // Recheck space after the revival, before committing to control.
            ClientCard protector = remaining.FirstOrDefault(c => c.IsFaceup() && c.IsCode(Augusta) && !c.IsDisabled());
            var vulnerable = remaining.Where(c => protector == null || c == protector ||
                !c.IsFaceup() || !c.HasSetcode(0x4)).ToList();
            bool space = Bot.GetMonstersInMainZone().Count < 5;
            int[] order = !space ? new[] { 3, 1, 4 } :
                vulnerable.Count(IsThreat) >= 2 || vulnerable.Count >= 4
                ? new[] { 3, 2, 1, 4 } : new[] { 2, 3, 1, 4 };
            foreach (int offset in order)
            {
                int index = options.IndexOf(Util.GetStringId(Formation, offset));
                if (index >= 0)
                    return index;
            }
            return base.OnSelectOption(options);
        }

        public override bool OnSelectYesNo(int desc)
        {
            if (desc == Util.GetStringId(Mirror, 2))
                return !StopFeedingDraws(CardLocation.Hand) && Bot.Hand.Any(c => c.IsCode(Harpie, Fighter)) ||
                    !StopFeedingDraws(CardLocation.Grave) && Bot.Graveyard.Any(c => c.IsCode(Harpie, Fighter) && c.IsCanRevive());
            return base.OnSelectYesNo(desc);
        }
    }
}
