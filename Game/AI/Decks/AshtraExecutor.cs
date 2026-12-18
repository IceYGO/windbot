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
    [Deck("Ashtra", "AI_Ashtra")]
    class AshtraExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int AkasunaTheBattleAshtra = 38331244;
            public const int YoaThePlagueAshtra = 1710647;
            public const int MikumariTheBanisherAshtra = 38114652;
            public const int Tamayori = 31439641;
            public const int FydraulisHarmonia = 70088809;
            public const int DiabellstarTheBlackWitch = 72270339;
            public const int WhiteForestFiend = 43596329;
            public const int AshBlossom = 14558127;
            public const int MaxxC = 23434538;
            public const int DrollLockBird = 94145021;
            public const int FiendsmithsRequiem = 2463794;
            public const int Terraforming = 73628505;
            public const int OriginalSinfulSpoilsSnakeEye = 89023486;
            public const int WantedSeekerOfSinfulSpoils = 80845034;
            public const int WhiteForest = 19954877;
            public const int PhantasmalWhiteForest = 31321471;
            public const int AshtrashenGateToTheWorldsBeyond = 2906939;
            public const int InfiniteImpermanence = 10045474;
            public const int AshtrasDomain = 37839434;
            public const int DominusImpulse = 40366667;
            public const int AshtrasWeb = 64455720;
            public const int MindMirrorForce = 66247039;
            public const int AshtrasHowl = 91444835;
            public const int SolemnAccusation = 78114463;
            public const int SaintAzamina = 85065943;
            public const int DiabellzeOfTheWhiteForest = 63928793;
            public const int AzaminaSilvia = 46396218;
            public const int KillerTuneB2B = 65961304;
            public const int EnigmasterPackbit = 72444406;
            public const int AccelSynchroStardustDragon = 30983281;
            public const int StardustDragon = 44508094;
            public const int Yamime = 21299968;
            public const int GoldenCloudBeastMalong = 93125329;
            public const int BaronneDeFleur = 84815190;
            public const int AshtrajaSusanoo = 17020474;
            public const int EkhajarDescendantDragonOfTheIceBarrier = 65424481;
            public const int AshtrayaMikumariNoMikoto = 43419178;
            public const int AdamancipatorRisenDragite = 9464441;
            public const int EcclesiaAndTheDarkDragon = 78397661;
        }

        public AshtraExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // Keep quick responses ahead of proactive main-phase plays.
            AddExecutor(ExecutorType.Activate, CardId.BaronneDeFleur, BaronneActivate);
            AddExecutor(ExecutorType.Activate, CardId.AdamancipatorRisenDragite, DragiteActivate);
            AddExecutor(ExecutorType.Activate, CardId.AzaminaSilvia, SilviaActivate);
            AddExecutor(ExecutorType.Activate, CardId.StardustDragon, StardustActivate);
            AddExecutor(ExecutorType.Activate, CardId.SolemnAccusation, SolemnActivate);
            AddExecutor(ExecutorType.Activate, CardId.MindMirrorForce, MindMirrorForceActivate);
            AddExecutor(ExecutorType.Activate, CardId.InfiniteImpermanence, ImpermanenceActivate);
            AddExecutor(ExecutorType.Activate, CardId.DominusImpulse, OpponentResponse);
            AddExecutor(ExecutorType.Activate, CardId.AshBlossom, AshBlossomActivate);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, MaxxCActivate);
            AddExecutor(ExecutorType.Activate, CardId.DrollLockBird, DrollActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrasDomain, AshtraTrapInterruption);
            AddExecutor(ExecutorType.Activate, CardId.PhantasmalWhiteForest,
                () => CanRespondToOpponent() && PhantasmalActivate());
            AddExecutor(ExecutorType.Activate, CardId.FydraulisHarmonia, FydraulisActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrasHowl, AshtraTrapInterruption);
            // Optional summon-success triggers must be accepted in their own
            // window, even when other starter cards have not been played yet.
            AddExecutor(ExecutorType.Activate, CardId.Tamayori, TamayoriActivate);
            AddExecutor(ExecutorType.Activate, CardId.WhiteForestFiend, WhiteForestFiendTrigger);
            AddExecutor(ExecutorType.Activate, CardId.DiabellstarTheBlackWitch, DiabellstarActivate);
            AddExecutor(ExecutorType.Activate, CardId.Yamime, YamimeTrigger);
            AddExecutor(ExecutorType.Activate, CardId.AshtrayaMikumariNoMikoto, MikumariNoMikotoActivate);
            AddExecutor(ExecutorType.Activate, CardId.AccelSynchroStardustDragon, AccelStardustActivate);
            AddExecutor(ExecutorType.Activate, CardId.EnigmasterPackbit, PackbitActivate);
            AddExecutor(ExecutorType.Activate, CardId.GoldenCloudBeastMalong, MalongActivate);
            AddExecutor(ExecutorType.Activate, CardId.DiabellzeOfTheWhiteForest, DiabellzeFusionActivate);
            AddExecutor(ExecutorType.Activate, CardId.SaintAzamina, SaintAzaminaActivate);
            AddExecutor(ExecutorType.Activate, CardId.KillerTuneB2B, KillerTuneActivate);
            AddExecutor(ExecutorType.Activate, CardId.Terraforming, TerraformingActivate);
            AddExecutor(ExecutorType.Activate, CardId.WhiteForest, WhiteForestActivate);
            AddExecutor(ExecutorType.Activate, CardId.WantedSeekerOfSinfulSpoils, WantedActivate);
            AddExecutor(ExecutorType.SpSummon, CardId.WhiteForestFiend, WhiteForestFiendSummon);
            AddExecutor(ExecutorType.Activate, CardId.WhiteForestFiend, WhiteForestFiendRevive);
            AddExecutor(ExecutorType.Activate, CardId.OriginalSinfulSpoilsSnakeEye, OriginalSinfulSpoilsActivate);
            AddExecutor(ExecutorType.SpSummon, CardId.DiabellstarTheBlackWitch, () => DiabellstarSummon(false));
            AddExecutor(ExecutorType.SpellSet, AshtraSetupSpellSet);
            AddExecutor(ExecutorType.SpSummon, CardId.MikumariTheBanisherAshtra, AshtraHandSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.YoaThePlagueAshtra, AshtraHandSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.AkasunaTheBattleAshtra, AshtraHandSummon);
            AddExecutor(ExecutorType.Activate, CardId.MikumariTheBanisherAshtra, MikumariActivate);
            AddExecutor(ExecutorType.Activate, CardId.YoaThePlagueAshtra, YoaActivate);
            AddExecutor(ExecutorType.Activate, CardId.AkasunaTheBattleAshtra, AkasunaActivate);
            AddExecutor(ExecutorType.Summon, CardId.Tamayori, TamayoriSummon);
            AddExecutor(ExecutorType.Summon, CardId.WhiteForestFiend, WhiteForestFiendSummon);
            AddExecutor(ExecutorType.Activate, CardId.EkhajarDescendantDragonOfTheIceBarrier, EkhajarActivate);
            AddExecutor(ExecutorType.Activate, CardId.EcclesiaAndTheDarkDragon, EcclesiaActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrashenGateToTheWorldsBeyond, GateActivate);
            AddExecutor(ExecutorType.Activate, CardId.WantedSeekerOfSinfulSpoils, WantedDrawActivate);
            AddExecutor(ExecutorType.Activate, CardId.Yamime, YamimeBounce);
            AddExecutor(ExecutorType.SpSummon, CardId.AshtrayaMikumariNoMikoto, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Yamime, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BaronneDeFleur, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.AccelSynchroStardustDragon, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.KillerTuneB2B, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.AdamancipatorRisenDragite, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.EnigmasterPackbit, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.EkhajarDescendantDragonOfTheIceBarrier, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.AshtrajaSusanoo, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.StardustDragon, SynchroSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.GoldenCloudBeastMalong, SynchroSummon);
            AddExecutor(ExecutorType.Activate, CardId.AshtrajaSusanoo, SusanooActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrasWeb, AshtraTrapActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrasHowl, AshtraTrapActivate);
            AddExecutor(ExecutorType.Activate, CardId.AshtrasDomain, AshtraTrapActivate);
            AddExecutor(ExecutorType.SpSummon, CardId.DiabellstarTheBlackWitch, () => DiabellstarSummon(true));
            AddExecutor(ExecutorType.Activate, CardId.PhantasmalWhiteForest, PhantasmalActivate);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, AshtraSpellSet);
        }

        private readonly HashSet<int> _usedEffects = new HashSet<int>();
        private readonly HashSet<int> _revealedAshtraRecruits = new HashSet<int>();
        private static readonly int[] AshtraNonTuners =
        {
            CardId.MikumariTheBanisherAshtra, CardId.YoaThePlagueAshtra, CardId.AkasunaTheBattleAshtra
        };

        private static readonly int[] AshtraTraps =
        {
            CardId.AshtrasDomain, CardId.AshtrasWeb, CardId.AshtrasHowl
        };
        private static readonly int[] AshtraMainDeck =
        {
            CardId.Tamayori, CardId.MikumariTheBanisherAshtra, CardId.YoaThePlagueAshtra,
            CardId.AkasunaTheBattleAshtra, CardId.AshtrasDomain, CardId.AshtrasWeb, CardId.AshtrasHowl,
            CardId.AshtrashenGateToTheWorldsBeyond
        };
        private const int TimingMainEnd = 0x4;
        private const int StrongLevelEightPriority = 23;

        private sealed class FydraulisPlan
        {
            public int RevealGoal;
            public int Revealed;
            public ClientCard DestructionTarget;
        }

        private sealed class SusanooRemovalPlan
        {
            public int Link;
            public int Budget;
            public int Paid;
            public int Removed;
            public readonly HashSet<ClientCard> SelectedCosts = new HashSet<ClientCard>();
        }

        private readonly Dictionary<int, FydraulisPlan> _fydraulisPlans = new Dictionary<int, FydraulisPlan>();
        private readonly Dictionary<int, List<ClientCard>> _diabellzePlacements =
            new Dictionary<int, List<ClientCard>>();
        private readonly Dictionary<int, List<ClientCard>> _phantasmalMaterials =
            new Dictionary<int, List<ClientCard>>();
        private readonly HashSet<ClientCard> _fusionSummonedDiabellze = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _accelSummonPending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _accelSummonedInChain = new HashSet<ClientCard>();
        private int _lastTurnPlayer = -1;
        private int _fydraulisOwnTurnsRemaining;
        private bool _tamayoriSynchroRestriction;
        private bool _phantasmalHandGraveRestriction;
        private ClientCard _offeredPhantasmal;
        private bool _impulseMonsterRestriction;
        private int _impulseFromHandIndex;
        private int _killerTuneUses;
        private int _pendingWebChainIndex;
        private readonly HashSet<int> _resolvedChainIndices = new HashSet<int>();
        private readonly Dictionary<int, List<ClientCard>> _reservedRemoval =
            new Dictionary<int, List<ClientCard>>();
        private readonly HashSet<ClientCard> _spentBaronne = new HashSet<ClientCard>();
        private readonly Dictionary<int, int> _plannedTrapOptions = new Dictionary<int, int>();
        private readonly Dictionary<int, ClientCard> _gateSearchTargets = new Dictionary<int, ClientCard>();
        private readonly Dictionary<int, List<ClientCard>> _susanooRecoveryTargets =
            new Dictionary<int, List<ClientCard>>();
        private readonly Dictionary<int, List<ClientCard>> _susanooRecoverySets =
            new Dictionary<int, List<ClientCard>>();
        private readonly HashSet<ClientCard> _ekhajarSummonPending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _ekhajarBouncePending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _ekhajarSummonedInChain = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _ekhajarBounceInChain = new HashSet<ClientCard>();
        private int _pendingHowlChainIndex;
        private readonly HashSet<ClientCard> _mikumariSummonPending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _mikumariSetPending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _mikumariSummonedInChain = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _mikumariSetInChain = new HashSet<ClientCard>();
        private readonly Dictionary<ClientCard, int> _acceptedMikumariEffects =
            new Dictionary<ClientCard, int>();
        private int _pendingSummonId;
        private ClientCard _diabellstarSummonCost;
        private bool _normalSummonUsed;
        private bool _originalSendPending;
        private int _whiteForestSetLink;
        private int _pendingSolemnLink;
        private bool _otherAshtraAccessed;
        private bool _mikumariHandSummonUsed;
        private bool _yoaPreferGate;
        private ClientCard _yoaLevelRaiseTarget;
        private readonly HashSet<ClientCard> _currentChainTrapCandidates = new HashSet<ClientCard>();
        private SusanooRemovalPlan _susanooRemoval;
        private readonly HashSet<ClientCard> _susanooSummonPending = new HashSet<ClientCard>();
        private readonly HashSet<ClientCard> _susanooSummonedInChain = new HashSet<ClientCard>();

        public override bool OnSelectHand()
        {
            return true;
        }

        public override void OnNewTurn()
        {
            _usedEffects.Clear();
            _revealedAshtraRecruits.Clear();
            _resolvedChainIndices.Clear();
            _reservedRemoval.Clear();
            _susanooRemoval = null;
            if (_lastTurnPlayer == 0 && _fydraulisOwnTurnsRemaining > 0)
                _fydraulisOwnTurnsRemaining--;
            _lastTurnPlayer = Duel.Player;
            _tamayoriSynchroRestriction = false;
            _phantasmalHandGraveRestriction = false;
            _offeredPhantasmal = null;
            _killerTuneUses = 0;
            _impulseFromHandIndex = 0;
            _accelSummonPending.Clear();
            _accelSummonedInChain.Clear();
            _pendingSummonId = 0;
            _diabellstarSummonCost = null;
            _normalSummonUsed = false;
            _originalSendPending = false;
            _whiteForestSetLink = 0;
            _pendingSolemnLink = 0;
            _otherAshtraAccessed = false;
            _mikumariHandSummonUsed = false;
            _yoaPreferGate = false;
            _yoaLevelRaiseTarget = null;
            _currentChainTrapCandidates.Clear();
            _plannedTrapOptions.Clear();
            _gateSearchTargets.Clear();
            _susanooRecoveryTargets.Clear();
            _susanooRecoverySets.Clear();
            _susanooSummonPending.Clear();
            _susanooSummonedInChain.Clear();
            _ekhajarSummonPending.Clear();
            _ekhajarBouncePending.Clear();
            _ekhajarSummonedInChain.Clear();
            _ekhajarBounceInChain.Clear();
            _pendingHowlChainIndex = 0;
            _mikumariSummonPending.Clear();
            _mikumariSetPending.Clear();
            _mikumariSummonedInChain.Clear();
            _mikumariSetInChain.Clear();
            _acceptedMikumariEffects.Clear();
            base.OnNewTurn();
        }

        public override void OnNewPhase()
        {
            _offeredPhantasmal = null;
            _susanooSummonPending.Clear();
            _susanooSummonedInChain.Clear();
            _accelSummonPending.Clear();
            _accelSummonedInChain.Clear();
            _ekhajarSummonPending.Clear();
            _ekhajarBouncePending.Clear();
            _ekhajarSummonedInChain.Clear();
            _ekhajarBounceInChain.Clear();
            _mikumariSummonPending.Clear();
            _mikumariSetPending.Clear();
            _mikumariSummonedInChain.Clear();
            _mikumariSetInChain.Clear();
            _acceptedMikumariEffects.Clear();
            base.OnNewPhase();
        }

        public override void OnSpSummoned()
        {
            // Graveyard revivals do not create Susanoo's Synchro-summon trigger.
            foreach (ClientCard summoned in Duel.LastSummonedCards.Where(c => c.Controller == 0 &&
                c.IsCode(CardId.AshtrajaSusanoo) && c.LastLocation == CardLocation.Extra))
            {
                _susanooSummonPending.Add(summoned);
                if (Duel.CurrentChain.Count > 0)
                    _susanooSummonedInChain.Add(summoned);
            }
            foreach (ClientCard summoned in Duel.LastSummonedCards.Where(c => c.Controller == 0 &&
                c.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier) && c.LastLocation == CardLocation.Extra))
            {
                _ekhajarSummonPending.Add(summoned);
                if (Duel.CurrentChain.Count > 0)
                    _ekhajarSummonedInChain.Add(summoned);
            }
            if (Duel.LastSummonedCards.Any(c => c.Controller == 1))
            {
                foreach (ClientCard monster in Bot.GetMonsters().Where(c => c.IsFaceup() &&
                    c.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier)))
                {
                    _ekhajarBouncePending.Add(monster);
                    if (Duel.CurrentChain.Count > 0)
                        _ekhajarBounceInChain.Add(monster);
                }
            }
            foreach (ClientCard summoned in Duel.LastSummonedCards.Where(c => c.Controller == 0 &&
                c.IsCode(CardId.AccelSynchroStardustDragon) && c.LastLocation == CardLocation.Extra))
            {
                _accelSummonPending.Add(summoned);
                if (Duel.CurrentChain.Count > 0)
                    _accelSummonedInChain.Add(summoned);
            }
            foreach (ClientCard summoned in Duel.LastSummonedCards.Where(c => c.Controller == 0 &&
                c.IsCode(CardId.DiabellzeOfTheWhiteForest) && c.LastLocation == CardLocation.Extra))
                _fusionSummonedDiabellze.Add(summoned);
            foreach (ClientCard summoned in Duel.LastSummonedCards.Where(c => c.Controller == 0 &&
                c.IsCode(CardId.AshtrayaMikumariNoMikoto)))
            {
                _mikumariSummonPending.Add(summoned);
                if (Duel.CurrentChain.Count > 0)
                    _mikumariSummonedInChain.Add(summoned);
            }
            base.OnSpSummoned();
        }

        public override void OnChaining(int player, ClientCard card)
        {
            _offeredPhantasmal = null;
            if (player == 0 && card != null && card.IsCode(CardId.AshBlossom, CardId.MaxxC, CardId.DrollLockBird))
                _usedEffects.Add(Util.GetStringId(card.Id, 0));
            if (player == 0 && card != null && card.IsCode(CardId.AshtrajaSusanoo))
            {
                _susanooSummonPending.Remove(card);
                _susanooSummonedInChain.Remove(card);
            }
            // The incoming link has not been appended yet. Cover all visible
            // monsters this non-targeting effect would set, not only the one
            // that made it worthwhile. Do not reserve an already-active monster
            // effect: setting it does not replace a necessary negate.
            if (player == 0 && card != null && card.IsCode(CardId.AkasunaTheBattleAshtra) &&
                (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2))
                _reservedRemoval[Duel.CurrentChain.Count + 1] =
                    Enemy.GetMonsters().Where(c => CanAkasunaSet(c) &&
                        !Duel.CurrentChainInfo.Where((info, index) =>
                            info.ActivatePlayer == 1 && info.RelatedCard == c &&
                            info.ActivateLocation == CardLocation.MonsterZone &&
                            !Duel.NegatedChainIndexList.Contains(index + 1)).Any()).ToList();
            if (player == 0 && card != null && card.IsCode(CardId.AshtrasHowl))
                _pendingHowlChainIndex = 0;
            if (player == 0 && card != null && card.IsCode(CardId.AccelSynchroStardustDragon))
            {
                _accelSummonPending.Remove(card);
                _accelSummonedInChain.Remove(card);
            }
            if (player == 0 && card != null && card.IsCode(CardId.AshtrasWeb))
                _pendingWebChainIndex = 0;
            // The incoming ChainInfo is not in the list yet. Use the callback
            // arguments to record the event, not the previous chain link.
            if (player == 1 && card != null && IsMonsterActivation(card.Id, card.Type, card.Location))
            {
                foreach (ClientCard monster in Bot.GetMonsters().Where(c => c.IsFaceup() &&
                    c.IsCode(CardId.AshtrayaMikumariNoMikoto)))
                {
                    _mikumariSetPending.Add(monster);
                    _mikumariSetInChain.Add(monster);
                }
            }
            int effect;
            if (player == 0 && card != null && _acceptedMikumariEffects.TryGetValue(card, out effect))
            {
                if (effect == 0)
                {
                    _mikumariSummonPending.Remove(card);
                    _mikumariSummonedInChain.Remove(card);
                }
                else
                {
                    _mikumariSetPending.Remove(card);
                    _mikumariSetInChain.Remove(card);
                }
                _acceptedMikumariEffects.Remove(card);
            }
            base.OnChaining(player, card);
        }

        public override void OnChainSolved(int chainIndex)
        {
            _resolvedChainIndices.Add(chainIndex);
            if (chainIndex > 0 && chainIndex <= Duel.CurrentChainInfo.Count)
            {
                ChainInfo info = Duel.CurrentChainInfo[chainIndex - 1];
                if (info.ActivatePlayer == 0 && info.ActivateDescription >= 0)
                    _usedEffects.Add(info.ActivateDescription);
                if (info.ActivatePlayer == 0 && !Duel.NegatedChainIndexList.Contains(chainIndex))
                {
                    if (info.IsActivateCode(CardId.Tamayori) && info.ActivateLocation == CardLocation.MonsterZone)
                        _tamayoriSynchroRestriction = true;
                    if (info.IsActivateCode(CardId.FydraulisHarmonia))
                        _fydraulisOwnTurnsRemaining = Duel.Player == 0 ? 2 : 1;
                    if (info.IsActivateCode(CardId.PhantasmalWhiteForest) &&
                        info.ActivateLocation == CardLocation.SpellZone)
                        _phantasmalHandGraveRestriction = true;
                    if (info.IsActivateCode(CardId.DominusImpulse) && _impulseFromHandIndex == chainIndex)
                        _impulseMonsterRestriction = true;
                }
            }
            base.OnChainSolved(chainIndex);
        }

        public override void OnChainEnd()
        {
            _resolvedChainIndices.Clear();
            _offeredPhantasmal = null;
            _originalSendPending = false;
            _whiteForestSetLink = 0;
            _pendingSolemnLink = 0;
            _yoaLevelRaiseTarget = null;
            _currentChainTrapCandidates.Clear();
            _fydraulisPlans.Clear();
            _diabellzePlacements.Clear();
            _phantasmalMaterials.Clear();
            AI.CleanSelectMaterials();
            _impulseFromHandIndex = 0;
            _accelSummonPending.Clear();
            _accelSummonPending.UnionWith(_accelSummonedInChain);
            _accelSummonedInChain.Clear();
            // A Synchro summon within the previous chain triggers only after
            // that chain ends. Keep new events, but expire older declined ones.
            _susanooSummonPending.Clear();
            _susanooSummonPending.UnionWith(_susanooSummonedInChain);
            _susanooSummonedInChain.Clear();
            _reservedRemoval.Clear();
            _gateSearchTargets.Clear();
            _yoaPreferGate = false;
            _susanooRecoveryTargets.Clear();
            _susanooRecoverySets.Clear();
            _ekhajarSummonPending.Clear();
            _ekhajarSummonPending.UnionWith(_ekhajarSummonedInChain);
            _ekhajarBouncePending.Clear();
            _ekhajarBouncePending.UnionWith(_ekhajarBounceInChain);
            _ekhajarSummonedInChain.Clear();
            _ekhajarBounceInChain.Clear();
            _susanooRemoval = null;
            _plannedTrapOptions.Clear();
            _pendingHowlChainIndex = 0;
            _pendingWebChainIndex = 0;
            // Retain events produced in the chain that just ended: their delayed
            // trigger window comes next. Older, declined events must expire.
            _mikumariSummonPending.Clear();
            _mikumariSummonPending.UnionWith(_mikumariSummonedInChain);
            _mikumariSetPending.Clear();
            _mikumariSetPending.UnionWith(_mikumariSetInChain);
            _mikumariSummonedInChain.Clear();
            _mikumariSetInChain.Clear();
            _acceptedMikumariEffects.Clear();
            base.OnChainEnd();
        }

        public override void OnSpSummoning()
        {
            if (_pendingSummonId == CardId.MikumariTheBanisherAshtra && Duel.LastSummonPlayer == 0)
                _mikumariHandSummonUsed = true;
            _pendingSummonId = 0;
            _diabellstarSummonCost = null;
            base.OnSpSummoning();
        }

        public override void OnSummoning()
        {
            if (Duel.LastSummonPlayer == 0)
                _normalSummonUsed = true;
            _pendingSummonId = 0;
            base.OnSummoning();
        }

        public override void OnSelectChain(IList<ClientCard> cards)
        {
            _offeredPhantasmal = cards.FirstOrDefault(c => c.Controller == 0 &&
                c.Location == CardLocation.SpellZone && c.IsCode(CardId.PhantasmalWhiteForest));
            _currentChainTrapCandidates.Clear();
            _currentChainTrapCandidates.UnionWith(cards.Where(c => c.Controller == 0 &&
                c.Location == CardLocation.SpellZone && IsAshtraTrap(c)));
            base.OnSelectChain(cards);
        }

        public override void OnDraw(int player)
        {
            if (player == 0)
                _revealedAshtraRecruits.Clear();
            base.OnDraw(player);
        }

        public override void OnMove(ClientCard card, int previousControler,
            int previousLocation, int currentControler, int currentLocation)
        {
            if (_susanooRemoval != null && previousControler == 0 && currentControler == 0 &&
                previousLocation == (int)CardLocation.Grave && currentLocation == (int)CardLocation.Removed &&
                Duel.GetCurrentSolvingChainInfo() == null && _susanooRemoval.SelectedCosts.Remove(card))
            {
                _susanooRemoval.Paid++;
                _reservedRemoval[_susanooRemoval.Link] = UnreservedSynchroTargets(false, _susanooRemoval.Link)
                    .Take(_susanooRemoval.Paid).ToList();
            }
            if (previousControler == 1 &&
                (currentControler != previousControler || currentLocation != previousLocation))
            {
                foreach (List<ClientCard> targets in _reservedRemoval.Values)
                    targets.Remove(card);
            }
            if (previousControler == 0 && previousLocation == (int)CardLocation.Deck &&
                (currentControler != 0 || currentLocation != (int)CardLocation.Deck))
            {
                if (card.Id == 0)
                    _revealedAshtraRecruits.Clear();
                else
                    _revealedAshtraRecruits.Remove(card.Id);
            }
            if (Duel.Player == 0 && currentControler == 0 &&
                card.IsCode(CardId.Tamayori, CardId.MikumariTheBanisherAshtra,
                    CardId.AkasunaTheBattleAshtra) &&
                (currentLocation == (int)CardLocation.MonsterZone ||
                    previousLocation == (int)CardLocation.Deck && currentLocation == (int)CardLocation.Hand))
                _otherAshtraAccessed = true;
            if (previousLocation == (int)CardLocation.MonsterZone &&
                currentLocation != (int)CardLocation.MonsterZone)
            {
                _spentBaronne.Remove(card);
                _fusionSummonedDiabellze.Remove(card);
                _accelSummonPending.Remove(card);
                _accelSummonedInChain.Remove(card);
                _mikumariSummonPending.Remove(card);
                _mikumariSetPending.Remove(card);
                _mikumariSummonedInChain.Remove(card);
                _mikumariSetInChain.Remove(card);
                _acceptedMikumariEffects.Remove(card);
                _ekhajarSummonPending.Remove(card);
                _ekhajarBouncePending.Remove(card);
                _ekhajarSummonedInChain.Remove(card);
                _ekhajarBounceInChain.Remove(card);
                _susanooSummonPending.Remove(card);
                _susanooSummonedInChain.Remove(card);
            }
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
        }

        public override bool OnPreActivate(ClientCard card)
        {
            if (card.Controller == 0 && card.Location == CardLocation.MonsterZone &&
                card.IsFaceup() && card.IsDisabled())
                return false;
            return base.OnPreActivate(card);
        }

        private bool StopExtraSummons()
        {
            // DefaultExecutor records successful resolutions, not activations.
            // Its shared state also ignores a negated Maxx C and resets per turn.
            return Duel.Player == 0 && enemyResolvedEffectIdList.Contains(CardId.MaxxC) &&
                !Enemy.GetMonsters().Any(c => c.IsFaceup() &&
                    (c.IsFloodgate() || c.Attack >= 3000));
        }

        private bool AcceptEffect(int offset)
        {
            _usedEffects.Add(Util.GetStringId(Card.Id, offset));
            return true;
        }

        private bool Used(int id, int offset)
        {
            return _usedEffects.Contains(Util.GetStringId(id, offset));
        }

        private bool IsDescription(int offset)
        {
            return ActivateDescription == Util.GetStringId(Card.Id, offset);
        }

        private bool CanRespondToOpponent()
        {
            ChainInfo latest = Duel.CurrentChainInfo.LastOrDefault();
            return latest != null && latest.ActivatePlayer == 1 &&
                !Duel.NegatedChainIndexList.Contains(Duel.CurrentChainInfo.Count);
        }

        private static bool IsMonsterActivation(int id, int type, CardLocation location)
        {
            // A revealed hand card may have an ID but no QUERY_TYPE update.
            // A monster card activated as a Spell/Trap is still not a monster effect.
            if (location == CardLocation.SpellZone || location == CardLocation.PendulumZone)
                return false;
            if (type == 0)
                type = NamedCard.Get(id)?.Type ?? 0;
            return (type & (int)CardType.Monster) != 0;
        }

        private bool OpponentResponse()
        {
            if (!CanRespondToOpponent() || IsOpponentChainCovered(Duel.CurrentChainInfo.Count) ||
                DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (!Card.IsCode(CardId.DominusImpulse) || Card.Location != CardLocation.Hand)
                return true;
            if (!_impulseMonsterRestriction &&
                (Bot.Hand.Any(c => c.HasAttribute(CardAttribute.Wind | CardAttribute.Earth)) ||
                Bot.GetMonsters().Concat(Bot.Graveyard).Any(c => IsImpulseRestricted(c) &&
                    HasUsefulRestrictedMonsterEffect(c))))
                return false;
            _impulseFromHandIndex = Duel.CurrentChain.Count + 1;
            return AcceptEffect(0);
        }

        private static bool IsImpulseRestricted(ClientCard monster)
        {
            CardAttribute attribute = (CardAttribute)(monster.Attribute != 0 ? monster.Attribute :
                monster.Data != null ? monster.Data.Attribute : 0);
            return (attribute & (CardAttribute.Light | CardAttribute.Wind | CardAttribute.Earth)) != 0;
        }

        private bool HasUsefulRestrictedMonsterEffect(ClientCard monster)
        {
            if (monster.Location == CardLocation.Grave)
                return monster.IsCode(CardId.EcclesiaAndTheDarkDragon) && CanUseEcclesiaRecovery();
            if (monster.Location != CardLocation.MonsterZone || !monster.IsFaceup() ||
                DefaultCheckWhetherCardIsNegated(monster))
                return false;
            return IsProtectedSynchroMaterial(monster) ||
                monster.IsCode(CardId.YoaThePlagueAshtra) && !Used(monster.Id, 1) &&
                    Bot.GetSpellCountWithoutField() < 5 && Bot.HasInDeck(AshtraTraps) ||
                monster.IsCode(CardId.Yamime) && !Used(monster.Id, 1) && Bot.Graveyard.Any(c => c.IsTrap()) ||
                monster.IsCode(CardId.AccelSynchroStardustDragon) && !Used(monster.Id, 1) &&
                    Bot.HasInExtra(CardId.StardustDragon);
        }

        private bool IsOpponentChainCovered(int chainIndex, int excludeResponse = 0)
        {
            if (chainIndex <= 0 || chainIndex > Duel.CurrentChainInfo.Count ||
                Duel.CurrentChainInfo[chainIndex - 1].ActivatePlayer != 1)
                return false;
            if (Duel.NegatedChainIndexList.Contains(chainIndex))
                return true;
            ChainInfo opponent = Duel.CurrentChainInfo[chainIndex - 1];
            for (int index = chainIndex; index < Duel.CurrentChainInfo.Count; index++)
            {
                ChainInfo own = Duel.CurrentChainInfo[index];
                if (own.ActivatePlayer != 0 || index + 1 == excludeResponse ||
                    _resolvedChainIndices.Contains(index + 1) ||
                    Duel.NegatedChainIndexList.Contains(index + 1))
                    continue;
                ClientCard source = own.RelatedCard;
                // Leaving the field does not cancel an activated effect. Name
                // negation (Called by/Crossout), however, still applies off-field.
                if (source != null && DefaultCheckWhetherCardIsNegated(source))
                    continue;
                if (own.IsActivateCode(CardId.InfiniteImpermanence) &&
                    own.ActivateLocation == CardLocation.SpellZone &&
                    opponent.ActivateLocation == CardLocation.MonsterZone &&
                    opponent.RelatedCard != null && opponent.RelatedCard.Controller == 1 &&
                    opponent.RelatedCard.Location == CardLocation.MonsterZone &&
                    opponent.RelatedCard.IsFaceup() && own.Targets.Contains(opponent.RelatedCard))
                    return true;
                // Negating the preceding link is not the same as negating every
                // effect of its card. A later opponent insertion remains uncovered.
                if (index != chainIndex)
                    continue;
                if ((own.IsActivateCode(CardId.BaronneDeFleur, CardId.AdamancipatorRisenDragite) &&
                    own.ActivateDescription == Util.GetStringId(own.ActivateId, 1)) ||
                    (own.IsActivateCode(CardId.DominusImpulse, CardId.SolemnAccusation,
                        CardId.AzaminaSilvia, CardId.StardustDragon) &&
                    own.ActivateDescription == Util.GetStringId(own.ActivateId, 0)) ||
                    own.IsActivateCode(CardId.AshBlossom))
                    return true;
                int option;
                if (own.IsActivateCode(CardId.AshtrasDomain) &&
                    _plannedTrapOptions.TryGetValue(index + 1, out option) && option == 2)
                    return true;
            }
            return false;
        }

        private bool MaxxCActivate()
        {
            return DefaultMaxxC();
        }

        private bool DrollActivate()
        {
            // The legal post-search window can arrive after LastChainPlayer
            // has been reset at chain end. The server supplies legal candidates.
            return Duel.Player == 1 &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool ImpermanenceActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            ChainInfo latest = Duel.CurrentChainInfo.LastOrDefault();
            return latest != null && latest.ActivatePlayer == 1 &&
                !IsOpponentChainCovered(Duel.CurrentChainInfo.Count) &&
                latest.ActivateLocation == CardLocation.MonsterZone &&
                latest.RelatedCard != null && latest.RelatedCard.Controller == 1 &&
                latest.RelatedCard.Location == CardLocation.MonsterZone &&
                !latest.RelatedCard.IsDisabled() && CanTarget(latest.RelatedCard, false) &&
                !IsRemovalReserved(latest.RelatedCard);
        }

        private bool SolemnActivate()
        {
            if (Bot.LifePoints <= 1500 || !OpponentResponse())
                return false;
            _pendingSolemnLink = Duel.CurrentChain.Count + 1;
            return true;
        }

        private bool MindMirrorForceActivate()
        {
            // A single copy already answers all opposing face-up cards. Do not
            // stack another one in the attack window, even if the opponent adds a link.
            if (DefaultCheckWhetherCardIsNegated(Card) || Duel.CurrentChainInfo.Any(info =>
                info.ActivatePlayer == 0 && info.IsActivateCode(CardId.MindMirrorForce)))
                return false;
            List<ClientCard> enemies = Enemy.GetMonsters().Concat(Enemy.GetSpells())
                .Where(c => c.IsFaceup() && !IsRemovalReserved(c)).ToList();
            return enemies.Count > 0 &&
                (CanRespondToOpponent() || Duel.Player == 1 && Bot.UnderAttack) &&
                (Duel.Player == 1 || enemies.Count >= 2 || enemies.Any(IsWorthRemoving));
        }

        private bool AshtraHandSummon()
        {
            if (StopExtraSummons())
                return false;
            _pendingSummonId = Card.Id;
            return true;
        }

        private bool IsMainPhase()
        {
            return Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2;
        }

        private bool CanAddFromDeck()
        {
            return !resolvedEffectIdList.Contains(CardId.DrollLockBird);
        }

        private bool AshBlossomActivate()
        {
            return OpponentResponse() && DefaultAshBlossomAndJoyousSpring() && AcceptEffect(0);
        }

        private bool CanUseTamayoriStarter()
        {
            return !Used(CardId.Tamayori, 0) && !StopExtraSummons() &&
                (Bot.HasInDeck(AshtraNonTuners) || _revealedAshtraRecruits.Count > 0);
        }

        private bool TamayoriSummon()
        {
            return Card.Location == CardLocation.Hand &&
                CanNormalSummonTamayori(null) &&
                !DefaultCheckWhetherCardIsNegated(Card);
        }

        private bool CanNormalSummonTamayori(ClientCard cardToSend)
        {
            int mainZoneCount = Bot.GetMonstersInMainZone().Count -
                (IsGateSearchTarget(cardToSend) && cardToSend.Location == CardLocation.MonsterZone &&
                    cardToSend.Sequence < 5 ? 1 : 0);
            return Duel.Player == 0 && !_normalSummonUsed && mainZoneCount < 4 &&
                CanUseTamayoriStarter();
        }

        private bool TamayoriActivate()
        {
            if (Card.Location == CardLocation.Grave)
                return ActivateDescription == 96 && !DefaultCheckWhetherCardIsNegated(Card);
            return Card.Location == CardLocation.MonsterZone &&
                (IsDescription(0) || ActivateDescription == -1) &&
                CanUseTamayoriStarter() && !DefaultCheckWhetherCardIsNegated(Card) && AcceptEffect(0);
        }

        private bool HasWhiteForestSearch()
        {
            return CanAddFromDeck() && Bot.HasInDeck(CardId.WhiteForest, CardId.PhantasmalWhiteForest,
                CardId.OriginalSinfulSpoilsSnakeEye, CardId.WantedSeekerOfSinfulSpoils);
        }

        private bool WhiteForestFiendSummon()
        {
            if (Card.Location != CardLocation.Hand ||
                Type == ExecutorType.SpSummon && StopExtraSummons() ||
                DefaultCheckWhetherCardIsNegated(Card))
                return false;
            return !Used(CardId.WhiteForestFiend, 1) && HasWhiteForestSearch() ||
                !StopExtraSummons() && HasUsefulSynchro(Card, null, Card) ||
                !StopExtraSummons() && !Used(CardId.WhiteForestFiend, 2) && HasSpellZoneMonsterToSummon(true);
        }

        private bool WhiteForestFiendTrigger()
        {
            // Both this and the ignition effect can be offered from the same
            // monster zone. Only a generic summon trigger may use -1 here.
            return Card.Location == CardLocation.MonsterZone &&
                (IsDescription(1) || ActivateDescription == -1 && Duel.LastSummonedCards.Contains(Card)) &&
                !Used(Card.Id, 1) && HasWhiteForestSearch() &&
                !DefaultCheckWhetherCardIsNegated(Card) && AcceptEffect(1);
        }

        private bool WhiteForestFiendRevive()
        {
            return Card.Location == CardLocation.MonsterZone && IsDescription(2) &&
                !Used(Card.Id, 2) && !StopExtraSummons() && !DefaultCheckWhetherCardIsNegated(Card) &&
                HasSpellZoneMonsterToSummon(true) && AcceptEffect(2);
        }

        private bool HasSpellZoneMonsterToSummon(bool whiteForestFiend, ClientCard excluded = null)
        {
            return Bot.GetMonstersInMainZone().Count < 5 && Bot.GetSpells()
                .Concat(whiteForestFiend ? Enemy.GetSpells() : Enumerable.Empty<ClientCard>())
                .Any(c => c != excluded && c.Location == CardLocation.SpellZone && c.Sequence < 5 &&
                    c.IsFaceup() && c.Data != null && c.Data.HasType(CardType.Monster) &&
                    (!c.Data.IsExtraCard() || c.ProcCompleted != 0) &&
                    (!whiteForestFiend || c.HasSetcode(0x1f1) || c.Data.Level == 7 || c.Data.Level == 8) &&
                    (c.Controller == 1 || !c.IsCode(CardId.AzaminaSilvia) || !Used(c.Id, 0)));
        }

        private bool TerraformingActivate()
        {
            return CanAddFromDeck() && !DefaultCheckWhetherCardIsNegated(Card) &&
                (Bot.HasInDeck(CardId.WhiteForest) && FieldSpellPriority(CardId.WhiteForest) < 100 ||
                    Bot.HasInDeck(CardId.AshtrashenGateToTheWorldsBeyond) &&
                        FieldSpellPriority(CardId.AshtrashenGateToTheWorldsBeyond) < 100);
        }

        private int FieldSpellPriority(int id)
        {
            ClientCard activeField = Bot.GetFieldSpellCard();
            if (Bot.HasInHand(id) || activeField != null && activeField.IsCode(id))
                return 100;
            if (id == CardId.WhiteForest)
                return HasWhiteForestFieldPayoff() ? 0 : 100;
            return HasActiveWhiteForest() && HasWhiteForestFieldPayoff() ? 100 : 10;
        }

        private bool HasActiveWhiteForest()
        {
            ClientCard field = Bot.GetFieldSpellCard();
            return field != null && field.IsCode(CardId.WhiteForest) && field.IsFaceup() &&
                !field.IsDisabled();
        }

        private bool HasWhiteForestFieldPayoff()
        {
            return CanAddFromDeck() && Bot.HasInDeck(CardId.WhiteForestFiend) ||
                Bot.HasInHand(CardId.WhiteForestFiend) ||
                !Bot.HasInHandOrInSpellZone(CardId.PhantasmalWhiteForest) &&
                    (Bot.HasInDeck(CardId.PhantasmalWhiteForest) || Bot.HasInGraveyard(CardId.PhantasmalWhiteForest));
        }

        private bool WhiteForestActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.SpellZone && Card.IsFaceup())
            {
                if (!(IsDescription(2) || ActivateDescription == -1 && Duel.Phase == DuelPhase.End) ||
                    Duel.Player != 0 || Used(Card.Id, 2) || !CanSetPhantasmalWithForest())
                    return false;
                _whiteForestSetLink = Duel.CurrentChain.Count + 1;
                return AcceptEffect(2);
            }
            ClientCard field = Bot.GetFieldSpellCard();
            return !Used(Card.Id, 0) && (field == null || field == Card || !field.IsCode(Card.Id)) &&
                HasWhiteForestFieldPayoff() && AcceptEffect(0);
        }

        private bool CanSetPhantasmalWithForest()
        {
            bool usePending = _whiteForestSetLink > 0 && !_resolvedChainIndices.Contains(_whiteForestSetLink) &&
                !Duel.NegatedChainIndexList.Contains(_whiteForestSetLink);
            return (!Used(CardId.WhiteForest, 2) || usePending) && Bot.GetSpellCountWithoutField() < 5 &&
                !Bot.HasInHandOrInSpellZone(CardId.PhantasmalWhiteForest) &&
                (Bot.HasInDeck(CardId.PhantasmalWhiteForest) || Bot.HasInGraveyard(CardId.PhantasmalWhiteForest));
        }

        private bool HasSpaceForAshtraEffectSet()
        {
            int occupied = Bot.GetSpellCountWithoutField();
            return occupied < 4 || occupied == 4 &&
                (Duel.Player != 0 || !HasActiveWhiteForest() || !CanSetPhantasmalWithForest());
        }

        private bool WantedActivate()
        {
            return (Card.Location == CardLocation.Hand || Card.Location == CardLocation.SpellZone) &&
                !DefaultCheckWhetherCardIsNegated(Card) &&
                !Used(Card.Id, 0) && !Bot.HasInHand(CardId.DiabellstarTheBlackWitch) &&
                (Bot.HasInGraveyard(CardId.DiabellstarTheBlackWitch) ||
                    CanAddFromDeck() && Bot.HasInDeck(CardId.DiabellstarTheBlackWitch)) &&
                (Duel.CurrentChain.Count == 0 && (Duel.Player == 0 || Duel.Phase == DuelPhase.End) ||
                    Card.Location == CardLocation.SpellZone && Card.IsFacedown() &&
                    CanRespondToOpponent() && Duel.CurrentChainInfo.Last().Targets.Contains(Card)) &&
                AcceptEffect(0);
        }

        private bool WantedDrawActivate()
        {
            const int original = CardId.OriginalSinfulSpoilsSnakeEye;
            if (Card.Location != CardLocation.Grave || Duel.Player != 0 || Used(Card.Id, 1) || !CanAddFromDeck() ||
                Bot.Deck.Count == 0 || DefaultCheckWhetherCardIsNegated(Card))
                return false;
            // Keep the Original's own recovery as a fallback when it has not been used yet.
            if (Bot.HasInGraveyard(original) && !Used(original, 0) && !Used(original, 1) && CanUseOriginalRecovery())
                return false;
            ClientCard recycle = Bot.Graveyard.Concat(Bot.Banished).FirstOrDefault(c => c.IsCode(original) &&
                (c.Location == CardLocation.Grave || c.IsFaceup()));
            if (recycle == null)
                return false;
            AI.SelectCard(recycle);
            return AcceptEffect(1);
        }

        private bool HasSinfulSpoilsToSet()
        {
            return Bot.HasInDeck(CardId.OriginalSinfulSpoilsSnakeEye, CardId.WantedSeekerOfSinfulSpoils);
        }

        private bool DiabellstarSummon(bool allowRescue)
        {
            if (Card.Location != CardLocation.Hand || StopExtraSummons() ||
                DefaultCheckWhetherCardIsNegated(Card))
                return false;
            bool setEffectAvailable = !Used(Card.Id, 1) && HasSinfulSpoilsToSet();
            int freeMonsterZones = 5 - Bot.GetMonstersInMainZone().Count;
            int freeBackrow = 5 - Bot.GetSpellCountWithoutField();
            bool openTamayoriSpace = freeMonsterZones == 1 && setEffectAvailable &&
                Bot.HasInGraveyard(CardId.WantedSeekerOfSinfulSpoils) &&
                !Used(CardId.WantedSeekerOfSinfulSpoils, 1) &&
                Bot.HasInDeck(CardId.OriginalSinfulSpoilsSnakeEye) &&
                !Used(CardId.OriginalSinfulSpoilsSnakeEye, 0) && !Used(CardId.OriginalSinfulSpoilsSnakeEye, 1) &&
                HasOriginalStarter(CardId.Tamayori, 2, null);
            ClientCard cost = Bot.GetMonsters().Concat(Bot.GetSpells()).Concat(Bot.Hand)
                .Where(c => c != Card)
                .Select(c => new { Card = c, Priority = DiabellstarCostPriority(c) })
                .Where(c => c.Priority < (allowRescue ? 90 : 50))
                .OrderBy(c => openTamayoriSpace &&
                    (c.Card.Location != CardLocation.MonsterZone || c.Card.Sequence >= 5) ? 1 : 0)
                .ThenBy(c => c.Priority).Select(c => c.Card)
                .FirstOrDefault(c =>
                {
                    int zones = freeMonsterZones + (c.Location == CardLocation.MonsterZone && c.Sequence < 5 ? 1 : 0);
                    if (zones <= 0)
                        return false;
                    bool roomToSet = freeBackrow > 0 || c.Location == CardLocation.SpellZone && c.Sequence < 5;
                    bool canSet = setEffectAvailable && roomToSet;
                    if (!allowRescue)
                        return canSet || HasUsefulSynchro(Card, c, Card);

                    // Only the late registration may spend a flexible hand card.
                    // Original can send the summoned Witch, leaving these same monster zones free.
                    const int original = CardId.OriginalSinfulSpoilsSnakeEye;
                    return !Used(original, 0) && !Used(original, 1) &&
                        !DefaultCheckWhetherCardIdIsNegated(original) &&
                        !Bot.HasInSpellZone(_CardId.ImperialOrder, true, true) &&
                        !Enemy.HasInSpellZone(_CardId.ImperialOrder, true, true) &&
                        (Bot.HasInSpellZone(original) || !DefaultSpellMustSetFirst() && roomToSet &&
                            (Bot.HasInHand(original) || canSet && Bot.HasInDeck(original))) &&
                        !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.MonsterZone) &&
                        (HasOriginalStarter(CardId.Tamayori, zones, c) ||
                            HasOriginalStarter(CardId.WhiteForestFiend, zones, c));
                });
            if (cost == null)
                return false;
            _pendingSummonId = Card.Id;
            _diabellstarSummonCost = cost;
            return true;
        }

        private bool HasOriginalStarter(int id, int freeZones, ClientCard cost)
        {
            return !DefaultCheckWhetherCardIdIsNegated(id) &&
                (Bot.HasInDeck(id) || Bot.Hand.Any(c => c != cost && c.IsCode(id))) &&
                OriginalSummonPriority(id, freeZones, cost) < 100;
        }

        private int DiabellstarCostPriority(ClientCard cost)
        {
            int general = EngineSendCostPriority(cost);
            if (general >= 100 || cost.IsCode(CardId.DiabellstarTheBlackWitch))
                return 100;
            if (cost.Location == CardLocation.Hand)
            {
                if (Bot.Hand.Count(c => c.IsCode(cost.Id)) > 1 || general == 0)
                    return 30;
                // Never trade away the only copy of an available engine piece or important interruption.
                if (general >= 90 || IsAshtraMonster(cost) || IsAshtraTrap(cost) ||
                    cost.IsCode(CardId.WhiteForest, CardId.WhiteForestFiend, CardId.AshtrashenGateToTheWorldsBeyond,
                        CardId.OriginalSinfulSpoilsSnakeEye, CardId.WantedSeekerOfSinfulSpoils, CardId.FydraulisHarmonia))
                    return 100;
                return general < 30 ? 35 : 70;
            }
            if (cost.IsFacedown())
                return cost.Id != 0 && cost.Location == CardLocation.SpellZone &&
                    Bot.GetSpells().Any(c => c != cost && c.IsCode(cost.Id)) &&
                    Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c != cost && IsGateSearchTarget(c)) ? 40 : 100;
            if (cost.Location == CardLocation.MonsterZone)
            {
                bool spent = cost.IsCode(CardId.Tamayori, CardId.MikumariTheBanisherAshtra) ?
                    Used(cost.Id, cost.IsCode(CardId.Tamayori) ? 0 : 1) : !IsAshtraMonster(cost) && general <= 25;
                if (cost.IsCode(CardId.WhiteForestFiend))
                    spent = IsSpentWhiteForestFiend();
                if (!spent && !cost.IsDisabled() || IsProtectedSynchroMaterial(cost) ||
                    HasUsefulSynchro() && !HasUsefulSynchro(null, cost))
                    return 100;
                return 15;
            }
            if (cost.Location != CardLocation.SpellZone || cost.Data != null && cost.Data.HasType(CardType.Monster))
                return 100;
            if (!cost.IsDisabled() &&
                (cost.IsCode(CardId.WhiteForest) && (!Used(cost.Id, 2) && HasWhiteForestFieldPayoff() ||
                    Bot.HasInHand(CardId.WhiteForestFiend)) ||
                 cost.IsCode(CardId.AshtrashenGateToTheWorldsBeyond) && !Used(cost.Id, 0) &&
                    CanAddFromDeck() && Bot.HasInDeck(CardId.Tamayori, CardId.MikumariTheBanisherAshtra)))
                return 100;
            return cost.HasType(CardType.Continuous | CardType.Field) && !cost.IsFloodgate() ? 10 : 100;
        }

        private bool DiabellstarActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Grave)
                return !_phantasmalHandGraveRestriction && !Used(Card.Id, 2) && !StopExtraSummons() &&
                    Bot.Hand.Concat(Bot.GetMonsters()).Concat(Bot.GetSpells())
                        .Any(c => EngineSendCostPriority(c) < 50) && AcceptEffect(2);
            return Card.Location == CardLocation.MonsterZone &&
                !Used(Card.Id, 1) && Bot.GetSpellCountWithoutField() < 5 && HasSinfulSpoilsToSet() &&
                AcceptEffect(1);
        }

        private bool CanUseOriginalRecovery()
        {
            return CanAddFromDeck() && Bot.HasInGraveyard(CardId.DiabellstarTheBlackWitch) &&
                (Bot.HasInDeck(CardId.Tamayori) && !Bot.HasInHand(CardId.Tamayori) ||
                    Bot.HasInDeck(CardId.WhiteForestFiend) && !Bot.HasInHand(CardId.WhiteForestFiend));
        }

        private bool OriginalSinfulSpoilsActivate()
        {
            if (Used(Card.Id, 0) || Used(Card.Id, 1) || DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Grave)
                return CanUseOriginalRecovery() && AcceptEffect(1);
            if (StopExtraSummons() || !Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c != Card &&
                OriginalSendCostPriority(c) < 80))
                return false;
            _originalSendPending = true;
            return AcceptEffect(0);
        }

        private int OriginalSendCostPriority(ClientCard card)
        {
            int priority = EngineSendCostPriority(card);
            if (priority >= 100 || !card.IsFaceup() || card.Location != CardLocation.SpellZone &&
                card.Location != CardLocation.MonsterZone)
                return 100;

            int freeZones = 5 - Bot.GetMonstersInMainZone().Count +
                (card.Location == CardLocation.MonsterZone && card.Sequence < 5 ? 1 : 0);
            if (!HasOriginalStarter(CardId.Tamayori, freeZones, card) &&
                !HasOriginalStarter(CardId.WhiteForestFiend, freeZones, card))
                return 100;

            if (card.Location == CardLocation.SpellZone)
            {
                if (card.IsCode(CardId.WhiteForest) && (CanSetPhantasmalWithForest() ||
                    Bot.HasInHand(CardId.WhiteForestFiend) && freeZones > 0 &&
                    !Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c != card &&
                        c.IsFaceup() && c.HasSetcode(0x1f1))))
                    return 100;
                if (card.IsCode(CardId.AshtrashenGateToTheWorldsBeyond) &&
                    !Used(card.Id, 0) && CanAddFromDeck() &&
                    Bot.GetMonsters().Concat(Bot.GetSpells()).Where(IsGateSearchTarget).Any(c =>
                        CanSearchTamayoriWithGate(c) || CanPreserveGateSetCard(c, false)))
                    return 85;
                if (card.HasType(CardType.Continuous | CardType.Field) &&
                    (card.IsDisabled() || !card.IsFloodgate() &&
                        (card.Data == null || !card.Data.HasType(CardType.Monster))))
                    return 5;
            }
            if (card.IsCode(CardId.WhiteForestFiend) && IsSpentWhiteForestFiend())
                return 15;
            return priority;
        }

        private bool IsSpentWhiteForestFiend()
        {
            return Used(CardId.WhiteForestFiend, 1) &&
                (Used(CardId.WhiteForestFiend, 2) || !HasSpellZoneMonsterToSummon(true));
        }

        private int OriginalSummonPriority(int id, int freeZones, ClientCard excluded = null)
        {
            if (id == CardId.Tamayori && freeZones >= 2 && CanUseTamayoriStarter())
                return 0;
            if (id == CardId.WhiteForestFiend && freeZones > 0 &&
                (!Used(id, 1) && HasWhiteForestSearch() ||
                    freeZones >= 2 && !Used(id, 2) && HasSpellZoneMonsterToSummon(true, excluded)))
                return 10;
            return 100;
        }

        private int EngineSendCostPriority(ClientCard card, bool asCost)
        {
            if (card == null || card.Controller != 0 || card.IsExtraCard() ||
                asCost && DefaultCheckWhetherBotWillBeBanished(card))
                return 100;
            if (card.IsCode(CardId.WhiteForest, CardId.AshtrashenGateToTheWorldsBeyond) &&
                card.Location == CardLocation.Hand && (Bot.HasInSpellZone(card.Id) ||
                    Bot.Hand.Count(c => c.IsCode(card.Id)) > 1))
                return 0;
            if (card.IsCode(CardId.Tamayori) && Used(card.Id, 0) ||
                card.IsCode(CardId.WhiteForestFiend) && Used(card.Id, 1) && Used(card.Id, 2) ||
                card.IsCode(CardId.OriginalSinfulSpoilsSnakeEye) && Used(card.Id, 0))
                return 10;
            if (card.Location == CardLocation.Hand && Bot.Hand.Count(c => c.IsCode(card.Id)) > 1)
                return 15;
            if (card.IsCode(CardId.DiabellstarTheBlackWitch) && card.Location == CardLocation.MonsterZone &&
                Used(card.Id, 1))
                return 20;
            if (card.Location == CardLocation.MonsterZone && card.IsDisabled() ||
                IsAshtraTrap(card) && Bot.HasInMonstersZone(CardId.AshtrayaMikumariNoMikoto))
                return 25;
            if (card.IsCode(CardId.PhantasmalWhiteForest, CardId.MindMirrorForce,
                CardId.SolemnAccusation, CardId.Tamayori, CardId.MaxxC, CardId.AshBlossom,
                CardId.DrollLockBird, CardId.DominusImpulse, CardId.InfiniteImpermanence))
                return 90;
            if (card.Location == CardLocation.MonsterZone && IsAshtraMonster(card))
                return 85;
            return 40;
        }

        private int EngineSendCostPriority(ClientCard card)
        {
            return EngineSendCostPriority(card, true);
        }

        private bool MikumariActivate()
        {
            if (Card.Location == CardLocation.Grave)
                return !Used(Card.Id, 2) && !_phantasmalHandGraveRestriction && Bot.GetSpellCountWithoutField() < 5 &&
                    !DefaultCheckWhetherCardIsNegated(Card) && AcceptEffect(2);
            return Card.Location == CardLocation.MonsterZone && !Used(Card.Id, 1) && CanAddFromDeck() &&
                !DefaultCheckWhetherCardIsNegated(Card) && AcceptEffect(1);
        }

        private bool YoaActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Duel.Player == 0)
            {
                bool preferGate = CanSetGateWithYoa();
                if (!preferGate && (!HasSpaceForAshtraEffectSet() || !Bot.HasInDeck(AshtraTraps)))
                    return false;
                _yoaPreferGate = preferGate;
                return AcceptEffect(1);
            }
            if (Enemy.GetFieldCount() == 0 && !StopExtraSummons() &&
                Bot.GetMonstersInMainZone().Count < 5)
            {
                List<ClientCard> tenStars = Bot.ExtraDeck.Where(c =>
                    c.IsCode(CardId.BaronneDeFleur, CardId.KillerTuneB2B)).ToList();
                List<ClientCard> traps = _currentChainTrapCandidates.Where(c =>
                    c.Location == CardLocation.SpellZone && c.IsFacedown() &&
                    !Used(c.Id, 0) && !DefaultCheckWhetherCardIsNegated(c)).ToList();
                bool hasBetterEight = Bot.ExtraDeck.Where(c => IsSynchroCard(c) && SynchroLevel(c) == 8)
                    .Any(c => traps.Any(t => SynchroPriority(c, FindSynchroMaterialsFor(c, t, null, t)) <=
                        StrongLevelEightPriority));
                if (!hasBetterEight && tenStars.Count > 0 && traps.Count > 0 && !tenStars.Any(s =>
                    traps.Any(t => FindSynchroMaterialsFor(s, t, null, t, null, true) != null)))
                {
                    ClientCard raiseTarget = Bot.GetMonsters().Where(c => c.IsFaceup() &&
                        !IsSynchroTuner(c) && c.Level == 8 && CanTarget(c, true))
                        .OrderBy(MaterialPriority).FirstOrDefault(c => traps.Any(t => tenStars.Any(s =>
                            FindSynchroMaterialsFor(s, t, null, t, c, true) != null)));
                    if (raiseTarget != null)
                    {
                        _yoaLevelRaiseTarget = raiseTarget;
                        return AcceptEffect(2);
                    }
                }
            }
            // Changing an opponent's level is useful against a visible tuner /
            // non-tuner board. Do not spend this effect on arbitrary Link/Xyz cards.
            if (!Enemy.GetMonsters().Any(c => c.IsFaceup() && c.Level > 0 && CanTarget(c, true)) ||
                !Enemy.GetMonsters().Any(c => c.IsFaceup() && c.IsTuner()))
                return false;
            _yoaLevelRaiseTarget = null;
            return AcceptEffect(2);
        }

        private bool CanSetGateWithYoa()
        {
            if (_otherAshtraAccessed || StopExtraSummons() || !CanAddFromDeck() ||
                Bot.HasInHandOrInSpellZone(CardId.AshtrashenGateToTheWorldsBeyond) ||
                !Bot.HasInDeck(CardId.AshtrashenGateToTheWorldsBeyond) ||
                HasActiveWhiteForest() && HasWhiteForestFieldPayoff() ||
                Bot.GetMonsters().Any(c => c.IsCode(CardId.Tamayori,
                    CardId.MikumariTheBanisherAshtra, CardId.AkasunaTheBattleAshtra)))
                return false;
            if (Bot.HasInHand(CardId.Tamayori) &&
                CanNormalSummonTamayori(null))
                return false;
            // Other hand summons are tried before this action. Only reserve
            // the field spell when an on-field set can turn it into a starter.
            return Bot.GetMonsters().Concat(Bot.GetSpells()).Where(IsGateSearchTarget).Any(c =>
                CanSearchTamayoriWithGate(c) ||
                Bot.HasInDeck(CardId.MikumariTheBanisherAshtra) &&
                CanSearchMikumariWithGate(c, true));
        }

        private bool AkasunaActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Duel.Phase == DuelPhase.End)
                return !Used(Card.Id, 2) && HasSpaceForAshtraEffectSet() && AcceptEffect(2);
            if (Duel.Phase != DuelPhase.Main1 && Duel.Phase != DuelPhase.Main2 ||
                !IsDescription(1) || _usedEffects.Contains(Util.GetStringId(Card.Id, 1)))
                return false;
            // Own-turn plays and opponent Main Phase free-chain windows are
            // both useful. Setting a monster does not negate its active link.
            if (Duel.CurrentChain.Count > 0 && !CanRespondToOpponent())
                return false;
            List<ClientCard> monsters = Enemy.GetMonsters().Where(c =>
                CanAkasunaSet(c) && !IsRemovalReserved(c)).ToList();
            if (monsters.Count == 0)
                return false;
            int costPriority = Bot.Hand.Concat(Bot.GetSpells()).Select(AkasunaCostPriority)
                .DefaultIfEmpty(1000).Min();
            if (costPriority >= 1000)
                return false;
            bool important = monsters.Any(c => !c.IsDisabled() &&
                (c.IsFloodgate() || c.IsMonsterDangerous() ||
                    c.IsMonsterShouldBeDisabledBeforeItUseEffect()));
            int liveEffects = monsters.Count(c => !c.IsDisabled() && c.HasType(CardType.Effect));
            bool combat = false;
            if (Duel.Player == 0 && Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1)
            {
                List<ClientCard> attackers = Bot.GetMonsters().Where(c => c.IsFaceup() &&
                    (c.IsAttack() || c.IsMonsterAttackWhileInDefPos()) && !c.Attacked &&
                    c.GetAttackPower() > 0).ToList();
                if (attackers.Count > 0)
                {
                    int strongest = attackers.Max(c => c.GetAttackPower());
                    // Do not assume hidden DEF, piercing or a future attacker.
                    combat = monsters.Any(c => c.IsAttack() && c.Attack >= strongest &&
                        c.Attack >= 1800 && c.Defense < strongest);
                }
            }
            if (!important && liveEffects < 2 && !combat)
                return false;
            // A unique premium interruption is only traded for a known threat
            // or at least three live effects, not an ordinary combat obstacle.
            if (costPriority >= 100 && !important && liveEffects < 3)
                return false;
            return AcceptEffect(1);
        }

        private bool CanAkasunaSet(ClientCard monster)
        {
            // This is a non-targeting position change: targeting protection is
            // not a reason to reject it. Opaque immunity remains engine-owned.
            return monster != null && monster.Controller == 1 &&
                monster.Location == CardLocation.MonsterZone && monster.IsFaceup() &&
                !monster.HasType(CardType.Link | CardType.Token);
        }

        private int AkasunaCostPriority(ClientCard trap)
        {
            if (trap == null || trap.Controller != 0 || !trap.IsTrap() ||
                trap.Location != CardLocation.Hand &&
                (trap.Location != CardLocation.SpellZone || !trap.IsFacedown()))
                return 1000;
            if (Bot.Hand.Concat(Bot.GetSpells()).Count(c => c.IsCode(trap.Id)) > 1)
                return 0;
            // Only name-limited traps lose their next activation to a prior use.
            // Imperm, Mind Mirror and Solemn are not spent merely by card name.
            if ((IsAshtraTrap(trap) || trap.IsCode(CardId.DominusImpulse, CardId.PhantasmalWhiteForest)) &&
                _usedEffects.Contains(Util.GetStringId(trap.Id, 0)))
                return 10;
            if (IsAshtraTrap(trap) &&
                (Bot.GetMonsters().Any(c => c.IsCode(CardId.AshtrayaMikumariNoMikoto) &&
                    c.IsFaceup() && !c.IsDisabled()) ||
                Bot.HasInGraveyard(CardId.MikumariTheBanisherAshtra)))
                return 20;
            if (trap.IsCode(CardId.MindMirrorForce, CardId.SolemnAccusation,
                CardId.DominusImpulse, CardId.PhantasmalWhiteForest, CardId.InfiniteImpermanence) ||
                IsAshtraTrap(trap))
                return 100;
            return 30;
        }

        private bool GateActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Hand || Card.IsFacedown())
            {
                ClientCard field = Bot.GetFieldSpellCard();
                return (field == null || field == Card || !field.IsCode(Card.Id)) &&
                    (!HasActiveWhiteForest() || !HasWhiteForestFieldPayoff());
            }
            if (IsDescription(1) || ActivateDescription == -1)
                return OrderedEnemyCards(Enemy.GetMonsters().Concat(Enemy.GetSpells()),
                    true, false).Any() && AcceptEffect(1);
            if (!IsDescription(0))
                return false;
            return !Used(Card.Id, 0) && CanAddFromDeck() &&
                Bot.GetMonsters().Concat(Bot.GetSpells()).Where(IsGateSearchTarget)
                    .Any(c => CanSearchTamayoriWithGate(c) || CanPreserveGateSetCard(c, true)) &&
                AcceptEffect(0);
        }

        private bool IsGateSearchTarget(ClientCard card)
        {
            return card != null && card.Controller == 0 && card.IsFacedown() &&
                (card.Location == CardLocation.MonsterZone ||
                    card.Location == CardLocation.SpellZone && card != Bot.GetFieldSpellCard());
        }

        private bool CanSearchTamayoriWithGate(ClientCard sentCard)
        {
            return Bot.HasInDeck(CardId.Tamayori) && !Bot.HasInHand(CardId.Tamayori) &&
                CanNormalSummonTamayori(sentCard);
        }

        private bool CanSearchMikumariWithGate(ClientCard sentCard, bool idleCheck)
        {
            int mainZoneCount = Bot.GetMonstersInMainZone().Count -
                (IsGateSearchTarget(sentCard) && sentCard.Location == CardLocation.MonsterZone &&
                    sentCard.Sequence < 5 ? 1 : 0);
            return !StopExtraSummons() && mainZoneCount < 5 && !_mikumariHandSummonUsed &&
                !Used(CardId.MikumariTheBanisherAshtra, 1) &&
                !Bot.HasInHand(CardId.MikumariTheBanisherAshtra) &&
                !Bot.HasInMonstersZone(CardId.MikumariTheBanisherAshtra) &&
                CanPreserveGateSetCard(sentCard, idleCheck);
        }

        private bool CanPreserveGateSetCard(ClientCard sentCard, bool idleCheck)
        {
            // Keep a face-down on-field card for the hand summon procedure.
            // A face-down monster also counts; this is not limited to backrow.
            if (Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c != sentCard && IsGateSearchTarget(c)))
                return true;
            int spellCount = Bot.GetSpellCountWithoutField() -
                (sentCard != null && sentCard.Location == CardLocation.SpellZone ? 1 : 0);
            if (spellCount >= AshtraSetLimit())
                return false;
            List<ClientCard> handSets = Bot.Hand.Where(c => c.IsTrap() ||
                c.HasType(CardType.QuickPlay)).ToList();
            if (!idleCheck)
                return handSets.Count > 0;
            // Only idle-command evaluation may read the current legal set list.
            // If all five zones are occupied, sending a backrow frees a zone;
            // the absent pre-send candidate alone does not imply a set lock.
            return Duel.MainPhase.SpellSetableCards.Any(handSets.Contains) ||
                Bot.GetSpellCountWithoutField() >= 5 &&
                sentCard != null && sentCard.Location == CardLocation.SpellZone && handSets.Count > 0;
        }

        private bool MikumariNoMikotoActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            int effect = IsDescription(0) ? 0 : IsDescription(1) ? 1 : -1;
            if (ActivateDescription == -1)
            {
                bool summonPending = _mikumariSummonPending.Contains(Card);
                bool setPending = _mikumariSetPending.Contains(Card);
                // Unknown descriptions are only safe when the visible events
                // identify exactly one branch; never assume -1 means offset 0.
                if (summonPending == setPending)
                    return false;
                effect = summonPending ? 0 : 1;
            }
            if (effect < 0)
                return false;
            // Sending a field card is compulsory after the optional mill.
            // Do not start this effect just to lose one of our own resources.
            bool accepted = effect == 1 ? Bot.GetSpellCountWithoutField() < 5 :
                !Used(Card.Id, 0) && HasMikumariMill() &&
                Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => !IsRemovalReserved(c));
            if (accepted)
            {
                _acceptedMikumariEffects[Card] = effect;
                if (effect == 0)
                {
                    ReserveSynchroRemoval(UnreservedSynchroTargets().Take(1));
                    return AcceptEffect(0);
                }
            }
            return accepted;
        }

        private bool CanMillAshtraCard(int id)
        {
            NamedCard data = NamedCard.Get(id);
            return data != null && !DefaultCheckWhetherBotWillBeBanished((CardType)data.Type, CardLocation.Deck);
        }

        private bool HasMikumariMill()
        {
            return AshtraMainDeck.Any(id => Bot.HasInDeck(id) && CanMillAshtraCard(id));
        }

        private bool CanUseSusanooClear(IList<ClientCard> materials = null,
            IList<ClientCard> enemies = null)
        {
            enemies = enemies ?? UnreservedSynchroTargets().ToList();
            if (enemies.Count == 0 ||
                !Bot.Graveyard.Any(c => c.IsTrap()) &&
                (materials == null || !materials.Any(c =>
                    ((c.Data != null ? c.Data.Type : c.Type) & (int)CardType.Trap) != 0 &&
                    WillSynchroMaterialReachGraveyard(c))))
                return false;
            return enemies.Any(c => c.IsFloodgate() || c.IsFaceup() &&
                (c.IsShouldNotBeTarget() || c.IsMonsterDangerous() || c.Attack >= 3000)) ||
                enemies.Count >= 3;
        }

        private bool SusanooActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            int effect = IsDescription(0) ? 0 : IsDescription(1) ? 1 : -1;
            if (ActivateDescription == -1)
            {
                // Summon-success takes precedence over the phase: traps can
                // perform a Synchro summon even during the End Phase.
                if (_susanooSummonPending.Contains(Card))
                    effect = 0;
                else if (Duel.Phase == DuelPhase.End)
                    effect = 1;
            }
            if (effect == 1)
                return !Used(Card.Id, 1) && Bot.Graveyard.Concat(Bot.Banished.Where(c => c.IsFaceup()))
                    .Any(c => IsAshtraMonster(c) || IsAshtraTrap(c)) && AcceptEffect(1);
            if (effect != 0 || Used(Card.Id, 0) || !CanUseSusanooClear())
                return false;
            List<ClientCard> targets = UnreservedSynchroTargets().Take(Bot.Graveyard.Count(c => c.IsTrap())).ToList();
            _susanooRemoval = new SusanooRemovalPlan
            {
                Link = Duel.CurrentChain.Count + 1,
                Budget = targets.Count
            };
            _reservedRemoval[_susanooRemoval.Link] = targets;
            return AcceptEffect(0);
        }

        private IList<ClientCard> SelectSusanooRemovalCost(IList<ClientCard> cards, int min, int max)
        {
            SusanooRemovalPlan plan = _susanooRemoval;
            int remaining = plan.Budget - plan.Paid - plan.SelectedCosts.Count;
            if (min == 0 && remaining <= 0)
                return new List<ClientCard>();
            IList<ClientCard> cost = TakeSelection(cards.Where(c => !plan.SelectedCosts.Contains(c)).OrderBy(c =>
                c.IsCode(CardId.MindMirrorForce, CardId.SolemnAccusation) ? 100 :
                IsAshtraTrap(c) ? 20 : 0), min, max, Math.Max(min, remaining));
            if (cost != null)
            {
                plan.SelectedCosts.UnionWith(cost);
                _reservedRemoval[plan.Link] = UnreservedSynchroTargets(false, plan.Link)
                    .Take(plan.Paid + plan.SelectedCosts.Count).ToList();
            }
            return cost;
        }

        private bool CanReleaseSusanooForRecovery(ClientCard source)
        {
            // Trading two resources must not remove our only useful defender.
            return source != null && source.IsDisabled() ||
                Bot.GetMonsters().Any(c => c != source && c.IsFaceup() && !c.IsDisabled() &&
                    (IsProtectedSynchroMaterial(c) ||
                    c.IsCode(CardId.DiabellzeOfTheWhiteForest, CardId.SaintAzamina,
                        CardId.Yamime, CardId.AshtrajaSusanoo)));
        }

        private int SusanooRecoveryPriority(ClientCard card)
        {
            if (IsAshtraTrap(card))
                return TrapPriority(card);
            return 10 + SearchPriority(card);
        }

        private bool CanUseDomainNegate(ChainInfo chain, int excludeResponse = 0)
        {
            if (chain == null || chain.ActivatePlayer != 1)
                return false;
            int type = chain.ActivateType;
            if (type == 0 && chain.ActivateLocation != CardLocation.MonsterZone)
                type = NamedCard.Get(chain.ActivateId)?.Type ?? 0;
            return (type & (int)(CardType.Spell | CardType.Trap)) != 0 &&
                !IsOpponentChainCovered(Duel.CurrentChainInfo.IndexOf(chain) + 1, excludeResponse) &&
                !Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => c.IsFacedown());
        }

        private bool AshtraTrapInterruption()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.IsCode(CardId.AshtrasDomain))
            {
                if (!CanUseDomainNegate(Duel.CurrentChainInfo.LastOrDefault()))
                    return false;
                _plannedTrapOptions[Duel.CurrentChain.Count + 1] = 2;
                return true;
            }
            // Ordinary trap plays wait for an earlier archetype trap to finish.
            bool destroy = !Duel.CurrentChainInfo.Any(i => i.ActivatePlayer == 0 &&
                i.IsActivateCode(CardId.AshtrasDomain, CardId.AshtrasWeb, CardId.AshtrasHowl)) &&
                Card.IsCode(CardId.AshtrasHowl) &&
                Bot.GetMonsters().Where(c => c.IsFaceup()).Concat(Bot.Graveyard).Any(IsAshtraMonster) &&
                Enemy.GetMonsters().Any(IsWorthHowlDestroying) &&
                (CanRespondToOpponent() || Duel.Player == 0 ||
                    Bot.UnderAttack && Enemy.GetMonsters().Contains(Enemy.BattlingMonster) &&
                    IsWorthHowlDestroying(Enemy.BattlingMonster));
            if (destroy)
            {
                _pendingHowlChainIndex = Duel.CurrentChain.Count + 1;
                _plannedTrapOptions[_pendingHowlChainIndex] = 2;
            }
            return destroy;
        }

        private bool AshtraTrapActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            // A direct Spell/Trap negate is the only exception to waiting for
            // our earlier archetype trap to finish when the opponent responds.
            if (AshtraTrapInterruption())
                return true;
            if (Duel.CurrentChainInfo.Any(i => i.ActivatePlayer == 0 &&
                i.IsActivateCode(CardId.AshtrasDomain, CardId.AshtrasWeb, CardId.AshtrasHowl)))
                return false;
            if (Enemy.GetFieldCount() > 0 && Card.IsCode(CardId.AshtrasWeb) && CanUseWebRevival() &&
                (Bot.GetMonsterCount() == 0 || CanRespondToOpponent() ||
                    Duel.Phase == DuelPhase.End || !CanUseTrapTuner(Card)))
            {
                _plannedTrapOptions[Duel.CurrentChain.Count + 1] = 2;
                _pendingWebChainIndex = Duel.CurrentChain.Count + 1;
                return true;
            }
            // A trap-tuner is not summoned without a useful non-tuner to pair
            // with. During Maxx C, retain these traps for their other branches.
            if (StopExtraSummons() || !CanUseTrapTuner(Card))
                return false;
            if (Card.IsCode(CardId.AshtrasDomain))
                _plannedTrapOptions[Duel.CurrentChain.Count + 1] = 1;
            if (Card.IsCode(CardId.AshtrasWeb))
            {
                _plannedTrapOptions[Duel.CurrentChain.Count + 1] = 1;
                _pendingWebChainIndex = Duel.CurrentChain.Count + 1;
            }
            if (Card.IsCode(CardId.AshtrasHowl))
            {
                _pendingHowlChainIndex = Duel.CurrentChain.Count + 1;
                _plannedTrapOptions[_pendingHowlChainIndex] = 1;
            }
            return true;
        }

        private bool CanUseWebRevival()
        {
            return (Duel.Player == 0 || Duel.Phase == DuelPhase.End) &&
                !StopExtraSummons() && Bot.GetMonstersInMainZone().Count < 5 &&
                Bot.Graveyard.Any(c => IsAshtraMonster(c) && c.IsCanRevive());
        }

        private bool IsWorthHowlDestroying(ClientCard monster)
        {
            if (monster == null || monster.Controller != 1 ||
                monster.Location != CardLocation.MonsterZone || !monster.IsMonster() ||
                IsRemovalReserved(monster) || !CanTarget(monster, false))
                return false;
            // Merely starting an effect, being an Extra Deck monster or having
            // high ATK does not make destruction a useful interruption.
            if (monster.IsFaceup() && !monster.IsDisabled() &&
                (monster.IsFloodgate() || monster.IsMonsterDangerous() ||
                    monster.IsMonsterShouldBeDisabledBeforeItUseEffect()))
                return true;
            if (Duel.Player == 1 && Bot.UnderAttack && Enemy.BattlingMonster == monster)
            {
                ClientCard defender = Bot.BattlingMonster;
                int damage = defender == null ? monster.GetAttackPower() :
                    defender.IsAttack() ? monster.GetAttackPower() - defender.Attack : 0;
                return damage > 0 && (damage >= Bot.LifePoints || damage >= 1800);
            }
            if (Duel.Player != 0 || Duel.Turn <= 1 ||
                Duel.Phase != DuelPhase.Main1 &&
                (Duel.Phase < DuelPhase.BattleStart || Duel.Phase > DuelPhase.Battle))
                return false;
            List<ClientCard> attackers = Bot.GetMonsters().Where(c => c.IsFaceup() &&
                (c.IsAttack() || c.IsMonsterAttackWhileInDefPos()) && !c.Attacked &&
                c.GetAttackPower() > 0).ToList();
            if (attackers.Count == 0)
                return false;
            // Removing the sole blocker can open a visible lethal attack.
            if (Enemy.GetMonsterCount() == 1 && attackers.Any(c =>
                c.GetAttackPower() >= Enemy.LifePoints))
                return true;
            return monster.IsFaceup() && monster.GetDefensePower() >= 2500 &&
                monster.GetDefensePower() >= attackers.Max(c => c.GetAttackPower());
        }

        private bool CanUseTrapTuner(ClientCard trap)
        {
            return trap != null && Bot.GetMonstersInMainZone().Count < 5 &&
                Bot.ExtraDeck.Any(c => IsSynchroCard(c) &&
                    FindSynchroMaterialsFor(c, trap, null, trap, null, true) != null);
        }

        private bool EcclesiaActivate()
        {
            return Card.Location == CardLocation.Grave && !DefaultCheckWhetherCardIsNegated(Card) &&
                CanUseEcclesiaRecovery() && AcceptEffect(1);
        }

        private bool CanUseEcclesiaRecovery()
        {
            return !_phantasmalHandGraveRestriction && !_impulseMonsterRestriction &&
                !Used(CardId.EcclesiaAndTheDarkDragon, 1) &&
                Bot.Graveyard.Concat(Bot.Banished).Any(c => c.HasType(CardType.Fusion) &&
                    c.Level == 8 && (c.Location != CardLocation.Removed || c.IsFaceup())) &&
                OrderedEnemyCards(Enemy.GetMonsters().Concat(Enemy.GetSpells()), true, true).Any();
        }

        private bool FydraulisActivate()
        {
            ChainInfo latest = Duel.CurrentChainInfo.LastOrDefault();
            if (Card.Location != CardLocation.Hand || Used(Card.Id, 0) || StopExtraSummons() ||
                _phantasmalHandGraveRestriction || !CanRespondToOpponent() ||
                latest.ActivateLocation != CardLocation.MonsterZone ||
                latest.ActivateType != 0 && (latest.ActivateType & (int)CardType.Monster) == 0 ||
                IsOpponentChainCovered(Duel.CurrentChainInfo.Count) ||
                DefaultCheckWhetherCardIsNegated(Card) ||
                Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    c.IsActivateCode(CardId.PhantasmalWhiteForest) && c.ActivateLocation == CardLocation.SpellZone))
                return false;

            int synchros = Bot.ExtraDeck.Count(IsSynchroCard);
            ClientCard destructionTarget = synchros >= 5 ? OrderedFydraulisTargets(Enemy.GetMonsters())
                .FirstOrDefault(c => IsWorthRemoving(c) || c == latest.RelatedCard) : null;
            bool worthwhileMill = synchros >= 3 && Bot.ExtraDeck.Where(IsSynchroCard)
                .Any(c => FydraulisMillPriority(c, destructionTarget) < 10);
            // Revealing fewer than three only buys a level-7 Tuner. Spend that
            // line when it completes a visible Synchro or gives a needed body.
            if (destructionTarget == null && !worthwhileMill && (synchros == 0 ||
                !HasUsefulSynchro(Card, null, Card) && (Bot.GetMonsterCount() != 0 || Enemy.GetMonsterCount() == 0)))
                return false;

            if (_offeredPhantasmal != null && GetPhantasmalPayoff(_offeredPhantasmal) < 100 &&
                !IsUrgentFydraulisPlay(destructionTarget, worthwhileMill, latest))
                return false;

            int index = Duel.CurrentChain.Count + 1;
            _fydraulisPlans[index] = new FydraulisPlan
            {
                RevealGoal = destructionTarget != null ? 5 : worthwhileMill ? 3 : 1,
                DestructionTarget = destructionTarget
            };
            if (destructionTarget != null)
                _reservedRemoval[index] = new List<ClientCard> { destructionTarget };
            return AcceptEffect(0);
        }

        private bool IsUrgentFydraulisPlay(ClientCard target, bool worthwhileMill, ChainInfo latest)
        {
            if (target != null)
                return worthwhileMill || target.IsFaceup() && !target.IsDisabled() &&
                    (target.IsFloodgate() || target.IsMonsterDangerous() ||
                        target.IsMonsterShouldBeDisabledBeforeItUseEffect() || target.Attack >= 3000);
            // A one-body line or a mill that only answers the same light
            // starter is not worth giving up the live Fusion line.
            return worthwhileMill && Bot.ExtraDeck.Where(IsSynchroCard)
                .Any(c => FydraulisMillPriority(c, latest.RelatedCard) < 10);
        }

        private IEnumerable<ClientCard> OrderedFydraulisTargets(IEnumerable<ClientCard> cards,
            int currentLink = 0)
        {
            return OrderedEnemyCards(cards.Where(c => c.Location == CardLocation.MonsterZone),
                false, true, currentLink)
                .OrderBy(c => c.IsDisabled() || c.IsCode(CardId.FiendsmithsRequiem) ? 1 : 0)
                .ThenBy(ThreatPriority).ThenByDescending(c => c.GetDefensePower());
        }

        private int FydraulisMillPriority(ClientCard synchro, ClientCard destructionTarget)
        {
            if (_impulseMonsterRestriction && IsImpulseRestricted(synchro) ||
                DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.Extra))
                return 30;
            if (synchro.IsCode(CardId.EnigmasterPackbit) && !Used(synchro.Id, 0) &&
                Enemy.GetMonsters().Any(c => c != destructionTarget && PackbitTargetPriority(c) < 100) &&
                Bot.Hand.Any(c => !c.IsCode(CardId.FydraulisHarmonia) &&
                    EngineSendCostPriority(c) < 80))
                return 0;
            if (synchro.IsCode(CardId.GoldenCloudBeastMalong) && !Used(synchro.Id, 1) &&
                OrderedEnemyCards(Enemy.GetMonsters().Concat(Enemy.GetSpells()).Where(c =>
                    c.IsFaceup() && c != destructionTarget), true, true).Any())
                return 1;
            if (synchro.IsCode(CardId.EcclesiaAndTheDarkDragon))
                return 10;
            if (synchro.IsCode(CardId.GoldenCloudBeastMalong, CardId.EnigmasterPackbit))
                return 12;
            if (synchro.IsCode(CardId.AccelSynchroStardustDragon, CardId.StardustDragon,
                CardId.AshtrayaMikumariNoMikoto, CardId.Yamime))
                return 25;
            return 20;
        }

        private IList<ClientCard> SelectFydraulisReveal(IList<ClientCard> cards, int min, int max,
            int chainIndex, FydraulisPlan plan)
        {
            int goal = plan.RevealGoal;
            // A monster that paid its cost may have left before the reveal
            // prompt. Recheck the board before taking the fifth-card branch.
            if (goal == 5 && !Enemy.GetMonsters().Any() && plan.Revealed < 5)
            {
                plan.RevealGoal = goal = 3;
                plan.DestructionTarget = null;
                _reservedRemoval.Remove(chainIndex);
            }
            if (min == 0 && plan.Revealed >= goal)
                return new List<ClientCard>();
            IList<ClientCard> selected = TakeSelection(cards.Where(IsSynchroCard)
                .OrderBy(c => plan.Revealed == 0 && goal >= 3 ? FydraulisMillPriority(c, plan.DestructionTarget) : 0)
                .ThenBy(c => c.Data != null ? c.Data.Attack : c.Attack), min, max, goal - plan.Revealed);
            if (selected != null)
                plan.Revealed += selected.Count;
            return selected;
        }

        private bool CanUseYamimeBounce(IList<ClientCard> opposing)
        {
            opposing = opposing ?? UnreservedSynchroTargets().ToList();
            int enemySet = opposing.Count(c => c.IsFacedown());
            List<ClientCard> ownSet = Bot.GetMonsters().Concat(Bot.GetSpells())
                .Where(c => c.IsFacedown()).ToList();
            int graveTraps = Bot.Graveyard.Count(c => c.IsTrap());
            if (enemySet + ownSet.Count == 0 || graveTraps == 0)
                return false;
            int cost = ownSet.Sum(c => c.IsCode(CardId.MindMirrorForce, CardId.SolemnAccusation,
                CardId.AshtrasDomain, CardId.PhantasmalWhiteForest) && !Used(c.Id, 0) ? 3 : 1);
            if (graveTraps >= 5 && opposing.Any(IsWorthRemoving))
            {
                // The second return needs at least one set card to actually
                // reach a hand, unlike a set Extra Deck monster.
                bool canFollowUp = ownSet.Concat(opposing.Where(c => c.IsFacedown())).Any(c =>
                    c.Id != 0 ? !c.IsExtraCard() : c.Location == CardLocation.SpellZone);
                if (canFollowUp)
                {
                    int value = enemySet + opposing.Where(c => c.IsFaceup()).Sum(c =>
                        !c.IsDisabled() && (c.IsFloodgate() || c.IsMonsterDangerous() ||
                            c.IsMonsterShouldBeDisabledBeforeItUseEffect()) ? 3 : 1);
                    if (value > cost)
                        return true;
                }
            }
            return enemySet > cost && (enemySet >= 2 || Duel.Turn > 1);
        }

        private bool YamimeTrigger()
        {
            if (Card.Location != CardLocation.MonsterZone && Card.Location != CardLocation.Grave ||
                (ActivateDescription != -1 && !IsDescription(0)) || Used(Card.Id, 0) ||
                DefaultCheckWhetherCardIsNegated(Card) || !Bot.HasInDeck(AshtraTraps))
                return false;
            if (Card.Location == CardLocation.Grave && _phantasmalHandGraveRestriction)
                return false;
            return (HasSpaceForAshtraEffectSet() || CanAddFromDeck()) && AcceptEffect(0);
        }

        private bool YamimeBounce()
        {
            if (Card.Location != CardLocation.MonsterZone || !IsDescription(1) || Used(Card.Id, 1) ||
                DefaultCheckWhetherCardIsNegated(Card))
                return false;
            List<ClientCard> enemies = UnreservedSynchroTargets().ToList();
            if (!CanUseYamimeBounce(enemies))
                return false;
            bool canSweep = Bot.Graveyard.Count(c => c.IsTrap()) >= 5 &&
                enemies.Concat(Bot.GetMonsters()).Concat(Bot.GetSpells()).Any(c => c.IsFacedown() &&
                    (c.Id != 0 ? !c.IsExtraCard() : c.Location == CardLocation.SpellZone));
            ReserveSynchroRemoval(canSweep ? enemies : enemies.Where(c => c.IsFacedown()));
            return AcceptEffect(1);
        }

        private bool StardustActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Grave)
                return Duel.Phase == DuelPhase.End && !_phantasmalHandGraveRestriction && !StopExtraSummons();
            // The server offers this only for an effect that destroys on-field cards.
            return Card.Location == CardLocation.MonsterZone && OpponentResponse();
        }

        private bool AccelStardustActivate()
        {
            if (Card.Location != CardLocation.MonsterZone || DefaultCheckWhetherCardIsNegated(Card) ||
                StopExtraSummons())
                return false;
            if (IsDescription(0) || ActivateDescription == -1 && _accelSummonPending.Contains(Card))
                return !Used(Card.Id, 0) && Bot.Graveyard.Any(IsAccelReviveTarget) && AcceptEffect(0);
            if (!IsDescription(1) || Used(Card.Id, 1) || !IsMainPhase())
                return false;
            ClientCard stardust = Bot.ExtraDeck.FirstOrDefault(c => c.IsCode(CardId.StardustDragon));
            if (stardust == null || !HasUsefulSynchro(stardust, Card, stardust))
                return false;
            return (Duel.Player == 0 || CanRespondToOpponent() ||
                    CurrentTiming >= 0 && (CurrentTiming & TimingMainEnd) != 0) &&
                AcceptEffect(1);
        }

        private bool IsAccelReviveTarget(ClientCard card)
        {
            return card.Location == CardLocation.Grave && IsSmallTuner(card) && card.IsCanRevive();
        }

        private bool IsSmallTuner(ClientCard card)
        {
            int level = SynchroLevel(card);
            return IsSynchroTuner(card) && level > 0 && level <= 2;
        }

        private bool KillerTuneActivate()
        {
            ChainInfo latest = Duel.CurrentChainInfo.LastOrDefault();
            if (Card.Location != CardLocation.MonsterZone || !CanRespondToOpponent() ||
                !IsMonsterActivation(latest.ActivateId, latest.ActivateType, latest.ActivateLocation) ||
                _killerTuneUses >= 2 ||
                DefaultCheckWhetherCardIsNegated(Card) ||
                !Bot.Graveyard.Concat(Bot.Banished).Any(c => KillerTuneTargetPriority(c) < 100))
                return false;
            _killerTuneUses++;
            return true;
        }

        private int KillerTuneTargetPriority(ClientCard card)
        {
            if (card.Controller != 0 || !IsSynchroTuner(card) || SynchroLevel(card) == 10 ||
                card.Location != CardLocation.Grave &&
                    (card.Location != CardLocation.Removed || !card.IsFaceup()))
                return 100;
            bool canSummon = !StopExtraSummons() && Bot.GetMonstersInMainZone().Count < 5 && card.IsCanRevive();
            if (IsSynchroCard(card))
                return canSummon ? 15 : 100;
            if (card.IsCode(CardId.Tamayori))
                return canSummon && Bot.GetMonstersInMainZone().Count < 4 && CanUseTamayoriStarter() ?
                    0 : Bot.HasInHand(card.Id) ? 12 : 4;
            if (card.IsCode(CardId.FydraulisHarmonia))
                return !Used(card.Id, 0) && !Bot.HasInHand(card.Id) ? 3 : canSummon ? 12 : 35;
            if (card.IsCode(CardId.AshBlossom) && !Used(card.Id, 0))
                return 5;
            return canSummon ? 20 : 40;
        }

        private int PackbitTargetPriority(ClientCard card)
        {
            return PackbitTargetPriority(card, 0);
        }

        private int PackbitTargetPriority(ClientCard card, int excludeLink)
        {
            if (card.Controller == 1 && card.Location == CardLocation.MonsterZone &&
                card.IsFaceup() && CanTarget(card, true) && !IsRemovalReserved(card, excludeLink) &&
                SpellSlotsForOwner(card) > 0)
                return ThreatPriority(card) + (card.IsDisabled() ? 10 : 0);
            if (card.Controller == 0 && card.Location == CardLocation.Grave && card.IsMonster() &&
                card.IsCanRevive() && Bot.GetSpellCountWithoutField() < 5 &&
                (Bot.HasInMonstersZone(CardId.WhiteForestFiend) &&
                    (card.HasSetcode(0x1f1) || SynchroLevel(card) == 7 || SynchroLevel(card) == 8) ||
                    card.IsCode(CardId.EnigmasterPackbit) && !Used(card.Id, 1)))
                return 40;
            return 100;
        }

        private bool PackbitActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.SpellZone)
                return !Used(Card.Id, 1) && !StopExtraSummons() && HasSpellZoneMonsterToSummon(false) &&
                    AcceptEffect(1);
            if ((Card.Location != CardLocation.MonsterZone &&
                (Card.Location != CardLocation.Grave || _phantasmalHandGraveRestriction)) ||
                Used(Card.Id, 0) || Duel.CurrentChainInfo.Any(c => c.ActivatePlayer == 0 &&
                    c.IsActivateCode(CardId.EnigmasterPackbit) &&
                    (c.ActivateLocation == CardLocation.MonsterZone || c.ActivateLocation == CardLocation.Grave)) ||
                !Bot.Hand.Any(c => EngineSendCostPriority(c, false) < 90))
                return false;
            ClientCard target = Enemy.GetMonsters().Concat(Bot.Graveyard)
                .Where(c => PackbitTargetPriority(c) < 100).OrderBy(PackbitTargetPriority).FirstOrDefault();
            if (target == null)
                return false;
            ReserveSynchroRemoval(new[] { target });
            return AcceptEffect(0);
        }

        private bool MalongActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Grave)
            {
                if (_phantasmalHandGraveRestriction || Used(Card.Id, 1))
                    return false;
                ClientCard target = OrderedEnemyCards(
                    Enemy.GetMonsters().Concat(Enemy.GetSpells()).Where(c => c.IsFaceup()),
                    true, true).FirstOrDefault();
                if (target == null)
                    return false;
                ReserveSynchroRemoval(new[] { target });
                return AcceptEffect(1);
            }
            return Card.Location == CardLocation.MonsterZone && !_tamayoriSynchroRestriction &&
                Bot.GetMonsters().Any(c => c != Card && c.IsFaceup() && !c.IsTuner() &&
                    Bot.ExtraDeck.Any(e => IsSynchroCard(e) &&
                        Math.Abs(SynchroLevel(e) - c.Level - Card.Level) == 1));
        }

        private int SpellSlotsForOwner(ClientCard card)
        {
            int owner = card.Owner < 0 ? card.Controller : card.Owner;
            return 5 - Duel.Fields[owner].GetSpellCountWithoutField();
        }

        private bool FusionEffectsRestricted()
        {
            return _fydraulisOwnTurnsRemaining > 0 || Duel.CurrentChainInfo.Where((info, index) =>
                info.ActivatePlayer == 0 && info.IsActivateCode(CardId.FydraulisHarmonia) &&
                !_resolvedChainIndices.Contains(index + 1) &&
                !Duel.NegatedChainIndexList.Contains(index + 1)).Any();
        }

        private bool PhantasmalActivate()
        {
            if (Card.Location == CardLocation.Grave)
                return Bot.GetSpellCountWithoutField() < 5 && !DefaultCheckWhetherCardIsNegated(Card);
            int payoff = GetPhantasmalPayoff(Card);
            if (payoff >= 100)
                return false;

            List<ChainInfo> opposing = PendingOpponentEffects().ToList();
            // A new monster still gets hit by an earlier pending wipe. An
            // opposing backrow-only wipe, on the other hand, may justify using the Trap now.
            if (opposing.Any(IsKnownMonsterWipe))
                return false;
            if (opposing.Any(info => info.Targets.Contains(Card) ||
                info.IsActivateCode(_CardId.HarpiesFeatherDuster, _CardId.HeavyStorm, _CardId.DarkMagicAttack) ||
                info.IsActivateCode(_CardId.LightningStorm) &&
                    info.HasAnnounce(Util.GetStringId(_CardId.LightningStorm, 1))))
                return AcceptEffect(0);

            if (Duel.CurrentChain.Count > 0 && !CanRespondToOpponent())
                return false;

            bool usefulNegate = payoff <= 20;
            if (Duel.Player == 0)
            {
                // The unchained registration comes after our engine and
                // Synchro actions. Do not trade an unresolved starter for a Fusion.
                if (Duel.CurrentChain.Count != 0)
                    return false;
                if (IsMainPhase())
                    return payoff == 0 &&
                        !(Bot.HasInGraveyard(CardId.EcclesiaAndTheDarkDragon) && CanUseEcclesiaRecovery()) &&
                        AcceptEffect(0);
                return Duel.Phase == DuelPhase.End && usefulNegate && AcceptEffect(0);
            }

            if (payoff == 0)
                return AcceptEffect(0);
            if (Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0)
                return (usefulNegate || Bot.GetMonsterCount() == 0) && AcceptEffect(0);
            if (!usefulNegate || !IsMainPhase() || HasLivePhantasmalHandTrap())
                return false;
            // Set up Silvia in a gap before a later key play, not on the
            // assumption that a Fusion made here can negate an existing link.
            return Enemy.GetMonsters().Any(c => c.IsFaceup() && !IsRemovalReserved(c) &&
                !c.IsDisabled() && IsWorthRemoving(c)) && AcceptEffect(0);
        }

        private int GetPhantasmalPayoff(ClientCard trap)
        {
            if (trap.Location != CardLocation.SpellZone || DefaultCheckWhetherCardIsNegated(trap) ||
                StopExtraSummons() || _tamayoriSynchroRestriction || FusionEffectsRestricted() ||
                Used(CardId.PhantasmalWhiteForest, 0))
                return 100;
            return Bot.ExtraDeck.Where(IsPhantasmalFusion)
                .Select(c => PhantasmalFusionPriority(c, FindPhantasmalMaterials(c)))
                .DefaultIfEmpty(100).Min();
        }

        private bool HasLivePhantasmalHandTrap()
        {
            return Bot.Hand.Any(c => c.IsCode(CardId.AshBlossom, CardId.MaxxC, CardId.DrollLockBird) &&
                !Used(c.Id, 0) && !DefaultCheckWhetherCardIsNegated(c) &&
                (!c.IsCode(CardId.DrollLockBird) || CanAddFromDeck()));
        }

        private IEnumerable<ChainInfo> PendingOpponentEffects()
        {
            return Duel.CurrentChainInfo.Where((info, index) => info.ActivatePlayer == 1 &&
                !_resolvedChainIndices.Contains(index + 1) && !IsOpponentChainCovered(index + 1));
        }

        private bool IsKnownMonsterWipe(ChainInfo info)
        {
            if (info.IsActivateCode(_CardId.Raigeki, _CardId.DarkHole, _CardId.InterruptedKaijuSlumber))
                return true;
            if (info.IsActivateCode(_CardId.BlackRoseDragon, _CardId.EvilswarmExcitonKnight))
                return info.ActivateDescription == Util.GetStringId(info.ActivateId, 0);
            return info.IsActivateCode(_CardId.JudgmentDragon, _CardId.DivineArsenalAAZEUS_SkyThunder) &&
                info.ActivateDescription == Util.GetStringId(info.ActivateId, 1);
        }

        private bool IsPhantasmalFusion(ClientCard card)
        {
            return card.IsCode(CardId.SaintAzamina, CardId.DiabellzeOfTheWhiteForest, CardId.AzaminaSilvia);
        }

        private List<ClientCard> FindPhantasmalMaterials(ClientCard fusion)
        {
            if (!IsPhantasmalFusion(fusion))
                return null;
            List<ClientCard> pool = Bot.GetMonsters().Concat(Bot.ExtraDeck)
                .Where(c => c != fusion && c.Data != null &&
                    !_fusionSummonedDiabellze.Contains(c) || c != fusion && c.Data != null && c.IsFacedown())
                .Where(c => c.Data.HasType(CardType.Monster) &&
                    (c.Location != CardLocation.Extra ||
                        !DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.Extra)) &&
                    PhantasmalMaterialPriority(c) < 100)
                .ToList();
            List<ClientCard> best = null;
            int bestPayoff = 100;
            int bestScore = int.MaxValue;
            foreach (ClientCard first in pool)
            {
                foreach (ClientCard second in pool)
                {
                    if (first == second || !MatchesPhantasmalMaterials(fusion, first, second))
                        continue;
                    List<ClientCard> materials = new List<ClientCard> { first, second };
                    int payoff = PhantasmalFusionPriority(fusion, materials);
                    int score = PhantasmalMaterialPriority(first) + PhantasmalMaterialPriority(second);
                    if (payoff >= 100 || payoff > bestPayoff || payoff == bestPayoff && score >= bestScore)
                        continue;
                    best = materials;
                    bestPayoff = payoff;
                    bestScore = score;
                }
            }
            return best;
        }

        private bool MatchesPhantasmalMaterials(ClientCard fusion, ClientCard first, ClientCard second)
        {
            if (fusion.IsCode(CardId.SaintAzamina))
                return first.Data.HasType(CardType.Fusion) && SynchroLevel(first) >= 6 &&
                    IsSynchroCard(second) && SynchroLevel(second) >= 6;
            CardRace race = (CardRace)(second.Race != 0 ? second.Race : second.Data.Race);
            CardAttribute attribute = (CardAttribute)(second.Attribute != 0 ? second.Attribute :
                second.Data.Attribute);
            if (fusion.IsCode(CardId.AzaminaSilvia))
            {
                CardRace firstRace = (CardRace)(first.Race != 0 ? first.Race : first.Data.Race);
                return firstRace == CardRace.Illusion && race == CardRace.SpellCaster &&
                    attribute == CardAttribute.Light;
            }
            return (first.Data.HasType(CardType.Fusion) || IsSynchroCard(first)) &&
                (race == CardRace.SpellCaster || race == CardRace.Illusion);
        }

        private int PhantasmalMaterialPriority(ClientCard card)
        {
            if (card.Location == CardLocation.Extra)
            {
                if (card.IsCode(CardId.EcclesiaAndTheDarkDragon))
                    return 0;
                if (card.IsCode(CardId.EnigmasterPackbit, CardId.GoldenCloudBeastMalong))
                    return 42; // Phantasmal prevents their GY effects for the rest of this turn.
                if (card.IsCode(CardId.AzaminaSilvia))
                    return 45;
                if (card.IsCode(CardId.SaintAzamina))
                    return 50;
                if (card.IsCode(CardId.AccelSynchroStardustDragon, CardId.StardustDragon,
                    CardId.Yamime, CardId.AshtrayaMikumariNoMikoto))
                    return 55;
                return 25;
            }
            if (IsProtectedSynchroMaterial(card))
                return 100;
            if (card.IsCode(CardId.Yamime) && !Used(card.Id, 0) && _phantasmalHandGraveRestriction)
                return 50;
            if (card.IsDisabled() || card.IsCode(CardId.DiabellstarTheBlackWitch) && Used(card.Id, 1))
                return 15;
            if (card.IsCode(CardId.EnigmasterPackbit, CardId.GoldenCloudBeastMalong))
                return 42;
            return IsAshtraMonster(card) && !Used(card.Id, 1) ? 65 : 30;
        }

        private int PhantasmalFusionPriority(ClientCard fusion, IList<ClientCard> materials)
        {
            if (materials == null || !IsPhantasmalFusion(fusion) ||
                _impulseMonsterRestriction && IsImpulseRestricted(fusion))
                return 100;
            if (fusion.IsCode(CardId.DiabellzeOfTheWhiteForest))
                return UnreservedSynchroTargets().Any(c => !c.IsDisabled() && IsWorthRemoving(c)) &&
                    Bot.GetMonsters().Any(c =>
                    !materials.Contains(c) && DiabellzePlacementPriority(c) < 100) ? 0 : 40;
            if (fusion.IsCode(CardId.SaintAzamina))
                return Bot.HasInExtra(CardId.AzaminaSilvia) && !Used(CardId.AzaminaSilvia, 0) &&
                    materials.All(c => !c.IsCode(CardId.AzaminaSilvia)) && !Used(fusion.Id, 1) ? 10 : 35;
            return Used(CardId.AzaminaSilvia, 0) ? 60 : 20;
        }

        private bool SaintAzaminaActivate()
        {
            return Card.Location == CardLocation.MonsterZone && !Used(Card.Id, 1) &&
                !Used(CardId.AzaminaSilvia, 0) && !StopExtraSummons() && !_tamayoriSynchroRestriction &&
                !FusionEffectsRestricted() && !DefaultCheckWhetherCardIsNegated(Card) &&
                Bot.HasInExtra(CardId.AzaminaSilvia) && AcceptEffect(1);
        }

        private bool SilviaActivate()
        {
            // Silvia has no searchable Sinful Spoils Trap in this list.
            return Card.Location == CardLocation.MonsterZone &&
                !Used(Card.Id, 0) && OpponentResponse() && AcceptEffect(0);
        }

        private bool DiabellzeFusionActivate()
        {
            return Card.Location == CardLocation.MonsterZone && !Used(Card.Id, 0) &&
                !DefaultCheckWhetherCardIsNegated(Card) && !IsRemovalReservedOnAllEnemies() &&
                Bot.GetMonsters().Any(c => c != Card && DiabellzePlacementPriority(c) < 100) &&
                AcceptEffect(0);
        }

        private int DiabellzePlacementPriority(ClientCard card)
        {
            if (card.Controller != 0 || card.Location != CardLocation.MonsterZone ||
                card.IsCode(CardId.DiabellzeOfTheWhiteForest) || SpellSlotsForOwner(card) <= 0 ||
                IsProtectedSynchroMaterial(card))
                return 100;
            if (card.Owner == 1)
                return 60;
            if (card.IsDisabled())
                return 0;
            if (card.IsCode(CardId.Tamayori) && Used(card.Id, 0) ||
                card.IsCode(CardId.WhiteForestFiend) && Used(card.Id, 1) ||
                card.IsCode(CardId.DiabellstarTheBlackWitch) && Used(card.Id, 1))
                return 10;
            return !card.IsExtraCard() ? 35 : 75;
        }

        private bool CanSearchWantedForAshtra()
        {
            const int wanted = CardId.WantedSeekerOfSinfulSpoils;
            const int witch = CardId.DiabellstarTheBlackWitch;
            const int original = CardId.OriginalSinfulSpoilsSnakeEye;
            if (Duel.Player != 0 || !CanAddFromDeck() || StopExtraSummons() || DefaultSpellMustSetFirst() ||
                Bot.GetSpellCountWithoutField() >= 5 ||
                Bot.HasInSpellZone(_CardId.ImperialOrder, true, true) ||
                Enemy.HasInSpellZone(_CardId.ImperialOrder, true, true) ||
                Used(wanted, 0) || Used(wanted, 1) || DefaultCheckWhetherCardIdIsNegated(wanted) ||
                Bot.HasInHandOrInSpellZone(wanted) || Bot.HasInGraveyard(wanted) ||
                Used(witch, 1) || DefaultCheckWhetherCardIdIsNegated(witch) ||
                Bot.HasInHand(witch) || Bot.HasInMonstersZone(witch) ||
                !(Bot.HasInDeck(witch) || Bot.HasInGraveyard(witch)) ||
                Used(original, 0) || Used(original, 1) || DefaultCheckWhetherCardIdIsNegated(original) ||
                !Bot.HasInDeck(original) || Bot.HasInHandOrInSpellZone(original) ||
                DefaultCheckWhetherBotWillBeBanished(CardType.Monster, CardLocation.MonsterZone))
                return false;

            // Evaluate what would remain if Witch sent a low-value card and
            // then paid for Original herself. This must leave room for Tamayori and its recruit.
            int freeZones = 5 - Bot.GetMonstersInMainZone().Count;
            return Bot.GetMonsters().Concat(Bot.GetSpells()).Concat(Bot.Hand).Any(c =>
                DiabellstarCostPriority(c) < 50 && HasOriginalStarter(CardId.Tamayori,
                    freeZones + (c.Location == CardLocation.MonsterZone && c.Sequence < 5 ? 1 : 0), c));
        }

        private int WhiteForestSearchPriority(ClientCard card, bool preferWanted)
        {
            int duplicate = Bot.HasInHandOrInSpellZone(card.Id) ? 30 : 0;
            if (preferWanted && card.IsCode(CardId.WantedSeekerOfSinfulSpoils))
                return -1;
            if (card.IsCode(CardId.WhiteForest))
                return (HasActiveWhiteForest() ? 15 : 0) + duplicate;
            if (card.IsCode(CardId.OriginalSinfulSpoilsSnakeEye))
                return (Used(card.Id, 0) || Used(card.Id, 1) ? 25 : 3) + duplicate;
            if (card.IsCode(CardId.WantedSeekerOfSinfulSpoils))
                return (Bot.HasInHand(CardId.DiabellstarTheBlackWitch) || Used(card.Id, 0) ? 25 : 4) + duplicate;
            return 6 + duplicate;
        }

        private bool ShouldSetMonsterWithTamayori()
        {
            return Duel.Player == 0 && !StopExtraSummons() &&
                !Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c.IsFacedown()) &&
                Bot.Hand.Any(c => c.IsCode(AshtraNonTuners) &&
                    !Bot.GetMonsters().Any(m => m.IsCode(c.Id))) &&
                !HasUsefulSynchro();
        }

        private int TamayoriSummonTargetPriority(ClientCard card)
        {
            int score = SearchPriority(card);
            if (_impulseMonsterRestriction && IsImpulseRestricted(card))
                score += 50;
            if (!CanAddFromDeck() && card.IsCode(CardId.MikumariTheBanisherAshtra))
                score += 20;
            return score;
        }

        private bool BaronneActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (IsDescription(1) && CanRespondToOpponent() &&
                !IsOpponentChainCovered(Duel.CurrentChainInfo.Count))
            {
                _spentBaronne.Add(Card);
                return true;
            }
            if (IsDescription(2) || Duel.Phase == DuelPhase.Standby)
                return _spentBaronne.Contains(Card) && !StopExtraSummons();
            if (!IsDescription(0))
                return false;
            ClientCard target = OrderedEnemyCards(Enemy.GetMonsters().Concat(Enemy.GetSpells()),
                true, true).FirstOrDefault();
            if (target == null)
                return false;
            ReserveSynchroRemoval(new[] { target });
            return true;
        }

        private bool DragiteActivate()
        {
            // There are no Rock monsters in this deck: the excavation branch
            // cannot return cards and should not be fired just to reorder it.
            return IsDescription(1) && Bot.Graveyard.Any(IsWaterMonster) && OpponentResponse();
        }

        private bool IsWaterMonster(ClientCard card)
        {
            // Treat a Trap Monster as its original Trap card once sent away.
            return card.Data != null &&
                card.Data.HasType(CardType.Monster) &&
                card.Data.Attribute == (int)CardAttribute.Water;
        }

        private bool EkhajarActivate()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (Card.Location == CardLocation.Grave)
            {
                if (_phantasmalHandGraveRestriction || Used(Card.Id, 2))
                    return false;
                List<ClientCard> remaining = UnreservedSynchroTargets(true).ToList();
                ClientCard target = remaining.FirstOrDefault(c => EkhajarTargetPriority(c) < 100);
                if (target == null && Enemy.Hand.Count == 0)
                    target = remaining.FirstOrDefault();
                if (target == null && Enemy.Hand.Count == 0)
                    return false;
                if (target != null)
                    ReserveSynchroRemoval(new[] { target });
                return AcceptEffect(2);
            }
            int effect = IsDescription(0) ? 0 : IsDescription(1) ? 1 : -1;
            if (ActivateDescription == -1)
            {
                bool summon = _ekhajarSummonPending.Contains(Card);
                bool bounce = _ekhajarBouncePending.Contains(Card);
                if (summon == bounce)
                    return false;
                effect = summon ? 0 : 1;
            }
            if (effect < 0 || _usedEffects.Contains(Util.GetStringId(Card.Id, effect)))
                return false;
            List<ClientCard> enemies = UnreservedSynchroTargets(true).ToList();
            bool worthwhile = effect == 0 ? enemies.Count >= 2 &&
                enemies.Any(c => EkhajarTargetPriority(c) < 100) :
                enemies.Concat(Bot.GetMonsters()).Concat(Bot.Graveyard)
                    .Any(c => EkhajarTargetPriority(c) < 100);
            // The grave replacement is script-dependent and cannot be inferred
            // from this deck. Actual cost prompts still use server candidates.
            if (!worthwhile || !CanPayEkhajarCost(enemies, effect == 0))
                return false;
            if (effect == 0)
            {
                ReserveSynchroRemoval(enemies.OrderBy(EkhajarTargetPriority).Take(2));
                _ekhajarSummonPending.Remove(Card);
                _ekhajarSummonedInChain.Remove(Card);
            }
            else
            {
                ReserveSynchroRemoval(enemies.Concat(Bot.GetMonsters()).Concat(Bot.Graveyard)
                    .Where(c => EkhajarTargetPriority(c) < 100).OrderBy(EkhajarTargetPriority).Take(1));
                _ekhajarBouncePending.Remove(Card);
                _ekhajarBounceInChain.Remove(Card);
            }
            return AcceptEffect(effect);
        }

        private int EkhajarTargetPriority(ClientCard card)
        {
            return EkhajarTargetPriority(card, 0);
        }

        private int EkhajarTargetPriority(ClientCard card, int excludeLink)
        {
            if (card == null || IsRemovalReserved(card, excludeLink))
                return 100;
            if (card.Controller == 1)
            {
                if (card.Location == CardLocation.Grave)
                {
                    bool activating = Duel.CurrentChainInfo.Where((info, index) =>
                        info.ActivatePlayer == 1 && info.RelatedCard == card &&
                        info.ActivateLocation == CardLocation.Grave &&
                        !Duel.NegatedChainIndexList.Contains(index + 1)).Any();
                    return activating ? 2 : card.IsExtraCard() ? 15 : 100;
                }
                return card.IsFacedown() || IsWorthRemoving(card) ? ThreatPriority(card) : 100;
            }
            // Never bounce our Extra Deck monsters merely to recover a card.
            if (!IsAshtraMonster(card) || card.IsExtraCard())
                return 100;
            if (card.Location == CardLocation.MonsterZone &&
                Duel.CurrentChainInfo.Where((info, index) => info.ActivatePlayer == 1 &&
                    info.Targets.Contains(card) && !Duel.NegatedChainIndexList.Contains(index + 1)).Any())
                return 0;
            if (card.Location == CardLocation.Grave && Duel.Player == 0 &&
                !Bot.HasInHand(card.Id) && !_usedEffects.Contains(Util.GetStringId(card.Id, 1)) &&
                Bot.GetMonsters().Concat(Bot.GetSpells()).Any(c => c.IsFacedown()))
                return 30 + SearchPriority(card);
            return 100;
        }

        private int EkhajarCostPriority(ClientCard card, bool discard)
        {
            if (discard && card.Location == CardLocation.Grave)
                return 0; // Only offered if a legal discard replacement exists.
            if (Bot.Hand.Count(c => c.IsCode(card.Id)) > 1)
                return 5;
            if (discard && IsAshtraTrap(card) &&
                (Bot.HasInMonstersZone(new int[] { CardId.AshtrayaMikumariNoMikoto, CardId.AshtrajaSusanoo }) ||
                Bot.HasInGraveyard(CardId.AshtrayaMikumariNoMikoto)))
                return 10;
            if (_usedEffects.Contains(Util.GetStringId(card.Id, 1)))
                return 20;
            if (card.IsTrap() && !card.IsCode(CardId.MindMirrorForce,
                CardId.SolemnAccusation, CardId.InfiniteImpermanence, CardId.DominusImpulse))
                return 30 + TrapPriority(card);
            return 100;
        }

        private bool CanPayEkhajarCost(IEnumerable<ClientCard> enemies, bool discard)
        {
            bool urgent = enemies.Any(c => c.Location != CardLocation.Grave && c.IsFaceup() &&
                !c.IsDisabled() && (c.IsFloodgate() || c.IsMonsterDangerous() ||
                c.IsMonsterShouldBeDisabledBeforeItUseEffect()));
            return Bot.Hand.Any(c => EkhajarCostPriority(c, discard) < 100 || urgent);
        }

        private bool SynchroSummon()
        {
            if (StopExtraSummons())
                return false;
            List<ClientCard> materials = FindSynchroMaterialsFor(Card);
            if (materials == null)
                return false;
            int priority = SynchroPriority(Card, materials);
            if (priority >= 100)
                return false;
            if (Duel.MainPhase.SpecialSummonableCards.Any(c => c != Card &&
                IsSynchroCard(c) && SynchroPriority(c) < priority))
                return false;
            AI.SelectMaterials(materials, HintMsg.SynchroMaterial);
            return true;
        }

        private int SynchroPriority(ClientCard card)
        {
            return SynchroPriority(card, FindSynchroMaterialsFor(card));
        }

        private int SynchroPriority(ClientCard card, IList<ClientCard> materials,
            ISet<ClientCard> pending = null)
        {
            if (materials == null || _impulseMonsterRestriction && IsImpulseRestricted(card))
                return 100;
            pending = pending ?? PredictPendingSynchroRemovals();
            if (card.IsCode(CardId.AshtrayaMikumariNoMikoto))
                return Used(card.Id, 0) || !HasMikumariMill() ||
                    !UnreservedSynchroTargets().Any(c => !pending.Contains(c))
                    ? 100 : 0;
            if (card.IsCode(CardId.BaronneDeFleur))
                return 27;
            if (card.IsCode(CardId.Yamime))
                return Duel.Player == 0 && !Used(card.Id, 1) &&
                    CanUseYamimeBounce(UnreservedSynchroTargets().Where(c => !pending.Contains(c)).ToList()) ? 6 :
                    !Used(card.Id, 0) && Bot.HasInDeck(AshtraTraps) &&
                        (CanAddFromDeck() || Bot.GetSpellCountWithoutField() < 5) ? 9 : 65;
            if (card.IsCode(CardId.AccelSynchroStardustDragon))
                return Bot.HasInExtra(CardId.StardustDragon) &&
                    (Bot.Graveyard.Any(IsAccelReviveTarget) || materials.Any(c =>
                        IsSmallTuner(c) && !IsAshtraTrap(c) && WillSynchroMaterialReachGraveyard(c)))
                    ? 12 : 75;
            if (card.IsCode(CardId.KillerTuneB2B))
                return Bot.Graveyard.Concat(Bot.Banished).Any(c => KillerTuneTargetPriority(c) < 100) ||
                    materials.Any(c => IsSynchroTuner(c) && !IsAshtraTrap(c) &&
                        WillSynchroMaterialReachGraveyard(c)) ? 29 : 85;
            if (card.IsCode(CardId.AdamancipatorRisenDragite))
                return Bot.Graveyard.Any(IsWaterMonster) ||
                    materials.Any(c => IsWaterMonster(c) && WillSynchroMaterialReachGraveyard(c))
                    ? 22 : 100;
            if (card.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier))
            {
                List<ClientCard> enemies = UnreservedSynchroTargets(true).Where(c => !pending.Contains(c)).ToList();
                return !Used(card.Id, 0) && enemies.Count >= 2 &&
                    enemies.Any(c => c.Location != CardLocation.Grave && EkhajarTargetPriority(c) < 100) &&
                    CanPayEkhajarCost(enemies, true) ? 40 : 100;
            }
            if (card.IsCode(CardId.EnigmasterPackbit))
            {
                if (!Used(card.Id, 0) && Enemy.GetMonsters().Any(c =>
                    !pending.Contains(c) && PackbitTargetPriority(c) < 100) &&
                    Bot.Hand.Any(c => EngineSendCostPriority(c, false) < 90))
                    return 17;
                if (Enemy.GetMonsters().Any(c => c.IsFaceup() && CanTarget(c, true) &&
                    SpellSlotsForOwner(c) > 0 && (pending.Contains(c) || IsRemovalReserved(c))) &&
                    !Bot.Graveyard.Any(c => PackbitTargetPriority(c) < 100))
                    return 100;
                return 85;
            }
            if (card.IsCode(CardId.StardustDragon))
                return 35;
            if (card.IsCode(CardId.GoldenCloudBeastMalong))
                return 85;
            if (card.IsCode(CardId.AshtrajaSusanoo))
                return !Used(card.Id, 0) && CanUseSusanooClear(materials,
                    UnreservedSynchroTargets().Where(c => !pending.Contains(c)).ToList()) ? 50 : 100;
            return 100;
        }

        private int TrapSynchroPriority(ClientCard card, IList<ClientCard> materials,
            ISet<ClientCard> pending = null)
        {
            pending = pending ?? PredictPendingSynchroRemovals();
            int priority = SynchroPriority(card, materials, pending);
            if (priority >= 100 || card.IsCode(CardId.BaronneDeFleur) ||
                card.IsCode(CardId.KillerTuneB2B) && priority == 29)
                return priority;
            if (card.IsCode(CardId.AshtrayaMikumariNoMikoto))
                return UnreservedSynchroTargets().Any(c =>
                    !pending.Contains(c) && (c.IsFacedown() || IsWorthRemoving(c))) ? priority : 100;
            if (card.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier, CardId.AshtrajaSusanoo))
                return priority;
            // Resource-only Synchros can wait for our turn or the opponent's
            // End Phase. Do not spend a disruption trap at the first prompt.
            if (card.IsCode(CardId.EnigmasterPackbit) && priority == 17 && CanRespondToOpponent())
                return priority;
            return (Duel.Player == 0 || Duel.Phase == DuelPhase.End) && priority <= StrongLevelEightPriority
                ? priority : 100;
        }

        private bool HasUsefulSynchro(ClientCard additional = null, ClientCard excluded = null,
            ClientCard required = null)
        {
            return Bot.ExtraDeck.Any(c => c != additional && IsSynchroCard(c) &&
                SynchroPriority(c, FindSynchroMaterialsFor(c, additional, excluded, required)) < 100);
        }

        private List<ClientCard> FindSynchroMaterialsFor(ClientCard synchro,
            ClientCard additional = null, ClientCard excluded = null, ClientCard required = null,
            ClientCard raisedByYoa = null, bool fromTrap = false)
        {
            int level = SynchroLevel(synchro);
            bool isB2B = synchro.IsCode(CardId.KillerTuneB2B);
            List<ClientCard> monsters = Bot.GetMonsters().Where(c => c != excluded && c.IsFaceup() &&
                SynchroLevel(c) > 0 && !c.IsMonsterNotBeSynchroMaterial()).ToList();
            if (additional != null && !monsters.Contains(additional) && SynchroLevel(additional) > 0 &&
                !additional.IsMonsterNotBeSynchroMaterial())
                monsters.Add(additional);
            List<ClientCard> best = null;
            ISet<ClientCard> pending = PredictPendingSynchroRemovals();
            int bestPriority = 100;
            int bestValue = int.MaxValue;
            // Search visible monsters plus an optional prospective revival;
            // that revival must participate, not merely accompany an existing
            // combination. This also supports levels changed by Yoa.
            for (int mask = 1; mask < (1 << monsters.Count); ++mask)
            {
                List<ClientCard> group = new List<ClientCard>();
                for (int i = 0; i < monsters.Count; ++i)
                    if ((mask & (1 << i)) != 0)
                        group.Add(monsters[i]);
                if (required != null && !group.Contains(required) || group.Count < 2 ||
                    raisedByYoa != null && !group.Contains(raisedByYoa) ||
                    group.Sum(c => SynchroLevel(c) + (c == raisedByYoa ? 1 : 0)) != level)
                    continue;
                // B2B needs one Tuner plus Synchro monsters in all remaining
                // slots. A Synchro Tuner may fill one of those other slots.
                if (!group.Any(c => IsSynchroTuner(c) &&
                    (!_tamayoriSynchroRestriction || SynchroLevel(c) == 1) &&
                    group.Where(m => m != c).All(m => isB2B ? IsSynchroCard(m) : !IsSynchroTuner(m))))
                    continue;
                if (group.Any(c => c != required && IsProtectedSynchroMaterial(c)))
                    continue;
                int priority = fromTrap ? TrapSynchroPriority(synchro, group, pending) :
                    SynchroPriority(synchro, group, pending);
                if (priority >= 100 || priority > bestPriority)
                    continue;
                int value = group.Sum(MaterialPriority);
                if (priority < bestPriority || value < bestValue)
                {
                    bestPriority = priority;
                    bestValue = value;
                    best = group;
                }
            }
            return best;
        }

        private static bool IsSynchroCard(ClientCard card)
        {
            return card.HasType(CardType.Synchro) || card.Type == 0 && card.Data != null &&
                card.Data.HasType(CardType.Synchro);
        }

        private bool IsSynchroTuner(ClientCard card)
        {
            return card.IsTuner() || card.Location != CardLocation.MonsterZone &&
                (IsAshtraTrap(card) && card.Location == CardLocation.SpellZone ||
                    card.Data != null && card.Data.HasType(CardType.Tuner));
        }

        private int SynchroLevel(ClientCard card)
        {
            if (card.Location == CardLocation.MonsterZone)
                return card.Level;
            if (card.Location == CardLocation.SpellZone && IsAshtraTrap(card))
                return 1;
            return card.Data != null ? card.Data.Level : card.Level;
        }

        private bool WillSynchroMaterialReachGraveyard(ClientCard card)
        {
            // Trap monsters return to their original trap type in the GY.
            // Use that type for redirects such as Dimensional Fissure.
            CardType originalType = (CardType)(card.Data != null ? card.Data.Type : card.Type);
            return (originalType & (CardType.Token | CardType.Pendulum)) == 0 &&
                !DefaultCheckWhetherBotWillBeBanished(originalType, CardLocation.MonsterZone);
        }

        private bool IsProtectedSynchroMaterial(ClientCard card)
        {
            return card.Location == CardLocation.MonsterZone && !DefaultCheckWhetherCardIsNegated(card) &&
                (!_impulseMonsterRestriction || !IsImpulseRestricted(card)) &&
                (card.IsCode(CardId.BaronneDeFleur) && !_spentBaronne.Contains(card) ||
                card.IsCode(CardId.StardustDragon) ||
                card.IsCode(CardId.AzaminaSilvia) && !Used(card.Id, 0) ||
                card.IsCode(CardId.KillerTuneB2B) && _killerTuneUses < 2 ||
                card.IsCode(CardId.SaintAzamina, CardId.DiabellzeOfTheWhiteForest) ||
                card.IsCode(CardId.AdamancipatorRisenDragite) &&
                    !_usedEffects.Contains(Util.GetStringId(card.Id, 1)) ||
                card.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier) &&
                    !_usedEffects.Contains(Util.GetStringId(card.Id, 1)) ||
                card.IsCode(CardId.AshtrayaMikumariNoMikoto) &&
                    Bot.GetMonsters().Count(m => m.IsCode(card.Id) &&
                        !DefaultCheckWhetherCardIsNegated(m)) == 1);
        }

        private int MaterialPriority(ClientCard card)
        {
            if (card.HasType(CardType.Tuner) && card.Level == 1)
                return 0;
            if (card.IsDisabled())
                return 5;
            if (card.IsCode(CardId.MikumariTheBanisherAshtra))
                return 10;
            if (card.IsCode(CardId.YoaThePlagueAshtra))
                return 20;
            if (!card.IsExtraCard())
                return 30;
            return card.IsCode(CardId.AshtrayaMikumariNoMikoto) ? 150 : 200;
        }

        private bool AshtraSetupSpellSet()
        {
            return Card.IsTrap() && AshtraSpellSet();
        }

        private bool AshtraSpellSet()
        {
            if (!Card.IsTrap() && !Card.HasType(CardType.QuickPlay))
                return false;
            if (Bot.GetSpellCountWithoutField() >= AshtraSetLimit())
                return false;
            return !Duel.MainPhase.SpellSetableCards.Any(c => c != Card &&
                c.IsTrap() && TrapPriority(c) < TrapPriority(Card));
        }

        private int AshtraSetLimit()
        {
            bool reserveForDiabellstar = Bot.HasInHand(CardId.DiabellstarTheBlackWitch) && !StopExtraSummons() &&
                !Used(CardId.DiabellstarTheBlackWitch, 1) && HasSinfulSpoilsToSet() &&
                Bot.GetMonsters().Concat(Bot.GetSpells()).Concat(Bot.Hand)
                    .Any(c => DiabellstarCostPriority(c) < 50);
            bool accessToForest = Bot.HasInHandOrInSpellZone(CardId.WhiteForest) ||
                CanAddFromDeck() && Bot.HasInHand(CardId.Terraforming) && Bot.HasInDeck(CardId.WhiteForest);
            bool reserveForForest = accessToForest && !Bot.HasInHandOrInSpellZone(CardId.PhantasmalWhiteForest) &&
                (Bot.HasInDeck(CardId.PhantasmalWhiteForest) || Bot.HasInGraveyard(CardId.PhantasmalWhiteForest));
            bool reserveForAshtra = Bot.GetMonsters().Any(c => c.IsCode(CardId.YoaThePlagueAshtra,
                CardId.AkasunaTheBattleAshtra));
            return reserveForDiabellstar || reserveForForest || reserveForAshtra ? 4 : 5;
        }

        private bool IsAshtraMonster(ClientCard card)
        {
            return card.IsMonster() && card.HasSetcode(0x1e4);
        }

        private bool IsAshtraTrap(ClientCard card)
        {
            return card.IsCode(AshtraTraps);
        }

        private int TrapPriority(ClientCard card)
        {
            int priority = card.IsCode(CardId.MindMirrorForce) ? 0 :
                card.IsCode(CardId.SolemnAccusation) ? 1 :
                card.IsCode(CardId.AshtrasDomain) ? 2 :
                card.IsCode(CardId.AshtrasWeb) ? 3 : card.IsCode(CardId.AshtrasHowl) ? 4 :
                card.IsCode(CardId.DominusImpulse) ? 5 :
                card.IsCode(CardId.InfiniteImpermanence) ? 6 :
                card.IsCode(CardId.PhantasmalWhiteForest) ? 7 : 8;
            if (Bot.GetSpells().Any(c => c != card && c.IsCode(card.Id)))
                priority += 20;
            return priority;
        }

        private int SearchPriority(ClientCard card)
        {
            int priority = card.IsCode(CardId.Tamayori) && !Used(card.Id, 0) ? 0 :
                card.IsCode(CardId.MikumariTheBanisherAshtra) ? 1 :
                card.IsCode(CardId.YoaThePlagueAshtra) ? 2 :
                card.IsCode(CardId.AkasunaTheBattleAshtra) ? 3 : TrapPriority(card) + 4;
            if (Bot.HasInHand(card.Id) || Bot.GetMonsters().Any(c => c.IsCode(card.Id)))
                priority += 30;
            if (Used(card.Id, card.IsCode(CardId.Tamayori) ? 0 : 1))
                priority += 20;
            return priority;
        }

        private bool CanTarget(ClientCard card, bool monsterEffect)
        {
            return !card.IsShouldNotBeTarget() && !(monsterEffect ?
                card.IsShouldNotBeMonsterTarget() : card.IsShouldNotBeSpellTrapTarget());
        }

        private bool IsRemovalReserved(ClientCard card, int excludeLink = 0)
        {
            return _reservedRemoval.Any(entry => entry.Key != excludeLink &&
                !_resolvedChainIndices.Contains(entry.Key) &&
                !Duel.NegatedChainIndexList.Contains(entry.Key) && entry.Value.Contains(card));
        }

        private bool IsRemovalReservedOnAllEnemies()
        {
            return !Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => !IsRemovalReserved(c));
        }

        private IEnumerable<ClientCard> UnreservedSynchroTargets(bool includeGraveyard = false, int excludeLink = 0)
        {
            IEnumerable<ClientCard> cards = Enemy.GetMonsters().Concat(Enemy.GetSpells());
            if (includeGraveyard)
                cards = cards.Concat(Enemy.Graveyard);
            return OrderedEnemyCards(cards, false, true, excludeLink);
        }

        private void ReserveSynchroRemoval(IEnumerable<ClientCard> targets)
        {
            List<ClientCard> enemies = targets.Where(c => c.Controller == 1).ToList();
            if (enemies.Count > 0)
                _reservedRemoval[Duel.CurrentChain.Count + 1] = enemies;
        }

        private ISet<ClientCard> PredictPendingSynchroRemovals()
        {
            // Summons during resolution open their trigger windows only after
            // the chain ends. Use these estimates for Synchro scoring only;
            // the real trigger must still recalculate from the latest board.
            HashSet<ClientCard> planned = new HashSet<ClientCard>();
            IEnumerable<ClientCard> pendingSources = _mikumariSummonedInChain.Concat(_ekhajarSummonedInChain)
                .Concat(_susanooSummonedInChain).Where(c => c.Controller == 0 &&
                    c.Location == CardLocation.MonsterZone && c.IsFaceup() && !Used(c.Id, 0) &&
                    !DefaultCheckWhetherCardIsNegated(c)).GroupBy(c => c.Id).Select(g => g.First());
            foreach (ClientCard source in pendingSources)
            {
                bool ekhajar = source.IsCode(CardId.EkhajarDescendantDragonOfTheIceBarrier);
                List<ClientCard> enemies = UnreservedSynchroTargets(ekhajar)
                    .Where(c => !planned.Contains(c)).ToList();
                if (source.IsCode(CardId.AshtrayaMikumariNoMikoto))
                {
                    if (enemies.Count > 0 && HasMikumariMill())
                        planned.Add(enemies[0]);
                }
                else if (ekhajar)
                {
                    if (enemies.Count >= 2 && enemies.Any(c => EkhajarTargetPriority(c) < 100) &&
                        CanPayEkhajarCost(enemies, true))
                        planned.UnionWith(enemies.OrderBy(EkhajarTargetPriority).Take(2));
                }
                else if (CanUseSusanooClear(null, enemies))
                {
                    planned.UnionWith(enemies.Take(Bot.Graveyard.Count(c => c.IsTrap())));
                }
            }
            return planned;
        }

        private int ThreatPriority(ClientCard card)
        {
            if (card.IsFaceup() && card.IsFloodgate())
                return 0;
            if (Duel.CurrentChainInfo.Any(i => i.ActivatePlayer == 1 && i.RelatedCard == card &&
                i.ActivateLocation == CardLocation.MonsterZone) && !card.IsDisabled())
                return 1;
            if (card.IsMonsterDangerous())
                return 2;
            if (card.IsExtraCard() && (!card.HasType(CardType.Link) || card.LinkCount > 1))
                return 3;
            if (card.IsFacedown())
                return 4;
            if (card.IsMonster())
                return 5;
            return card.HasType(CardType.Continuous) || card.HasType(CardType.Field) ? 3 : 8;
        }

        private IEnumerable<ClientCard> OrderedEnemyCards(IEnumerable<ClientCard> cards,
            bool targeting, bool monsterEffect, int excludeLink = 0)
        {
            return cards.Where(c => c.Controller == 1 && !IsRemovalReserved(c, excludeLink) &&
                (!targeting || CanTarget(c, monsterEffect)))
                .OrderBy(ThreatPriority).ThenByDescending(c => c.GetDefensePower());
        }

        private bool IsWorthRemoving(ClientCard card)
        {
            if (card.IsFacedown())
                return false;
            if (card.IsFloodgate())
                return true;
            if (!card.IsMonster())
                return card.HasType(CardType.Continuous | CardType.Field | CardType.Equip);
            return card.IsMonsterDangerous() || card.IsMonsterShouldBeDisabledBeforeItUseEffect() ||
                card.IsExtraCard() && (!card.HasType(CardType.Link) || card.LinkCount > 1) ||
                card.Attack + card.Defense >= 2700 && (card.Attack >= 1800 || card.Defense >= 2100);
        }

        private IList<ClientCard> TakeSelection(IEnumerable<ClientCard> ordered,
            int min, int max, int desired)
        {
            List<ClientCard> candidates = ordered.Distinct().ToList();
            if (candidates.Count < min)
                return null;
            return candidates.Take(Math.Min(max, Math.Max(min, desired))).ToList();
        }

        private IList<ClientCard> SelectEnemy(IList<ClientCard> cards, int min, int max,
            bool targeting, bool monsterEffect, bool reserve)
        {
            int chainIndex = Duel.SolvingChainIndex != 0 ? Duel.SolvingChainIndex : Duel.CurrentChain.Count;
            IList<ClientCard> selected = TakeSelection(OrderedEnemyCards(cards, targeting,
                monsterEffect, chainIndex), min, max, max);
            if (selected != null && reserve && chainIndex > 0)
                _reservedRemoval[chainIndex] = selected.ToList();
            return selected;
        }

        private IList<ClientCard> SelectDiabellzePlacement(IList<ClientCard> cards, int min, int max)
        {
            int chainIndex = Duel.SolvingChainIndex;
            List<ClientCard> placed;
            if (!_diabellzePlacements.TryGetValue(chainIndex, out placed))
            {
                placed = new List<ClientCard>();
                _diabellzePlacements[chainIndex] = placed;
            }
            int desired = Math.Min(2, Enemy.GetMonsters().Concat(Enemy.GetSpells())
                .Count(c => !IsRemovalReserved(c)));
            if (min == 0 && placed.Count >= desired)
                return new List<ClientCard>();
            List<ClientCard> order = cards.Where(c => !placed.Contains(c) &&
                DiabellzePlacementPriority(c) < 100)
                .OrderBy(DiabellzePlacementPriority).ToList();
            List<ClientCard> candidates = new List<ClientCard>();
            foreach (ClientCard card in order)
            {
                int owner = card.Owner < 0 ? card.Controller : card.Owner;
                if (placed.Concat(candidates).Count(c => (c.Owner < 0 ? c.Controller : c.Owner) == owner) <
                    SpellSlotsForOwner(card))
                    candidates.Add(card);
            }
            if (min == 0 && candidates.Count == 0)
                return new List<ClientCard>();
            IList<ClientCard> selected = TakeSelection(candidates.Concat(cards.Where(c => !placed.Contains(c))),
                min, max, Math.Min(candidates.Count, desired - placed.Count));
            if (selected != null)
                placed.AddRange(selected);
            return selected;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards,
            int min, int max, int hint, bool cancelable)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            ClientCard activating = Duel.GetCurrentChainCard();
            int chainIndex = solving != null ? Duel.SolvingChainIndex : Duel.CurrentChain.Count;
            if (solving == null && hint == HintMsg.Remove && _susanooRemoval != null &&
                (_susanooRemoval.Link == chainIndex + 1 || _susanooRemoval.Link == chainIndex &&
                    activating != null && activating.Controller == 0 && activating.IsCode(CardId.AshtrajaSusanoo)) &&
                cards.All(c => c.Controller == 0 && c.Location == CardLocation.Grave &&
                    (c.IsTrap() || c.Data != null && c.Data.HasType(CardType.Trap))))
                return SelectSusanooRemovalCost(cards, min, max);
            if (solving == null && hint == HintMsg.Confirm && _pendingSolemnLink == chainIndex + 1 &&
                cards.Count > 0 && cards.All(c => c.Controller == 0 &&
                    c.Location == CardLocation.SpellZone && c.IsFacedown() && c.IsTrap()))
            {
                _pendingSolemnLink = 0;
                return TakeSelection(cards.OrderByDescending(TrapPriority), min, max, 1);
            }
            if (solving == null && hint == HintMsg.ToGrave && cards.Count > 0 &&
                (_originalSendPending && activating == null || activating != null &&
                    activating.Controller == 0 && activating.IsCode(CardId.OriginalSinfulSpoilsSnakeEye)) &&
                cards.All(c => c.Controller == 0 &&
                    (c.Location == CardLocation.SpellZone || c.Location == CardLocation.MonsterZone)))
            {
                _originalSendPending = false;
                return TakeSelection(cards.OrderBy(OriginalSendCostPriority), min, max, 1);
            }
            if (solving == null && hint == HintMsg.Confirm && cards.Count > 0 &&
                cards.All(c => c.Controller == 0 && c.Location == CardLocation.Extra && IsSynchroCard(c)))
            {
                // The reveal cost can be prompted before or after the engine
                // sends the activation link. The accepted link holds its budget.
                int revealLink = activating != null && activating.Controller == 0 &&
                    activating.IsCode(CardId.FydraulisHarmonia) ? chainIndex : chainIndex + 1;
                FydraulisPlan plan;
                if (_fydraulisPlans.TryGetValue(revealLink, out plan))
                    return SelectFydraulisReveal(cards, min, max, revealLink, plan);
            }
            if (solving == null && activating == null)
            {
                if (hint == HintMsg.ReturnToHand && AshtraNonTuners.Contains(_pendingSummonId))
                    return TakeSelection(cards.Where(c => c.Controller == 0 && c.IsFacedown())
                        .OrderBy(c => c.IsExtraCard() || c.Data != null && c.Data.IsExtraCard() ? 2 :
                            c.IsCode(CardId.Tamayori) && CanNormalSummonTamayori(c) ? 0 : 1)
                        .ThenByDescending(TrapPriority), min, max, min);
                if (hint == HintMsg.ToGrave && _pendingSummonId == CardId.DiabellstarTheBlackWitch)
                    return TakeSelection(cards.OrderBy(c => c == _diabellstarSummonCost ? -1 :
                        DiabellstarCostPriority(c)), min, max, 1);
                return base.OnSelectCard(cards, min, max, hint, cancelable);
            }
            int id = solving != null ? solving.ActivateId : activating.Id;
            int player = solving != null ? solving.ActivatePlayer : activating.Controller;
            if (player != 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            if (id == CardId.FydraulisHarmonia && solving != null)
            {
                FydraulisPlan plan;
                ClientCard target = _fydraulisPlans.TryGetValue(chainIndex, out plan)
                    ? plan.DestructionTarget : null;
                if (hint == HintMsg.ToGrave && cards.All(c => c.Location == CardLocation.Extra))
                    return TakeSelection(cards.OrderBy(c => FydraulisMillPriority(c, target))
                        .ThenBy(c => c.Data != null ? c.Data.Attack : c.Attack), min, max, 1);
                if (hint == HintMsg.Destroy)
                    return TakeSelection(OrderedFydraulisTargets(cards, chainIndex)
                        .OrderBy(c => c == target ? 0 : 1).Concat(cards.Where(c => c.Controller == 1)),
                        min, max, 1);
            }

            if (id == CardId.Tamayori && solving != null)
            {
                if (hint == HintMsg.SpSummon)
                    return TakeSelection(cards.OrderBy(TamayoriSummonTargetPriority), min, max, 1);
                if (hint == HintMsg.PosChange)
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) ? 0 : 1)
                        .ThenBy(MaterialPriority), min, max, 1);
            }
            if (id == CardId.Terraforming && hint == HintMsg.AddToHand)
                return TakeSelection(cards.OrderBy(c => FieldSpellPriority(c.Id)), min, max, 1);
            if (id == CardId.WhiteForest)
            {
                if (hint == HintMsg.AddToHand)
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.WhiteForestFiend) ? 0 : 1),
                        min, max, 1);
                if (hint == HintMsg.Set)
                    return TakeSelection(cards.OrderBy(c => c.Location == CardLocation.Grave ? 0 : 1)
                        .ThenBy(TrapPriority), min, max, 1);
            }
            if (id == CardId.WhiteForestFiend)
            {
                if (hint == HintMsg.AddToHand)
                {
                    bool preferWanted = cards.Any(c => c.IsCode(CardId.WantedSeekerOfSinfulSpoils)) &&
                        CanSearchWantedForAshtra();
                    return TakeSelection(cards.OrderBy(c => WhiteForestSearchPriority(c, preferWanted)), min, max, 1);
                }
                if (hint == HintMsg.SpSummon)
                    return TakeSelection(cards.OrderBy(c => c.Controller == 1 ? 0 : 1)
                        .ThenByDescending(c => c.Data != null ? c.Data.Attack : c.Attack), min, max, 1);
            }
            if (id == CardId.DiabellstarTheBlackWitch)
            {
                if (hint == HintMsg.ToGrave)
                    return TakeSelection(cards.OrderBy(EngineSendCostPriority), min, max, 1);
                if (hint == HintMsg.Set)
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.OriginalSinfulSpoilsSnakeEye) &&
                        !Bot.HasInHandOrInSpellZone(c.Id) && !Used(c.Id, 0) && !Used(c.Id, 1) ? 0 : 1),
                        min, max, 1);
            }
            if (id == CardId.WantedSeekerOfSinfulSpoils && hint == HintMsg.AddToHand)
                return TakeSelection(cards.OrderBy(c => c.Location == CardLocation.Grave ? 0 : 1), min, max, 1);
            if (id == CardId.OriginalSinfulSpoilsSnakeEye)
            {
                if (hint == HintMsg.SpSummon && solving != null)
                    return TakeSelection(cards.OrderBy(c => OriginalSummonPriority(c.Id,
                        5 - Bot.GetMonstersInMainZone().Count))
                        .ThenBy(c => c.Location == CardLocation.Deck ? 0 : 1), min, max, 1);
                if (hint == HintMsg.AddToHand && solving != null)
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) && CanUseTamayoriStarter() ?
                        0 : c.IsCode(CardId.WhiteForestFiend) ? 1 : 2)
                        .ThenBy(c => c.Location == CardLocation.Deck ? 0 : 1), min, max, 1);
            }
            if (id == CardId.Yamime && hint == HintMsg.OperateCard && solving != null)
                return TakeSelection(cards.OrderBy(TrapPriority), min, max, 1);

            if (id == CardId.PhantasmalWhiteForest && solving != null)
            {
                if (hint == HintMsg.SpSummon && cards.All(c => c.Location == CardLocation.Extra))
                {
                    var order = cards.Select(c => new { Card = c, Materials = FindPhantasmalMaterials(c) })
                        .OrderBy(x => PhantasmalFusionPriority(x.Card, x.Materials)).ToList();
                    if (order.Count == 0)
                        return null;
                    if (order[0].Materials != null)
                        _phantasmalMaterials[chainIndex] = order[0].Materials;
                    return TakeSelection(order.Select(x => x.Card), min, max, 1);
                }
                if (hint == HintMsg.FusionMaterial)
                {
                    List<ClientCard> plan;
                    IEnumerable<ClientCard> chosen = _phantasmalMaterials.TryGetValue(chainIndex, out plan)
                        ? plan.Where(cards.Contains) : Enumerable.Empty<ClientCard>();
                    return TakeSelection(chosen.Concat(cards.OrderBy(PhantasmalMaterialPriority)),
                        min, max, min);
                }
            }
            if (id == CardId.SaintAzamina && hint == HintMsg.SpSummon)
                return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.AzaminaSilvia) ? 0 : 1), min, max, 1);
            if (id == CardId.DiabellzeOfTheWhiteForest && solving != null)
            {
                if (hint == HintMsg.ToField)
                    return SelectDiabellzePlacement(cards, min, max);
                if (hint == HintMsg.ReturnToHand)
                {
                    IEnumerable<ClientCard> enemy = OrderedEnemyCards(cards, false, true, chainIndex);
                    return TakeSelection(enemy.Concat(cards.OrderBy(c => c.Controller == 1 ? 0 : 1)
                        .ThenBy(ThreatPriority)), min, max, Math.Min(max, enemy.Count()));
                }
            }
            if (id == CardId.EnigmasterPackbit)
            {
                if (hint == HintMsg.Discard && solving != null)
                    return TakeSelection(cards.OrderBy(c => EngineSendCostPriority(c, false)), min, max, 1);
                if (hint == HintMsg.Target && solving == null)
                {
                    IList<ClientCard> target = TakeSelection(
                        cards.OrderBy(c => PackbitTargetPriority(c, chainIndex)), min, max, 1);
                    if (target != null)
                        _reservedRemoval[chainIndex] = target.Where(c => c.Controller == 1).ToList();
                    return target;
                }
                if (hint == HintMsg.SpSummon && solving != null)
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) && CanUseTamayoriStarter()
                        ? 0 : 1).ThenByDescending(c => c.Data != null ? c.Data.Attack : c.Attack), min, max, 1);
            }
            if (id == CardId.GoldenCloudBeastMalong && hint == HintMsg.ReturnToHand)
                return SelectEnemy(cards, min, max, true, true, true);
            if (id == CardId.KillerTuneB2B && hint == HintMsg.OperateCard && solving == null)
                return TakeSelection(cards.OrderBy(KillerTuneTargetPriority), min, max, 1);

            if (hint == HintMsg.SynchroMaterial)
                return null;
            if (hint == HintMsg.SpSummon && cards.All(c => c.Location == CardLocation.Extra) &&
                (AshtraTraps.Contains(id) || id == CardId.KillerTuneB2B ||
                    id == CardId.AccelSynchroStardustDragon))
            {
                if (id == CardId.AccelSynchroStardustDragon && cards.All(c => c.IsCode(CardId.StardustDragon)))
                    return TakeSelection(cards, min, max, 1);
                bool fromTrap = AshtraTraps.Contains(id);
                ClientCard required = fromTrap ? solving?.RelatedCard :
                    id == CardId.AccelSynchroStardustDragon ?
                        Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.StardustDragon)) : null;
                var order = cards.Select(c => new { Card = c,
                    Materials = FindSynchroMaterialsFor(c, null, null, required, null, fromTrap) })
                    .OrderBy(x => fromTrap ? TrapSynchroPriority(x.Card, x.Materials) :
                        SynchroPriority(x.Card, x.Materials)).ToList();
                if (order.Count == 0)
                    return null;
                if (order[0].Materials != null)
                    AI.SelectMaterials(order[0].Materials, HintMsg.SynchroMaterial);
                return TakeSelection(order.Select(x => x.Card), min, max, 1);
            }
            if (id == CardId.AccelSynchroStardustDragon && hint == HintMsg.SpSummon)
                return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) && CanUseTamayoriStarter() ?
                    0 : 1).ThenByDescending(c => c.Attack), min, max, 1);

            if (id == CardId.EcclesiaAndTheDarkDragon && hint == HintMsg.ToDeck)
            {
                if (cards.All(c => c.Location == CardLocation.Grave || c.Location == CardLocation.Removed))
                    return TakeSelection(cards.OrderBy(c => c.Location == CardLocation.Removed ? 0 : 1),
                        min, max, 1);
                return SelectEnemy(cards, min, max, true, true, true);
            }
            if (id == CardId.MikumariTheBanisherAshtra && solving != null &&
                hint == HintMsg.AddToHand && cards.All(c => c.Location == CardLocation.Deck))
            {
                // The search prompt can prove that a non-Tuner is still in
                // the deck even when the local deck count does not know it.
                _revealedAshtraRecruits.UnionWith(cards.Where(c => c.IsCode(AshtraNonTuners))
                    .Select(c => c.Id));
                bool wantTamayori = !Bot.HasInHand(CardId.Tamayori) &&
                    CanNormalSummonTamayori(null);
                return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) ?
                    (wantTamayori ? -1 : SearchPriority(c) + 5) : SearchPriority(c)), min, max, 1);
            }
            if (id == CardId.YoaThePlagueAshtra && solving != null && hint == HintMsg.Set)
                return TakeSelection(cards.OrderBy(c => _yoaPreferGate &&
                    c.IsCode(CardId.AshtrashenGateToTheWorldsBeyond) ? -1 : TrapPriority(c)), min, max, 1);
            if ((id == CardId.MikumariTheBanisherAshtra || id == CardId.YoaThePlagueAshtra ||
                id == CardId.AkasunaTheBattleAshtra ||
                id == CardId.AshtrayaMikumariNoMikoto) && hint == HintMsg.Set)
                return TakeSelection(cards.OrderBy(c => id == CardId.AshtrayaMikumariNoMikoto ?
                    c.IsCode(CardId.MindMirrorForce) ? 0 :
                    c.IsCode(CardId.SolemnAccusation) ? 1 : 2 : 0)
                    .ThenBy(TrapPriority), min, max, 1);
            if (id == CardId.AkasunaTheBattleAshtra && hint == HintMsg.ToGrave)
                return TakeSelection(cards.OrderBy(AkasunaCostPriority)
                    .ThenBy(c => c.Location == CardLocation.Hand ? 0 : 1)
                    .ThenByDescending(TrapPriority), min, max, 1);
            if (id == CardId.YoaThePlagueAshtra && hint == HintMsg.Faceup)
            {
                if (_yoaLevelRaiseTarget != null && cards.Contains(_yoaLevelRaiseTarget))
                    return TakeSelection(new[] { _yoaLevelRaiseTarget }, min, max, 1);
                _yoaLevelRaiseTarget = null;
                return TakeSelection(OrderedEnemyCards(cards, true, true)
                    .OrderBy(c => c.IsTuner() ? 0 : 1), min, max, 1);
            }

            if (id == CardId.AshtrashenGateToTheWorldsBeyond)
            {
                if (hint == HintMsg.ReturnToHand)
                    return SelectEnemy(cards, min, max, true, false, true);
                if (hint == HintMsg.ToGrave)
                {
                    // SelectTarget may issue repeated SelectUnselect prompts.
                    // Finish after one, rather than spending the retained set.
                    if (min == 0 && _gateSearchTargets.ContainsKey(chainIndex))
                        return new List<ClientCard>();
                    IList<ClientCard> selected = TakeSelection(cards.Where(IsGateSearchTarget).Where(c =>
                        CanSearchTamayoriWithGate(c) || CanPreserveGateSetCard(c, false))
                        .OrderBy(c => CanSearchTamayoriWithGate(c) ? 0 : 1)
                        .ThenBy(c => CanPreserveGateSetCard(c, false) ? 0 : 1)
                        .ThenBy(c => c.IsTrap() ? 0 : 1)
                        .ThenByDescending(TrapPriority), min, max, 1);
                    if (selected == null)
                    {
                        if (cancelable)
                            return new List<ClientCard>();
                        // Once the server requires a mandatory response, obey
                        // its legal candidates even if an earlier safeguard
                        // became impossible. Do not return an invalid count.
                        selected = TakeSelection(cards.Where(c => c.Controller == 0 &&
                            c.IsFacedown()).OrderByDescending(TrapPriority), min, max, 1);
                    }
                    if (selected != null && selected.Count > 0)
                        _gateSearchTargets[chainIndex] = selected[0];
                    return selected;
                }
                if (hint == HintMsg.AddToHand && solving != null)
                {
                    ClientCard toSend = solving.Targets.FirstOrDefault();
                    if (toSend == null)
                        _gateSearchTargets.TryGetValue(chainIndex, out toSend);
                    _revealedAshtraRecruits.UnionWith(cards.Where(c =>
                        c.Location == CardLocation.Deck && c.IsCode(AshtraNonTuners)).Select(c => c.Id));
                    bool wantTamayori = !Bot.HasInHand(CardId.Tamayori) &&
                        CanNormalSummonTamayori(toSend);
                    bool wantMikumari = toSend != null && CanSearchMikumariWithGate(toSend, false);
                    // SelectSubGroup requires different names. Already selected
                    // names are tracked in the engine's unselectable group.
                    return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) ?
                        (wantTamayori ? -2 : SearchPriority(c) + 5) :
                        wantMikumari && c.IsCode(CardId.MikumariTheBanisherAshtra) ? -1 : SearchPriority(c))
                        .GroupBy(c => c.CurrentCode)
                        .Select(g => g.First()), min, max, min);
                }
            }
            if (id == CardId.AshtrayaMikumariNoMikoto && hint == HintMsg.ToGrave)
            {
                if (cards.All(c => c.Location == CardLocation.Deck))
                    return TakeSelection(cards.OrderBy(c => CanMillAshtraCard(c.Id) ? 0 : 1)
                        .ThenBy(c => c.IsCode(CardId.Tamayori) &&
                        !Bot.HasInGraveyard(CardId.Tamayori) && Bot.GetCardCountInDeck(c.Id) > 1 ? 0 :
                        IsAshtraTrap(c) ? 1 : c.IsCode(CardId.AshtrashenGateToTheWorldsBeyond) ? 2 : 3)
                        .ThenBy(TrapPriority), min, max, 1);
                // Even if every enemy is already reserved, an enemy is still
                // better than our own card for this mandatory field selection.
                IList<ClientCard> enemy = TakeSelection(cards.Where(c => c.Controller == 1)
                    .OrderBy(c => IsRemovalReserved(c, chainIndex) ? 1 : 0).ThenBy(ThreatPriority)
                    .ThenByDescending(c => c.GetDefensePower()), min, max, 1);
                if (enemy != null)
                    return enemy;
                return TakeSelection(cards.OrderBy(c => c.IsTrap() && c.IsFacedown() ? 0 :
                    c.IsCode(CardId.AshtrayaMikumariNoMikoto) ? 3 : 2)
                    .ThenByDescending(TrapPriority), min, max, 1);
            }
            if (id == CardId.AshtrajaSusanoo)
            {
                if (hint == HintMsg.Remove && solving != null)
                {
                    SusanooRemovalPlan plan = _susanooRemoval != null && _susanooRemoval.Link == chainIndex
                        ? _susanooRemoval : null;
                    int remaining = plan != null
                        ? (plan.Paid > 0 ? plan.Paid : plan.SelectedCosts.Count) - plan.Removed : min;
                    if (min == 0 && remaining <= 0)
                        return new List<ClientCard>();
                    // Pay for opponents, not our own cards. If they leave after
                    // payment, a mandatory exact-count prompt still needs a
                    // legal least-damaging fallback; we cannot undo the cost.
                    IList<ClientCard> selected = TakeSelection(OrderedEnemyCards(cards, false, true, chainIndex)
                        .Concat(cards.Where(c => c.Controller == 1).OrderBy(ThreatPriority))
                        .Concat(cards.Where(c => c.Controller == 0).OrderBy(MaterialPriority)),
                        min, max, Math.Max(min, remaining));
                    if (selected != null && plan != null)
                        plan.Removed += selected.Count;
                    return selected;
                }
                int recoveryIndex = solving != null ? Duel.SolvingChainIndex : Duel.CurrentChain.Count;
                if (hint == HintMsg.OperateCard)
                {
                    List<ClientCard> previous;
                    if (!_susanooRecoveryTargets.TryGetValue(recoveryIndex, out previous))
                    {
                        previous = new List<ClientCard>();
                        _susanooRecoveryTargets[recoveryIndex] = previous;
                    }
                    int desired = CanReleaseSusanooForRecovery(solving != null ?
                        solving.RelatedCard : activating) ? 2 : 1;
                    if (min == 0 && previous.Count >= desired)
                        return new List<ClientCard>();
                    IList<ClientCard> selected = TakeSelection(cards.Where(c => !previous.Contains(c))
                        .OrderBy(SusanooRecoveryPriority), min, max, Math.Max(0, desired - previous.Count));
                    if (selected != null)
                        previous.AddRange(selected);
                    return selected;
                }
                if (hint == HintMsg.Set)
                {
                    List<ClientCard> previous;
                    if (!_susanooRecoverySets.TryGetValue(recoveryIndex, out previous))
                    {
                        previous = new List<ClientCard>();
                        _susanooRecoverySets[recoveryIndex] = previous;
                    }
                    // Return monsters to hand rather than setting them without
                    // their summon triggers, or giving Maxx C a needless draw.
                    int free = Math.Max(0, 5 - Bot.GetSpellCountWithoutField() - previous.Count);
                    IList<ClientCard> selected = TakeSelection(cards.Where(c => c.IsTrap() &&
                        !previous.Contains(c)).OrderBy(SusanooRecoveryPriority), min, max, Math.Min(free, max));
                    if (free == 0 && min == 0)
                        return new List<ClientCard>();
                    if (selected != null)
                        previous.AddRange(selected);
                    return selected ?? (min == 0 ? new List<ClientCard>() : null);
                }
            }
            if (id == CardId.EkhajarDescendantDragonOfTheIceBarrier)
            {
                if (hint == HintMsg.Discard || hint == HintMsg.Remove && solving == null)
                    return TakeSelection(cards.OrderBy(c => EkhajarCostPriority(c, hint == HintMsg.Discard))
                        .ThenByDescending(TrapPriority), min, max, 1);
                if (hint == HintMsg.Remove || hint == HintMsg.ReturnToHand)
                {
                    IEnumerable<ClientCard> preferred = hint == HintMsg.ReturnToHand ?
                        cards.Where(c => EkhajarTargetPriority(c, chainIndex) < 100)
                            .OrderBy(c => EkhajarTargetPriority(c, chainIndex)) :
                        OrderedEnemyCards(cards, false, true, chainIndex)
                            .OrderBy(c => EkhajarTargetPriority(c, chainIndex));
                    IList<ClientCard> selected = TakeSelection(preferred.Concat(cards.Where(c =>
                        c.Controller == 1).OrderBy(ThreatPriority)), min, max, min);
                    if (selected != null)
                        _reservedRemoval[Duel.SolvingChainIndex] = selected.Where(c => c.Controller == 1).ToList();
                    return selected;
                }
            }
            if (id == CardId.BaronneDeFleur && hint == HintMsg.Destroy)
                return SelectEnemy(cards, min, max, true, true, true);
            if (id == CardId.AshtrasHowl && hint == HintMsg.Destroy)
            {
                // Reapply the value filter at the actual target prompt. If an
                // already-accepted activation now forces a selection, obey its
                // minimum rather than returning an illegal empty response.
                IList<ClientCard> selected = TakeSelection(
                    OrderedEnemyCards(cards, true, false).OrderBy(c => IsWorthHowlDestroying(c) ? 0 : 1),
                    min, max, 1);
                if (selected != null)
                    _reservedRemoval[Duel.CurrentChain.Count] = selected.ToList();
                return selected;
            }
            if (id == CardId.InfiniteImpermanence)
            {
                // Prefer the immediately preceding field effect, not another
                // monster with a higher ATK elsewhere on the board.
                ChainInfo previous = Duel.CurrentChainInfo.Count > 1 ?
                    Duel.CurrentChainInfo[Duel.CurrentChainInfo.Count - 2] : null;
                ClientCard target = previous != null ? previous.RelatedCard : null;
                IList<ClientCard> selected = TakeSelection(OrderedEnemyCards(cards.Where(c =>
                    !c.IsDisabled()), true, false).OrderBy(c => c == target ? 0 : 1),
                    min, max, 1);
                if (selected != null)
                    _reservedRemoval[Duel.CurrentChain.Count] = selected.ToList();
                return selected;
            }
            if (id == CardId.SolemnAccusation && hint == HintMsg.Confirm)
                return TakeSelection(cards.OrderByDescending(TrapPriority), min, max, 1);
            if (hint == HintMsg.SpSummon && (id == CardId.AshtrasWeb || id == CardId.BaronneDeFleur))
                return TakeSelection(cards.OrderBy(c => c.IsCode(CardId.Tamayori) && CanUseTamayoriStarter()
                    ? 0 : IsAshtraMonster(c) ? 1 : 2)
                    .ThenBy(SearchPriority).ThenByDescending(c => c.Attack), min, max, 1);
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override int OnSelectOption(IList<int> options)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            ClientCard activating = Duel.GetCurrentChainCard();
            int chainIndex = solving != null ? Duel.SolvingChainIndex : Duel.CurrentChain.Count;
            // Branch options can precede MSG_CHAINING. Their card-specific
            // descriptions identify the prompt without a stale Card context.
            foreach (int trapId in AshtraTraps)
            {
                int tuner = options.IndexOf(Util.GetStringId(trapId, 1));
                int other = options.IndexOf(Util.GetStringId(trapId, 2));
                if (tuner < 0 && other < 0)
                    continue;
                bool appended = solving != null || activating != null && activating.IsCode(trapId);
                int optionLink = appended ? chainIndex : chainIndex + 1;
                if (trapId == CardId.AshtrasHowl && _pendingHowlChainIndex != 0)
                    optionLink = _pendingHowlChainIndex;
                if (trapId == CardId.AshtrasWeb && _pendingWebChainIndex != 0)
                    optionLink = _pendingWebChainIndex;

                int preferred;
                if (trapId == CardId.AshtrasDomain)
                {
                    ChainInfo previous = Duel.CurrentChainInfo.ElementAtOrDefault(optionLink - 2);
                    preferred = CanUseDomainNegate(previous, optionLink) ? 2 : 1;
                }
                else if (trapId == CardId.AshtrasWeb && !CanUseWebRevival())
                    preferred = 1;
                else if (!_plannedTrapOptions.TryGetValue(optionLink, out preferred))
                    preferred = trapId == CardId.AshtrasWeb ?
                        (Bot.GetMonsterCount() == 0 || Duel.Phase == DuelPhase.End ? 2 : 1) :
                        (Enemy.GetMonsters().Any(IsWorthHowlDestroying) ? 2 : 1);
                int selected = preferred == 2 && other >= 0 || tuner < 0 ? other : tuner;
                _plannedTrapOptions[optionLink] = selected == other ? 2 : 1;
                return selected;
            }
            int cheaperSolemn = options.IndexOf(Util.GetStringId(CardId.SolemnAccusation, 1));
            if (cheaperSolemn >= 0)
                return cheaperSolemn;
            int id = solving != null ? solving.ActivateId : activating != null ? activating.Id : 0;
            int player = solving != null ? solving.ActivatePlayer : activating != null ? activating.Controller : -1;
            if (player != 0)
                return base.OnSelectOption(options);
            int desired = -1;
            if (id == CardId.YoaThePlagueAshtra)
            {
                ClientCard target = solving != null ? solving.Targets.FirstOrDefault() : null;
                desired = Util.GetStringId(id, (target ?? _yoaLevelRaiseTarget)?.Controller == 0 ? 3 : 4);
            }
            if (id == CardId.Yamime)
                desired = HasSpaceForAshtraEffectSet() ? 1153 : 1190;
            if (id == CardId.KillerTuneB2B && solving != null)
            {
                ClientCard tuner = solving.Targets.FirstOrDefault();
                bool summon = tuner != null && !StopExtraSummons() &&
                    (IsSynchroCard(tuner) || tuner.IsCode(CardId.Tamayori) &&
                        Bot.GetMonstersInMainZone().Count < 4 && CanUseTamayoriStarter() ||
                        HasUsefulSynchro(tuner, null, tuner));
                desired = summon ? 1152 : 1190;
            }
            if (id == CardId.GoldenCloudBeastMalong)
            {
                ClientCard source = solving != null ? solving.RelatedCard : activating;
                bool increase = source != null && Bot.GetMonsters().Any(c => c != source && c.IsFaceup() &&
                    !c.IsTuner() && Bot.ExtraDeck.Any(e => IsSynchroCard(e) &&
                        SynchroLevel(e) == c.Level + source.Level + 1));
                desired = Util.GetStringId(id, increase ? 2 : 3);
            }
            if (id == CardId.AshtrajaSusanoo)
            {
                List<ClientCard> targets;
                if (!_susanooRecoveryTargets.TryGetValue(chainIndex, out targets) && solving != null)
                    targets = solving.Targets.ToList();
                bool recoverMonster = targets != null && targets.Any(c =>
                    (c.Location == CardLocation.Grave || c.Location == CardLocation.Removed) && c.IsMonster());
                desired = !recoverMonster && Bot.GetSpellCountWithoutField() < 5 ? 1153 : 1190;
            }
            int index = options.IndexOf(desired);
            if (index >= 0)
                return index;
            return base.OnSelectOption(options);
        }

        public override bool OnSelectYesNo(int desc)
        {
            if (desc == Util.GetStringId(CardId.WhiteForest, 3))
                return CanAddFromDeck() && Bot.HasInDeck(CardId.WhiteForestFiend);
            if (desc == Util.GetStringId(CardId.Tamayori, 2))
                return ShouldSetMonsterWithTamayori();
            if (desc == Util.GetStringId(CardId.Yamime, 2))
                return UnreservedSynchroTargets(false, Duel.SolvingChainIndex).Any();
            if (desc == Util.GetStringId(CardId.DiabellzeOfTheWhiteForest, 3))
                return !IsRemovalReservedOnAllEnemies();
            if (desc == Util.GetStringId(CardId.EkhajarDescendantDragonOfTheIceBarrier, 3))
            {
                // The hand branch is RANDOM, never inspect hidden hand IDs.
                // Choose visible threats first; otherwise take the random card.
                return Enemy.Hand.Count > 0 && !Enemy.GetMonsters().Concat(Enemy.GetSpells())
                    .Concat(Enemy.Graveyard).Any(c => EkhajarTargetPriority(c, Duel.SolvingChainIndex) < 100);
            }
            if (desc == Util.GetStringId(CardId.AshtrasDomain, 3) ||
                desc == Util.GetStringId(CardId.AshtrasWeb, 3) ||
                desc == Util.GetStringId(CardId.AshtrasHowl, 3))
            {
                ClientCard trap = Duel.GetCurrentSolvingChainInfo()?.RelatedCard;
                return !StopExtraSummons() && trap != null && trap.Location == CardLocation.MonsterZone &&
                    IsAshtraTrap(trap) && Bot.ExtraDeck.Any(c => IsSynchroCard(c) &&
                        FindSynchroMaterialsFor(c, null, null, trap, null, true) != null);
            }
            if (desc == Util.GetStringId(CardId.KillerTuneB2B, 1))
                return !StopExtraSummons() && HasUsefulSynchro();
            return base.OnSelectYesNo(desc);
        }

        public override int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            if (player == 0 && location == CardLocation.MonsterZone)
            {
                if ((available & (1 << 5)) != 0)
                    return 1 << 5;
                if ((available & (1 << 6)) != 0)
                    return 1 << 6;
            }
            return base.OnSelectPlace(cardId, player, location, available);
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (positions.Contains(CardPosition.FaceUpDefence) && solving != null &&
                solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.PhantasmalWhiteForest) &&
                PendingOpponentEffects().Any(info => info.IsActivateCode(_CardId.LightningStorm) &&
                    info.HasAnnounce(Util.GetStringId(_CardId.LightningStorm, 0))))
                return CardPosition.FaceUpDefence;
            CardPosition preferred = AshtraTraps.Contains(cardId) ||
                cardId == CardId.Tamayori || cardId == CardId.SaintAzamina ||
                Duel.Player == 1 && cardId == CardId.Yamime
                ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack;
            return positions.Contains(preferred) ? preferred : base.OnSelectPosition(cardId, positions);
        }
    }
}
