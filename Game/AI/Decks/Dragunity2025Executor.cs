using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper;
using YGOSharp.OCGWrapper.Enums;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using WindBot.Game.AI.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Dragunity2025", "AI_Dragunity2025")]
    class Dragunity2025Executor : DefaultExecutor
    {
        public class CardId
        {
            public const int ShiinaTwinTempestsOfCelestialThunder = 12197223;
            public const int TempestDragonRulerOfStorms = 89399912;
            public const int BystialMagnamhut = 33854624;
            public const int DragunityLegatus = 89172051;
            public const int BlackwingZephyrosTheElite = 14785765;
            public const int DragunityQuirinus = 71645463;
            public const int MulcharmyFuwalos = 42141493;
            public const int MulcharmyPurulia = 84192580;
            public const int AshBlossomJoyousSpring = 14558127;
            public const int GhostBelleHauntedMansion = 73642296;
            public const int DragunityFalchion = 8039562;
            public const int DragunityRemus = 26577155;
            public const int DragunityPhalanx = 59755122;
            public const int MaxxC = 23434538;
            public const int Terraforming = 73628505;
            public const int GoldSarcophagus = 75500286;
            public const int ForbiddenCrown = 98829635;
            public const int DragunityDivineLance = 60004971;
            public const int DragunityDivineWind = 7917970;
            public const int DragonRavine = 62265044;
            public const int InfiniteImpermanence = 10045474;
            public const int DragunityOubliette = 51849216;
            public const int UltimayaTzolkin = 1686814;
            public const int DragunityKnightAscalon = 48891960;
            public const int DragunityKnightAreadbhair = 88234821;
            public const int BorreloadSavageDragon = 27548199;
            public const int CrystalWingSynchroDragon = 50954680;
            public const int DragunityKnightGaeDearg = 34116027;
            public const int MannadiumTrisukta = 21368273;
            public const int DragunityKnightVajrayana = 21249921;
            public const int DragunityKnightLuin = 12496261;
            public const int DragunityLordGeorgius = 70522875;
            public const int CrystronHalqifibraxPrism = 65400671;
            public const int PrismToken = 65400672;
            public const int DragunityKnightRomulus = 11969228;
            public const int HieraticSealOfTheHeavenlySpheres = 24361622;
            public const int GuardragonPisty = 13143275;
            public const int StrikerDragon = 73539069;
            public const int MagicianOfDarkChaosBlackChaos = 44001993;
            public const int AmazonessSwordMaster = 90139089;
            public const int RadiantTyphoonVortex = 53927851;
            public const int TotemBird = 71068247;
            public const int BaronneDeFleur = 84815190;
            public const int RadiantTyphoonMandate = 53813120;
            public const int MindShuffle = 24749710;
        }

        private const int Shiina = CardId.ShiinaTwinTempestsOfCelestialThunder;
        private const int Tempest = CardId.TempestDragonRulerOfStorms;
        private const int Magnamhut = CardId.BystialMagnamhut;
        private const int Legatus = CardId.DragunityLegatus;
        private const int Zephyros = CardId.BlackwingZephyrosTheElite;
        private const int Quirinus = CardId.DragunityQuirinus;
        private const int Falchion = CardId.DragunityFalchion;
        private const int Remus = CardId.DragunityRemus;
        private const int Phalanx = CardId.DragunityPhalanx;
        private const int DivineLance = CardId.DragunityDivineLance;
        private const int DivineWind = CardId.DragunityDivineWind;
        private const int Ravine = CardId.DragonRavine;
        private const int Oubliette = CardId.DragunityOubliette;
        private const int Tzolkin = CardId.UltimayaTzolkin;
        private const int Ascalon = CardId.DragunityKnightAscalon;
        private const int Areadbhair = CardId.DragunityKnightAreadbhair;
        private const int Savage = CardId.BorreloadSavageDragon;
        private const int CrystalWing = CardId.CrystalWingSynchroDragon;
        private const int GaeDearg = CardId.DragunityKnightGaeDearg;
        private const int Trisukta = CardId.MannadiumTrisukta;
        private const int Vajrayana = CardId.DragunityKnightVajrayana;
        private const int Luin = CardId.DragunityKnightLuin;
        private const int Georgius = CardId.DragunityLordGeorgius;
        private const int Prism = CardId.CrystronHalqifibraxPrism;
        private const int Romulus = CardId.DragunityKnightRomulus;
        private const int HieraticSeal = CardId.HieraticSealOfTheHeavenlySpheres;
        private const int Pisty = CardId.GuardragonPisty;
        private const int Striker = CardId.StrikerDragon;
        private const int ForbiddenCrown = CardId.ForbiddenCrown;
        private const int GoldSarc = CardId.GoldSarcophagus;
        private const int Terraforming = CardId.Terraforming;

        private const int DragunitySetcode = 0x29;
        private static readonly int[] TzolkinSetOrder =
        {
            Oubliette, CardId.InfiniteImpermanence, ForbiddenCrown, DivineLance, GoldSarc, Terraforming
        };

        private static readonly HashSet<int> NotToNegateIds = new HashSet<int>
        {
            _CardId.UpstartGoblin,
            _CardId.CyberEmergency,
            _CardId.TheAgentOfCreationVenus,
            _CardId.MacroCosmos
        };

        // Turn flags
        private bool _normalUsed;
        private bool _quirinusSearchUsed;
        private bool _quirinusBounceUsed;
        private bool _falchionEquipUsed;
        private bool _falchionBanishUsed;
        private bool _remusSearchUsed;
        private bool _remusReviveUsed;
        private bool _dragonExtraLock;
        private bool _legatusSummonUsed;
        private bool _legatusDestroyUsed;
        private bool _divineLanceEquipUsed;
        private bool _divineWindUsed;
        private bool _romulusSearchUsed;
        private bool _romulusHandSummonUsed;
        private bool _trisuktaReviveUsed;
        private bool _prismSummonUsed;
        private bool _prismTokenUsed;
        private bool _luinEquipUsed;
        private bool _luinReequipUsed;
        private bool _pistyUsed;
        private bool _georgiusSummonUsed;
        private bool _georgiusNegateUsed;
        private bool _gaeDeargUsed;
        private bool _tzolkinUsed;
        private bool _crystalWingNegateUsed;
        private bool _savageNegateUsed;
        // ClientCard does not expose counters. Estimate from the observed equip and paid costs.
        private int _savageCounters;
        private bool _areadbhairNegateUsed;
        private bool _hieraticBounceUsed;
        private bool _magnamhutSummonUsed;
        private bool _magnamhutSearchPending;
        private bool _tempestUsed;
        private bool _shiinaUsed;
        private bool _forbiddenCrownUsed;
        private bool _oublietteUsed;
        private bool _ravineActivatedOnce;
        private bool _enemySwordNegateUsed;
        private bool _enemyVortexNegateUsed;
        private bool _enemyBaronneNegateUsed;
        private readonly HashSet<ClientCard> _spentFieldNegates = new HashSet<ClientCard>();
        private ClientCard _interruptedRavine;
        private bool _ownMaxxC;
        private bool _ownFuwalos;
        private bool _ownPurulia;
        private int _summonsIntoMaxxC;
        private int _summonsIntoFuwalos;
        private int _summonsIntoPurulia;
        private int _summonsIntoNyalus;
        private ClientCard _pendingPuruliaNormal;

        // Duel-long flag
        private bool _zephyrosUsedInDuel;

        // Short-lived selection context
        private int _plannedExtraSummon;
        private IList<ClientCard> _plannedExtraMaterials;
        private int _ravineMode; // 1 = search Dragunity, 2 = send Dragon
        private int _ravineSearchId;
        private int _gaeDeargTargetId;
        private ClientCard _pendingTarget;
        private ClientCard _pendingCost;
        private ClientCard _pendingCrownTarget;
        private ClientCard _plannedCrownTarget;
        private readonly HashSet<ClientCard> _crownedMonsters = new HashSet<ClientCard>();
        private readonly HashSet<int> _coveredLinks = new HashSet<int>();
        private MainPhase _lastNonIdleMainPhase;

        public Dragunity2025Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // 1. Narrow negates and urgent opponent-turn responses first (preserve omni-negates).
            AddExecutor(ExecutorType.Activate, Oubliette, OublietteEffect);
            AddExecutor(ExecutorType.Activate, Georgius, GeorgiusNegateEffect);
            AddExecutor(ExecutorType.Activate, Areadbhair, AreadbhairEffect);
            AddExecutor(ExecutorType.Activate, CrystalWing, CrystalWingEffect);
            AddExecutor(ExecutorType.Activate, CardId.AshBlossomJoyousSpring, AshEffect);
            AddExecutor(ExecutorType.Activate, CardId.GhostBelleHauntedMansion, BelleEffect);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, () => !_ownFuwalos && !_ownPurulia && DefaultMaxxC());
            AddExecutor(ExecutorType.Activate, CardId.MulcharmyFuwalos, FuwalosEffect);
            AddExecutor(ExecutorType.Activate, CardId.MulcharmyPurulia, PuruliaEffect);
            AddExecutor(ExecutorType.Activate, CardId.InfiniteImpermanence, ImpermanenceEffect);
            AddExecutor(ExecutorType.Activate, ForbiddenCrown, ForbiddenCrownEffect);
            AddExecutor(ExecutorType.Activate, Savage, SavageNegateEffect);
            AddExecutor(ExecutorType.Activate, HieraticSeal, HieraticSealEffect);
            AddExecutor(ExecutorType.Activate, Magnamhut, MagnamhutEffect);
            AddExecutor(ExecutorType.Activate, Shiina, ShiinaEffect);

            // 2. Mandatory / summon / GY trigger effects (must resolve immediately).
            AddExecutor(ExecutorType.Activate, Tempest, TempestBanishedEffect);
            AddExecutor(ExecutorType.Activate, Luin, LuinEffect);
            AddExecutor(ExecutorType.Activate, Quirinus, QuirinusSearchEffect);
            AddExecutor(ExecutorType.Activate, Trisukta, TrisuktaEffect);
            AddExecutor(ExecutorType.Activate, Romulus, RomulusEffect);
            AddExecutor(ExecutorType.Activate, Prism, PrismEffect);
            AddExecutor(ExecutorType.Activate, Georgius, GeorgiusSummonEffect);
            AddExecutor(ExecutorType.Activate, Tzolkin, TzolkinEffect);
            AddExecutor(ExecutorType.Activate, Vajrayana, VajrayanaEquipEffect);
            AddExecutor(ExecutorType.Activate, Savage, SavageEquipEffect);
            AddExecutor(ExecutorType.Activate, Ascalon, AscalonFloatEffect);

            // Against a Set backrow, try to retain lethal even if our largest attack fails.
            AddExecutor(ExecutorType.Activate, Tempest, () => Card.Location == CardLocation.Grave &&
                NeedsDirectAttackBackup() && TempestSelfSummonEffect());
            AddExecutor(ExecutorType.SpSummon, Savage, () => NeedsDirectAttackBackup() && SavageSummon(true));
            // Do not turn a winning board into more materials. Recheck after every action.
            AddExecutor(ExecutorType.GoToBattlePhase, HasLethalOnBoard);
            AddExecutor(ExecutorType.Repos, RepositionForLethal);
            AddExecutor(ExecutorType.Activate, Vajrayana, () => VajrayanaBoostEffect(true));

            // Under Maxx "C", take a live stop board before spending the pair on an extender.
            AddExecutor(ExecutorType.SpSummon, HieraticSeal, () => MaxxCOpening() && HieraticSealFallbackSummon());
            AddExecutor(ExecutorType.SpSummon, GaeDearg, () => MaxxCOpening() &&
                Bot.HasInHandOrInSpellZone(Oubliette) && GaeDeargFallbackSummon());
            AddExecutor(ExecutorType.Activate, Remus, () => MaxxCOpening() && Card.Location == CardLocation.Grave &&
                Bot.HasInHandOrInSpellZone(Oubliette) && Bot.HasInMonstersZone(Quirinus) &&
                Bot.HasInExtra(GaeDearg) && RemusGraveSummonEffect());

            // 3. Tzolkin trigger: if Tzolkin is on field and unused, Set a Spell/Trap before linking it away.
            foreach (int id in TzolkinSetOrder)
                AddExecutor(ExecutorType.SpellSet, id, TzolkinTriggerSet);
            // Cash in the Lv6 pair before a newly searched Remus/Ravine spends the last Set.
            AddExecutor(ExecutorType.SpSummon, Tzolkin, () => Duel.Turn == 1 && _gaeDeargUsed &&
                Bot.HasInMonstersZone(Luin) && Bot.HasInMonstersZone(GaeDearg) && TzolkinSummon());

            // Remove a live monster lock before spending a monster effect on incidental backrow.
            AddExecutor(ExecutorType.Activate, Ascalon, () => Duel.Turn > 1 && AscalonBanishEffect(true));
            AddExecutor(ExecutorType.Activate, Falchion, () => FalchionBanishRemovalEffect(true));
            // Use an existing Legatus before Quirinus picks up the equipment.
            AddExecutor(ExecutorType.Activate, Legatus, LegatusBackrowDestroyEffect);
            AddExecutor(ExecutorType.Activate, Legatus, () => Card.Location == CardLocation.Hand &&
                LegatusTarget(true) != null && LegatusSpecialSummonEffect());
            AddExecutor(ExecutorType.Activate, Ascalon, () => AscalonBanishEffect(false));

            // 4. Starter spells & searchers.
            // Make Quirinus the first add, before Droll can strand a redundant field search.
            AddExecutor(ExecutorType.Activate, Ravine, () => Duel.Turn > 1 && !_normalUsed &&
                !_quirinusSearchUsed && !SearchLocked() && Bot.HasInHand(Remus) && Bot.HasInDeck(Quirinus) &&
                !Bot.HasInHandOrHasInMonstersZone(Quirinus) &&
                (RavineFieldActivateEffect() || ActivateDescription == Util.GetStringId(Ravine, 1) && RavineIgnitionEffect()));
            AddExecutor(ExecutorType.Activate, Terraforming, TerraformingEffect);
            AddExecutor(ExecutorType.Activate, GoldSarc, GoldSarcEffect);
            AddExecutor(ExecutorType.Activate, Remus, RemusHandSearchEffect);
            AddExecutor(ExecutorType.Activate, Tempest, TempestHandSearchEffect);
            AddExecutor(ExecutorType.Activate, Ravine, RavineFieldActivateEffect);
            AddExecutor(ExecutorType.Activate, Ravine, RavineIgnitionEffect);
            AddExecutor(ExecutorType.Summon, Quirinus, () => MaxxCOpening() && QuirinusNormalSummon());
            AddExecutor(ExecutorType.Activate, DivineWind, DivineWindFieldActivateEffect);
            AddExecutor(ExecutorType.Activate, DivineWind, DivineWindIgnitionEffect);

            // 5. Core Quirinus / Equip / Tuner engine (before Remus GY lock).
            AddExecutor(ExecutorType.Summon, Quirinus, QuirinusNormalSummon);
            AddExecutor(ExecutorType.Activate, DivineLance, DivineLanceActivateEffect);
            AddExecutor(ExecutorType.Activate, DivineLance, DivineLanceEquipEffect);
            AddExecutor(ExecutorType.Activate, Quirinus, QuirinusBounceEffect);
            AddExecutor(ExecutorType.Activate, Falchion, () => FalchionBanishRemovalEffect(false));
            AddExecutor(ExecutorType.SpSummon, Striker, StrikerCoreSummon);
            AddExecutor(ExecutorType.Activate, Falchion, FalchionEquipEffect);
            AddExecutor(ExecutorType.Activate, Phalanx, PhalanxSpecialSummonEffect);
            AddExecutor(ExecutorType.SpSummon, HieraticSeal, () =>
                Duel.Turn == 1 && _summonsIntoFuwalos == 1 && GetAvailableDisruptionCount() == 0 &&
                !StopFeedingDraws() && HieraticSealFallbackSummon());
            // Divine Wind can supply both Lv4 + Lv2 without using the Normal Summon.
            // Add the third body for Romulus before committing the pair to Gae Dearg.
            AddExecutor(ExecutorType.Summon, Falchion, NormalForTrisuktaBridge);
            AddExecutor(ExecutorType.Summon, Phalanx, NormalForTrisuktaBridge);
            AddExecutor(ExecutorType.SpSummon, Trisukta, TrisuktaSummon);
            AddExecutor(ExecutorType.SpSummon, Romulus, RomulusCoreSummon);
            AddExecutor(ExecutorType.SpSummon, Prism, PrismCoreSummon);
            AddExecutor(ExecutorType.SpSummon, Pisty, PistyCoreSummon);
            AddExecutor(ExecutorType.Activate, Pisty, PistyEffect);
            AddExecutor(ExecutorType.SpSummon, Georgius, GeorgiusCoreSummon);
            AddExecutor(ExecutorType.Activate, GaeDearg, GaeDeargEffect);
            AddExecutor(ExecutorType.SpSummon, Tzolkin, TzolkinSummon);
            AddExecutor(ExecutorType.SpSummon, HieraticSeal, HieraticSealCoreSummon);

            // 6. Going-second board breaking & late-stage extensions (after Prism/Trisukta or fallback).
            AddExecutor(ExecutorType.Activate, Zephyros, ZephyrosEffect);
            AddExecutor(ExecutorType.Activate, Legatus, LegatusSpecialSummonEffect);
            AddExecutor(ExecutorType.Activate, Remus, RemusGraveSummonEffect);
            AddExecutor(ExecutorType.SpSummon, Ascalon, AscalonSummon);
            AddExecutor(ExecutorType.SpSummon, Vajrayana, VajrayanaSummon);
            AddExecutor(ExecutorType.SpSummon, Savage, () => SavageSummon(false));
            AddExecutor(ExecutorType.SpSummon, CrystalWing, CrystalWingSummon);
            AddExecutor(ExecutorType.SpSummon, Areadbhair, AreadbhairSummon);
            AddExecutor(ExecutorType.SpSummon, GaeDearg, GaeDeargFallbackSummon);

            // 7. Backup Normal Summons / Extenders when Quirinus wasn't drawn or was interrupted.
            AddExecutor(ExecutorType.Summon, Phalanx, FallbackNormalSummon);
            AddExecutor(ExecutorType.Summon, Falchion, FallbackNormalSummon);
            AddExecutor(ExecutorType.Summon, Remus, FallbackNormalSummon);
            AddExecutor(ExecutorType.Summon, Legatus, FallbackNormalSummon);
            AddExecutor(ExecutorType.Summon, Zephyros, FallbackNormalSummon);
            AddExecutor(ExecutorType.Activate, Tempest, TempestSelfSummonEffect);
            AddExecutor(ExecutorType.SpSummon, Striker, StrikerFallbackSummon);
            AddExecutor(ExecutorType.SpSummon, Romulus, RomulusFallbackSummon);
            AddExecutor(ExecutorType.SpSummon, Prism, PrismFallbackSummon);
            AddExecutor(ExecutorType.SpSummon, Georgius, GeorgiusFallbackSummon);
            AddExecutor(ExecutorType.SpSummon, HieraticSeal, HieraticSealFallbackSummon);

            // 8. Battle boost, defensive sets, repos.
            AddExecutor(ExecutorType.Activate, Vajrayana, () => VajrayanaBoostEffect(false));
            foreach (int id in new[] { Oubliette, CardId.InfiniteImpermanence, ForbiddenCrown })
                AddExecutor(ExecutorType.SpellSet, id, DefensiveSet);
            AddExecutor(ExecutorType.MonsterSet, DefensiveMonsterSet);
            AddExecutor(ExecutorType.Repos, DragunityRepos);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (previousLocation == (int)CardLocation.MonsterZone && currentLocation != previousLocation)
            {
                _crownedMonsters.Remove(card);
                _spentFieldNegates.Remove(card);
            }
            if (card == null || previousControler != 0 || previousLocation != (int)CardLocation.MonsterZone ||
                currentLocation == (int)CardLocation.MonsterZone)
                return;
            if (card.Id == Savage)
                _savageCounters = 0;
            if (card.Id == GaeDearg)
                _gaeDeargUsed = false;
            if (card.Id == CrystalWing)
                _crystalWingNegateUsed = false;
        }

        public override void OnPosChange(ClientCard card, int previousPosition, int currentPosition)
        {
            base.OnPosChange(card, previousPosition, currentPosition);
            if ((currentPosition & (int)CardPosition.FaceDown) != 0)
                _spentFieldNegates.Remove(card);
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _normalUsed = false;
            _quirinusSearchUsed = _quirinusBounceUsed = false;
            _falchionEquipUsed = _falchionBanishUsed = false;
            _remusSearchUsed = _remusReviveUsed = _dragonExtraLock = false;
            _legatusSummonUsed = _legatusDestroyUsed = false;
            _divineLanceEquipUsed = _divineWindUsed = false;
            _romulusSearchUsed = _romulusHandSummonUsed = false;
            _trisuktaReviveUsed = _prismSummonUsed = _prismTokenUsed = false;
            _luinEquipUsed = _luinReequipUsed = false;
            _pistyUsed = _georgiusSummonUsed = _georgiusNegateUsed = false;
            _gaeDeargUsed = _tzolkinUsed = false;
            _crystalWingNegateUsed = _savageNegateUsed = _areadbhairNegateUsed = false;
            _hieraticBounceUsed = false;
            _magnamhutSummonUsed = _tempestUsed = _shiinaUsed = false;
            _forbiddenCrownUsed = _oublietteUsed = false;
            _ravineActivatedOnce = false;
            _enemySwordNegateUsed = _enemyVortexNegateUsed = _enemyBaronneNegateUsed = false;
            // Crystal Wing refreshes each turn; Baronne must leave the field or be flipped down.
            _spentFieldNegates.RemoveWhere(c => c.Id != CardId.BaronneDeFleur);
            _interruptedRavine = null;
            _ownMaxxC = _ownFuwalos = _ownPurulia = false;
            _summonsIntoMaxxC = _summonsIntoFuwalos = _summonsIntoPurulia = _summonsIntoNyalus = 0;
            _pendingPuruliaNormal = null;
            _plannedExtraSummon = 0;
            _plannedExtraMaterials = null;
            _ravineMode = _ravineSearchId = 0;
            _magnamhutSearchPending = false;
            _gaeDeargTargetId = 0;
            _pendingTarget = _pendingCost = _pendingCrownTarget = null;
            _crownedMonsters.Clear();
            _coveredLinks.Clear();
            _lastNonIdleMainPhase = Duel.MainPhase;
            if (Duel.Turn <= 1)
                _zephyrosUsedInDuel = false;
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

        private void ConfirmPuruliaNormalSummon()
        {
            if (_pendingPuruliaNormal != null && Duel.LastSummonedCards.Contains(_pendingPuruliaNormal))
            {
                _summonsIntoPurulia++;
                _pendingPuruliaNormal = null;
            }
        }

        public override void OnSpSummoning()
        {
            _lastNonIdleMainPhase = Duel.MainPhase;
            _pendingPuruliaNormal = null;
            _plannedExtraSummon = 0;
            _plannedExtraMaterials = null;
            base.OnSpSummoning();
        }

        public override void OnSpSummoned()
        {
            base.OnSpSummoned();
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

        public override void OnSelectChain(IList<ClientCard> cards)
        {
            ConfirmPuruliaNormalSummon();
            _lastNonIdleMainPhase = Duel.MainPhase;
            base.OnSelectChain(cards);
        }

        public override void OnChaining(int player, ClientCard card)
        {
            ConfirmPuruliaNormalSummon();
            _lastNonIdleMainPhase = Duel.MainPhase;
            base.OnChaining(player, card);
            if (player != 0 || card == null)
                return;

            CardLocation loc = Duel.LastChainLocation;
            if (card.IsCode(Quirinus) && loc == CardLocation.MonsterZone)
            {
                if (Duel.LastSummonPlayer == 0 && Duel.LastSummonedCards.Contains(card))
                    _quirinusSearchUsed = true;
                else if (Duel.Player == 0 && Duel.CurrentChain.Count == 0)
                    _quirinusBounceUsed = true;
            }
            if (card.IsCode(Romulus) && loc == CardLocation.MonsterZone)
            {
                if (Duel.LastSummonPlayer == 0 && Duel.LastSummonedCards.Contains(card))
                    _romulusSearchUsed = true;
                else
                    _romulusHandSummonUsed = true;
            }
            if (card.IsCode(Prism) && loc == CardLocation.MonsterZone)
            {
                if (Duel.Player == 1)
                    _prismTokenUsed = true;
                else
                    _prismSummonUsed = true;
            }
            if (card.IsCode(HieraticSeal) && loc == CardLocation.MonsterZone)
                _hieraticBounceUsed = true;
            if (card.IsCode(Remus) && loc == CardLocation.Hand)
                _remusSearchUsed = true;
            if (card.IsCode(Remus) && loc == CardLocation.Grave)
                _remusReviveUsed = true;
            if (card.IsCode(Falchion) && (loc == CardLocation.Hand || loc == CardLocation.Grave))
                _falchionEquipUsed = true;
            if (card.IsCode(Falchion) && loc == CardLocation.SpellZone)
                _falchionBanishUsed = true;
            if (card.IsCode(Legatus) && loc == CardLocation.Hand)
                _legatusSummonUsed = true;
            if (card.IsCode(Legatus) && loc == CardLocation.MonsterZone)
                _legatusDestroyUsed = true;
            if (card.IsCode(Zephyros) && loc == CardLocation.Grave)
                _zephyrosUsedInDuel = true;
            if (card.IsCode(DivineLance) && loc == CardLocation.SpellZone && card.EquipTarget != null)
                _divineLanceEquipUsed = true;
            if (card.IsCode(Trisukta) && loc == CardLocation.MonsterZone)
                _trisuktaReviveUsed = true;
            if (card.IsCode(Luin) && loc == CardLocation.MonsterZone)
                _luinEquipUsed = true;
            if (card.IsCode(Luin) && loc == CardLocation.Grave)
                _luinReequipUsed = true;
            if (card.IsCode(Pisty) && loc == CardLocation.MonsterZone)
                _pistyUsed = true;
            if (card.IsCode(GaeDearg) && loc == CardLocation.MonsterZone)
                _gaeDeargUsed = true;
            if (card.IsCode(Tzolkin) && loc == CardLocation.MonsterZone)
                _tzolkinUsed = true;
            if (card.IsCode(Magnamhut) && loc == CardLocation.Hand)
                _magnamhutSummonUsed = true;
            if (card.IsCode(Tempest))
                _tempestUsed = true;
            if (card.IsCode(Shiina) && loc == CardLocation.Hand)
                _shiinaUsed = true;
            if (card.IsCode(ForbiddenCrown))
                _forbiddenCrownUsed = true;
            if (card.IsCode(Oubliette))
                _oublietteUsed = true;
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info == null)
                return;
            if (info.ActivatePlayer != 0)
            {
                if (info.HasLocation(CardLocation.MonsterZone))
                {
                    _enemySwordNegateUsed |= info.IsActivateCode(CardId.AmazonessSwordMaster) &&
                        info.ActivateDescription == Util.GetStringId(CardId.AmazonessSwordMaster, 2);
                    _enemyVortexNegateUsed |= info.IsActivateCode(CardId.RadiantTyphoonVortex) &&
                        info.ActivateDescription == Util.GetStringId(CardId.RadiantTyphoonVortex, 1);
                    bool baronne = info.IsActivateCode(CardId.BaronneDeFleur) &&
                        info.ActivateDescription == Util.GetStringId(CardId.BaronneDeFleur, 1);
                    _enemyBaronneNegateUsed |= baronne;
                    if ((baronne || info.IsActivateCode(CrystalWing) &&
                        info.ActivateDescription == Util.GetStringId(CrystalWing, 0)) &&
                        info.RelatedCard != null && info.RelatedCard.Location == CardLocation.MonsterZone &&
                        info.RelatedCard.IsFaceup())
                        _spentFieldNegates.Add(info.RelatedCard);
                }
                return;
            }
            bool negated = Duel.IsCurrentSolvingChainNegated();
            if (info.IsActivateCode(Magnamhut) && info.HasLocation(CardLocation.MonsterZone) && !negated)
                _magnamhutSearchPending = true;
            if (info.IsActivateCode(Quirinus))
            {
                if (info.ActivateDescription == Util.GetStringId(Quirinus, 0))
                    _quirinusSearchUsed = true;
                else if (info.ActivateDescription == Util.GetStringId(Quirinus, 1))
                    _quirinusBounceUsed = true;
            }
            if (info.IsActivateCode(Romulus))
            {
                if (info.ActivateDescription == Util.GetStringId(Romulus, 0))
                    _romulusSearchUsed = true;
                else if (info.ActivateDescription == Util.GetStringId(Romulus, 1))
                    _romulusHandSummonUsed = true;
            }
            if (info.IsActivateCode(Prism))
            {
                if (info.ActivateDescription == Util.GetStringId(Prism, 0))
                    _prismSummonUsed = true;
                else if (info.ActivateDescription == Util.GetStringId(Prism, 1))
                    _prismTokenUsed = true;
            }
            if (info.IsActivateCode(Georgius))
            {
                if (info.ActivateDescription == Util.GetStringId(Georgius, 0))
                    _georgiusSummonUsed = true;
                else if (info.ActivateDescription == Util.GetStringId(Georgius, 1))
                    _georgiusNegateUsed = true;
            }
            if (info.IsActivateCode(Savage) && !negated && info.ActivateDescription == Util.GetStringId(Savage, 0) &&
                info.RelatedCard != null && info.RelatedCard.Location == CardLocation.MonsterZone)
                _savageCounters = info.RelatedCard.EquipCards.Where(c => c.HasType(CardType.Link))
                    .Select(c => c.LinkCount).DefaultIfEmpty(0).Max();
            if (info.IsActivateCode(Areadbhair) && info.ActivateDescription == Util.GetStringId(Areadbhair, 0))
                _areadbhairNegateUsed = true;
            if (info.IsActivateCode(ForbiddenCrown))
            {
                if (!negated && _pendingCrownTarget != null)
                    _crownedMonsters.Add(_pendingCrownTarget);
                _pendingCrownTarget = null;
            }
            if (info.IsActivateCode(Remus) && info.ActivateLocation == CardLocation.Grave && !negated)
                _dragonExtraLock = true;
            if (info.IsActivateCode(DivineWind) && info.ActivateDescription == Util.GetStringId(DivineWind, 0))
                _divineWindUsed = true;
            if (info.IsActivateCode(Ravine) &&
                (info.ActivateDescription == Util.GetStringId(Ravine, 1) ||
                 info.ActivateDescription == Util.GetStringId(Ravine, 2)))
            {
                _ravineActivatedOnce = true;
                _interruptedRavine = negated && info.ActivateDescription == Util.GetStringId(Ravine, 1)
                    ? info.RelatedCard : null;
            }
            else if (info.IsActivateCode(Ravine) && !negated && _interruptedRavine != null)
            {
                _ravineActivatedOnce = false;
                _interruptedRavine = null;
            }
            if (!negated)
            {
                _ownMaxxC |= info.IsActivateCode(_CardId.MaxxC);
                _ownFuwalos |= info.IsActivateCode(CardId.MulcharmyFuwalos);
                _ownPurulia |= info.IsActivateCode(CardId.MulcharmyPurulia);
            }
        }

        public override void OnChainEnd()
        {
            _ravineMode = _ravineSearchId = 0;
            _plannedCrownTarget = null;
            _coveredLinks.Clear();
            _plannedExtraSummon = 0;
            _plannedExtraMaterials = null;
            _pendingTarget = _pendingCost = _pendingCrownTarget = null;
            _gaeDeargTargetId = 0;
            base.OnChainEnd();
        }

        // ============================================================
        // Core state & helper predicates
        // ============================================================

        private bool OwnMain()
        {
            return Duel.Player == 0 && Duel.CurrentChain.Count == 0 &&
                (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2);
        }

        private bool FreshIdleDecision()
        {
            return OwnMain() && Duel.MainPhase != null && Duel.MainPhase != _lastNonIdleMainPhase;
        }

        private bool IdleCanActivate(int id, CardLocation location)
        {
            return FreshIdleDecision() &&
                Duel.MainPhase.ActivableCards.Any(c => c.IsCode(id) && c.Location == location);
        }

        private bool OpponentResponse()
        {
            return Duel.LastChainPlayer == 1 && Duel.GetCurrentChainCard() != null;
        }

        private bool FreshResponse()
        {
            return OpponentResponse() && !_coveredLinks.Contains(Duel.CurrentChain.Count) &&
                !Duel.NegatedChainIndexList.Contains(Duel.CurrentChain.Count);
        }

        private bool CoverResponse()
        {
            _coveredLinks.Add(Duel.CurrentChain.Count);
            return true;
        }

        // The reply to opponent link N is link N+1. Reserve its source for optional
        // removal, not for negation: a new higher link resolves BEFORE that reply.
        private bool PendingAnswer(ClientCard card)
        {
            foreach (int link in _coveredLinks)
            {
                if (link < 1 || link >= Duel.CurrentChainInfo.Count ||
                    Duel.SolvingChainIndex > 0 && link + 1 >= Duel.SolvingChainIndex ||
                    Duel.NegatedChainIndexList.Contains(link + 1))
                    continue;
                ChainInfo source = Duel.CurrentChainInfo[link - 1];
                ChainInfo reply = Duel.CurrentChainInfo[link];
                if (source.ActivatePlayer != 1 || reply.ActivatePlayer != 0)
                    continue;
                if (source.RelatedCard == card && source.ActivateLocation == card.Location ||
                    reply.IsActivateCode(CardId.InfiniteImpermanence) && reply.Targets.Contains(card))
                    return true;
            }
            return false;
        }

        private bool SearchLocked()
        {
            return resolvedEffectIdList.Contains(_CardId.LockBird);
        }

        private bool PistyOnField()
        {
            return Bot.HasInMonstersZone(Pisty, true, false, true);
        }

        private bool CanSummonNonDragonExtra()
        {
            return !_dragonExtraLock && !PistyOnField();
        }

        private bool OpeningLine()
        {
            return Duel.Turn == 1 && Duel.Player == 0 && !StopFeedingDraws();
        }

        private bool ShouldNegate(ClientCard source)
        {
            if (source == null || source.Controller != 1)
                return false;
            if (NotToNegateIds.Contains(source.Id))
                return false;
            if (source.HasSetcode(_Setcode.Danger) && source.Location == CardLocation.Hand)
                return false;
            if (source.IsMonster() && source.HasSetcode(0x4a) && Duel.Phase == DuelPhase.Standby)
                return false;
            if (source.IsMonster() && source.Location == CardLocation.MonsterZone &&
                source.IsDefense() && DefaultCheckWhetherNumber41IsActive())
                return false;
            if (DefaultCheckWhetherCardIsNegated(source))
                return false;
            if (Duel.Player == 1 && source.IsCode(_CardId.MulcharmyPurulia, _CardId.MulcharmyFuwalos, _CardId.MulcharmyNyalus))
                return false;
            return true;
        }

        private bool IsThreat(ClientCard c)
        {
            return c.IsFaceup() && (IsActiveBlackChaos(c) || c.IsFloodgate() || c.IsMonsterDangerous() ||
                c.IsExtraCard() && !c.IsDisabled() || c.Attack >= 2500);
        }

        // Black Chaos ignores non-targeting activated effects and protects its controller's
        // backrow from destruction and banishment. Targeting the monster itself still works.
        private bool IsActiveBlackChaos(ClientCard card)
        {
            return card.Controller == 1 && card.Location == CardLocation.MonsterZone &&
                card.IsFaceup() && !card.IsDisabled() && card.Id == CardId.MagicianOfDarkChaosBlackChaos;
        }

        private bool IsUsefulBackrowTarget(ClientCard card)
        {
            return card.IsFacedown() || card.HasType(CardType.Continuous | CardType.Field |
                CardType.Equip | CardType.Pendulum) || card.IsFloodgate();
        }

        private bool IsDragonOrWingedBeast(ClientCard c)
        {
            if (c == null)
                return false;
            if (c.Data != null)
                return (c.Data.Race & (int)(CardRace.Dragon | CardRace.WindBeast)) != 0;
            return c.HasRace(CardRace.Dragon) || c.HasRace(CardRace.WindBeast);
        }

        private bool IsWindMonster(ClientCard c)
        {
            if (c == null || !c.IsMonster())
                return false;
            return c.HasAttribute(CardAttribute.Wind) ||
                c.Data != null && (c.Data.Attribute & (int)CardAttribute.Wind) != 0;
        }

        private bool IsDragonMonster(ClientCard c)
        {
            if (c == null || !c.IsMonster())
                return false;
            return c.HasRace(CardRace.Dragon) ||
                c.Data != null && (c.Data.Race & (int)CardRace.Dragon) != 0;
        }

        private bool IsDragunityDragon(ClientCard c)
        {
            return IsDragonMonster(c) && c.HasSetcode(DragunitySetcode);
        }

        private bool IsWindOrDragonMonster(ClientCard c)
        {
            return IsWindMonster(c) || IsDragonMonster(c);
        }

        private ClientCard LegatusTarget(bool urgentOnly)
        {
            // An equipped Dragunity currently has Spell type; Legatus checks the original type.
            if (_legatusDestroyUsed || Enemy.GetSpellCount() == 0 || Enemy.GetMonsters().Any(IsActiveBlackChaos) ||
                !Bot.GetSpells().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode) &&
                    c.Data != null && c.Data.HasType(CardType.Monster)))
                return null;
            var backrow = Enemy.GetSpells().Where(IsUsefulBackrowTarget);
            // With a clear direct lethal, avoid offering a fresh monster-effect window
            // for marginal removal. Still answer known face-up locks.
            if (urgentOnly || Duel.Phase == DuelPhase.Main1 && FreshIdleDecision() && Duel.MainPhase.CanBattlePhase &&
                Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints)
                return EnemyTarget(true, backrow.Where(c => c.IsFaceup() && c.IsFloodgate() && !c.IsDisabled()));
            return EnemyTarget(true, backrow.Where(c => c.IsFaceup())) ??
                EnemyTarget(true, backrow.Where(c => c.IsFacedown()));
        }

        private int GetPistyTargetZones()
        {
            int valid = 0;
            var links = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Link)).ToList();
            for (int i = 0; i < 5; i++)
            {
                if (Bot.MonsterZone[i] != null)
                    continue;
                int count = links.Count(l => (l.GetLinkedZones() & (1 << i)) != 0);
                if (count >= 2)
                    valid |= 1 << i;
            }
            return valid;
        }

        private bool StopFeedingDraws()
        {
            return StopFeedingDraws(CardLocation.Deck | CardLocation.Extra);
        }

        private bool MaxxCOpening()
        {
            return Duel.Turn == 1 && Duel.Player == 0 && enemyResolvedEffectIdList.Contains(_CardId.MaxxC);
        }

        private bool HasLiveDisruption(ClientCard monster)
        {
            if (!monster.IsFaceup() || monster.IsDisabled())
                return false;
            if (monster.IsCode(HieraticSeal))
                return !_hieraticBounceUsed && (monster.Sequence == 5 || monster.Sequence == 6);
            if (monster.IsCode(CrystalWing))
                return !_crystalWingNegateUsed;
            if (monster.IsCode(Savage))
                return !_savageNegateUsed && _savageCounters > 0;
            if (monster.IsCode(Areadbhair))
                return !_areadbhairNegateUsed &&
                    Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode));
            if (monster.IsCode(Georgius))
                return monster.EquipCards.Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)) ||
                    !_georgiusNegateUsed && Bot.GetSpells().Any(c => c.IsFaceup() && c.EquipTarget != null);
            return false;
        }

        private int GetAvailableDisruptionCount()
        {
            return Bot.GetMonsters().Count(HasLiveDisruption);
        }

        private bool StopFeedingDraws(CardLocation sources, bool normalSummon = false)
        {
            if (Duel.Player != 0)
                return false;
            ConfirmPuruliaNormalSummon();
            bool established = GetAvailableDisruptionCount() > 0;
            if (!normalSummon && MaxxCOpening() && (established ||
                Bot.HasInHandOrInSpellZone(Oubliette) && Bot.GetMonsters().Any(c =>
                    c.IsFaceup() && c.HasType(CardType.Synchro) && c.HasSetcode(DragunitySetcode))))
                return true;
            bool notBehind = Bot.GetMonsterCount() >= Enemy.GetMonsterCount() &&
                Enemy.GetMonsters().Count(IsThreat) <= Bot.GetMonsters().Count(c => c.IsExtraCard() && !c.IsDisabled());
            if (!normalSummon && enemyResolvedEffectIdList.Contains(_CardId.MaxxC) && _summonsIntoMaxxC > 0 &&
                (established && notBehind || _summonsIntoMaxxC >= 2 && notBehind))
                return true;
            if (!notBehind)
                return false;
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

        private ClientCard ActivatingEnemyMonster()
        {
            if (!FreshResponse())
                return null;
            ChainInfo info = Duel.CurrentChainInfo.LastOrDefault();
            ClientCard source = Duel.GetCurrentChainCard();
            return info != null && info.ActivatePlayer == 1 && info.ActivateLocation == CardLocation.MonsterZone &&
                source.Controller == 1 && source.Location == CardLocation.MonsterZone &&
                source.IsFaceup() && !source.IsDisabled() && ShouldNegate(source) ? source : null;
        }

        private enum BreakRank
        {
            Inactive, Ordinary, Disruption, Negate, Lock
        }

        // Rank public, face-up effects for our Main Phase only. A spent negate is
        // still removable, but it must not outrank a live interruption on ATK alone.
        private BreakRank BoardBreakRank(ClientCard card)
        {
            if (Duel.Turn <= 1 || Duel.Player != 0 || !card.IsFaceup() ||
                (Duel.Phase != DuelPhase.Main1 && Duel.Phase != DuelPhase.Main2))
                return BreakRank.Ordinary;
            if (DefaultCheckWhetherCardIsNegated(card) || _crownedMonsters.Contains(card))
                return BreakRank.Inactive;
            if (card.Location == CardLocation.MonsterZone)
            {
                if (_spentFieldNegates.Contains(card) ||
                    card.IsCode(CardId.BaronneDeFleur) && _enemyBaronneNegateUsed)
                    return BreakRank.Inactive;
                if (card.IsCode(CardId.AmazonessSwordMaster))
                    return _enemySwordNegateUsed ? BreakRank.Inactive : BreakRank.Negate;
                if (card.IsCode(CardId.RadiantTyphoonVortex))
                    return !_enemyVortexNegateUsed && Enemy.HasInGraveyard(_CardId.MysticalSpaceTyphoon)
                        ? BreakRank.Negate : BreakRank.Inactive;
                if (card.IsCode(CardId.TotemBird))
                    return card.OverlayCount >= 2 ? BreakRank.Negate : BreakRank.Inactive;
                if (card.IsCode(CardId.BaronneDeFleur, CrystalWing))
                    return BreakRank.Negate;
                if (IsActiveBlackChaos(card) && Enemy.GetSpellCount() > 0)
                    return BreakRank.Lock;
            }
            else if (card.Location == CardLocation.SpellZone)
            {
                if (card.IsCode(CardId.RadiantTyphoonMandate))
                    return BreakRank.Disruption;
                if (card.IsCode(CardId.MindShuffle) &&
                    Enemy.GetMonsters().Any(c => c.IsFaceup() && c.Level >= 7))
                    return BreakRank.Disruption;
            }
            if (card.IsCode(_CardId.SkillDrain, _CardId.DimensionalFissure, _CardId.MacroCosmos,
                _CardId.KashtiraAriseHeart, _CardId.MaskedHERODarkLaw, _CardId.ThunderDragonColossus,
                (int)Floodgate.Necrovalley, (int)Floodgate.ElShaddollWinda, (int)Floodgate.FossilDynaPachycephalo))
                return BreakRank.Lock;
            return card.IsFloodgate() ? BreakRank.Disruption : BreakRank.Ordinary;
        }

        private ClientCard EnemyTarget(bool monsterEffect, IEnumerable<ClientCard> candidates)
        {
            return candidates.Where(c => c.Controller == 1 && !Util.IsChainTarget(c) &&
                    !_crownedMonsters.Contains(c) &&
                    !c.IsShouldNotBeTarget() && !(monsterEffect && c.IsShouldNotBeMonsterTarget()) &&
                    !(!monsterEffect && c.IsShouldNotBeSpellTrapTarget()))
                .OrderByDescending(c => OwnMain() ? BoardBreakRank(c) : BreakRank.Ordinary)
                .ThenByDescending(c => c.IsFaceup() && !c.IsDisabled() && (c.IsFloodgate() || IsActiveBlackChaos(c)))
                .ThenByDescending(c => c == Duel.GetCurrentChainCard())
                .ThenByDescending(IsThreat)
                .ThenByDescending(c => c.IsFacedown())
                .ThenByDescending(c => c.GetDefensePower()).FirstOrDefault();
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

        private int DiscardScore(ClientCard c, bool preferMonster, bool keepRemus, bool keepQuirinus)
        {
            if (c == null)
                return -1000;
            int id = c.Id;
            int score = 0;
            // High priority discards (want to be in GY or dead in hand)
            if (id == Zephyros && !_zephyrosUsedInDuel) score += 120;
            if (id == Phalanx && !Bot.HasInGraveyard(Phalanx)) score += 110;
            if (id == Falchion && !_falchionEquipUsed && !Bot.HasInGraveyard(Falchion)) score += 95;
            if (id == Tempest && !_tempestUsed) score += 85;
            if ((id == CardId.MulcharmyFuwalos || id == CardId.MulcharmyPurulia) && Bot.GetFieldCount() > 0) score += 105;
            if (id == CardId.MulcharmyPurulia && Duel.Turn == 1 && Duel.Player == 0) score += 90;
            if (id == CardId.MulcharmyFuwalos && Duel.Turn == 1 && Duel.Player == 0) score += 88;
            if (id == Remus && !keepRemus && (_remusSearchUsed || Bot.HasInSpellZone(Ravine, false, true))) score += 80;
            if (id == DivineLance && _divineLanceEquipUsed) score += 75;
            if (id == DivineWind && _divineWindUsed) score += 75;
            if (id == GoldSarc && (_tempestUsed || !Bot.HasInDeck(Tempest))) score += 85;
            if (id == Terraforming && !Bot.HasInDeck(Ravine)) score += 95;
            if (id == Ravine && Bot.HasInSpellZone(Ravine, false, true)) score += 70;
            // Duplicate cards in hand
            if (Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode) > 1) score += 45;
            // Penalize discarding live starters or key interruptions
            if (id == Remus && keepRemus) score -= 120;
            if (id == Quirinus && keepQuirinus) score -= 140;
            if (id == Oubliette && Bot.HasInMonstersZone(Tzolkin, true, false, true) && !_tzolkinUsed) score -= 130;
            if (id == CardId.AshBlossomJoyousSpring || id == CardId.GhostBelleHauntedMansion || id == CardId.MaxxC) score -= 40;
            if (id == CardId.InfiniteImpermanence || id == ForbiddenCrown || id == Oubliette) score -= 35;
            if (id == Legatus && !_legatusSummonUsed && Bot.GetMonsters().Any(m => m.HasSetcode(DragunitySetcode))) score -= 25;
            if (id == Magnamhut && !_magnamhutSummonUsed) score -= 20;
            if (id == Shiina) score -= 15;
            if (preferMonster && c.IsMonster()) score += 5;
            return score;
        }

        private ClientCard ChooseRavineDiscard(IEnumerable<ClientCard> candidates, bool keepRemus)
        {
            bool reserveTrap = Duel.Turn == 1 && !_tzolkinUsed && Bot.HasInExtra(Tzolkin) &&
                Bot.HasInExtra(CrystalWing) && Bot.HasInMonstersZone(Georgius);
            bool keepQuirinus = !_normalUsed && Bot.Hand.Count(c => c.IsCode(Quirinus)) == 1;
            return candidates.Where(c => !reserveTrap || !c.IsCode(Oubliette))
                .OrderByDescending(c => DiscardScore(c, false, keepRemus, keepQuirinus)).FirstOrDefault();
        }

        private ClientCard ChooseGaeDeargDiscard(IEnumerable<ClientCard> candidates)
        {
            // GaeDearg must discard a Dragon or Winged Beast from hand.
            // With a spare Lv2 tuner, Zephyros converts a spent field spell into Vajrayana.
            if (!_zephyrosUsedInDuel && Bot.HasInExtra(Vajrayana) && Bot.HasInExtra(Savage) &&
                Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Ravine, DivineWind)) &&
                Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(Phalanx, Remus)))
            {
                ClientCard zephyros = Pick(candidates, Zephyros);
                if (zephyros != null)
                    return zephyros;
            }
            bool keepRemus = !_remusSearchUsed && !Bot.HasInSpellZone(Ravine, false, true) &&
                candidates.Any(c => !c.IsCode(Remus));
            return candidates.OrderByDescending(c => DiscardScore(c, true, keepRemus, true)).FirstOrDefault();
        }

        // ============================================================
        // 1. Negates & Opponent-Turn Disruptions
        // ============================================================

        private bool OublietteEffect()
        {
            if (_oublietteUsed || DefaultTrapWillBeNegated() || !FreshResponse())
                return false;
            ClientCard source = Duel.GetCurrentChainCard();
            if (!ShouldNegate(source))
                return false;
            return CoverResponse();
        }

        private bool GeorgiusNegateEffect()
        {
            if (Card.IsDisabled() || _georgiusNegateUsed)
                return false;
            if (ActivateDescription != Util.GetStringId(Georgius, 1))
                return false;
            if (!FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            bool banished = DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.SpellZone);
            var equips = Bot.GetSpells().Where(c => c.IsFaceup() && c.EquipTarget != null)
                .OrderBy(c => c.IsCode(Luin) ? (_luinReequipUsed || banished ? 2 : 0) : 1).ToList();
            if (equips.Count == 0)
                return false;
            // Preserve Georgius's GY monster lock if Luin is our last equip and cannot re-equip,
            // when Savage can cleanly handle this Spell/Trap instead.
            if (equips.Count == 1 && equips[0].IsCode(Luin) && (_luinReequipUsed || banished) &&
                Enemy.Graveyard.Any(c => c.IsMonster()) &&
                Bot.GetMonsters().Any(c => c.IsCode(Savage) && HasLiveDisruption(c)))
                return false;
            _georgiusNegateUsed = true;
            AI.SelectCard(equips);
            return CoverResponse();
        }

        private bool AreadbhairEffect()
        {
            if (Card.IsDisabled())
                return false;
            // Effect 3: GY trigger when destroyed by opponent (destroy all enemy S/T).
            if (Card.Location != CardLocation.MonsterZone)
                return Enemy.GetSpellCount() > 0;
            // Effect 2: Battle destruction banish.
            if (ActivateDescription == Util.GetStringId(Areadbhair, 1) ||
                Duel.Phase == DuelPhase.Damage && !OpponentResponse())
                return true;
            // Effect 1: Monster effect negate & banish (cost: banish 1 Dragunity monster from GY).
            if (_areadbhairNegateUsed || !FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            var cost = Bot.Graveyard.Where(c => c.IsMonster() && c.HasSetcode(DragunitySetcode))
                .OrderBy(c => c.IsCode(Phalanx, Falchion, Remus, Quirinus) ? 2 : c.IsCode(Luin) ? 3 : 0)
                .FirstOrDefault();
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            _areadbhairNegateUsed = true;
            return CoverResponse();
        }

        private bool CrystalWingEffect()
        {
            if (Card.IsDisabled())
                return false;
            // Effect 2: Damage calculation ATK gain vs Lv5+ (mandatory, never block).
            if (Duel.Phase == DuelPhase.Damage && !OpponentResponse())
                return true;
            if (_crystalWingNegateUsed || !FreshResponse())
                return false;
            ClientCard source = Duel.GetCurrentChainCard();
            if (!ShouldNegate(source))
                return false;
            // The mandatory battle boost also starts a chain, but does not spend the negate.
            _crystalWingNegateUsed = true;
            return CoverResponse();
        }

        private bool SavageNegateEffect()
        {
            if (Card.IsDisabled() || _savageNegateUsed)
                return false;
            if (ActivateDescription != Util.GetStringId(Savage, 1) &&
                !(ActivateDescription <= 0 && OpponentResponse()))
                return false;
            if (!FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            _savageNegateUsed = true;
            _savageCounters = Math.Max(0, _savageCounters - 1);
            return CoverResponse();
        }

        private bool AshEffect()
        {
            if (!FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            return DefaultAshBlossomAndJoyousSpring() && CoverResponse();
        }

        private bool BelleEffect()
        {
            if (!FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            return DefaultGhostBelleAndHauntedMansion() && CoverResponse();
        }

        private bool FuwalosEffect()
        {
            return Duel.Player == 1 && Bot.GetFieldCount() == 0 && !_ownFuwalos &&
                !_ownMaxxC && !SearchLocked() &&
                (Duel.Phase == DuelPhase.Draw || Duel.Phase == DuelPhase.Standby || Duel.Phase == DuelPhase.Main1) &&
                !Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    (c.IsActivateCode(_CardId.MaxxC) || c.IsActivateCode(CardId.MulcharmyFuwalos))) &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool PuruliaEffect()
        {
            return Duel.Player == 1 && Bot.GetFieldCount() == 0 && !_ownPurulia &&
                !_ownMaxxC && !SearchLocked() &&
                (Duel.Phase == DuelPhase.Draw || Duel.Phase == DuelPhase.Standby || Duel.Phase == DuelPhase.Main1) &&
                !Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    (c.IsActivateCode(_CardId.MaxxC) || c.IsActivateCode(CardId.MulcharmyPurulia))) &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        // Do not wait for Sword Master to tribute itself or for our starter to be negated.
        private bool BlocksOpening(ClientCard enemy)
        {
            if (Duel.Turn <= 1 || !FreshIdleDecision() || !enemy.IsFaceup() || enemy.IsDisabled() ||
                _crownedMonsters.Contains(enemy))
                return false;
            if (enemy.IsCode(CardId.TotemBird))
                return enemy.OverlayCount >= 2 && Duel.MainPhase.ActivableCards.Any(c =>
                    c.IsCode(Ravine, DivineWind, DivineLance, GoldSarc, Terraforming) && c.Location != CardLocation.Grave);

            bool sword = enemy.IsCode(CardId.AmazonessSwordMaster) && !_enemySwordNegateUsed;
            bool vortex = enemy.IsCode(CardId.RadiantTyphoonVortex) && !_enemyVortexNegateUsed &&
                Enemy.HasInGraveyard(_CardId.MysticalSpaceTyphoon);
            if (!sword && !vortex)
                return false;
            if (!_normalUsed && !_quirinusSearchUsed && !SearchLocked() &&
                !StopFeedingDraws(CardLocation.Hand, true) && Duel.MainPhase.SummonableCards.Any(c => c.IsCode(Quirinus)))
                return true;
            return Duel.MainPhase.ActivableCards.Any(c =>
                c.Location == CardLocation.MonsterZone && c.IsCode(GaeDearg, Ascalon, Legatus, Quirinus) ||
                vortex && c.Location == CardLocation.Hand && c.IsCode(Remus) &&
                    !_remusSearchUsed && !SearchLocked() && Bot.HasInDeck(Ravine));
        }

        private bool ImpermanenceEffect()
        {
            if (DefaultTrapWillBeNegated())
                return false;
            // Column spell/trap negation when Set on field.
            if (Card.Location == CardLocation.SpellZone && FreshResponse())
            {
                ClientCard source = Duel.GetCurrentChainCard();
                if (source != null && source.Controller == 1 && source.Location == CardLocation.SpellZone &&
                    source.Sequence >= 0 && source.Sequence < 5 && 4 - source.Sequence == Card.Sequence &&
                    ShouldNegate(source))
                {
                    ClientCard anyMonster = EnemyTarget(false, Enemy.GetMonsters().Where(c => c.IsFaceup() &&
                        c.HasType(CardType.Effect) && !c.IsDisabled() && !PendingAnswer(c)));
                    if (anyMonster != null)
                    {
                        AI.SelectCard(anyMonster);
                        return CoverResponse();
                    }
                }
            }
            ClientCard target = ActivatingEnemyMonster();
            if (target == null && (OwnMain() || Duel.CurrentChain.Count == 0 && Duel.Player == 1))
                target = EnemyTarget(false, Enemy.GetMonsters().Where(c => c.IsFaceup() &&
                    !c.IsDisabled() && c.HasType(CardType.Effect) &&
                    (!OwnMain() || BoardBreakRank(c) != BreakRank.Inactive) &&
                    (c.IsFloodgate() || c.IsMonsterShouldBeDisabledBeforeItUseEffect() ||
                     OwnMain() && IsActiveBlackChaos(c) || BlocksOpening(c))));
            if (target == null || target.IsShouldNotBeTarget() || target.IsShouldNotBeSpellTrapTarget())
                return false;
            AI.SelectCard(target);
            return OpponentResponse() ? CoverResponse() : true;
        }

        private bool ForbiddenCrownEffect()
        {
            if (_forbiddenCrownUsed || DefaultSpellWillBeNegated())
                return false;
            // Opponent turn: freeze activating monster or key extra-deck threat before it links/attacks.
            if (Duel.Player == 1)
            {
                ClientCard source = ActivatingEnemyMonster();
                if (source != null && !IsActiveBlackChaos(source) && !_crownedMonsters.Contains(source))
                {
                    _plannedCrownTarget = source;
                    return CoverResponse();
                }
                if (Duel.CurrentChain.Count == 0)
                {
                    ClientCard freeze = Enemy.GetMonsters().Where(c => c.IsFaceup() && !c.IsDisabled() &&
                        !IsActiveBlackChaos(c) && !_crownedMonsters.Contains(c) &&
                        (c.IsFloodgate() || c.IsMonsterShouldBeDisabledBeforeItUseEffect() ||
                         Duel.Phase == DuelPhase.BattleStart && c.IsAttack() && c.Attack >= 2500))
                        .OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.Attack).FirstOrDefault();
                    if (freeze != null)
                    {
                        _plannedCrownTarget = freeze;
                        return true;
                    }
                }
                return false;
            }
            // Own turn: chain to opponent's monster disruption, or freeze a true floodgate/negator before comboing.
            // Avoid giving a plain beatstick an indestructible shield when battle/Ascalon can remove it.
            if (FreshResponse())
            {
                ClientCard source = ActivatingEnemyMonster();
                if (source != null && !IsActiveBlackChaos(source) && !_crownedMonsters.Contains(source))
                {
                    _plannedCrownTarget = source;
                    return CoverResponse();
                }
                return false;
            }
            if (!OwnMain())
                return false;
            ClientCard blocker = Enemy.GetMonsters().Where(c => c.IsFaceup() && !c.IsDisabled() &&
                !IsActiveBlackChaos(c) && !_crownedMonsters.Contains(c) &&
                BoardBreakRank(c) != BreakRank.Inactive &&
                c.HasType(CardType.Effect) && (c.IsFloodgate() || c.IsMonsterShouldBeDisabledBeforeItUseEffect() ||
                    BlocksOpening(c)))
                .OrderByDescending(BoardBreakRank).ThenByDescending(c => c.IsFloodgate())
                .ThenByDescending(c => c.Attack).FirstOrDefault();
            if (blocker == null)
                return false;
            _plannedCrownTarget = blocker;
            return true;
        }

        private bool HieraticSealEffect()
        {
            // Effect 2 (mandatory trigger from GY/Removed when tributed): always allow; OnSelectCard picks target.
            if (Card.Location != CardLocation.MonsterZone)
                return true;
            if (Card.IsDisabled() || _hieraticBounceUsed || Duel.Player != 1)
                return false;
            var targets = Enemy.GetMonsters().Concat(Enemy.GetSpells().Where(IsUsefulBackrowTarget))
                .Where(c => c.IsFaceup() && !PendingAnswer(c) && !IsActiveBlackChaos(c) && !_crownedMonsters.Contains(c)).ToList();
            if (targets.Count == 0)
                return false;
            bool threatened = OpponentResponse() && DefaultOnBecomeTarget(Card);
            bool urgentEnemy = FreshResponse() && targets.Contains(Duel.GetCurrentChainCard()) &&
                (Duel.GetCurrentChainCard().Location == CardLocation.MonsterZone && IsThreat(Duel.GetCurrentChainCard()) ||
                 Duel.GetCurrentChainCard().Location == CardLocation.SpellZone && IsUsefulBackrowTarget(Duel.GetCurrentChainCard()));
            // Preemptive Main Phase disruption: bounce before opponent Links/Synchros/Xyzs away 2+ monsters,
            // or bounce a face-up Extra Deck monster / strong body immediately on open game state.
            bool inEnemyMain = (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2) &&
                Duel.CurrentChain.Count == 0;
            var enemyFaceupMonsters = targets.Where(c => c.Location == CardLocation.MonsterZone).ToList();
            bool mainPhaseDisrupt = inEnemyMain && (
                enemyFaceupMonsters.Count >= 2 ||
                enemyFaceupMonsters.Any(c => c.IsExtraCard() && !c.IsDisabled() || c.Attack >= 2000));
            // HieraticSeal has 0 ATK, so any Attack-Position monster at BattleStart threatens to run it over.
            bool battleThreat = Duel.Phase == DuelPhase.BattleStart &&
                enemyFaceupMonsters.Any(c => c.IsAttack() && c.Attack > 0);
            bool endStepBounce = Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0 &&
                targets.Any(c => c.IsMonster() && IsThreat(c) || c.IsSpell() && IsUsefulBackrowTarget(c));
            bool floodgate = targets.Any(c => c.IsFloodgate() && !c.IsDisabled());
            if (!(threatened || urgentEnemy || mainPhaseDisrupt || battleThreat || endStepBounce || floodgate))
                return false;
            return true;
        }

        private bool MagnamhutEffect()
        {
            if (Card.Location == CardLocation.MonsterZone)
                return !Card.IsDisabled();
            if (Card.Location != CardLocation.Hand || _magnamhutSummonUsed || DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (StopFeedingDraws(CardLocation.Hand))
                return false;
            // On opponent turn: disrupt opponent's LIGHT/DARK GY target (especially activating or targeted).
            if (Duel.Player == 1)
            {
                ChainInfo response = OpponentResponse() ? Duel.CurrentChainInfo.LastOrDefault() : null;
                if (Duel.CurrentChain.Count > 0 && !FreshResponse())
                    return false;
                ClientCard target = Enemy.Graveyard.Where(c => !PendingAnswer(c) &&
                    (c.HasAttribute(CardAttribute.Light) || c.HasAttribute(CardAttribute.Dark)) &&
                    (response == null || response.Targets.Contains(c) ||
                        response.HasLocation(CardLocation.Grave) && response.RelatedCard == c))
                    .OrderByDescending(c => response != null && response.Targets.Contains(c))
                    .ThenByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.Attack).FirstOrDefault();
                if (target == null)
                    return false;
                AI.SelectCard(target);
                return true;
            }
            if (!OwnMain())
                return false;
            // On own Turn 1: don't clog a Main Monster Zone unless Magnamhut immediately serves as Synchro/Link material!
            // Never jump out mid-Prism combo (would clog zones before Georgius/Tzolkin).
            if (Duel.Turn == 1)
            {
                if (Bot.GetMonstersInMainZone().Count >= 4 || CanStillDoPrismLine() || Bot.HasInMonstersZone(Prism))
                    return false;
                bool luinNeedsTzolkinPartner = SpareMaterials().Any(c => c.IsCode(Luin) && c.Level == 6) &&
                    !Bot.HasInMonstersZone(GaeDearg) && !Bot.HasInMonstersZone(Vajrayana) &&
                    !(Bot.HasInMonstersZone(Georgius) && !_georgiusSummonUsed) &&
                    Bot.HasInExtra(Tzolkin) && Bot.Hand.Any(c => c.IsSpell() || c.IsTrap());
                bool canUseAsMaterial =
                    SpareMaterials().Any(c => c.HasType(CardType.Tuner) && c.Level == 2 && !c.IsCode(Remus) &&
                        Bot.HasInExtra(Savage) && Bot.Graveyard.Any(g => g.HasType(CardType.Link))) ||
                    luinNeedsTzolkinPartner ||
                    !Bot.HasInMonstersZone(HieraticSeal) && Bot.HasInExtra(HieraticSeal) &&
                        Bot.GetMonstersInExtraZone().Count == 0 && SpareMaterials().Any(IsDragonMonster) ||
                    !Bot.HasInMonstersZone(Romulus) && !_romulusSearchUsed && Bot.HasInExtra(Romulus) &&
                        SpareMaterials().Any(c => !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c));
                if (!canUseAsMaterial)
                    return false;
            }
            ClientCard banish = Enemy.Graveyard.Where(c => c.HasAttribute(CardAttribute.Light) || c.HasAttribute(CardAttribute.Dark))
                .OrderByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.Attack).FirstOrDefault()
                ?? Bot.Graveyard.Where(c => (c.HasAttribute(CardAttribute.Light) || c.HasAttribute(CardAttribute.Dark)) &&
                    !c.IsCode(Zephyros, Prism, Savage, Pisty, Striker))
                    .FirstOrDefault();
            if (banish == null)
                return false;
            AI.SelectCard(banish);
            return true;
        }

        private bool ShiinaEffect()
        {
            if (_shiinaUsed || Card.Location != CardLocation.Hand || DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (!FreshResponse() || !ShouldNegate(Duel.GetCurrentChainCard()))
                return false;
            ChainInfo chain = Duel.CurrentChainInfo.LastOrDefault();
            if (chain == null || chain.ActivatePlayer != 1)
                return false;

            bool monster = chain.HasLocation(CardLocation.MonsterZone);
            bool backrow = chain.HasLocation(CardLocation.SpellZone | CardLocation.FieldZone);
            if (!monster && !backrow)
            {
                monster = (chain.ActivateType & (int)CardType.Monster) != 0;
                backrow = (chain.ActivateType & (int)(CardType.Spell | CardType.Trap)) != 0;
            }
            if (monster == backrow)
                return false;

            // Shiina returns cards, not the activated effect. Do not mark the link as negated.
            if (monster)
            {
                int enemyFaceup = Enemy.GetMonsters().Count(c => c.IsFaceup() && !c.IsCode(Shiina) && !IsActiveBlackChaos(c) &&
                    !_crownedMonsters.Contains(c));
                if (enemyFaceup == 0 || GetAvailableDisruptionCount() > 0)
                    return false;
                int ownExtra = Bot.GetMonsters().Count(c => c.IsFaceup() && c.IsExtraCard());
                return enemyFaceup > ownExtra;
            }

            // Don't dismantle the equipped graveyard lock or pick up live set interruptions.
            if (Bot.GetMonsters().Any(c => c.IsCode(Georgius) && !c.IsDisabled() && c.IsFaceup() &&
                c.EquipCards.Any(eq => eq.IsFaceup() && eq.HasSetcode(DragunitySetcode))))
                return false;
            if (Duel.Player == 1 && Bot.GetSpells().Any(c => c.IsFacedown() &&
                c.IsCode(Oubliette, CardId.InfiniteImpermanence, ForbiddenCrown)))
                return false;
            int usefulBackrow = Enemy.GetSpells().Count(IsUsefulBackrowTarget);
            return usefulBackrow > 0 && usefulBackrow >= Bot.GetSpellCount();
        }

        // ============================================================
        // 2. Mandatory / Summon / GY Triggers
        // ============================================================

        private bool TempestBanishedEffect()
        {
            if (Card.Location != CardLocation.Removed || _tempestUsed)
                return false;
            return !SearchLocked();
        }

        private bool LuinEffect()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (_luinReequipUsed)
                    return false;
                ClientCard target = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode))
                    .OrderByDescending(c => c.IsCode(Georgius) && !c.IsDisabled())
                    .ThenByDescending(c => c.IsCode(Areadbhair, Ascalon))
                    .ThenByDescending(c => c.Attack).FirstOrDefault();
                if (target == null)
                    return false;
                AI.SelectCard(target);
                return true;
            }
            if (Card.IsDisabled() || _luinEquipUsed)
                return false;
            ClientCard equip = Pick(Bot.Graveyard.Where(c => c.IsMonster() && c.HasSetcode(DragunitySetcode)),
                Phalanx, Falchion, Remus, Quirinus, Legatus);
            if (equip == null)
                return false;
            AI.SelectCard(equip);
            return true;
        }

        private bool QuirinusSearchEffect()
        {
            if (Card.IsDisabled() || _quirinusSearchUsed || SearchLocked())
                return false;
            bool isBounce = ActivateDescription == Util.GetStringId(Quirinus, 1);
            if (isBounce)
                return false;
            if (ActivateDescription != Util.GetStringId(Quirinus, 0) &&
                !(ActivateDescription <= 0 && Duel.LastSummonPlayer == 0 && Duel.LastSummonedCards.Contains(Card)))
                return false;
            return true;
        }

        private bool TrisuktaEffect()
        {
            if (Card.IsDisabled())
                return false;
            // Never use effect 2 (level modulation locks Extra to Synchro only).
            if (ActivateDescription == Util.GetStringId(Trisukta, 1))
                return false;
            if (_trisuktaReviveUsed || StopFeedingDraws(CardLocation.Grave))
                return false;
            ClientCard tuner = Pick(Bot.Graveyard.Where(c => c.IsMonster() && c.IsCanRevive() &&
                c.HasType(CardType.Tuner) && (c.Data != null ? c.Data.Level == 2 : c.Level == 2)),
                Phalanx, Falchion, Remus);
            if (tuner == null)
                return false;
            AI.SelectCard(tuner);
            return true;
        }

        private bool RomulusEffect()
        {
            if (Card.IsDisabled())
                return false;
            bool handSummon = ActivateDescription == Util.GetStringId(Romulus, 1);
            if (!handSummon)
            {
                if (_romulusSearchUsed || SearchLocked())
                    return false;
                return true;
            }
            if (_romulusHandSummonUsed || StopFeedingDraws(CardLocation.Hand))
                return false;
            // Only summon a free body from hand if we actually have a good Dragon/Winged Beast extender
            // and don't break the core line (remember Romulus ② prevents being used as Link material!).
            if (OpeningLine() && !Bot.HasInMonstersZone(Georgius))
                return false;
            ClientCard body = Pick(Bot.Hand.Where(IsDragonOrWingedBeast),
                Legatus, Phalanx, Falchion, Remus, Quirinus, Zephyros);
            if (body == null)
                return false;
            AI.SelectCard(body);
            return true;
        }

        private bool PrismEffect()
        {
            if (Card.IsDisabled())
                return false;
            bool tokenEffect = ActivateDescription == Util.GetStringId(Prism, 1) ||
                ActivateDescription <= 0 && Duel.Player == 1 &&
                (_prismSummonUsed || Duel.LastSummonPlayer != 0 || !Duel.LastSummonedCards.Contains(Card));
            if (!tokenEffect)
            {
                if (_prismSummonUsed || StopFeedingDraws(CardLocation.Extra))
                    return false;
                return true;
            }
            if (_prismTokenUsed || Duel.Player != 1 || !(OpponentResponse() && Util.IsChainTarget(Card) ||
                Duel.Phase == DuelPhase.BattleStart && Enemy.GetMonsters().Count(c => c.IsFaceup() && c.IsAttack()) >= 2))
                return false;
            return true;
        }

        private bool GeorgiusSummonEffect()
        {
            if (Card.IsDisabled() || _georgiusSummonUsed)
                return false;
            if (ActivateDescription == Util.GetStringId(Georgius, 1))
                return false;
            bool extra = !StopFeedingDraws(CardLocation.Extra) && (Bot.HasInExtra(GaeDearg) ||
                Bot.HasInExtra(Areadbhair) || Bot.HasInExtra(Ascalon) || Bot.HasInExtra(Luin) || Bot.HasInExtra(Vajrayana));
            bool grave = !StopFeedingDraws(CardLocation.Grave) &&
                Bot.Graveyard.Any(c => IsDragunityDragon(c) && c.IsCanRevive() &&
                    (c.Data != null ? c.Data.Level >= 5 : c.Level >= 5));
            if (!extra && !grave)
                return false;
            _georgiusSummonUsed = true;
            return true;
        }

        private bool TzolkinEffect()
        {
            if (Card.IsDisabled() || _tzolkinUsed || StopFeedingDraws(CardLocation.Extra))
                return false;
            return Bot.HasInExtra(CrystalWing);
        }

        private bool VajrayanaEquipEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(Vajrayana, 1))
                return false;
            ClientCard tuner = Pick(Bot.Graveyard.Where(c => IsDragunityDragon(c) &&
                (c.Data != null ? c.Data.Level <= 3 : c.Level <= 3)),
                Phalanx, Falchion, Remus);
            if (tuner == null)
                return false;
            AI.SelectCard(tuner);
            return true;
        }

        private bool SavageEquipEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription == Util.GetStringId(Savage, 1))
                return false;
            if (ActivateDescription != Util.GetStringId(Savage, 0) &&
                !(ActivateDescription <= 0 && Duel.LastSummonPlayer == 0 && Duel.LastSummonedCards.Contains(Card)))
                return false;
            return Bot.Graveyard.Any(c => c.HasType(CardType.Link));
        }

        private bool AscalonFloatEffect()
        {
            if (Card.Location == CardLocation.MonsterZone)
                return false;
            return Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg) || Bot.HasInExtra(Luin);
        }

        // ============================================================
        // 3. Tzolkin Set Trigger
        // ============================================================

        private bool HasTzolkinSet()
        {
            return FreshIdleDecision() && Bot.GetSpellCountWithoutField() < 5 &&
                Duel.MainPhase.SpellSetableCards.Any(c => c.Location == CardLocation.Hand &&
                    TzolkinSetOrder.Contains(c.Id));
        }

        private bool TzolkinTriggerSet()
        {
            // Registration order handles priority among the server's legal Set candidates.
            return OwnMain() && !_tzolkinUsed && Bot.HasInMonstersZone(Tzolkin, true, false, true) &&
                Bot.HasInExtra(CrystalWing) && Bot.GetMonstersInMainZone().Count < 5 &&
                !StopFeedingDraws(CardLocation.Extra);
        }

        // ============================================================
        // 4. Starters & Field Spells
        // ============================================================

        // Ravine shares its two modes per copy. Only spend a second field spell
        // and another discard if the interrupted starter can still be Normal Summoned.
        private bool RetryRavineSearch()
        {
            ClientCard field = Bot.GetFieldSpellCard();
            return field != null && field.IsCode(Ravine) && (field == _interruptedRavine || field.IsDisabled()) &&
                !_normalUsed && !_quirinusSearchUsed && !SearchLocked() && Bot.HasInDeck(Quirinus) &&
                !Bot.HasInHandOrHasInMonstersZone(Quirinus) && Bot.Hand.Count >= 2 &&
                !StopFeedingDraws(CardLocation.Hand, true);
        }

        private bool TerraformingEffect()
        {
            if (!OwnMain() || SearchLocked() || DefaultSpellWillBeNegated())
                return false;
            return Bot.HasInDeck(Ravine) && !Bot.HasInHand(Ravine) &&
                (!Bot.HasInSpellZone(Ravine) || RetryRavineSearch());
        }

        private bool GoldSarcEffect()
        {
            if (!OwnMain() || DefaultSpellWillBeNegated())
                return false;
            // 1. Primarily banish Tempest to trigger its search for Remus / WIND Dragon.
            if (!_tempestUsed && !SearchLocked() && Bot.HasInDeck(Tempest))
                return true;
            // 2. If Pisty is live with no revivable Dragon in GY/Banished, banish a Dragon Tuner for Pisty.
            if (Bot.HasInMonstersZone(Pisty, true, false, true) && !_pistyUsed && GetPistyTargetZones() != 0 &&
                !Bot.Banished.Any(c => c.IsFaceup() && IsDragonMonster(c) && c.IsCanRevive()) &&
                !Bot.Graveyard.Any(c => IsDragonMonster(c) && c.IsCanRevive()) &&
                (Bot.HasInDeck(Falchion) || Bot.HasInDeck(Phalanx)))
                return true;
            // 3. Mid-game fallback when we have no Ravine discard need or Tzolkin set need: bank a follow-up.
            if (Duel.Turn >= 2 && !Bot.HasInSpellZone(Ravine, false, true) && !Bot.HasInHand(Ravine) &&
                !Bot.HasInMonstersZone(Tzolkin, true, false, true) &&
                (Bot.HasInDeck(Quirinus) || Bot.HasInDeck(Remus)))
                return true;
            return false;
        }

        private bool RemusHandSearchEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || _remusSearchUsed || SearchLocked())
                return false;
            if (!Bot.HasInDeck(Ravine))
                return false;
            if (Bot.HasInSpellZone(Ravine, false, true) && !Bot.HasInMonstersZone(Zephyros) &&
                !(RetryRavineSearch() && !Bot.HasInHand(Ravine)))
                return false;
            return true;
        }

        private bool TempestHandSearchEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || _tempestUsed || SearchLocked())
                return false;
            if (ActivateDescription != Util.GetStringId(Tempest, 2))
                return false;
            if (Bot.HasInHand(Remus) || Bot.HasInHandOrInSpellZone(Ravine) ||
                Bot.HasInHand(Terraforming) || Bot.HasInHand(GoldSarc) || !Bot.HasInDeck(Remus))
                return false;
            // A second Quirinus is not a starter after the Normal Summon. Against a live
            // negate, probe with expendable WIND fuel while preserving the normal line.
            bool hasQuirinus = Bot.HasInHand(Quirinus);
            if (hasQuirinus && (Duel.Turn == 1 || _remusSearchUsed || !Bot.HasInDeck(Ravine) ||
                !_normalUsed && !Enemy.GetMonsters().Any(BlocksOpening) ||
                _normalUsed && (Bot.GetMonsterCount() != 0 || !Bot.HasInHand(Legatus) || _legatusSummonUsed)))
                return false;
            var windDiscard = Bot.Hand.Where(c => c != Card && IsWindMonster(c) &&
                (!hasQuirinus || c.IsCode(Phalanx, Falchion, CardId.MulcharmyFuwalos) ||
                    c.IsCode(Quirinus) && (_normalUsed || Bot.Hand.Count(h => h.IsCode(Quirinus)) > 1)))
                .OrderByDescending(c => DiscardScore(c, true, false, true)).FirstOrDefault();
            if (windDiscard == null)
                return false;
            _pendingCost = windDiscard;
            return true;
        }

        private bool RavineFieldActivateEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || DefaultSpellWillBeNegated())
                return false;
            if (Bot.HasInSpellZone(Ravine, false, true))
                return RetryRavineSearch();
            // Don't replace an active DivineWind that hasn't been used yet.
            if (Bot.HasInSpellZone(DivineWind, false, true) && !_divineWindUsed)
                return false;
            // Need at least 1 other card in hand to discard (or want Ravine in GY for DivineWind).
            return Bot.Hand.Count >= 2 || Bot.HasInHand(DivineWind);
        }

        private bool PlanRavineSearch(int target, ClientCard discard)
        {
            if (discard == null || discard.IsCode(Quirinus) && !_normalUsed &&
                Bot.Hand.Count(c => c.IsCode(Quirinus)) == 1)
                return false;
            _ravineMode = 1;
            _ravineSearchId = target;
            _pendingCost = discard;
            return true;
        }

        private bool RavineIgnitionEffect()
        {
            if (Card.Location != CardLocation.SpellZone || !OwnMain() || Card.IsDisabled() || DefaultSpellWillBeNegated())
                return false;
            if (MaxxCOpening() && (_normalUsed || Bot.HasInHand(Quirinus)))
                return false;
            bool isSearch = ActivateDescription == Util.GetStringId(Ravine, 1);
            bool isDump = ActivateDescription == Util.GetStringId(Ravine, 2);
            if (!isSearch && !isDump)
                return false;
            if (Bot.Hand.Count == 0)
                return false;

            if (isSearch)
            {
                if (SearchLocked())
                    return false;
                // A board wipe after our Normal Summon can strand Quirinus in hand.
                // Ravine still enables Legatus, and discarding Remus supplies its tuner.
                if (Duel.Turn > 1 && _normalUsed && Bot.GetMonsterCount() == 0 &&
                    !_legatusSummonUsed && !Bot.HasInHand(Legatus) && Bot.HasInDeck(Legatus) &&
                    !_remusReviveUsed && Bot.HasInHand(Remus) && !StopFeedingDraws(CardLocation.Hand) &&
                    !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.Hand))
                {
                    return PlanRavineSearch(Legatus, Pick(Bot.Hand, Remus));
                }
                // Case 1: Need Quirinus as primary starter (or Lv4 Winged Beast Normal Summon when a Tuner is live!).
                if (!_normalUsed && !Bot.HasInHandOrHasInMonstersZone(Quirinus) && Bot.HasInDeck(Quirinus) &&
                    (!_quirinusSearchUsed || Bot.HasInMonstersZone(Phalanx) || Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Phalanx))))
                {
                    ClientCard remus = Duel.Turn > 1 && !_remusReviveUsed && !Bot.HasInGraveyard(Remus) &&
                        !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.Hand)
                        ? Pick(Bot.Hand, Remus) : null;
                    return PlanRavineSearch(Quirinus, remus ?? ChooseRavineDiscard(Bot.Hand, false));
                }
                // Case 2: Post-Tzolkin / Zephyros extension — fetch Remus or Legatus for Vajrayana -> Savage!
                if (Bot.HasInMonstersZone(Zephyros) && !_remusReviveUsed && !Bot.HasInGraveyard(Remus) &&
                    !Bot.HasInHand(Remus) && Bot.HasInDeck(Remus) && Bot.HasInExtra(Vajrayana))
                {
                    return PlanRavineSearch(Remus, ChooseRavineDiscard(Bot.Hand, true));
                }
                if (Bot.HasInGraveyard(Remus) && !_remusReviveUsed && !_legatusSummonUsed &&
                    !Bot.HasInHand(Legatus) && Bot.HasInDeck(Legatus) && Bot.HasInExtra(Vajrayana) &&
                    !Bot.HasInMonstersZone(Zephyros))
                {
                    return PlanRavineSearch(Legatus, ChooseRavineDiscard(Bot.Hand, false));
                }
                // Case 3: Fallback — grab Legatus if we have a disposable discard,
                // EXCEPT when a Dragunity on field (Quirinus/Romulus) needs Falchion dumped first!
                bool dragunityNeedsFalchionDump = Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)) &&
                    !Bot.HasInGraveyard(Phalanx) && !Bot.HasInGraveyard(Falchion) &&
                    Bot.HasInDeck(Falchion) && !_falchionEquipUsed;
                if (!dragunityNeedsFalchionDump && Bot.HasInDeck(Legatus) && !_legatusSummonUsed && !Bot.HasInHand(Legatus) &&
                    Bot.Hand.Any(c => DiscardScore(c, false, true, true) >= 50))
                {
                    return PlanRavineSearch(Legatus, ChooseRavineDiscard(Bot.Hand, true));
                }
                return false;
            }

            // A live Lance gives Quirinus a body for Striker AND the tuner via Falchion.
            // Dumping Falchion first loses the Striker body and can even discard Lance itself.
            if (!_quirinusBounceUsed && !_divineLanceEquipUsed && !_falchionEquipUsed &&
                Bot.HasInMonstersZone(Quirinus, true, false, true) && Bot.HasInDeck(Falchion) &&
                IdleCanActivate(DivineLance, CardLocation.Hand) && Bot.GetSpellCountWithoutField() <= 3)
                return false;

            // Dump mode: dump Dragon (Falchion / Phalanx / Tempest) when search isn't needed or Droll is up.
            // If any Dragunity (Quirinus, Romulus, etc.) is on field and Falchion is unused, dumping Falchion
            // directly equips Phalanx -> SS -> GaeDearg / HieraticSeal!
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)) &&
                !Bot.HasInGraveyard(Phalanx) && !Bot.HasInGraveyard(Falchion) &&
                Bot.HasInDeck(Falchion) && !_falchionEquipUsed &&
                Bot.Hand.Any(c => !c.IsCode(Quirinus) && DiscardScore(c, false, false, true) >= -45))
            {
                _ravineMode = 2;
                _pendingCost = ChooseRavineDiscard(Bot.Hand, false);
                return _pendingCost != null;
            }
            if (SearchLocked() && !Bot.HasInGraveyard(Falchion) && !_falchionEquipUsed && Bot.HasInDeck(Falchion) &&
                Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)))
            {
                _ravineMode = 2;
                _pendingCost = ChooseRavineDiscard(Bot.Hand, false);
                return _pendingCost != null;
            }
            // Also allow dumping Tempest (when GY has 2+ WIND/Dragon fuel) or missing Phalanx/Falchion with disposable discard.
            if (Bot.Hand.Any(c => DiscardScore(c, false, true, true) >= 60))
            {
                bool canDumpTempest = !_tempestUsed && Bot.HasInDeck(Tempest) && !Bot.HasInGraveyard(Tempest) &&
                    Bot.Graveyard.Count(c => IsWindOrDragonMonster(c) && !c.IsCode(Phalanx, Luin, Prism)) >= 2;
                bool canDumpTuner = !Bot.HasInGraveyard(Phalanx) && Bot.HasInDeck(Phalanx) &&
                    (Bot.HasInExtra(Luin) || Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(Trisukta));
                if (canDumpTempest || canDumpTuner)
                {
                    _ravineMode = 2;
                    _pendingCost = ChooseRavineDiscard(Bot.Hand, true);
                    return _pendingCost != null;
                }
            }
            return false;
        }

        private bool DivineWindFieldActivateEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || DefaultSpellWillBeNegated() || _divineWindUsed)
                return false;
            if (MaxxCOpening() && Bot.HasInMonstersZone(Quirinus) &&
                (Bot.HasInHand(DivineLance) || IdleCanActivate(Falchion, CardLocation.Hand) ||
                 IdleCanActivate(Falchion, CardLocation.Grave) || StopFeedingDraws(CardLocation.Hand)))
                return false;
            if (Bot.HasInSpellZone(DivineWind, false, true))
                return false;
            // Activate over Ravine when Ravine has already been used (puts Ravine in GY so DivineWind applies BOTH effects!).
            bool ravineInGyOrField = Bot.HasInGraveyard(Ravine) || Bot.HasInSpellZone(Ravine, false, true);
            bool hasGyTarget = Bot.Graveyard.Any(IsDragonOrWingedBeast);
            if (Bot.HasInSpellZone(Ravine, true, true) && !_ravineActivatedOnce &&
                IdleCanActivate(Ravine, CardLocation.SpellZone))
                return false;
            if (ravineInGyOrField && hasGyTarget)
                return true;
            return CanDivineWindSummonUseful();
        }

        private bool CanDivineWindSummonUseful()
        {
            if (Bot.GetMonstersInMainZone().Count >= 5 || StopFeedingDraws(CardLocation.Hand))
                return false;
            var handDrag = Bot.Hand.Where(c => c.IsMonster() && c.HasSetcode(DragunitySetcode)).ToList();
            if (handDrag.Count == 0)
                return false;
            if (MaxxCOpening() && Bot.HasInMonstersZone(Quirinus))
                return handDrag.Any(c => c.IsCode(Remus, Falchion, Phalanx));
            // On a finished T1 board (Georgius + HieraticSeal already up and 3+ monsters), don't clog zones with a brick!
            if (Duel.Turn == 1 && Bot.HasInMonstersZone(Georgius) && Bot.HasInMonstersZone(HieraticSeal) &&
                Bot.GetMonstersInMainZone().Count >= 3)
            {
                bool canExtendToSynchro = handDrag.Any(c => c.Level == 4 && c.HasRace(CardRace.WindBeast)) &&
                    (Bot.HasInDeck(Phalanx) || !_remusReviveUsed && Bot.HasInGraveyard(Remus)) &&
                    (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg));
                return canExtendToSynchro;
            }
            // Need an actual deck equip (Phalanx/Falchion) OR Quirinus OR a field partner OR going-second battle.
            bool hasDeckEquip = Bot.GetSpellCountWithoutField() < 5 && (Bot.HasInDeck(Phalanx) || Bot.HasInDeck(Falchion));
            bool hasFieldPartner = SpareMaterials().Any(IsDragonOrWingedBeast);
            return hasDeckEquip || hasFieldPartner || handDrag.Any(c => c.IsCode(Quirinus) && !_quirinusSearchUsed) ||
                Duel.Turn > 1;
        }

        private bool DivineWindIgnitionEffect()
        {
            if (Card.Location != CardLocation.SpellZone || !OwnMain() || Card.IsDisabled() ||
                _divineWindUsed || DefaultSpellWillBeNegated())
                return false;
            return Bot.Graveyard.Any(IsDragonOrWingedBeast) || CanDivineWindSummonUseful();
        }

        // ============================================================
        // 5. Quirinus Core Engine & Extra Deck Ladders
        // ============================================================

        private bool QuirinusNormalSummon()
        {
            if (!OwnMain() || StopFeedingDraws(CardLocation.Hand, true))
                return false;
            return true;
        }

        private bool DivineLanceActivateEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || DefaultSpellWillBeNegated())
                return false;
            var dragunityMonsters = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)).ToList();
            ClientCard target = Pick(dragunityMonsters,
                Quirinus, Legatus, Romulus, Georgius, Areadbhair, Ascalon, Vajrayana, GaeDearg, Luin, Remus, Phalanx, Falchion)
                ?? dragunityMonsters.FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool DivineLanceEquipEffect()
        {
            if (Card.Location != CardLocation.SpellZone || !OwnMain() || Card.IsDisabled() ||
                _divineLanceEquipUsed || DefaultSpellWillBeNegated())
                return false;
            if (Bot.GetSpellCountWithoutField() >= 5)
                return false;
            return Bot.HasInDeck(Falchion) || Bot.HasInDeck(Phalanx) || Bot.HasInDeck(Remus);
        }

        private bool QuirinusBounceEffect()
        {
            if (Card.Location != CardLocation.MonsterZone || !OwnMain() || Card.IsDisabled() || _quirinusBounceUsed)
                return false;
            // Keep Lance + Falchion for battle protection unless the bounce completes Seal.
            if (MaxxCOpening() && !SpareMaterials().Any(IsDragonMonster))
                return false;
            if (ActivateDescription != Util.GetStringId(Quirinus, 1))
                return false;
            if (StopFeedingDraws(CardLocation.Hand))
                return false;
            // Main combo: bounce equipped Falchion from SZone, then SS Falchion from hand!
            ClientCard eqFalchion = Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Falchion));
            if (eqFalchion != null && Bot.GetMonstersInMainZone().Count < 5)
            {
                _pendingTarget = eqFalchion;
                return true;
            }
            // Fallback 1: bounce equipped Phalanx/Remus if we want to SS a Dragunity from hand (or free a zone).
            ClientCard eqOther = Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() &&
                c.HasSetcode(DragunitySetcode) && c.Data != null && c.Data.HasType(CardType.Monster) && !c.IsCode(Luin));
            if (eqOther != null && Bot.GetMonstersInMainZone().Count < 5 &&
                (!Bot.HasInDeck(Falchion) || Bot.Hand.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode))))
            {
                _pendingTarget = eqOther;
                return true;
            }
            // Fallback 2 (post-disruption / going second): bounce another non-boss Dragunity monster on field
            // to SS a Dragunity extender from hand (e.g. Falchion/Phalanx/Legatus).
            if (Bot.Hand.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode) && c.IsCode(Falchion, Phalanx, Legatus, Remus)))
            {
                ClientCard fieldDragunity = Bot.GetMonsters().Where(c => c != Card && c.IsFaceup() &&
                    c.HasSetcode(DragunitySetcode) &&
                    !c.IsCode(Georgius, Areadbhair, Ascalon, Vajrayana, Luin) &&
                    !(c.IsCode(GaeDearg) && !_gaeDeargUsed) &&
                    !(c.IsCode(Romulus) && !_romulusSearchUsed))
                    .OrderByDescending(c => c.IsDisabled()).ThenBy(c => c.Attack).FirstOrDefault();
                if (fieldDragunity != null)
                {
                    _pendingTarget = fieldDragunity;
                    return true;
                }
            }
            return false;
        }

        private bool FalchionBanishRemovalEffect(bool urgentOnly)
        {
            if (Card.Location != CardLocation.SpellZone || !OwnMain() || Card.IsDisabled() || _falchionBanishUsed)
                return false;
            // Going second / mid-game: banish a threatening face-up opponent card while equipped.
            if (Duel.Turn == 1)
                return false;
            // Don't throw away Falchion if Quirinus still needs to bounce it for combo.
            if (Bot.HasInMonstersZone(Quirinus, true, false, true) && !_quirinusBounceUsed &&
                !Bot.HasInMonstersZone(Striker) && !Bot.HasInMonstersZone(Romulus))
                return false;
            ClientCard target = EnemyTarget(false, Enemy.GetMonsters().Where(c =>
                    IsThreat(c) || BoardBreakRank(c) >= BreakRank.Negate)
                .Concat(Enemy.GetSpells().Where(c => c.IsFaceup() && IsUsefulBackrowTarget(c) &&
                    !Enemy.GetMonsters().Any(IsActiveBlackChaos))));
            if (target == null || urgentOnly && (BoardBreakRank(target) < BreakRank.Disruption ||
                target.Location == CardLocation.SpellZone && IdleCanActivate(Legatus, CardLocation.MonsterZone) &&
                Bot.HasInMonstersZone(Legatus, true, false, true) && LegatusTarget(false) == target))
                return false;
            _pendingTarget = target;
            return true;
        }

        private bool LegatusBackrowDestroyEffect()
        {
            if (Card.Location != CardLocation.MonsterZone || !OwnMain() || Card.IsDisabled())
                return false;
            ClientCard target = LegatusTarget(false);
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool StrikerCoreSummon()
        {
            if (MaxxCOpening())
                return false;
            if (!OwnMain() || Bot.HasInMonstersZone(Striker) || Bot.HasInMonstersZone(Romulus) ||
                Bot.HasInMonstersZone(Prism) || Bot.HasInMonstersZone(Georgius) || StopFeedingDraws())
                return false;
            // Main combo: link off Falchion so Falchion's GY effect can equip Phalanx to Quirinus!
            ClientCard falchion = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Falchion));
            if (falchion != null && !_falchionEquipUsed &&
                Bot.GetMonsters().Any(c => c != falchion && c.IsFaceup() && c.HasSetcode(DragunitySetcode)))
                return SelectExtraMaterials(new[] { falchion }, HintMsg.LinkMaterial);
            return false;
        }

        private bool FalchionEquipEffect()
        {
            if (!OwnMain() || _falchionEquipUsed || MaxxCOpening() && StopFeedingDraws(CardLocation.SpellZone))
                return false;
            if (Card.Location != CardLocation.Grave && Card.Location != CardLocation.Hand)
                return false;
            if (Bot.GetSpellCountWithoutField() >= 5)
                return false;
            // Prefer activating from Grave (after StrikerDragon) over Hand ONLY when Quirinus actually has
            // a live way to equip & bounce Falchion (DivineLance/DivineWind/already equipped).
            // If Quirinus was Ashed with no Lance/Wind, immediately banish Falchion from hand to equip Phalanx!
            bool quirinusHasLiveEquipRoute = Bot.HasInMonstersZone(Quirinus, true, false, true) &&
                !_quirinusBounceUsed && Bot.GetMonstersInMainZone().Count < 5 && Bot.HasInExtra(Striker) &&
                (Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Falchion)) ||
                 Bot.HasInHandOrInSpellZone(DivineLance) && !_divineLanceEquipUsed ||
                 Bot.HasInHandOrInSpellZone(DivineWind) && !_divineWindUsed);
            if (Card.Location == CardLocation.Hand && quirinusHasLiveEquipRoute && !MaxxCOpening())
                return false;
            var dragunityTargets = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)).ToList();
            ClientCard target = Pick(dragunityTargets,
                Quirinus, Legatus, Romulus, Georgius, Luin, Remus, Vajrayana, GaeDearg, Areadbhair, Ascalon, Phalanx, Falchion)
                ?? dragunityTargets.FirstOrDefault();
            if (target == null)
                return false;
            if (!Bot.HasInDeck(Phalanx) && !Bot.HasInGraveyard(Phalanx) &&
                !Bot.HasInDeck(Remus) && !Bot.HasInGraveyard(Remus))
                return false;
            _pendingTarget = target;
            return true;
        }

        private bool PhalanxSpecialSummonEffect()
        {
            if (Card.Location != CardLocation.SpellZone || !OwnMain() || Card.IsDisabled())
                return false;
            if (Bot.GetMonstersInMainZone().Count >= 5 || StopFeedingDraws(CardLocation.SpellZone))
                return false;
            return true;
        }

        private bool NormalForTrisuktaBridge()
        {
            if (Duel.Turn != 1 || _normalUsed || !FreshIdleDecision() || !CanSummonNonDragonExtra() ||
                StopFeedingDraws(CardLocation.Hand, true) || StopFeedingDraws() || _trisuktaReviveUsed ||
                _prismSummonUsed || _romulusSearchUsed || !Bot.HasInExtra(Prism) || !Bot.HasInExtra(Luin) ||
                !Bot.HasInExtra(Romulus) || !Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(Trisukta)))
                return false;
            var bodies = Bot.GetMonsters();
            return bodies.Count == 2 && bodies.Any(c => c.IsFaceup() && c.IsCode(Phalanx) && c.Level == 2) &&
                bodies.Any(c => c.IsFaceup() && c.IsCode(Legatus, Quirinus) && c.Level == 4);
        }

        private bool TrisuktaSummon()
        {
            if (!OwnMain() || !CanSummonNonDragonExtra() || _trisuktaReviveUsed || StopFeedingDraws())
                return false;
            // Main combo: only summon Trisukta when we have Striker (or another Dragon/Winged Beast)
            // so Striker + revived Phalanx -> Romulus, then Romulus + Trisukta -> Prism!
            // Without Striker (e.g. Legatus + Phalanx), GaeDearg is much stronger.
            ClientCard phalanx = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Phalanx) && c.Level == 2);
            ClientCard lv4 = Pick(Bot.GetMonsters().Where(c => c.IsFaceup() && !c.HasType(CardType.Tuner) && c.Level == 4),
                Quirinus, Legatus, Zephyros);
            if (phalanx != null && lv4 != null)
            {
                bool hasRomulusBridge = Bot.HasInMonstersZone(Striker) ||
                    Bot.GetMonsters().Any(c => c.IsFaceup() && c != phalanx && c != lv4 &&
                        !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c));
                if (!hasRomulusBridge)
                    return false;
                // Make sure Quirinus has already done its bounce if DivineLance/Falchion is still equipped!
                if (lv4.IsCode(Quirinus) && !_quirinusBounceUsed &&
                    Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Falchion, DivineLance)))
                    return false;
                return SelectExtraMaterials(new[] { phalanx, lv4 }, HintMsg.SynchroMaterial);
            }
            return false;
        }

        private bool RomulusCoreSummon()
        {
            if (!OwnMain() || Bot.HasInMonstersZone(Romulus) || Bot.HasInMonstersZone(Prism) ||
                Bot.HasInMonstersZone(Georgius) || StopFeedingDraws())
                return false;
            // Main combo: keep Trisukta on field for Prism!
            ClientCard striker = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Striker));
            ClientCard trisukta = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Trisukta));
            if (trisukta != null)
            {
                if (striker != null)
                {
                    ClientCard partner = Pick(Bot.GetMonsters().Where(c => c.IsFaceup() && c != striker && c != trisukta &&
                        !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c)),
                        Phalanx, Falchion, Remus, Quirinus, Legatus, Zephyros);
                    if (partner != null)
                        return SelectExtraMaterials(new[] { striker, partner }, HintMsg.LinkMaterial);
                }
                // Disrupted-Quirinus recovery (e.g. Quirinus Impermed + DivineWind/Legatus):
                // Link 2 non-Trisukta Dragon/Winged Beast bodies into Romulus while preserving Trisukta for Prism!
                var nonTrisukta = Bot.GetMonsters().Where(c => c.IsFaceup() && c != trisukta &&
                    !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c))
                    .OrderBy(MaterialCost).ToList();
                if (nonTrisukta.Count >= 2 &&
                    MaterialGroups(nonTrisukta, 2, 2).Any(g => LinkValueMatches(g, 2) &&
                        SelectExtraMaterials(g, HintMsg.LinkMaterial)))
                    return true;
            }
            return false;
        }

        private bool PrismCoreSummon()
        {
            if (!OwnMain() || !CanSummonNonDragonExtra() || _prismSummonUsed ||
                !Bot.HasInExtra(Luin) || StopFeedingDraws())
                return false;
            // Main combo: Romulus(Link-2, EMZ) + Trisukta(Lv6 Tuner) -> Prism(EMZ), Level sum = 6 -> Luin!
            ClientCard romulus = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Romulus));
            ClientCard trisukta = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Trisukta) && c.HasType(CardType.Tuner));
            if (romulus != null && trisukta != null)
                return SelectExtraMaterials(new[] { romulus, trisukta }, HintMsg.LinkMaterial);
            return false;
        }

        private bool PistyCoreSummon()
        {
            if (!OwnMain() || _pistyUsed || Bot.HasInMonstersZone(Pisty) || StopFeedingDraws())
                return false;
            // Main combo: Prism in EMZ[5] (or EMZ[6]) + Luin equipped & summoned Phalanx -> Link Phalanx into Pisty at M[0]!
            ClientCard prism = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Prism) && c.Sequence >= 5);
            if (prism == null)
                return false;
            // Must have a Dragon in GY/Banished to revive (Falchion in Banished is ideal!).
            bool hasDragonTarget = Bot.Banished.Any(c => c.IsFaceup() && IsDragonMonster(c) && c.IsCanRevive()) ||
                Bot.Graveyard.Any(c => IsDragonMonster(c) && c.IsCanRevive());
            if (!hasDragonTarget)
                return false;
            // The material vacates its zone before Pisty lands. Keep the shared arrow free.
            int landing = prism.Sequence == 5 ? 0 : 2;
            ClientCard mat = Pick(Bot.GetMonsters().Where(c => c.IsFaceup() && IsDragonMonster(c) &&
                !c.HasType(CardType.Link | CardType.Xyz) && c.Level <= 4 &&
                (Bot.MonsterZone[landing] == null || Bot.MonsterZone[landing] == c) &&
                (Bot.MonsterZone[landing + 1] == null || Bot.MonsterZone[landing + 1] == c)),
                Phalanx, Falchion);
            if (mat == null)
                return false;
            return SelectExtraMaterials(new[] { mat }, HintMsg.LinkMaterial);
        }

        private bool PistyEffect()
        {
            if (Card.IsDisabled() || _pistyUsed || !OwnMain() || StopFeedingDraws(CardLocation.Grave | CardLocation.Removed))
                return false;
            if (GetPistyTargetZones() == 0)
                return false;
            // Prefer Falchion from Banished (Tuner for Prism + Falchion -> Georgius!), else any Dragon Tuner / Dragon.
            ClientCard target = Pick(Bot.Banished.Where(c => c.IsFaceup() && IsDragonMonster(c) && c.IsCanRevive()),
                Falchion, Phalanx, Remus)
                ?? Pick(Bot.Graveyard.Where(c => IsDragonMonster(c) && c.IsCanRevive()),
                    Falchion, Phalanx, Remus, GaeDearg, Luin, Vajrayana);
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool GeorgiusCoreSummon()
        {
            if (!OwnMain() || Bot.HasInMonstersZone(Georgius) || StopFeedingDraws())
                return false;
            ClientCard prism = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Prism));
            if (prism == null)
                return false;
            // Phalanx, Pisty summon and revival all precede this executor. If none was accepted,
            // do not wait for an unavailable action or a revival with no useful target.
            // Main combo: Prism(Link-3) + Falchion(Tuner) -> Georgius(M[1]), preserving Luin(6) for Tzolkin!
            ClientCard tuner = Pick(Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Tuner) &&
                c != prism && !c.IsCode(Luin)),
                Falchion, Phalanx, Remus);
            if (tuner != null)
                return SelectExtraMaterials(new[] { prism, tuner }, HintMsg.LinkMaterial);
            ClientCard luin = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Luin));
            if (luin != null)
                return SelectExtraMaterials(new[] { prism, luin }, HintMsg.LinkMaterial);
            return false;
        }

        private bool GaeDeargEffect()
        {
            if (Card.IsDisabled() || _gaeDeargUsed || !OwnMain() || SearchLocked())
                return false;
            if (MaxxCOpening() && StopFeedingDraws() && Bot.HasInDeck(Quirinus) && !Bot.HasInHand(Quirinus) &&
                Bot.Hand.Any(c => IsDragonOrWingedBeast(c) && DiscardScore(c, false, true, true) >= 70))
            {
                _gaeDeargTargetId = Quirinus;
                return true;
            }
            // On 2-card fallback (no Georgius/Prism yet and Falchion unused): dump Falchion to equip Phalanx -> Striker -> Romulus!
            if (!Bot.HasInMonstersZone(Georgius) && !Bot.HasInMonstersZone(Romulus) && !_falchionEquipUsed &&
                !Bot.HasInGraveyard(Falchion) && Bot.HasInDeck(Falchion))
            {
                _gaeDeargTargetId = Falchion;
                return true;
            }
            // Decide search target cleanly before activating.
            bool hasFieldToBounce = Bot.HasInSpellZone(DivineWind, false, true) || Bot.HasInSpellZone(Ravine, false, true);
            if (hasFieldToBounce && !_zephyrosUsedInDuel && !Bot.HasInGraveyard(Zephyros) && Bot.HasInDeck(Zephyros))
            {
                _gaeDeargTargetId = Zephyros;
                return true;
            }
            if (!_remusSearchUsed && !Bot.HasInHand(Remus) && !Bot.HasInGraveyard(Remus) && Bot.HasInDeck(Remus))
            {
                _gaeDeargTargetId = Remus;
                return true;
            }
            if (!_zephyrosUsedInDuel && !Bot.HasInGraveyard(Zephyros) && Bot.HasInDeck(Zephyros) &&
                Bot.GetSpells().Any(c => c.IsFaceup()))
            {
                _gaeDeargTargetId = Zephyros;
                return true;
            }
            if (!_falchionEquipUsed && !Bot.HasInGraveyard(Falchion) && Bot.HasInDeck(Falchion))
            {
                _gaeDeargTargetId = Falchion;
                return true;
            }
            if (!Bot.HasInGraveyard(Phalanx) && Bot.HasInDeck(Phalanx))
            {
                _gaeDeargTargetId = Phalanx;
                return true;
            }
            if (!_legatusSummonUsed && !Bot.HasInHand(Legatus) && Bot.HasInDeck(Legatus))
            {
                _gaeDeargTargetId = Legatus;
                return true;
            }
            return false;
        }

        private bool TzolkinSummon()
        {
            if (!OwnMain() || _tzolkinUsed || !Bot.HasInExtra(CrystalWing) || StopFeedingDraws())
                return false;
            // Gae Dearg already had priority in this idle decision. Don't wait for a declined search.
            if (!HasTzolkinSet())
                return false;
            // Pair Lv5+ Tuner (Luin Lv6) + same-level non-Tuner (GaeDearg / Vajrayana / Magnamhut Lv6).
            var tuners = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasType(CardType.Tuner) && c.Level >= 5).ToList();
            var nonTuners = Bot.GetMonsters().Where(c => c.IsFaceup() && !c.HasType(CardType.Tuner) && c.Level >= 5 &&
                !c.IsCode(CrystalWing, Savage, Areadbhair, Ascalon)).ToList();
            foreach (ClientCard t in tuners)
            {
                ClientCard nt = nonTuners.FirstOrDefault(c => c.Level == t.Level);
                if (nt != null)
                    return SelectExtraMaterials(new[] { t, nt }, HintMsg.ToGrave);
            }
            return false;
        }

        private bool HieraticSealCoreSummon()
        {
            if (!OwnMain() || Bot.HasInMonstersZone(HieraticSeal) || StopFeedingDraws())
                return false;
            // TzolkinTriggerSet runs first; reaching this point means it cannot trigger now.
            // Must have an EMZ free so HieraticSeal's ① bounce is live.
            if (Bot.GetMonstersInExtraZone().Any(c => !c.IsCode(Tzolkin, Pisty)))
                return false;
            ClientCard pisty = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Pisty));
            ClientCard tzolkin = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Tzolkin));
            if (pisty != null && tzolkin != null && (_pistyUsed || GetPistyTargetZones() == 0))
                return SelectExtraMaterials(new[] { pisty, tzolkin }, HintMsg.LinkMaterial);
            return false;
        }

        // ============================================================
        // 6. Late Extensions, Board Breakers & Fallbacks
        // ============================================================

        private bool AscalonBanishEffect(bool urgentOnly)
        {
            if (Card.Location != CardLocation.MonsterZone || !OwnMain() || Card.IsDisabled())
                return false;
            ClientCard target = EnemyTarget(true, Enemy.GetMonsters());
            if (target == null || urgentOnly && BoardBreakRank(target) < BreakRank.Negate)
                return false;
            ClientCard cost = Bot.Graveyard.Where(c => c.IsMonster() && c.HasSetcode(DragunitySetcode))
                .OrderBy(c => c.IsCode(Phalanx, Falchion, Remus, Quirinus) ? 2 : c.IsCode(Luin) ? 3 : 0)
                .FirstOrDefault();
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool ZephyrosEffect()
        {
            if (Card.Location != CardLocation.Grave || !OwnMain() || _zephyrosUsedInDuel ||
                Bot.LifePoints <= 400 || Bot.GetMonstersInMainZone().Count >= 5 ||
                StopFeedingDraws(CardLocation.Grave))
                return false;
            // Wait until Pisty is off the field (Zephyros is Winged Beast, cannot SS under Pisty!).
            if (PistyOnField())
                return false;
            // Wait until Tzolkin + HieraticSeal are done during opening line.
            if (Bot.HasInMonstersZone(Tzolkin))
                return false;
            ClientCard bounce = Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() && c.IsCode(Ravine))
                ?? Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() && c.IsCode(DivineWind))
                ?? Bot.GetSpells().FirstOrDefault(c => c.IsFaceup() && c.IsCode(DivineLance));
            if (bounce == null)
                return false;
            // Only summon Zephyros if bouncing unlocks a real Synchro / Link / Ravine follow-up or T2+ battle!
            bool ravineReuse = bounce.IsCode(Ravine) && Bot.Hand.Count >= 1 &&
                (!_remusReviveUsed && Bot.HasInDeck(Remus) && (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg)) ||
                 !_normalUsed && !_quirinusSearchUsed && Bot.HasInDeck(Quirinus) ||
                 !_falchionEquipUsed && Bot.HasInDeck(Falchion) && Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode)));
            bool hasSynchroPartner =
                SpareMaterials().Any(c => c.HasType(CardType.Tuner) && IsDragonMonster(c) && c.Level == 2) &&
                    (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg) || Bot.HasInExtra(Trisukta)) ||
                Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Phalanx)) &&
                    (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg)) ||
                !_remusReviveUsed && Bot.HasInGraveyard(Remus) &&
                    (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg)) ||
                SpareMaterials().Any(c => c.IsCode(Luin) && c.Level == 6) &&
                    (Bot.HasInExtra(Ascalon) || Bot.HasInExtra(Areadbhair));
            bool hasLinkPartner = !Bot.HasInMonstersZone(Romulus) && !_romulusSearchUsed && Bot.HasInExtra(Romulus) &&
                SpareMaterials().Any(c => !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c));
            bool battlePush = Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                (Enemy.GetMonsterCount() == 0 || Bot.GetMonstersInMainZone().Count < 4);
            if (!(ravineReuse || hasSynchroPartner || hasLinkPartner || battlePush))
                return false;
            AI.SelectCard(bounce);
            return true;
        }

        private bool LegatusSpecialSummonEffect()
        {
            if (Card.Location != CardLocation.Hand || !OwnMain() || _legatusSummonUsed ||
                Bot.GetMonstersInMainZone().Count >= 5 || StopFeedingDraws(CardLocation.Hand))
                return false;
            if (MaxxCOpening() && Bot.HasInMonstersZone(Quirinus) && Enemy.GetSpellCount() == 0)
                return false;
            if (PistyOnField())
                return false;
            // On the Quirinus opening, wait until Pisty/Tzolkin are cleared so we don't clog zones.
            if (Bot.HasInMonstersZone(Prism) || Bot.HasInMonstersZone(Tzolkin))
                return false;
            // Do not clog zones with an unused Legatus on a finished board; require a real Synchro/Link/S-T pop/battle exit!
            bool hasTunerReady =
                SpareMaterials().Any(c => c.HasType(CardType.Tuner) && IsDragonMonster(c) && c.Level == 2) ||
                Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Phalanx)) ||
                !_remusReviveUsed && Bot.HasInGraveyard(Remus) && !CanStillDoPrismLine() ||
                !_falchionEquipUsed && (Bot.HasInHand(Falchion) || Bot.HasInGraveyard(Falchion));
            bool canSynchro = hasTunerReady &&
                (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg) || Bot.HasInExtra(Trisukta)) ||
                SpareMaterials().Any(c => c.IsCode(Luin) && c.Level == 6) &&
                (Bot.HasInExtra(Ascalon) || Bot.HasInExtra(Areadbhair));
            bool canLinkRomulus = !Bot.HasInMonstersZone(Romulus) && !_romulusSearchUsed && Bot.HasInExtra(Romulus) &&
                SpareMaterials().Any(c => !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c));
            bool canPopBackrow = LegatusTarget(false) != null;
            bool canEquipLance = Bot.HasInHand(DivineLance) && !_divineLanceEquipUsed &&
                !Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode));
            bool battlePush = Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                (Enemy.GetMonsterCount() == 0 || Bot.GetMonstersInMainZone().Count < 4);
            // If Georgius is already up with 4 monsters on field (only 1 zone left for opp-turn Areadbhair),
            // only SS Legatus when it immediately fuses off into a Synchro/Link!
            if (Duel.Turn == 1 && Bot.HasInMonstersZone(Georgius) && Bot.GetMonstersInMainZone().Count >= 4 &&
                !(canSynchro || canLinkRomulus))
                return false;
            return canSynchro || canLinkRomulus || canPopBackrow || canEquipLance || battlePush;
        }

        private bool RemusGraveSummonEffect()
        {
            if (Card.Location != CardLocation.Grave || !OwnMain() || _remusReviveUsed ||
                Bot.GetMonstersInMainZone().Count >= 5 || StopFeedingDraws(CardLocation.Grave))
                return false;
            // CRITICAL: Remus ② locks Extra Deck to Dragons for the rest of the turn!
            // Never activate while we can still execute the Trisukta -> Prism opening line.
            if (!MaxxCOpening() && CanStillDoPrismLine() && !Bot.HasInMonstersZone(GaeDearg))
                return false;
            // After Quirinus loses its search, Remus itself can complete Gae Dearg.
            // If a live Romulus can already find Divine Wind, keep Remus in the GY for it.
            if (FreshIdleDecision() && !_romulusSearchUsed && !SearchLocked() && !_divineWindUsed &&
                Bot.HasInDeck(DivineWind) && Bot.HasInSpellZone(Ravine, false, true) &&
                Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(Romulus)) &&
                SpareMaterials().Count(c => IsDragonOrWingedBeast(c) && !c.HasType(CardType.Token)) >= 2)
                return false;
            // Worth reviving when we have a spare Lv4 Winged Beast (Legatus/Zephyros/Quirinus) for Vajrayana/GaeDearg,
            // or a spare body for Romulus/HieraticSeal. Never count protected bosses as Synchro fodder,
            // never revive a redundant 2nd Lv2 Dragon Tuner, and remember Remus can ONLY Synchro Dragunity monsters!
            bool alreadyHasLv2DragonTuner = SpareMaterials().Any(c => c.HasType(CardType.Tuner) && IsDragonMonster(c) && c.Level == 2);
            bool hasSynchroPartner = !alreadyHasLv2DragonTuner && SpareMaterials().Any(c => !c.HasType(CardType.Tuner) &&
                (c.Level == 4 && c.HasRace(CardRace.WindBeast) && (Bot.HasInExtra(Vajrayana) || Bot.HasInExtra(GaeDearg)) ||
                 c.Level == 8 && (Bot.HasInExtra(Ascalon) || Bot.HasInExtra(Areadbhair))));
            bool hasLinkPartner = SpareMaterials().Any(c => IsDragonOrWingedBeast(c) &&
                (!Bot.HasInMonstersZone(Romulus) && !_romulusSearchUsed && Bot.HasInExtra(Romulus) ||
                 IsDragonMonster(c) && !Bot.HasInMonstersZone(HieraticSeal) && Bot.HasInExtra(HieraticSeal) &&
                 Bot.GetMonstersInExtraZone().Count == 0));
            return hasSynchroPartner || hasLinkPartner;
        }

        private bool CanStillDoPrismLine()
        {
            if (_dragonExtraLock || _prismSummonUsed || !Bot.HasInExtra(Prism) || !Bot.HasInExtra(Luin))
                return false;
            if (Bot.HasInMonstersZone(Georgius) || Bot.HasInMonstersZone(HieraticSeal))
                return false;
            if (Bot.HasInMonstersZone(Trisukta) || Bot.HasInMonstersZone(Prism))
                return true;
            if (Bot.HasInMonstersZone(Romulus) &&
                (Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasType(CardType.Tuner)) ||
                 IdleCanActivate(Phalanx, CardLocation.SpellZone)))
                return true;
            if (Bot.HasInMonstersZone(Quirinus, true, false, true))
            {
                bool hasFollowupEquip = Bot.HasInMonstersZone(Striker) ||
                    Bot.HasInGraveyard(Falchion) && !_falchionEquipUsed ||
                    Bot.HasInHandOrInSpellZone(DivineLance) && !_divineLanceEquipUsed ||
                    Bot.HasInHandOrInSpellZone(DivineWind) && !_divineWindUsed ||
                    !_quirinusBounceUsed && Bot.GetSpells().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode) && c.HasType(CardType.Monster));
                if (hasFollowupEquip)
                    return true;
            }
            // Even if Quirinus was Impermed/Veilered, if we already have Phalanx + another body for Trisukta + Romulus, Prism is still live!
            if (Bot.HasInMonstersZone(Quirinus) && Bot.HasInMonstersZone(Phalanx) &&
                Bot.GetMonsters().Count(c => c.IsFaceup() && !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c)) >= 3)
                return true;
            if (!_normalUsed && Bot.HasInHand(Quirinus))
                return true;
            return false;
        }

        private bool AscalonSummon()
        {
            if (!OwnMain() || Duel.Turn == 1 || StopFeedingDraws())
                return false;
            if (EnemyTarget(true, Enemy.GetMonsters()) == null)
                return false;
            // A Dragunity material can itself supply the first banish cost.
            bool fuel = Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode));
            bool toGrave = !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.MonsterZone);
            return SynchroGroups(10, true, 6).Any(g => (fuel || toGrave &&
                g.Any(c => c.HasSetcode(DragunitySetcode) && !c.IsCode(Remus) && !c.HasType(CardType.Token))) &&
                SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool VajrayanaSummon()
        {
            if (!OwnMain() || StopFeedingDraws())
                return false;
            if (CanStillDoPrismLine() && !Bot.HasInMonstersZone(GaeDearg))
                return false;
            // Don't summon Vajrayana over GaeDearg when we haven't used GaeDearg yet and have no Romulus/Georgius.
            if (!Bot.HasInMonstersZone(Georgius) && !Bot.HasInMonstersZone(Romulus) && !_gaeDeargUsed && Bot.HasInExtra(GaeDearg))
                return false;
            // Vajrayana: Dragon Tuner + Winged Beast non-Tuner = 6.
            // Ideal when Phalanx is in GY so Vajrayana -> Phalanx -> Savage(8)!
            if (!Bot.Graveyard.Any(c => IsDragunityDragon(c) && (c.Data != null ? c.Data.Level <= 3 : c.Level <= 3)) &&
                Duel.Turn == 1)
                return false;
            var tuners = SpareMaterials().Where(c => c.HasType(CardType.Tuner) && IsDragonMonster(c) && c.Level == 2).ToList();
            var nonTuners = SpareMaterials().Where(c => !c.HasType(CardType.Tuner) && c.HasRace(CardRace.WindBeast) && c.Level == 4)
                .OrderByDescending(c => c.IsCode(Legatus, Zephyros)).ToList();
            if (tuners.Count > 0 && nonTuners.Count > 0)
                return SelectExtraMaterials(new[] { tuners[0], nonTuners[0] }, HintMsg.SynchroMaterial);
            return false;
        }

        private bool SavageSummon(bool protectLethal)
        {
            if (!OwnMain() || StopFeedingDraws() || !Bot.Graveyard.Any(c => c.HasType(CardType.Link)))
                return false;
            // Note: Remus cannot be used for non-Dragunity Synchro!
            return SynchroGroups(8, false, 6, true).Any(g =>
                (!protectLethal || Bot.GetMonsters().Where(c => !g.Contains(c) && c.IsAttack() && CanCountAttacker(c))
                    .Sum(c => c.Attack) >= Enemy.LifePoints) && SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool CrystalWingSummon()
        {
            if (!OwnMain() || StopFeedingDraws())
                return false;
            // Tuner (not Remus!) + 1+ non-Tuner Synchro monster = 8.
            var spare = SpareMaterials().Where(c => c.Level > 0 && !c.HasType(CardType.Link | CardType.Xyz) &&
                !c.IsCode(Remus)).ToList();
            return MaterialGroups(spare, 2, 3).Where(g => g.Sum(c => c.Level) == 8 &&
                g.Count(c => c.HasType(CardType.Tuner)) == 1 &&
                g.Where(c => !c.HasType(CardType.Tuner)).All(c => c.HasType(CardType.Synchro)))
                .Any(g => SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool AreadbhairSummon()
        {
            if (!OwnMain() || StopFeedingDraws())
                return false;
            // Only hard-Synchro Areadbhair when we have Dragunity GY fuel and aren't sacrificing live omni-negates.
            if (!Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode)))
                return false;
            return SynchroGroups(10, true, 6).Any(g => SelectExtraMaterials(g, HintMsg.SynchroMaterial));
        }

        private bool GaeDeargFallbackSummon()
        {
            if (!OwnMain() || _gaeDeargUsed || StopFeedingDraws())
                return false;
            // Avoid stealing Quirinus + Phalanx from the Trisukta -> Prism line when Striker is already on field.
            if (Bot.HasInMonstersZone(Striker) && CanStillDoPrismLine())
                return false;
            var tuners = SpareMaterials().Where(c => c.HasType(CardType.Tuner) && IsDragonMonster(c) && c.Level == 2).ToList();
            var nonTuners = SpareMaterials().Where(c => !c.HasType(CardType.Tuner) && c.HasRace(CardRace.WindBeast) && c.Level == 4).ToList();
            if (tuners.Count > 0 && nonTuners.Count > 0)
                return SelectExtraMaterials(new[] { tuners[0], nonTuners[0] }, HintMsg.SynchroMaterial);
            return false;
        }

        private bool FallbackNormalSummon()
        {
            if (!OwnMain() || _normalUsed || StopFeedingDraws(CardLocation.Hand, true))
                return false;
            // Wait if we still have a live Quirinus search pending.
            if (!SearchLocked() && !_quirinusSearchUsed && Bot.HasInDeck(Quirinus) &&
                (IdleCanActivate(Terraforming, CardLocation.Hand) && Bot.HasInDeck(Ravine) && !Bot.HasInSpellZone(Ravine) ||
                 IdleCanActivate(GoldSarc, CardLocation.Hand) && !_tempestUsed && Bot.HasInDeck(Tempest) ||
                 IdleCanActivate(Remus, CardLocation.Hand) && !_remusSearchUsed && Bot.HasInDeck(Ravine) &&
                    !Bot.HasInSpellZone(Ravine, false, true) ||
                 IdleCanActivate(Ravine, CardLocation.SpellZone) && Bot.HasInSpellZone(Ravine, true, true) &&
                    Bot.Hand.Count >= 1))
                return false;
            // Never strand a brick monster on an empty Turn-1 field (especially if it would turn off Mulcharmy/Imperm)!
            bool otherDragunityInHand = Bot.Hand.Any(c => c != Card && c.IsMonster() && c.HasSetcode(DragunitySetcode));
            bool otherFalchionAvailable = !_falchionEquipUsed &&
                (Bot.Hand.Any(c => c != Card && c.IsCode(Falchion)) || Bot.HasInGraveyard(Falchion));
            // If the field spell is lost, a normal summoned tuner is still a Dragunity
            // for Remus or another Falchion. Two Dragons can make Romulus or Seal.
            if (Duel.Turn > 1 && Bot.GetMonsterCount() == 0 && Card.IsCode(Phalanx, Falchion, Remus) &&
                (Bot.HasInExtra(HieraticSeal) || !SearchLocked() && !_romulusSearchUsed && Bot.HasInExtra(Romulus)) &&
                (!_remusReviveUsed && Bot.HasInGraveyard(Remus) && !StopFeedingDraws(CardLocation.Grave) ||
                 otherFalchionAvailable && Bot.GetSpellCountWithoutField() < 5 && !StopFeedingDraws(CardLocation.SpellZone) &&
                    (Bot.HasInDeck(Phalanx) || Bot.HasInGraveyard(Phalanx))))
                return true;
            if (Card.IsCode(Phalanx, Falchion, Remus))
                return !Bot.HasInHand(DivineLance) && Bot.HasInHand(Legatus) && !_legatusSummonUsed ||
                    Bot.GetMonsters().Any(c => c.IsFaceup() && !c.HasType(CardType.Tuner)) ||
                    Bot.HasInHand(DivineLance) && !_divineLanceEquipUsed && (Bot.HasInDeck(Phalanx) || Bot.HasInDeck(Falchion)) ||
                    Card.IsCode(Falchion) && !_falchionEquipUsed && Bot.HasInExtra(Striker) &&
                        (Bot.HasInHand(Legatus) && !_legatusSummonUsed ||
                         Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode))) ||
                    Bot.HasInHandOrInSpellZone(DivineWind) && !_divineWindUsed && otherDragunityInHand;
            if (Card.IsCode(Legatus))
            {
                bool hasCombo = Bot.HasInHand(DivineLance) && !_divineLanceEquipUsed ||
                    Bot.GetMonsters().Any(c => c.IsFaceup() && (c.HasType(CardType.Tuner) ||
                        !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c))) ||
                    otherFalchionAvailable ||
                    !_remusReviveUsed && Bot.HasInGraveyard(Remus) ||
                    Bot.HasInHandOrInSpellZone(DivineWind) && !_divineWindUsed &&
                        (Bot.HasInGraveyard(Ravine) && Bot.Graveyard.Any(IsDragonOrWingedBeast) || otherDragunityInHand);
                bool canBattle = Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                    (Enemy.GetMonsterCount() == 0 && Enemy.LifePoints <= 1800 ||
                     Enemy.GetMonsters().Any(c => c.IsFaceup() && c.GetDefensePower() < 1800 && !_crownedMonsters.Contains(c)));
                return hasCombo || canBattle;
            }
            if (Card.IsCode(Zephyros))
            {
                bool hasCombo = Bot.GetMonsters().Any(c => c.IsFaceup() && (c.HasType(CardType.Tuner) ||
                        !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c))) ||
                    Bot.HasInHand(Legatus) && !_legatusSummonUsed && Bot.HasInSpellZone(Ravine, false, true);
                bool canBattle = Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                    (Enemy.GetMonsterCount() == 0 && Enemy.LifePoints <= 1600 ||
                     Enemy.GetMonsters().Any(c => c.IsFaceup() && c.GetDefensePower() < 1600 && !_crownedMonsters.Contains(c)));
                return hasCombo || canBattle;
            }
            return false;
        }

        private bool ReserveTempestFuel(ClientCard card)
        {
            return card.IsCode(Luin, Prism) ||
                card.IsCode(Phalanx) && (Duel.Turn == 1 || Bot.GetMonsterCount() > 0) ||
                card.IsCode(Remus) && !_remusReviveUsed && Duel.Turn == 1 ||
                (card.IsCode(Remus) && !_remusReviveUsed || card.IsCode(Falchion) && !_falchionEquipUsed) &&
                    Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(DragunitySetcode));
        }

        private bool TempestSelfSummonEffect()
        {
            if (!OwnMain() || _tempestUsed || Bot.GetMonstersInMainZone().Count >= 5 || StopFeedingDraws(Card.Location))
                return false;
            if (ActivateDescription != Util.GetStringId(Tempest, 0))
                return false;
            // Don't banish key GY pieces before the main combo finishes.
            if (CanStillDoPrismLine() && !Bot.HasInMonstersZone(GaeDearg))
                return false;
            // An unused Gae Dearg is not a line if disruption left no material pair.
            if (!Bot.HasInMonstersZone(Georgius) && !Bot.HasInMonstersZone(Romulus) && !_gaeDeargUsed &&
                Bot.HasInExtra(GaeDearg) && (Duel.Turn == 1 || !FreshIdleDecision() ||
                    Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(GaeDearg))))
                return false;
            if (Bot.Graveyard.Count(c => c != Card && IsWindOrDragonMonster(c) && !ReserveTempestFuel(c)) < 2)
                return false;
            // On Turn 1, don't summon a 2400 vanilla that bounces in opp's EP and clogs a zone unless it Links into Seal/Romulus/Georgius!
            if (Duel.Turn == 1)
            {
                bool canLinkSeal = !Bot.HasInMonstersZone(HieraticSeal) && Bot.HasInExtra(HieraticSeal) &&
                    Bot.GetMonstersInExtraZone().Count == 0 && SpareMaterials().Any(IsDragonMonster);
                bool canLinkRomulus = !Bot.HasInMonstersZone(Romulus) && !_romulusSearchUsed && Bot.HasInExtra(Romulus) &&
                    SpareMaterials().Any(c => !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c));
                bool canLinkGeorgius = !Bot.HasInMonstersZone(Georgius) && Bot.HasInExtra(Georgius) &&
                    LinkFallbackPool().Any(c => c.HasType(CardType.Tuner)) &&
                    LinkFallbackPool().Sum(c => c.HasType(CardType.Link) ? c.LinkCount : 1) >= 3;
                return canLinkSeal || canLinkRomulus || canLinkGeorgius;
            }
            return Duel.Phase == DuelPhase.Main1;
        }

        private bool StrikerFallbackSummon()
        {
            if (!OwnMain() || MaxxCOpening() || Bot.HasInMonstersZone(Striker) || StopFeedingDraws())
                return false;
            if (Duel.Turn > 1 && SpareMaterials().Count(IsDragonMonster) >= 2 &&
                FreshIdleDecision() &&
                Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(Romulus, HieraticSeal)))
                return false;
            // Convert a lone Lv4- Dragon (e.g. Falchion/Phalanx/Remus) into Striker to put it in GY.
            ClientCard dragon = Pick(SpareMaterials().Where(c => IsDragonMonster(c) &&
                !c.HasType(CardType.Link | CardType.Xyz) && c.Level <= 4),
                Falchion, Phalanx, Remus);
            if (dragon == null)
                return false;
            bool worthIt = dragon.IsCode(Falchion) && !_falchionEquipUsed &&
                Bot.GetMonsters().Any(c => c != dragon && c.IsFaceup() && c.HasSetcode(DragunitySetcode)) ||
                !_romulusSearchUsed && !Bot.HasInMonstersZone(Romulus) && Bot.HasInExtra(Romulus) &&
                SpareMaterials().Any(c => c != dragon && IsDragonOrWingedBeast(c) && !c.HasType(CardType.Token));
            return worthIt && SelectExtraMaterials(new[] { dragon }, HintMsg.LinkMaterial);
        }

        private bool RomulusFallbackSummon()
        {
            if (!OwnMain() || _romulusSearchUsed || Bot.HasInMonstersZone(Romulus) || StopFeedingDraws())
                return false;
            if (SearchLocked() && FreshIdleDecision() &&
                Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(HieraticSeal)) &&
                SpareMaterials().Count(IsDragonMonster) >= 2)
                return false;
            var pool = SpareMaterials().Where(c => !c.HasType(CardType.Token) && IsDragonOrWingedBeast(c)).ToList();
            return MaterialGroups(pool, 2, 2).Any(g => LinkValueMatches(g, 2) &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool PrismFallbackSummon()
        {
            if (!OwnMain() || !CanSummonNonDragonExtra() || _prismSummonUsed ||
                !Bot.HasInExtra(Luin) || !Bot.HasInExtra(Georgius) || StopFeedingDraws())
                return false;
            return MaterialGroups(LinkFallbackPool(), 2, 3).Any(g =>
                g.Any(c => c.HasType(CardType.Tuner)) && LinkValueMatches(g, 3) &&
                g.Where(c => c.Data != null && !c.HasType(CardType.Link | CardType.Xyz)).Sum(c => c.Data.Level) >= 6 &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool GeorgiusFallbackSummon()
        {
            if (!OwnMain() || Bot.HasInMonstersZone(Georgius) || StopFeedingDraws())
                return false;
            bool hasTarget = Bot.HasInExtra(GaeDearg) || Bot.HasInExtra(Areadbhair) || Bot.HasInExtra(Luin) ||
                Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode) && c.IsCanRevive() &&
                    (c.Data != null ? c.Data.Level >= 5 : c.Level >= 5));
            if (!hasTarget)
                return false;
            return MaterialGroups(LinkFallbackPool(), 2, 4).Any(g =>
                g.Any(c => c.HasType(CardType.Tuner)) && LinkValueMatches(g, 4) &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial));
        }

        private bool HieraticSealFallbackSummon()
        {
            bool allowMaxxCStopBoard = enemyResolvedEffectIdList.Contains(_CardId.MaxxC) &&
                !enemyResolvedEffectIdList.Contains(_CardId.MulcharmyFuwalos) &&
                GetAvailableDisruptionCount() == 0 && _summonsIntoMaxxC <= 3;
            if (!OwnMain() || Bot.HasInMonstersZone(HieraticSeal) ||
                StopFeedingDraws() && !allowMaxxCStopBoard)
                return false;
            var pool = LinkFallbackPool().Where(c => IsDragonMonster(c) && !c.IsCode(Georgius, CrystalWing, Savage, Areadbhair, Ascalon)).ToList();
            return MaterialGroups(pool, 2, 2).Any(g => LinkValueMatches(g, 2) &&
                (Bot.GetMonstersInExtraZone().Count == 0 || g.Any(c => c.Sequence >= 5)) &&
                SelectExtraMaterials(g, HintMsg.LinkMaterial, allowMaxxCStopBoard));
        }

        private bool CanPushThisTurn()
        {
            return Duel.Player == 0 && Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 &&
                Duel.MainPhase != null && Duel.MainPhase.CanBattlePhase &&
                !Enemy.HasInSpellZone((int)Floodgate.SwordsofRevealingLight, true, true);
        }

        private bool CanCountAttacker(ClientCard monster)
        {
            if (!monster.IsFaceup() || monster.Attack <= 0 || _crownedMonsters.Contains(monster) ||
                monster.OwnTargets.Any(c => c.IsCode(_CardId.PhantomKnightsFogBlade) && !c.IsDisabled()))
                return false;
            if (monster.Level >= 4 && Enemy.HasInSpellZone((int)Floodgate.GravityBind, true, true))
                return false;
            return monster.Attack < 1500 || !Enemy.HasInSpellZone((int)Floodgate.MessengerofPeace, true, true);
        }

        private bool NeedsDirectAttackBackup()
        {
            if (!CanPushThisTurn() || !FreshIdleDecision() || Enemy.GetMonsterCount() != 0 ||
                !Enemy.GetSpells().Any(c => c.IsFacedown()))
                return false;
            var attacks = Bot.GetMonsters().Where(c => c.IsAttack() && CanCountAttacker(c))
                .Select(c => c.Attack).ToList();
            int total = attacks.Sum();
            return attacks.Count > 0 && total >= Enemy.LifePoints && total - attacks.Max() < Enemy.LifePoints;
        }

        private bool HasLethalOnBoard()
        {
            if (!CanPushThisTurn() || !FreshIdleDecision())
                return false;
            var attackers = Bot.GetMonsters().Where(c => c.IsAttack() && CanCountAttacker(c)).ToList();
            return FindLethal(attackers, Enemy.GetMonsters()) != null;
        }

        private bool RepositionForLethal()
        {
            if (!CanPushThisTurn() || !FreshIdleDecision() || !Card.IsDefense() || !CanCountAttacker(Card) ||
                DefaultCheckWhetherNumber41IsActive())
                return false;
            var attackers = Bot.GetMonsters().Where(c => CanCountAttacker(c) &&
                (c.IsAttack() || Duel.MainPhase.ReposableCards.Contains(c))).ToList();
            return FindLethal(attackers, Enemy.GetMonsters()) != null;
        }

        private bool VajrayanaBoostEffect(bool lethalOnly)
        {
            if (Card.Location != CardLocation.MonsterZone || !OwnMain() || Card.IsDisabled())
                return false;
            if (ActivateDescription != Util.GetStringId(Vajrayana, 1))
                return false;
            if (Duel.Turn == 1 || Duel.Phase != DuelPhase.Main1)
                return false;
            if (lethalOnly && (!CanPushThisTurn() || !FreshIdleDecision() || !Card.IsAttack() || !CanCountAttacker(Card)))
                return false;
            // Pay the equip first: its bonus is gone when Vajrayana doubles its ATK.
            var cost = Card.EquipCards.Where(c => c.Controller == 0 && !c.IsCode(Phalanx))
                .Select(c => new { Equip = c, Lost = c.IsDisabled() ? 0 :
                    c.IsCode(Luin) ? 1000 : c.IsCode(DivineLance) ? Card.Level * 100 : 0 })
                .OrderBy(c => c.Lost).FirstOrDefault();
            if (cost == null)
                return false;
            int boosted = Math.Max(0, Card.Attack - cost.Lost) * 2;
            bool useful = lethalOnly
                ? boosted > Card.Attack && FindLethal(Bot.GetMonsters().Where(c => c.IsAttack() &&
                    CanCountAttacker(c)).ToList(), Enemy.GetMonsters(), Card, boosted) != null
                : Enemy.GetMonsters().Any(c => c.IsFaceup() && c.GetDefensePower() >= Card.Attack && c.GetDefensePower() < boosted) ||
                    Enemy.GetMonsterCount() == 0 && boosted >= Enemy.LifePoints;
            if (!useful)
                return false;
            AI.SelectCard(cost.Equip);
            return true;
        }

        private bool DefensiveSet()
        {
            if (!OwnMain() || Bot.GetSpellCountWithoutField() >= 5)
                return false;
            // On an empty field, NEVER Set a trap/spell if we hold Mulcharmy Fuwalos/Purulia (requires 0 cards on field)!
            if (Bot.GetFieldCount() == 0 &&
                Bot.Hand.Any(c => c.IsCode(CardId.MulcharmyFuwalos, CardId.MulcharmyPurulia)))
                return false;
            if (Card.IsCode(Oubliette))
                return !Bot.HasInSpellZone(Oubliette);
            if (Card.IsCode(ForbiddenCrown))
                return !Bot.HasInSpellZone(ForbiddenCrown) && Bot.GetSpellCountWithoutField() < 4;
            if (Card.IsCode(CardId.InfiniteImpermanence))
            {
                if (Bot.GetFieldCount() == 0 &&
                    (Bot.Hand.All(c => c.IsCode(CardId.InfiniteImpermanence)) ||
                     Bot.Hand.Count(c => c.IsCode(CardId.InfiniteImpermanence)) >= 2 &&
                     !Bot.Hand.Any(c => c.IsCode(Oubliette, ForbiddenCrown))))
                    return false;
                return true;
            }
            return false;
        }

        private bool DefensiveMonsterSet()
        {
            return OwnMain() && Bot.GetMonsterCount() == 0 && Bot.LifePoints <= 3200 && Enemy.GetMonsterCount() > 0 &&
                Card.IsCode(Phalanx, Falchion, Remus, CardId.GhostBelleHauntedMansion, CardId.AshBlossomJoyousSpring);
        }

        private bool DragunityRepos()
        {
            if (!Card.IsFaceup() || Card.HasType(CardType.Link))
                return DefaultMonsterRepos();
            if (Duel.Turn == 1 && Card.IsAttack() && Card.Attack < Card.Defense)
                return true;
            if (Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 && Card.IsDefense() &&
                Card.IsCode(CrystalWing, Savage, Areadbhair, Ascalon, Shiina, Magnamhut, Tempest, GaeDearg, Vajrayana))
                return true;
            return DefaultMonsterRepos();
        }

        // ============================================================
        // Material enumeration helpers
        // ============================================================

        private IEnumerable<ClientCard> SpareMaterials()
        {
            return Bot.GetMonsters().Where(c => c.IsFaceup() &&
                !c.IsCode(Georgius, CrystalWing, Savage, Areadbhair, Ascalon, HieraticSeal) &&
                !(c.IsCode(Tzolkin) && !_tzolkinUsed && !c.IsDisabled() && Bot.HasInExtra(CrystalWing) &&
                    HasTzolkinSet() && Bot.GetMonstersInMainZone().Count < 5 && !StopFeedingDraws(CardLocation.Extra)) &&
                !(c.IsCode(Pisty) && !_pistyUsed && GetPistyTargetZones() != 0))
                .OrderByDescending(c => c.IsDisabled() || c.IsCode(Striker, Pisty, Tzolkin))
                .ThenBy(c => c.Attack);
        }

        private IEnumerable<ClientCard> LinkFallbackPool()
        {
            return SpareMaterials().Concat(Bot.GetMonsters().Where(c => c.IsFaceup() &&
                (c.IsCode(Romulus) && _romulusSearchUsed ||
                 c.IsCode(Prism) && _prismSummonUsed ||
                 c.IsCode(Pisty) && _pistyUsed ||
                 c.IsCode(Tzolkin) && _tzolkinUsed))).Distinct();
        }

        private int MaterialCost(ClientCard card)
        {
            if (card.IsDisabled() || card.HasType(CardType.Token))
                return 0;
            int cost = 10 + Math.Max(0, card.Attack) / 200;
            if (card.IsCode(Striker, Pisty, Tzolkin)) cost -= 8;
            if (card.IsCode(Luin) && !_luinReequipUsed) cost -= 6;
            if (card.IsCode(Romulus) && _romulusSearchUsed) cost -= 5;
            if (card.IsCode(Prism) && _prismSummonUsed) cost -= 4;
            if (card.IsCode(Quirinus) && !_quirinusBounceUsed) cost += 20;
            if (card.IsCode(GaeDearg) && !_gaeDeargUsed) cost += 18;
            if (card.IsExtraCard()) cost += 6;
            return Math.Max(1, cost);
        }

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

        private IEnumerable<IList<ClientCard>> SynchroGroups(int level, bool dragunityTunerOnly, int maxNonTuners, bool forbidRemus = false)
        {
            var spare = SpareMaterials().Where(c => c.Level > 0 && !c.HasType(CardType.Link | CardType.Xyz) &&
                (!forbidRemus || !c.IsCode(Remus))).ToList();
            return MaterialGroups(spare, 2, 1 + maxNonTuners).Where(g => g.Sum(c => c.Level) == level &&
                g.Count(c => c.HasType(CardType.Tuner)) == 1 &&
                (!dragunityTunerOnly || g.Any(c => c.HasType(CardType.Tuner) && c.HasSetcode(DragunitySetcode))));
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

        private bool SelectExtraMaterials(IList<ClientCard> materials, int hint, bool ignoreDrawStop = false)
        {
            if (materials == null || materials.Count == 0 || !ignoreDrawStop && StopFeedingDraws())
                return false;
            AI.SelectMaterials(materials, hint);
            if (Type == ExecutorType.SpSummon)
            {
                _plannedExtraSummon = Card.Id;
                _plannedExtraMaterials = materials.ToList();
            }
            return true;
        }

        // ============================================================
        // Selection callbacks (OnSelectCard / Sum / Place / Option / YesNo / Position)
        // ============================================================

        public override IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0 && source.IsCode(HieraticSeal) && min == 1 && max >= 1)
            {
                // Tribute HieraticSeal itself to trigger its ② mandatory Dragon summon from Deck!
                ClientCard self = cards.FirstOrDefault(c => c == source) ?? Pick(cards, HieraticSeal);
                if (self != null)
                    return new List<ClientCard> { self };
            }
            return base.OnSelectTribute(cards, min, max, hint, cancelable);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();

            // Planned Extra Deck materials (Link / Synchro / Tzolkin SelectUnselectCard)
            if (info == null && Duel.CurrentChain.Count == 0 && _plannedExtraMaterials != null &&
                (hint == HintMsg.LinkMaterial || hint == HintMsg.SynchroMaterial || hint == HintMsg.ToGrave || hint == 0) &&
                cards.All(c => c.Location == CardLocation.MonsterZone))
            {
                var remaining = _plannedExtraMaterials.Where(cards.Contains).Take(max).ToList();
                if (remaining.Count >= min && (remaining.Count != 0 || cancelable))
                    return remaining;
            }

            // Tempest ② banish 2 WIND/Dragon from Hand/GY
            if (info == null && min == 2 && max == 2)
            {
                ClientCard src = Duel.GetCurrentChainCard();
                if (src != null && src.Controller == 0 && src.IsCode(Tempest))
                {
                    var chosen = cards.OrderBy(c => c.Location != CardLocation.Grave)
                        .ThenBy(ReserveTempestFuel)
                        .ThenBy(c => c.IsCode(Phalanx, Remus, Falchion))
                        .Take(2).ToList();
                    if (chosen.Count == 2)
                        return chosen;
                }
            }

            if (cards.Count == 0 || min != 1 || max != 1)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            ClientCard selected = null;
            if (info == null)
            {
                // Magnamhut registers a continuous End Phase operation, not a new chain.
                if (_magnamhutSearchPending && Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0 &&
                    hint == HintMsg.AddToHand && cards.All(c => c.Controller == 0 &&
                        (c.Location == CardLocation.Deck || c.Location == CardLocation.Grave) &&
                        IsDragonMonster(c) && !c.IsCode(Magnamhut)))
                {
                    _magnamhutSearchPending = false;
                    selected = Pick(cards.OrderByDescending(c => c.Location == CardLocation.Deck),
                        Remus, Shiina, Tempest, Falchion, Phalanx);
                }

                // Chain construction: cost or target selection.
                ClientCard source = Duel.GetCurrentChainCard();
                if (source != null && source.Controller == 0)
                {
                    if (source.IsCode(Quirinus))
                        selected = _pendingTarget != null && cards.Contains(_pendingTarget) ? _pendingTarget :
                            Pick(cards, Falchion, Phalanx, Remus);
                    else if (source.IsCode(Falchion))
                        selected = _pendingTarget != null && cards.Contains(_pendingTarget) ? _pendingTarget :
                            (cards.Any(c => c.Controller == 1) ? EnemyTarget(false, cards) :
                             Pick(cards, Quirinus, Legatus, Romulus, Georgius, Luin, Remus) ?? cards.FirstOrDefault());
                    else if (source.IsCode(Ravine))
                        selected = _pendingCost != null && cards.Contains(_pendingCost) ? _pendingCost :
                            ChooseRavineDiscard(cards, _ravineMode != 1);
                    else if (source.IsCode(Tempest))
                        selected = _pendingCost != null && cards.Contains(_pendingCost) ? _pendingCost :
                            cards.OrderByDescending(c => DiscardScore(c, true, false, true)).FirstOrDefault();
                    else if (source.IsCode(HieraticSeal))
                        selected = cards.FirstOrDefault(c => c == source) ?? Pick(cards, HieraticSeal);
                }
            }
            else if (info.ActivatePlayer == 0)
            {
                // During resolution GetCurrentChainCard() is null. The immediately lower
                // link is the one we responded to, even if more links were added later.
                int previous = Duel.SolvingChainIndex - 2;
                ChainInfo prior = previous >= 0 ? Duel.CurrentChainInfo[previous] : null;
                ClientCard respondingTo = prior != null && prior.ActivatePlayer == 1 ? prior.RelatedCard : null;
                if (info.IsActivateCode(Quirinus))
                {
                    if (cards.All(c => c.Location == CardLocation.Deck))
                    {
                        // A live tuner turns the normal summon into a two-draw Gae Dearg + Oubliette.
                        if (MaxxCOpening() && Bot.HasInExtra(GaeDearg) && !Bot.HasInHandOrInSpellZone(Oubliette) &&
                            (!_remusReviveUsed && Bot.HasInGraveyard(Remus) ||
                             !_falchionEquipUsed && (Bot.HasInGraveyard(Falchion) || Bot.HasInHand(Falchion)) &&
                                (Bot.HasInDeck(Phalanx) || Bot.HasInGraveyard(Phalanx)) ||
                             !_divineLanceEquipUsed && Bot.HasInHand(DivineLance) && Bot.HasInDeck(Phalanx) ||
                             !_divineWindUsed && Bot.HasInHand(DivineWind) && Bot.Hand.Any(c => c.IsCode(Phalanx, Remus))))
                        {
                            ClientCard trap = Pick(cards, Oubliette);
                            if (trap != null)
                                return new List<ClientCard> { trap };
                        }
                        // If Ravine is already on field or in GY and Remus is in GY (Remus -> Ravine -> Quirinus route),
                        // search DivineWind so DivineWind applies BOTH effects!
                        bool useDivineWind = (Bot.HasInSpellZone(Ravine, false, true) || Bot.HasInGraveyard(Ravine)) &&
                            Bot.HasInGraveyard(Remus) && !_divineWindUsed && !Bot.HasInHandOrInSpellZone(DivineWind);
                        if (useDivineWind)
                            selected = Pick(cards, DivineWind, DivineLance, Oubliette);
                        else if (!Bot.HasInHandOrInSpellZone(DivineLance) && !_divineLanceEquipUsed)
                            selected = Pick(cards, DivineLance, DivineWind, Oubliette);
                        else
                            selected = Pick(cards, DivineWind, Oubliette, DivineLance);
                    }
                    else if (cards.All(c => c.Location == CardLocation.Hand))
                    {
                        selected = Pick(cards, Falchion, Phalanx, Legatus, Remus, Quirinus);
                    }
                }
                else if (info.IsActivateCode(DivineLance))
                {
                    bool quirinusCanBounce = Bot.HasInMonstersZone(Quirinus, true, false, true) && !_quirinusBounceUsed;
                    // A copy in hand/GY cannot replace the equipped card Quirinus needs to return.
                    selected = quirinusCanBounce && !_falchionEquipUsed && !Bot.HasInSpellZone(Falchion, false, true) &&
                        !(MaxxCOpening() && Bot.HasInHandOrInSpellZone(Oubliette))
                        ? Pick(cards, Falchion, Phalanx, Remus)
                        : Pick(cards, Phalanx, Falchion, Remus);
                }
                else if (info.IsActivateCode(Falchion))
                {
                    selected = Pick(cards.OrderByDescending(c => c.Location == CardLocation.Deck),
                        Phalanx, Remus, Falchion);
                }
                else if (info.IsActivateCode(Romulus))
                {
                    if (cards.All(c => c.Location == CardLocation.Deck))
                    {
                        // Going second: search DivineWind instead of Trap (Oubliette), per strategy requirement.
                        if (Duel.Turn > 1)
                            selected = (!Bot.HasInHandOrInSpellZone(DivineWind) ? Pick(cards, DivineWind) : null)
                                ?? (!Bot.HasInHandOrInSpellZone(Ravine) ? Pick(cards, Ravine) : null)
                                ?? (!Bot.HasInHandOrInSpellZone(DivineLance) ? Pick(cards, DivineLance) : null)
                                ?? Pick(cards, DivineWind, Ravine, DivineLance, Oubliette);
                        else
                        {
                            // Going first: on Prism/Tzolkin core line grab Oubliette; on disrupted/fallback lines
                            // grab DivineWind (if Ravine is in field/GY), DivineLance (if Falchion & Remus are already spent -> Romulus + Phalanx -> HieraticSeal!),
                            // or Ravine (if we can still dump Falchion / search starter).
                            bool onPrismTzolkinLine = Bot.HasInMonstersZone(Trisukta) && Bot.HasInExtra(Prism) &&
                                Bot.HasInExtra(Luin) && Bot.HasInExtra(Tzolkin);
                            bool lanceExtendsRomulusDirectly = !_divineLanceEquipUsed && !Bot.HasInHandOrInSpellZone(DivineLance) &&
                                Bot.HasInDeck(Phalanx) && (_falchionEquipUsed && _remusReviveUsed || Bot.Hand.Count == 0);
                            if (onPrismTzolkinLine && !Bot.HasInHandOrInSpellZone(Oubliette))
                                selected = Pick(cards, Oubliette, DivineWind, Ravine, DivineLance);
                            else if ((Bot.HasInSpellZone(Ravine, false, true) || Bot.HasInGraveyard(Ravine)) &&
                                Bot.Graveyard.Any(IsDragonOrWingedBeast) && !_divineWindUsed && !Bot.HasInHandOrInSpellZone(DivineWind))
                                selected = Pick(cards, DivineWind, DivineLance, Oubliette, Ravine);
                            else if (lanceExtendsRomulusDirectly)
                                selected = Pick(cards, DivineLance, Ravine, DivineWind, Oubliette);
                            else if (!Bot.HasInHandOrInSpellZone(Ravine) && !Bot.HasInGraveyard(Ravine) && Bot.Hand.Count >= 1)
                                selected = Pick(cards, Ravine, DivineLance, DivineWind, Oubliette);
                            else if (!Bot.HasInHandOrInSpellZone(DivineLance) && !_divineLanceEquipUsed)
                                selected = Pick(cards, DivineLance, DivineWind, Ravine, Oubliette);
                            else
                                selected = Pick(cards, Oubliette, DivineWind, DivineLance, Ravine);
                        }
                    }
                }
                else if (info.IsActivateCode(Prism))
                {
                    selected = Pick(cards, Luin, Trisukta);
                }
                else if (info.IsActivateCode(Georgius) && hint == HintMsg.SpSummon)
                {
                    // A choice of location is not a summon from both locations. Prefer a free
                    // source, but always finish a mandatory selection if the board changed.
                    bool avoidExtra = Duel.Player == 0 && enemyResolvedEffectIdList.Contains(_CardId.MulcharmyFuwalos);
                    bool avoidGrave = Duel.Player == 0 && enemyResolvedEffectIdList.Contains(_CardId.MulcharmyNyalus);
                    var pool = cards.Where(c => !StopFeedingDraws(c.Location)).ToList();
                    if (pool.Count == 0)
                        pool = cards.ToList();
                    if (avoidExtra != avoidGrave)
                    {
                        CardLocation preferred = avoidExtra ? CardLocation.Grave : CardLocation.Extra;
                        if (pool.Any(c => c.Location == preferred))
                            pool = pool.Where(c => c.Location == preferred).ToList();
                    }
                    bool canNegate = Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode) &&
                        !c.IsCode(Areadbhair));
                    if (Duel.Player == 1)
                        selected = Pick(pool, Areadbhair, Luin, GaeDearg, Ascalon, Vajrayana);
                    else if (Duel.Turn > 1 && EnemyTarget(true, Enemy.GetMonsters()) != null &&
                        Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(DragunitySetcode) && !c.IsCode(Ascalon)))
                        selected = Pick(pool, Ascalon, GaeDearg, Areadbhair, Luin, Vajrayana);
                    else if (canNegate && (SearchLocked() || _gaeDeargUsed || StopFeedingDraws(CardLocation.Extra)))
                        selected = Pick(pool, Areadbhair, Luin, Ascalon, Vajrayana, GaeDearg);
                    else
                        selected = Pick(pool, GaeDearg, Areadbhair, Luin, Vajrayana, Ascalon);
                    selected = selected ?? pool.First();
                }
                else if (info.IsActivateCode(GaeDearg))
                {
                    if (cards.All(c => c.Location == CardLocation.Deck))
                    {
                        selected = (_gaeDeargTargetId != 0 ? Pick(cards, _gaeDeargTargetId) : null)
                            ?? Pick(cards, Zephyros, Remus, Falchion, Phalanx, Legatus, Quirinus);
                    }
                    else if (cards.All(c => c.Location == CardLocation.Hand))
                    {
                        selected = ChooseGaeDeargDiscard(cards);
                    }
                }
                else if (info.IsActivateCode(Tzolkin))
                {
                    selected = Pick(cards, CrystalWing, Savage);
                }
                else if (info.IsActivateCode(Savage))
                {
                    // Equip highest Link Rating Link monster from GY (Georgius=4, Prism=3, Romulus=2, HieraticSeal=2, Striker=1).
                    selected = cards.Where(c => c.HasType(CardType.Link))
                        .OrderByDescending(c => c.LinkCount)
                        .ThenByDescending(c => c.Attack).FirstOrDefault();
                }
                else if (info.IsActivateCode(Ravine))
                {
                    if (cards.All(c => c.Location == CardLocation.Deck))
                    {
                        if (_ravineMode == 2)
                        {
                            bool preferTempest = !_tempestUsed && !Bot.HasInGraveyard(Tempest) &&
                                Bot.Graveyard.Count(c => IsWindOrDragonMonster(c) && !c.IsCode(Phalanx, Luin, Prism)) >= 2 &&
                                (Bot.HasInGraveyard(Phalanx) || Bot.HasInGraveyard(Falchion));
                            selected = preferTempest
                                ? Pick(cards, Tempest, Falchion, Phalanx, Remus)
                                : Pick(cards, Falchion, Phalanx, Tempest, Remus);
                        }
                        else
                        {
                            if (_ravineSearchId != 0)
                                selected = Pick(cards, _ravineSearchId);
                            if (selected == null && !_normalUsed && !Bot.HasInHandOrHasInMonstersZone(Quirinus) &&
                                (!_quirinusSearchUsed || Bot.HasInMonstersZone(Phalanx) || Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(Phalanx))))
                                selected = Pick(cards, Quirinus);
                            if (selected == null && Bot.HasInMonstersZone(Zephyros) && !_remusReviveUsed && !Bot.HasInGraveyard(Remus))
                                selected = Pick(cards, Remus);
                            if (selected == null && Bot.HasInGraveyard(Remus) && !_legatusSummonUsed && !Bot.HasInHand(Legatus))
                                selected = Pick(cards, Legatus);
                            selected = selected ?? Pick(cards, Quirinus, Remus, Legatus, Falchion, Phalanx);
                        }
                    }
                }
                else if (info.IsActivateCode(DivineWind))
                {
                    if (cards.All(c => c.Location == CardLocation.Grave))
                        selected = Pick(cards, Remus, Quirinus, Legatus, Falchion, Phalanx, Zephyros);
                    else if (cards.All(c => c.Location == CardLocation.Hand))
                        selected = MaxxCOpening() && Bot.HasInMonstersZone(Quirinus)
                            ? Pick(cards, Remus, Phalanx, Falchion)
                            : Pick(cards, Remus, Quirinus, Legatus, Falchion, Phalanx);
                    else if (cards.All(c => c.Location == CardLocation.Deck))
                        selected = !_falchionEquipUsed && Bot.HasInMonstersZone(Quirinus, true, false, true) && !_quirinusBounceUsed
                            ? Pick(cards, Falchion, Phalanx, Remus)
                            : Pick(cards, Phalanx, Falchion, Remus);
                }
                else if (info.IsActivateCode(GoldSarc))
                {
                    if (!_tempestUsed && !SearchLocked() && cards.Any(c => c.IsCode(Tempest)))
                        selected = Pick(cards, Tempest);
                    else if (Bot.HasInMonstersZone(Pisty, true, false, true) && !_pistyUsed)
                        selected = Pick(cards, Falchion, Phalanx, Remus);
                    else
                        selected = Pick(cards, Tempest, Quirinus, Remus, Falchion);
                }
                else if (info.IsActivateCode(Tempest))
                {
                    if (cards.All(c => c.Location == CardLocation.Deck))
                    {
                        // Tempest ④ searches WIND Dragon; Tempest ① searches any Dragon.
                        if (!_remusSearchUsed && !Bot.HasInHand(Remus) && !Bot.HasInSpellZone(Ravine, false, true))
                            selected = Pick(cards, Remus);
                        selected = selected ?? Pick(cards, Remus, Falchion, Shiina, Magnamhut, Phalanx);
                    }
                }
                else if (info.IsActivateCode(HieraticSeal))
                {
                    if (info.ActivateLocation == CardLocation.MonsterZone)
                    {
                        // Effect 1: non-targeting bounce 1 face-up card on field (skip crowned immune monsters).
                        selected = cards.Where(c => c.Controller == 1 && c.IsFaceup() && !_crownedMonsters.Contains(c))
                            .OrderBy(IsActiveBlackChaos)
                            .ThenBy(PendingAnswer)
                            .ThenByDescending(c => c.Location == CardLocation.MonsterZone || IsUsefulBackrowTarget(c))
                            .ThenByDescending(c => c.IsFloodgate() && !c.IsDisabled())
                            .ThenByDescending(c => c == respondingTo &&
                                (c.Location == CardLocation.MonsterZone || IsUsefulBackrowTarget(c)))
                            .ThenByDescending(c => c.IsMonster() && c.IsExtraCard() && !c.IsDisabled())
                            .ThenByDescending(c => c.IsMonster() && c.HasType(CardType.Tuner))
                            .ThenByDescending(IsThreat)
                            .ThenByDescending(c => c.IsSpell() && IsUsefulBackrowTarget(c))
                            .ThenByDescending(c => c.Attack).FirstOrDefault()
                            ?? cards.FirstOrDefault(c => c.Controller == 1 && !_crownedMonsters.Contains(c))
                            ?? cards.FirstOrDefault(c => c.Controller == 1);
                    }
                    else
                    {
                        // Effect 2 (mandatory): SS 1 Dragon from Hand/Deck with 0/0 -> Magnamhut for EP search!
                        selected = Pick(cards.OrderByDescending(c => c.Location == CardLocation.Deck),
                            Magnamhut, Tempest, Remus, Falchion, Phalanx, Shiina);
                    }
                }
                else if (info.IsActivateCode(ForbiddenCrown))
                {
                    selected = cards.Where(c => c.Controller == 1 && c.IsFaceup() && !_crownedMonsters.Contains(c))
                            .OrderBy(IsActiveBlackChaos)
                            .ThenByDescending(c => c == _plannedCrownTarget)
                            .ThenByDescending(c => c == respondingTo)
                            .ThenByDescending(BoardBreakRank)
                            .ThenByDescending(c => c.IsFloodgate() && !c.IsDisabled())
                            .ThenByDescending(IsThreat)
                            .ThenByDescending(c => c.Attack).FirstOrDefault();
                    _pendingCrownTarget = selected != null && !IsActiveBlackChaos(selected) ? selected : null;
                }
                else if (info.IsActivateCode(Oubliette))
                {
                    selected = Pick(cards, Areadbhair, Ascalon, Georgius, CrystalWing, Savage);
                }
                else if (info.IsActivateCode(Ascalon))
                {
                    selected = Pick(cards, GaeDearg, Vajrayana, Luin);
                }
                else if (info.IsActivateCode(Terraforming))
                {
                    selected = Pick(cards, Ravine);
                }
            }

            if (selected != null)
                return new List<ClientCard> { selected };
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override IList<ClientCard> OnSelectSum(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, int hint, bool exactEqual)
        {
            if (hint == HintMsg.SynchroMaterial && _plannedExtraMaterials != null &&
                Duel.GetCurrentSolvingChainInfo() == null && Duel.CurrentChain.Count == 0)
            {
                var preferred = cards.Where(_plannedExtraMaterials.Contains).ToList();
                var result = AI.FindSumSelection(preferred, mandatoryCards, sum, min, max, exactEqual);
                if (result != null)
                    return result;
                var spare = SpareMaterials().ToList();
                result = AI.FindSumSelection(cards.Where(spare.Contains).OrderBy(MaterialCost).ToList(),
                    mandatoryCards, sum, min, max, exactEqual);
                if (result != null)
                    return result;
            }
            return base.OnSelectSum(cards, mandatoryCards, sum, min, max, hint, exactEqual);
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (AI.HaveSelectedPosition())
                return base.OnSelectPosition(cardId, positions);
            if (positions.Contains(CardPosition.FaceUpDefence))
            {
                // HieraticSeal ② summons a Dragon with 0 ATK / 0 DEF: always summon in Defense Position!
                if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(HieraticSeal) &&
                    solving.ActivateLocation != CardLocation.MonsterZone)
                    return CardPosition.FaceUpDefence;
                if (positions.Contains(CardPosition.FaceUpAttack) && CanPushThisTurn())
                {
                    NamedCard data = NamedCard.Get(cardId);
                    if (data != null && data.Attack > 0 &&
                        (data.Attack >= 1500 || Enemy.GetMonsterCount() == 0 ||
                         Enemy.GetMonsters().Any(c => c.IsFaceup() && !c.IsMonsterDangerous() &&
                             c.GetDefensePower() < data.Attack) ||
                         Bot.GetMonsters().Any(c => c.IsAttack() && c.Attack >= 2000)))
                        return CardPosition.FaceUpAttack;
                }
                if (cardId == Falchion || cardId == Phalanx || cardId == Remus ||
                    cardId == Trisukta || cardId == Luin || cardId == GaeDearg ||
                    cardId == Tzolkin || cardId == Zephyros ||
                    Duel.Player == 1 && (cardId == Magnamhut || cardId == Tempest))
                    return CardPosition.FaceUpDefence;
                if ((Duel.Turn == 1 || Duel.Player == 1) && (cardId == Quirinus || cardId == Legatus))
                    return CardPosition.FaceUpDefence;
            }
            if (positions.Contains(CardPosition.FaceUpAttack) &&
                (cardId == CrystalWing || cardId == Savage || cardId == Areadbhair || cardId == Ascalon ||
                 cardId == Shiina || cardId == Vajrayana))
                return CardPosition.FaceUpAttack;
            return base.OnSelectPosition(cardId, positions);
        }

        public override int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            if (player == 0 && location == CardLocation.MonsterZone)
            {
                int id = _plannedExtraSummon != 0 ? _plannedExtraSummon : cardId;

                // A crowded opening needs the last main zone for Crystal Wing. Tzolkin
                // then vacates the extra zone as material for Hieratic Seal.
                if (id == Striker || id == Romulus || id == Prism || id == HieraticSeal ||
                    id == Tzolkin && Bot.GetMonstersInMainZone().Count >= 4)
                {
                    if ((available & (1 << 5)) != 0)
                        return 1 << 5;
                    if ((available & (1 << 6)) != 0)
                        return 1 << 6;
                }

                // 2. Pisty MUST land at M[0] when Prism is in EMZ[5] (so Prism+Pisty double-point to M[1]),
                //    or M[2] when Prism is in EMZ[6] (double-pointing to M[3]).
                if (id == Pisty)
                {
                    ClientCard emz = Bot.GetMonstersInExtraZone().FirstOrDefault(c => c.IsFaceup() && c.HasType(CardType.Link));
                    if (emz != null && emz.Sequence == 5 && (available & (1 << 0)) != 0 && Bot.MonsterZone[1] == null)
                        return 1 << 0;
                    if (emz != null && emz.Sequence == 6 && (available & (1 << 2)) != 0 && Bot.MonsterZone[3] == null)
                        return 1 << 2;
                    if ((available & (1 << 0)) != 0)
                        return 1 << 0;
                }

                // 3. Georgius prefers Main Monster Zone M[1] (keeps EMZ[5] open for HieraticSeal!).
                if (id == Georgius)
                {
                    int[] gOrder = new[] { 1, 3, 2, 0, 4, 5, 6 };
                    foreach (int seq in gOrder)
                        if ((available & (1 << seq)) != 0)
                            return 1 << seq;
                }

                // Reserve the two main zones below the actual (or available) Prism side.
                bool reservePistyZones = !_pistyUsed && Bot.HasInExtra(Pisty) && !Bot.HasInMonstersZone(Georgius);
                bool rightSide = Bot.MonsterZone[6] != null || Enemy.MonsterZone[6] != null && Bot.MonsterZone[5] == null;
                int[] mOrder = !reservePistyZones ? new[] { 4, 3, 2, 1, 0 } :
                    rightSide ? new[] { 4, 1, 0, 2, 3 } : new[] { 4, 3, 2, 0, 1 };
                foreach (int seq in mOrder)
                    if ((available & (1 << seq)) != 0)
                        return 1 << seq;
            }

            if (player == 0 && location == CardLocation.SpellZone && (available & 0x1f) != 0)
            {
                bool imperm = cardId == CardId.InfiniteImpermanence;
                int column = Enumerable.Range(0, 5).Where(i => (available & (1 << i)) != 0)
                    .OrderBy(i => infiniteImpermanenceNegatedColumns.Contains(i))
                    .ThenByDescending(i => imperm ? Enemy.SpellZone[4 - i] != null : Enemy.SpellZone[4 - i] == null)
                    .ThenBy(i => Bot.GetColumnCount(i)).First();
                return 1 << column;
            }

            return base.OnSelectPlace(cardId, player, location, available);
        }

        public override int OnSelectOption(IList<int> options)
        {
            // DragonRavine options (str2 = search Dragunity, str3 = send Dragon)
            int ravineSearch = options.IndexOf(Util.GetStringId(Ravine, 1));
            int ravineDump = options.IndexOf(Util.GetStringId(Ravine, 2));
            if (ravineSearch >= 0 && ravineDump >= 0)
                return _ravineMode == 2 ? ravineDump : ravineSearch;

            return base.OnSelectOption(options);
        }

        public override bool OnSelectYesNo(int desc)
        {
            // Quirinus ③: SS returned/hand Dragunity?
            if (desc == Util.GetStringId(Quirinus, 2))
                return !StopFeedingDraws(CardLocation.Hand) && Bot.GetMonstersInMainZone().Count < 5;
            // Without Ravine, accepting recovery forfeits the hand summon.
            if (desc == Util.GetStringId(DivineWind, 1))
                return Bot.HasInGraveyard(Ravine) || !CanDivineWindSummonUseful();
            // Re-evaluate the hand after recovery.
            if (desc == Util.GetStringId(DivineWind, 2))
                return CanDivineWindSummonUseful();
            // DivineWind ①: equip Dragon Dragunity from Deck?
            if (desc == Util.GetStringId(DivineWind, 3))
                return Bot.GetSpellCountWithoutField() < 5 &&
                    (Bot.HasInDeck(Falchion) || Bot.HasInDeck(Phalanx) || Bot.HasInDeck(Remus));
            // Oubliette: boost a Dragunity monster's ATK?
            if (desc == Util.GetStringId(Oubliette, 0))
                return true;
            return base.OnSelectYesNo(desc);
        }

        // ============================================================
        // Battle overrides (Crystal Wing Lv5+ boost, Areadbhair banish)
        // ============================================================

        private sealed class LethalLine
        {
            public ClientCard Attacker;
            public ClientCard Defender;
            public int Damage;
            public int Cleared;
        }

        // RealPower is scratch space shared with the default battle evaluator.
        private int BattleDamage(ClientCard attacker, ClientCard defender, int power)
        {
            int oldAttack = attacker.RealPower;
            int oldDefense = defender.RealPower;
            try
            {
                attacker.RealPower = power;
                defender.RealPower = defender.GetDefensePower();
                if (!OnPreBattleBetween(attacker, defender) || attacker.RealPower <= defender.RealPower)
                    return -1;
                // Never count artificial "always wins" power as damage.
                return defender.IsAttack() ? Math.Min(power, attacker.RealPower - defender.RealPower) : 0;
            }
            finally
            {
                attacker.RealPower = oldAttack;
                defender.RealPower = oldDefense;
            }
        }

        // One bit per attacker. Process each defender once, keeping the best damage
        // for each assignment. Only unused attackers can go direct after a full clear.
        private LethalLine FindLethal(IList<ClientCard> attackers, IList<ClientCard> defenders,
            ClientCard boosted = null, int boostedPower = 0)
        {
            if (attackers.Count == 0 || Enemy.LifePoints <= 0)
                return null;
            int[] power = attackers.Select(c => c == boosted ? boostedPower : Math.Max(0, c.GetAttackPower())).ToArray();
            int total = power.Sum();
            if (total < Enemy.LifePoints)
                return null;
            if (defenders.Count == 0)
                return new LethalLine { Attacker = attackers[Array.IndexOf(power, power.Max())], Damage = total };

            var best = new LethalLine[1 << attackers.Count];
            best[0] = new LethalLine();
            foreach (ClientCard defender in defenders)
            {
                if (!defender.IsFaceup() || defender.IsMonsterInvincible() || _crownedMonsters.Contains(defender) ||
                    defender.IsCode(Shiina) && !defender.IsDisabled())
                    continue;
                int[] damage = new int[attackers.Count];
                for (int i = 0; i < attackers.Count; ++i)
                {
                    damage[i] = BattleDamage(attackers[i], defender, power[i]);
                    if (damage[i] >= Enemy.LifePoints)
                        return new LethalLine { Attacker = attackers[i], Defender = defender, Damage = damage[i] };
                }

                // Descending masks prevent using the same defender twice.
                for (int mask = best.Length - 1; mask >= 0; --mask)
                {
                    LethalLine prior = best[mask];
                    if (prior == null)
                        continue;
                    for (int i = 0; i < attackers.Count; ++i)
                    {
                        int next = mask | (1 << i);
                        if (next == mask || damage[i] < 0)
                            continue;
                        int dealt = prior.Damage + damage[i];
                        if (best[next] != null && best[next].Damage >= dealt)
                            continue;
                        var line = new LethalLine
                        {
                            Attacker = prior.Attacker ?? attackers[i],
                            Defender = prior.Defender ?? defender,
                            Damage = dealt,
                            Cleared = prior.Cleared + 1
                        };
                        best[next] = line;
                        if (dealt >= Enemy.LifePoints)
                            return line;
                        if (line.Cleared == defenders.Count)
                        {
                            int direct = 0;
                            for (int j = 0; j < attackers.Count; ++j)
                                if ((next & (1 << j)) == 0)
                                    direct += power[j];
                            if (dealt + direct >= Enemy.LifePoints)
                                return line;
                        }
                    }
                }
            }
            return null;
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // The battle command, not our Main Phase estimate, decides who can attack.
            var direct = attackers.Where(c => c.CanDirectAttack && c.GetAttackPower() > 0)
                .OrderByDescending(c => c.GetAttackPower()).ToList();
            if (direct.Count > 0 && (defenders.Count == 0 || direct[0].GetAttackPower() >= Enemy.LifePoints))
            {
                if (direct.Count > 1 && Enemy.GetSpells().Any(c => c.IsFacedown()))
                {
                    int highest = Bot.GetMonsters().Where(c => c.IsFaceup()).Select(c => c.Attack)
                        .DefaultIfEmpty(0).Max();
                    var others = direct.Where(c => c.Attack < highest).ToList();
                    if (others.Count > 0 && others.Sum(c => c.GetAttackPower()) >= Enemy.LifePoints)
                        return AI.Attack(others[0], null);
                }
                return AI.Attack(direct[0], null);
            }
            if (defenders.Count == 0 && attackers.All(c => c.GetAttackPower() <= 0))
            {
                if (Duel.BattlePhase.CanMainPhaseTwo)
                    return AI.ToMainPhase2();
                if (Duel.BattlePhase.CanEndPhase)
                    return AI.ToEndPhase();
            }
            if (defenders.Count > 0)
            {
                LethalLine line = FindLethal(attackers, defenders);
                if (line != null)
                    return AI.Attack(line.Attacker, line.Defender);
            }
            return null;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (!base.OnPreBattleBetween(attacker, defender))
                return false;
            if (attacker.IsCode(CrystalWing) && !attacker.IsDisabled() &&
                defender.IsFaceup() && defender.Level >= 5 && !defender.HasType(CardType.Xyz | CardType.Link) &&
                !defender.IsMonsterHasPreventActivationEffectInBattle())
            {
                attacker.RealPower += Math.Max(0, defender.Attack);
            }
            // Monsters affected by ForbiddenCrown cannot be destroyed by battle; avoid pointless attacks.
            if (_crownedMonsters.Contains(defender) &&
                (defender.IsDefense() || attacker.RealPower <= defender.RealPower))
                return false;
            return true;
        }
    }
}
