using System.Linq;
using System.Collections.Generic;
using System.Threading;
using WindBot.Game.AI;
using WindBot.Game.AI.Enums;
using YGOSharp.OCGWrapper;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game
{
    public enum DeckError
    {
        File, // Deck file not found or unreadable
        Oversized, // Deck exceeds the standard size limits, do not block execution
        Card, // Specific card error
        Illegal, // Other server-side deck error
    }

    public class GameAI
    {
        public GameClient Game { get; private set; }
        public Duel Duel { get; private set; }
        public Executor Executor { get; set; }

        private DuelLogger Log { get { return Game.Log; } }
        private Dialogs _dialogs;

        // record activated count to prevent infinite actions
        private Dictionary<int, int> _activatedCards;

        private bool _selectingPendulumSummon;

        private ClientCard _pendingAttacker;
        private ClientCard _pendingAttackTarget;
        private ISet<ClientCard> _attackersWithInvalidPreselectedTarget = new HashSet<ClientCard>();

        public GameAI(GameClient game, Duel duel)
        {
            Game = game;
            Duel = duel;

            _dialogs = new Dialogs(game);
            _activatedCards = new Dictionary<int, int>();
        }

        private void CheckSurrender()
        {
            foreach (CardExecutor exec in Executor.Executors)
            {
                if (exec.Type == ExecutorType.Surrender && exec.Func())
                {
                    Log?.Event("decision", new { action = "surrender", rule = Log.Number(exec) }, "Surrender");
                    _dialogs.SendSurrender();
                    Game.Surrender();
                }
            }
        }

        /// <summary>
        /// Called when the AI got the error message.
        /// </summary>
        public void OnRetry()
        {
            _dialogs.SendSorry();
        }

        public void OnDeckError(DeckError error, string card = null)
        {
            _dialogs.SendDeckSorry(error, card);
            if (error == DeckError.Oversized)
                return;

            Thread.Sleep(1000);
            _dialogs.SendSurrender();
            Game.Connection.Close();
        }

        /// <summary>
        /// Called when the AI join the game.
        /// </summary>
        public void OnJoinGame()
        {
            _dialogs.SendWelcome();
        }

        /// <summary>
        /// Called when the duel starts.
        /// </summary>
        public void OnStart()
        {
            _dialogs.SendDuelStart();
        }

        /// <summary>
        /// Customized called when the AI do something in a duel.
        /// </summary>
        public void SendCustomChat(int index, params object[] opts)
        {
            _dialogs.SendCustomChat(index, opts);
        }

        /// <summary>
        /// Called when the AI do the rock-paper-scissors.
        /// </summary>
        /// <returns>1 for Scissors, 2 for Rock, 3 for Paper.</returns>
        public int OnRockPaperScissors()
        {
            return Executor.OnRockPaperScissors();
        }

        /// <summary>
        /// Called when the AI won the rock-paper-scissors.
        /// </summary>
        /// <returns>True if the AI should begin first, false otherwise.</returns>
        public bool OnSelectHand()
        {
            return Game.GoFirst || Executor.OnSelectHand();
        }

        /// <summary>
        /// Called when any player draw card.
        /// </summary>
        public void OnDraw(int player)
        {
            Executor.OnDraw(player);
        }

        /// <summary>
        /// Called when it's a new turn.
        /// </summary>
        public void OnNewTurn()
        {
            _activatedCards.Clear();
            Executor.OnNewTurn();
        }

        /// <summary>
        /// Called when it's a new phase.
        /// </summary>
        public void OnNewPhase()
        {
            ResetPhaseSelections(Game.CurrentSTOCMessage);
            if (Duel.Player == 0 && Duel.Phase == DuelPhase.Draw)
            {
                _dialogs.SendNewTurn();
            }
            Executor.OnNewPhase();
            CheckSurrender();
        }

        public void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            Executor.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
        }

        /// <summary>
        /// Called when a card's battle position changes without leaving its zone.
        /// </summary>
        public void OnPosChange(ClientCard card, int previousPosition, int currentPosition)
        {
            Executor.OnPosChange(card, previousPosition, currentPosition);
        }

        /// <summary>
        /// Called when an attack has been declared and its battling monsters have been recorded.
        /// </summary>
        public void OnAttack(ClientCard attacker, bool direct)
        {
            // Direct attacks skip target selection, so the declaration confirms the preselection.
            bool used = direct && _pendingAttacker == attacker && _pendingAttackTarget == null;
            ClearPendingAttack(used ? "use" : "clear");
            _attackersWithInvalidPreselectedTarget.Clear();
        }

        private void ClearPendingAttack(string stage = "clear")
        {
            Log?.Consume("attack", stage);
            _pendingAttacker = null;
            _pendingAttackTarget = null;
        }

        /// <summary>
        /// Called when the AI got attack directly.
        /// </summary>
        public void OnDirectAttack(ClientCard card)
        {
            _dialogs.SendOnDirectAttack(card.Name);
            CheckSurrender();
        }

        /// <summary>
        /// Called when a chain is executed.
        /// </summary>
        /// <param name="card">Card who is chained.</param>
        /// <param name="player">Player who is currently chaining.</param>
        public void OnChaining(ClientCard card, int player)
        {
            Executor.OnChaining(player,card);
        }

        public void OnSummoning()
        {
            Executor.OnSummoning();
        }

        public void OnChainSolved(int chainIndex)
        {
            Executor.OnChainSolved(chainIndex);
        }

        /// <summary>
        /// Called when card is successfully special summoned.
        /// Used on monsters that can only special summoned once per turn.
        /// </summary>
        public void OnSpSummoned()
        {
            Executor.OnSpSummoned();
        }

        public void OnSpSummoning()
        {
            _selectingPendulumSummon = false;
            Executor.OnSpSummoning();
        }
        
        /// <summary>
        /// Called when a chain has been solved.
        /// </summary>
        public void OnChainEnd()
        {
            ClearSelections(Game.CurrentSTOCMessage);
            Executor.OnChainEnd();
            CheckSurrender();
        }

        internal void ResetPhaseSelections(string reason)
        {
            ClearPendingAttack();
            _attackersWithInvalidPreselectedTarget.Clear();
            ClearSelections(reason);
            _selectingPendulumSummon = false;
        }

        private void ClearSelections(string reason)
        {
            if (Log != null && (m_selector.Count > 0 || m_materialSelector != null || Log.Pending.Count > 0))
            {
                Log.Event("preselection", new { stage = "clear", pending = Log.Pending,
                    cards = m_selector.Select(c => c.SelectionId), material = m_materialSelector?.SelectionId, reason });
                Log.Pending.Clear();
            }
            m_selector.Clear();
            m_position.Clear();
            m_selector_pointer = -1;
            m_materialSelector = null;
            m_materialSelectorHint = 0;
            m_place = 0;
            m_option = -1;
            m_number = -1;
            m_announce = 0;
            m_yesno = -1;
            m_attributes.Clear();
            m_races.Clear();
        }

        /// <summary>
        /// Called when a PlayerHint message is received (e.g. effect description add/remove hints).
        /// </summary>
        /// <param name="player">Player index</param>
        /// <param name="hintType">Hint type, see PlayerHintType (DescAdd=6, DescRemove=7)</param>
        /// <param name="description">Effect description id (peffect->description)</param>
        public void OnPlayerHint(int player, int hintType, int description)
        {
            Executor.OnPlayerHint(player, hintType, description);
        }

        /// <summary>
        /// Called when a zone hint is received.
        /// </summary>
        /// <param name="player">Player index.</param>
        /// <param name="zone">Zone data (hinted zones, bit field).</param>
        public void OnHintZone(int player, int zone)
        {
            Executor.OnHintZone(player, zone);
        }

        /// <summary>
        /// Called when receiving annouce
        /// </summary>
        /// <param name="player">Player who announce.</param>
        /// <param name="data">Annouced info.</param>
        public void OnReceivingAnnouce(int player, int data)
        {
            Executor.OnReceivingAnnouce(player, data);
        }

        /// <summary>
        /// Called when the AI has to do something during the battle phase.
        /// </summary>
        /// <param name="battle">Informations about usable cards.</param>
        /// <returns>A new BattlePhaseAction containing the action to do.</returns>
        public BattlePhaseAction OnSelectBattleCmd(BattlePhase battle)
        {
            ClearPendingAttack();

            foreach (CardExecutor exec in Executor.Executors)
            {
                if (exec.Type == ExecutorType.GoToMainPhase2 && battle.CanMainPhaseTwo && Evaluate(exec)) // check if should enter main phase 2 directly
                {
                    return ToMainPhase2();
                }
                if (exec.Type == ExecutorType.GoToEndPhase && battle.CanEndPhase && Evaluate(exec)) // check if should enter end phase directly
                {
                    return ToEndPhase();
                }
                for (int i = 0; i < battle.ActivableCards.Count; ++i)
                {
                    ClientCard card = battle.ActivableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.Activate, battle.ActivableDescs[i], aiIndex: i))
                    {
                        _dialogs.SendChaining(card.Name);
                        return new BattlePhaseAction(BattlePhaseAction.BattleAction.Activate, battle.ActivableIndexes[i]);
                    }
                }
            }

            // Sort the attackers and defenders, make monster with higher battle power go first.
            List<ClientCard> attackers = battle.AttackableCards
                .Where(card => !_attackersWithInvalidPreselectedTarget.Contains(card))
                .ToList();
            attackers.Sort(CardContainer.CompareCardAttackPower);
            attackers.Reverse();

            List<ClientCard> defenders = new List<ClientCard>(Duel.Fields[1].GetMonsters());
            defenders.Sort(CardContainer.CompareDefensePower);
            defenders.Reverse();

            if (attackers.Count > 0)
            { // bad indent, just to reduce the diff

            // Let executor decide which card should attack first.
            ClientCard selected = Executor.OnSelectAttacker(attackers, defenders);
            if (selected != null && attackers.Contains(selected))
            {
                attackers.Remove(selected);
                attackers.Insert(0, selected);
            }

            // Check for the executor.
            BattlePhaseAction result = Executor.OnBattle(attackers, defenders);
            if (result != null)
            {
                if (Log != null) Log.Source = "callback";
                return result;
            }

            if (defenders.Count == 0)
            {
                // Attack with the monster with the lowest attack first
                ClientCard attacker = attackers[attackers.Count - 1];
                return Chosen(Attack(attacker, null), "default_attack");
            }
            else
            {
                for (int k = 0; k < attackers.Count; ++k)
                {
                    ClientCard attacker = attackers[k];
                    attacker.IsLastAttacker = (k == attackers.Count - 1);
                    result = Executor.OnSelectAttackTarget(attacker, defenders);
                    if (result != null)
                    {
                        if (Log != null) Log.Source = "callback";
                        return result;
                    }
                }
            }

            } // end of if (attackers.Count > 0)

            if (battle.CanMainPhaseTwo)
                return Chosen(ToMainPhase2(), "default_phase");
            if (battle.CanEndPhase)
                return Chosen(ToEndPhase(), "default_phase");

            Log?.Event("warning", new { detail = "No monster to attack, but can't leave battle phase." }, "No monster to attack, but can't leave battle phase.");
            BattlePhaseAction fallbackAction = Attack(battle.AttackableCards[0], (defenders.Count == 0) ? null : defenders[0]);
            ClearPendingAttack(); // A forced attack must not loop through cancellation.
            return Chosen(fallbackAction, "forced_fallback");
        }

        /// <summary>
        /// Called when the AI has to select one or more cards.
        /// </summary>
        /// <param name="cards">List of available cards.</param>
        /// <param name="min">Minimal quantity.</param>
        /// <param name="max">Maximal quantity.</param>
        /// <param name="hint">The hint message of the select.</param>
        /// <param name="cancelable">True if you can return an empty list.</param>
        /// <returns>A new list containing the selected cards.</returns>
        public IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            IList<ClientCard> result;

            // Check for the pendulum summon selection first.
            if (hint == HintMsg.SpSummon && _selectingPendulumSummon)
            {
                result = Executor.OnSelectPendulumSummon(cards, min, max);
                result = ValidateCardSelection(result, cards, min, max, cancelable);
                if (result != null)
                {
                    if (Log != null) Log.Source = "callback";
                    return result;
                }
            }

            // Attack target selection uses GameMessage.SelectCard.
            // Some scripts also use this HintMsg so check _pendingAttacker.
            if (hint == HintMsg.AttackTarget && _pendingAttacker != null)
            {
                ClientCard attacker = _pendingAttacker;
                if ((_pendingAttackTarget == null || !cards.Contains(_pendingAttackTarget)) && cards.Count > 0)
                {
                    // TODO: Avoid this by redefining the attack logic.
                    // The actual target list can be narrower than the visible field, especially after a replay.
                    ClearPendingAttack();
                    attacker.CanDirectAttack = false;
                    List<ClientCard> defenders = cards.ToList();
                    defenders.Sort(CardContainer.CompareDefensePower);
                    defenders.Reverse();
                    Executor.OnSelectAttackTarget(attacker, defenders);
                }
                if (_pendingAttackTarget != null && cards.Contains(_pendingAttackTarget))
                {
                    var target = new List<ClientCard> { _pendingAttackTarget };
                    ClearPendingAttack("use");
                    return Chosen(target, "attack_target");
                }
                ClearPendingAttack();
                if (cancelable)
                {
                    if (Duel.Fields[0].BattlingMonster != attacker)
                        _attackersWithInvalidPreselectedTarget.Add(attacker);
                    return Chosen(new List<ClientCard>(), "cancel_attack");
                }
            }

            // Check for the executor.
            result = Executor.OnSelectCard(cards, min, max, hint, cancelable);
            result = ValidateCardSelection(result, cards, min, max, cancelable);
            if (result != null)
            {
                if (Log != null) Log.Source = "callback";
                return result;
            }

            CardSelector selector = null;
            if (hint == HintMsg.FusionMaterial || hint == HintMsg.SynchroMaterial || hint == HintMsg.XyzMaterial || hint == HintMsg.LinkMaterial)
            {
                if (m_materialSelector != null)
                {
                    selector = m_materialSelector;
                }
                else
                {
                    if (hint == HintMsg.FusionMaterial)
                        result = Executor.OnSelectFusionMaterial(cards, min, max);
                    if (hint == HintMsg.SynchroMaterial)
                        result = Executor.OnSelectSynchroMaterial(cards, new List<ClientCard>(), 0, min, max);
                    if (hint == HintMsg.XyzMaterial)
                        result = Executor.OnSelectXyzMaterial(cards, min, max);
                    if (hint == HintMsg.LinkMaterial)
                        result = Executor.OnSelectLinkMaterial(cards, min, max);

                    result = ValidateCardSelection(result, cards, min, max, cancelable);
                    if (result != null)
                    {
                        if (Log != null) Log.Source = "callback";
                        return result;
                    }

                    // Update the next selector.
                    selector = GetSelectedCards();
                }
            }
            else
            {
                if (m_materialSelector != null && hint == m_materialSelectorHint)
                {
                    selector = m_materialSelector;
                }
                else
                {
                    // Update the next selector.
                    selector = GetSelectedCards();
                }
            }

            // If we selected a card, use this card.
            if (selector != null)
            {
                if (Log != null) Log.Source = "preselected";
                return selector.Select(cards, min, max, hint);
            }
            if (Log != null) Log.Source = "default";

            if (hint == HintMsg.AttackTarget && cancelable)
                Log?.Event("warning", new { detail = "Attack target selection not covered by _pendingAttacker." }, "Attack target selection not covered by _pendingAttacker.");

            if (min == 0 || cards.Count < min)
                return new List<ClientCard>();
            return OrderFallbackCards(cards, hint).Take(min).ToList();
        }

        /// <summary>
        /// Orders candidates for fallback selection when no cards were preselected or too few matched.
        /// Apply this ordering only after matching preselected cards so it cannot change which copies match.
        /// </summary>
        /// <param name="cards">Candidates in their original order.</param>
        /// <param name="hint">The selection hint used to prioritize candidates by controller and location.</param>
        /// <returns>All candidates in priority order. Ties and unhandled hints preserve the original order.</returns>
        internal static IEnumerable<ClientCard> OrderFallbackCards(IEnumerable<ClientCard> cards, int hint)
        {
            switch (hint)
            {
                case HintMsg.Destroy:
                case HintMsg.Disable:
                case HintMsg.Remove:
                case HintMsg.ToGrave:
                case HintMsg.ToDeck:
                case HintMsg.ReturnToHand:
                case HintMsg.Release:
                case HintMsg.FusionMaterial:
                case HintMsg.SynchroMaterial:
                case HintMsg.XyzMaterial:
                case HintMsg.LinkMaterial:
                    return cards.OrderByDescending(card => card.Controller == 1 && card.IsOnField());
                case HintMsg.SpSummon:
                case HintMsg.AddToHand:
                    return cards.OrderByDescending(card => card.Location == CardLocation.Deck);
                default:
                    return cards;
            }
        }

        /// <summary>
        /// Validates the card selection returned by the executor. Ensures the selection meets the required constraints.
        /// </summary>
        /// <param name="selected">List of selected cards.</param>
        /// <param name="cards">List of activable cards.</param>
        /// <param name="min">Minimum number of cards that must be selected.</param>
        /// <param name="max">Maximum number of cards that can be selected.</param>
        /// <param name="cancelable">
        /// Indicates if the selection can be canceled.
        /// When min is nonzero, true allows an empty selection to finish or cancel the selection process.
        /// When min is zero, both true and false allow an empty selection, which usually means finishing the selection process.
        /// </param>
        /// <returns>Validated list of selected cards or null if invalid.</returns>
        private IList<ClientCard> ValidateCardSelection(IList<ClientCard> selected, IList<ClientCard> cards, int min, int max, bool cancelable)
        {
            if (selected == null)
                return null;

            bool validCount = selected.Count >= min && selected.Count <= max;
            if (cancelable && selected.Count == 0)
                validCount = true;

            if (!validCount || selected.Distinct().Count() != selected.Count || selected.Any(card => card == null || !cards.Contains(card)))
            {
                Log?.Event("warning", new { code = "INVALID_SELECTION", selected }, "Invalid selection");
                Logger.WriteErrorLine("Invalid card selection returned by executor, using default selection.");
                return null;
            }

            return selected;
        }

        /// <summary>
        /// Called when the AI can chain (activate) a card.
        /// </summary>
        /// <param name="cards">List of activable cards.</param>
        /// <param name="descs">List of effect descriptions.</param>
        /// <param name="forced">You can't return -1 if this param is true.</param>
        /// <param name="timing">Current hint timing</param>
        /// <returns>Index of the activated card or -1.</returns>
        public int OnSelectChain(IList<ClientCard> cards, IList<int> descs, IList<bool> forces, int timing = -1)
        {
            Executor.OnSelectChain(cards);
            foreach (CardExecutor exec in Executor.Executors)
            {
                for (int i = 0; i < cards.Count; ++i)
                {
                    ClientCard card = cards[i];
                    if (ShouldExecute(exec, card, ExecutorType.Activate, descs[i], timing, i))
                    {
                        _dialogs.SendChaining(card.Name);
                        return i;
                    }
                }
            }
            for (int i = 0; i < forces.Count; ++i)
            {
                if (forces[i])
                {
                    // If the card is forced, we have to activate it.
                    _dialogs.SendChaining(cards[i].Name);
                    if (Log != null) Log.Source = "forced_fallback";
                    return i;
                }
            }
            if (Log != null && !Log.HasChecks) Log.Source = "no_matching_rule";
            // Don't do anything.
            return -1;
        }
        
        /// <summary>
        /// Called when the AI has to use one or more counters.
        /// </summary>
        /// <param name="type">Type of counter to use.</param>
        /// <param name="quantity">Quantity of counter to select.</param>
        /// <param name="cards">List of available cards.</param>
        /// <param name="counters">List of available counters.</param>
        /// <returns>List of used counters.</returns>
        public IList<int> OnSelectCounter(int type, int quantity, IList<ClientCard> cards, IList<int> counters)
        {
            // Always select the first available counters.
            int[] used = new int[counters.Count];
            int i = 0;
            while (quantity > 0)
            {
                if (counters[i] >= quantity)
                {
                    used[i] = quantity;
                    quantity = 0;
                }
                else
                {
                    used[i] = counters[i];
                    quantity -= counters[i];
                }
                i++;
            }
            return used;
        }

        /// <summary>
        /// Called when the AI has to sort cards.
        /// </summary>
        /// <param name="cards">Cards to sort.</param>
        /// <returns>List of sorted cards.</returns>
        public IList<ClientCard> OnCardSorting(IList<ClientCard> cards)
        {
            IList<ClientCard> result = Executor.OnCardSorting(cards);
            if (result != null)
                return Chosen(result, "callback");
            return Chosen(cards.ToList(), "default");
        }

        /// <summary>
        /// Called when the AI has to choose to activate or not an effect.
        /// </summary>
        /// <param name="card">Card to activate.</param>
        /// <returns>True for yes, false for no.</returns>
        public bool OnSelectEffectYn(ClientCard card, int desc)
        {
            foreach (CardExecutor exec in Executor.Executors)
            {
                if (ShouldExecute(exec, card, ExecutorType.Activate, desc, aiIndex: 0))
                    return true;
            }
            if (Log != null && !Log.HasChecks) Log.Source = "no_matching_rule";
            return false;
        }

        /// <summary>
        /// Called when the AI has to do something during the main phase.
        /// </summary>
        /// <param name="main">A lot of informations about the available actions.</param>
        /// <returns>A new MainPhaseAction containing the action to do.</returns>
        public MainPhaseAction OnSelectIdleCmd(MainPhase main)
        {
            _selectingPendulumSummon = false;
            CheckSurrender();
            foreach (CardExecutor exec in Executor.Executors)
            {
                if (exec.Type == ExecutorType.GoToEndPhase && main.CanEndPhase && Evaluate(exec)) // check if should enter end phase directly
                {
                    _dialogs.SendEndTurn();
                    return new MainPhaseAction(MainPhaseAction.MainAction.ToEndPhase);
                }
                if (exec.Type==ExecutorType.GoToBattlePhase && main.CanBattlePhase && Evaluate(exec)) // check if should enter battle phase directly
                {
                    return new MainPhaseAction(MainPhaseAction.MainAction.ToBattlePhase);
                }
                // NOTICE: GoToBattlePhase and GoToEndPhase has no "card" can be accessed to ShouldExecute(), so instead use exec.Func() to check ...
                // enter end phase and enter battle pahse is in higher priority. 

                for (int i = 0; i < main.ActivableCards.Count; ++i)
                {
                    ClientCard card = main.ActivableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.Activate, main.ActivableDescs[i], aiIndex: i))
                    {
                        _dialogs.SendActivate(card.Name);
                        return new MainPhaseAction(MainPhaseAction.MainAction.Activate, main.ActivableIndexes[i]);
                    }
                }
                for (int i = 0; i < main.MonsterSetableCards.Count; ++i)
                {
                    ClientCard card = main.MonsterSetableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.MonsterSet, aiIndex: i))
                    {
                        _dialogs.SendSetMonster();
                        return new MainPhaseAction(MainPhaseAction.MainAction.SetMonster, card.ActionIndex);
                    }
                }
                for (int i = 0; i < main.ReposableCards.Count; ++i)
                {
                    ClientCard card = main.ReposableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.Repos, aiIndex: i))
                        return new MainPhaseAction(MainPhaseAction.MainAction.Repos, card.ActionIndex);
                }
                for (int i = 0; i < main.SpecialSummonableCards.Count; ++i)
                {
                    ClientCard card = main.SpecialSummonableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.SpSummon, aiIndex: i))
                    {
                        ClientCard leftScale = Executor.Util.GetPZone(0, 0);
                        ClientCard rightScale = Executor.Util.GetPZone(0, 1);
                        _selectingPendulumSummon = card.HasType(CardType.Pendulum)
                            && (card == leftScale || card == rightScale);
                        if (!_selectingPendulumSummon)
                            _dialogs.SendSummon(card.Name);
                        return new MainPhaseAction(MainPhaseAction.MainAction.SpSummon, card.ActionIndex);
                    }
                }
                for (int i = 0; i < main.SummonableCards.Count; ++i)
                {
                    ClientCard card = main.SummonableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.Summon, aiIndex: i))
                    {
                        _dialogs.SendSummon(card.Name);
                        return new MainPhaseAction(MainPhaseAction.MainAction.Summon, card.ActionIndex);
                    }
                    if (ShouldExecute(exec, card, ExecutorType.SummonOrSet, aiIndex: i))
                    {
                        if (main.MonsterSetableCards.Contains(card) && Executor.OnSelectMonsterSummonOrSet(card))
                        {
                            _dialogs.SendSetMonster();
                            return new MainPhaseAction(MainPhaseAction.MainAction.SetMonster, card.ActionIndex);
                        }
                        _dialogs.SendSummon(card.Name);
                        return new MainPhaseAction(MainPhaseAction.MainAction.Summon, card.ActionIndex);
                    }
                }
                for (int i = 0; i < main.SpellSetableCards.Count; ++i)
                {
                    ClientCard card = main.SpellSetableCards[i];
                    if (ShouldExecute(exec, card, ExecutorType.SpellSet, aiIndex: i))
                        return new MainPhaseAction(MainPhaseAction.MainAction.SetSpell, card.ActionIndex);
                }
            }

            if (Log != null) Log.Source = "default_phase";
            if (main.CanBattlePhase && (Duel.Fields[0].HasAttackingMonster() || !main.CanEndPhase))
                return new MainPhaseAction(MainPhaseAction.MainAction.ToBattlePhase);

            _dialogs.SendEndTurn();
            return new MainPhaseAction(MainPhaseAction.MainAction.ToEndPhase); 
        }

        /// <summary>
        /// Called when the AI has to select an option.
        /// </summary>
        /// <param name="options">List of available options.</param>
        /// <returns>Index of the selected option.</returns>
        public int OnSelectOption(IList<int> options)
        {
            int selectorSelected = m_option;
            Log?.Consume("option");
            m_option = -1;

            int result = Executor.OnSelectOption(options);
            if (result >= 0 && result < options.Count)
                return Chosen(result, "callback");

            if (selectorSelected >= 0 && selectorSelected < options.Count)
                return Chosen(selectorSelected, "preselected");

            return Chosen(0, "default");
        }

        public uint OnSelectPlace(int cardId, int count, uint available)
        {
            if (count > 1)
            {
                m_place = 0;
                Log?.Consume("place", "discard", "multi_zone");
                return OnSelectDisfield(cardId, count, available);
            }

            int player;
            CardLocation location;
            int filter;
            if ((available & 0x7fu) != 0)
            {
                player = 0;
                location = CardLocation.MonsterZone;
                filter = (int)(available & (uint)Zones.MonsterZones);
            }
            else if ((available & 0x1f00u) != 0)
            {
                player = 0;
                location = CardLocation.SpellZone;
                filter = (int)((available >> 8) & (uint)Zones.SpellZones);
            }
            else if ((available & 0x2000u) != 0)
            {
                player = 0;
                location = CardLocation.FieldZone;
                filter = Zones.FieldZone;
            }
            else if ((available & 0xc000u) != 0)
            {
                player = 0;
                location = CardLocation.PendulumZone;
                filter = (int)((available >> 14) & (uint)Zones.PendulumZones);
            }
            else if ((available & 0x7f0000u) != 0)
            {
                player = 1;
                location = CardLocation.MonsterZone;
                filter = (int)((available >> 16) & (uint)Zones.MonsterZones);
            }
            else if ((available & 0x1f000000u) != 0)
            {
                player = 1;
                location = CardLocation.SpellZone;
                filter = (int)((available >> 24) & (uint)Zones.SpellZones);
            }
            else if ((available & 0x20000000u) != 0)
            {
                player = 1;
                location = CardLocation.FieldZone;
                filter = Zones.FieldZone;
            }
            else
            {
                player = 1;
                location = CardLocation.PendulumZone;
                filter = (int)((available >> 30) & (uint)Zones.PendulumZones);
            }

            int selector_selected = m_place;
            Log?.Consume("place");
            m_place = 0;

            int executor_selected = Executor.OnSelectPlace(NamedCard.GetNonAltartCode(cardId), player, location, filter);

            if (Log != null)
                Log.Source = (executor_selected & filter) > 0 ? "callback" : (selector_selected & filter) > 0 ? "preselected" : "default";
            if ((executor_selected & filter) > 0)
                filter &= executor_selected;
            else if ((selector_selected & filter) > 0)
                filter &= selector_selected;

            // TODO: Some helpers for prefering linked zones or non-linked zones

            int sequence = 0;
            if (location != CardLocation.PendulumZone && location != CardLocation.FieldZone)
            {
                if ((filter & Zones.z2) != 0) sequence = 2;
                else if ((filter & Zones.z1) != 0) sequence = 1;
                else if ((filter & Zones.z3) != 0) sequence = 3;
                else if ((filter & Zones.z0) != 0) sequence = 0;
                else if ((filter & Zones.z4) != 0) sequence = 4;
                else if ((filter & Zones.z6) != 0) sequence = 6;
                else if ((filter & Zones.z5) != 0) sequence = 5;
            }
            else
            {
                location = CardLocation.SpellZone;
                if ((filter & Zones.FieldZone) != 0) sequence = 5;
                if ((filter & Zones.z0) != 0) sequence = 6;
                if ((filter & Zones.z1) != 0) sequence = 7;
            }
            return 1u << (player * 16 + (location == CardLocation.MonsterZone ? 0 : 8) + sequence);
        }

        public uint OnSelectDisfield(int hint, int count, uint available)
        {
            int required = System.Math.Max(1, count);
            uint original = Executor.OnSelectDisfield(hint, count, available);
            uint executorSelected = original & available;
            int executorSelectedCount = 0;
            for (uint pending = executorSelected; pending != 0; pending &= pending - 1u)
                ++executorSelectedCount;
            bool selectsMirroredExtraMonsterZones =
                (executorSelected & ((1u << 5) | (1u << 22))) == ((1u << 5) | (1u << 22))
                || (executorSelected & ((1u << 6) | (1u << 21))) == ((1u << 6) | (1u << 21));
            bool usable = executorSelectedCount == required && !selectsMirroredExtraMonsterZones;
            if (original != 0 && (!usable || original != executorSelected))
                Log?.Event("warning", new { code = "INVALID_SELECTION", source = "callback", callback = nameof(Executor.OnSelectDisfield),
                    selected = original, masked = executorSelected, required, selectsMirroredExtraMonsterZones }, "Invalid zone selection");
            if (usable)
                return Chosen(executorSelected, original == executorSelected ? "callback" : "fallback");

            // Select zones in central order, opponent's zones first.
            IList<uint> zones = new List<uint>();
            int[] monsterZoneOrder = { 2, 1, 3, 0, 4, 6, 5 };
            int[] spellZoneOrder = { 2, 1, 3, 0, 4 };
            foreach (int player in new[] { 1, 0 })
            {
                int offset = player * 16;
                foreach (int sequence in monsterZoneOrder)
                {
                    uint zone = 1u << (offset + sequence);
                    if ((available & zone) != 0)
                        zones.Add(zone);
                }
                foreach (int sequence in spellZoneOrder)
                {
                    uint zone = 1u << (offset + 8 + sequence);
                    if ((available & zone) != 0)
                        zones.Add(zone);
                }
            }
            foreach (int player in new[] { 0, 1 })
            {
                int offset = player * 16 + 8;
                foreach (int sequence in new[] { 5, 7, 6 })
                {
                    uint zone = 1u << (offset + sequence);
                    if ((available & zone) != 0)
                        zones.Add(zone);
                }
            }

            uint selected = 0;
            int remaining = required;
            foreach (uint zone in zones)
            {
                if (remaining == 0)
                    break;

                // Each extra monster zone has two protocol coordinates, but selecting both is invalid.
                if ((zone == (1u << 5) && (selected & (1u << 22)) != 0)
                    || (zone == (1u << 22) && (selected & (1u << 5)) != 0)
                    || (zone == (1u << 6) && (selected & (1u << 21)) != 0)
                    || (zone == (1u << 21) && (selected & (1u << 6)) != 0))
                    continue;

                selected |= zone;
                --remaining;
            }
            return Chosen(selected, original == 0 ? "default" : "fallback");
        }

        /// <summary>
        /// Called when the AI has to select a card position.
        /// </summary>
        /// <param name="cardId">Id of the card to position on the field.</param>
        /// <param name="positions">List of available positions.</param>
        /// <returns>Selected position.</returns>
        public CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            CardPosition executor_selected = Executor.OnSelectPosition(NamedCard.GetNonAltartCode(cardId), positions);

            bool hasPreference = m_position.Count > 0;
            CardPosition selector_selected = GetSelectedPosition();

            // Selects the selected position if available, the first available otherwise.
            if (positions.Contains(executor_selected))
                return Chosen(executor_selected, "callback");
            if (positions.Contains(selector_selected))
                return Chosen(selector_selected, hasPreference ? "preselected" : "default");

            return Chosen(positions[0], "default");
        }

        /// <summary>
        /// Called when the AI has to tribute for a synchro monster or ritual monster.
        /// </summary>
        /// <param name="cards">Available optional cards.</param>
        /// <param name="mandatoryCards">Cards that must be included.</param>
        /// <param name="sum">Result of the operation.</param>
        /// <param name="min">Minimum cards.</param>
        /// <param name="max">Maximum cards.</param>
        /// <param name="exactEqual">True for exact equality; false for the greater-than mode.</param>
        /// <returns></returns>
        public IList<ClientCard> OnSelectSum(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, int hint, bool exactEqual)
        {
            IList<ClientCard> selected = Executor.OnSelectSum(cards, mandatoryCards, sum, min, max,
                hint, exactEqual);
            if (IsValidSumSelection(selected, cards, mandatoryCards, sum, min, max, exactEqual))
                return Chosen(selected, "callback");
            if (selected != null)
                Log?.Event("warning", new { code = "INVALID_SELECTION", source = "callback",
                    callback = nameof(Executor.OnSelectSum), selected }, "Invalid sum selection");

            if (hint == HintMsg.Release || hint == HintMsg.SynchroMaterial)
            {
                CardSelector selector = m_materialSelector;
                string callback = null;
                if (selector != null)
                {
                    selected = selector.Select(cards, min, max, hint);
                }
                else if (hint == HintMsg.SynchroMaterial)
                {
                    callback = nameof(Executor.OnSelectSynchroMaterial);
                    selected = Executor.OnSelectSynchroMaterial(cards, mandatoryCards, sum, min, max);
                }
                else
                {
                    callback = nameof(Executor.OnSelectRitualTribute);
                    selected = Executor.OnSelectRitualTribute(cards, mandatoryCards, sum, min, max, exactEqual);
                }
                string source = selector == null ? "callback" : "preselected";
                if (IsValidSumSelection(selected, cards, mandatoryCards, sum, min, max, exactEqual))
                    return Chosen(selected, source);
                if (selected != null)
                    Log?.Event("warning", new { code = "INVALID_SELECTION", source, callback,
                        selectionId = selector?.SelectionId, selected }, "Invalid sum selection");
            }

            IList<ClientCard> orderedCards = new List<ClientCard>();
            if (selected != null)
            {
                foreach (ClientCard card in selected)
                {
                    if (card != null && cards.Contains(card) && !orderedCards.Contains(card))
                        orderedCards.Add(card);
                }
            }
            foreach (ClientCard card in OrderFallbackCards(cards, hint))
            {
                if (!orderedCards.Contains(card))
                    orderedCards.Add(card);
            }

            selected = FindSumSelection(orderedCards, mandatoryCards, sum, min, max, exactEqual);
            if (selected != null)
                return Chosen(selected, "default");

            Log?.Event("error", "Fail to select sum.");
            Logger.WriteErrorLine("Fail to select sum.");
            return Chosen(new List<ClientCard>(), "fallback");
        }

        private bool CanReachSum(IList<ClientCard> cards, int index, long currentSum, int min, int max)
        {
            if (currentSum > max)
                return false;
            if (index == cards.Count)
                return currentSum >= min && currentSum <= max;

            ClientCard card = cards[index];
            if (CanReachSum(cards, index + 1, currentSum + card.OpParam1, min, max))
                return true;
            return card.OpParam2 > 0 && card.OpParam2 != card.OpParam1
                && CanReachSum(cards, index + 1, currentSum + card.OpParam2, min, max);
        }

        private bool IsValidSumSelection(IList<ClientCard> selected, IList<ClientCard> cards,
            IList<ClientCard> mandatoryCards, int sum, int min, int max, bool exactEqual)
        {
            if (selected == null || selected.Distinct().Count() != selected.Count
                || selected.Any(card => card == null || !cards.Contains(card)))
                return false;

            if (exactEqual && (selected.Count < min || selected.Count > max))
                return false;

            IList<ClientCard> allSelected = mandatoryCards.Concat(selected).ToList();
            if (exactEqual)
                return CanReachSum(allSelected, 0, 0, sum, sum);

            // OCGCore's greater-than mode accepts only a minimal set: its maximum
            // possible sum reaches the target, but removing the smallest minimum
            // contribution would no longer reach it.
            if (allSelected.Count == 0)
                return sum <= 0;

            long minimumSum = 0;
            long maximumSum = 0;
            int smallestMinimum = int.MaxValue;
            foreach (ClientCard card in allSelected)
            {
                int minimum = card.OpParam2 > 0 ? System.Math.Min(card.OpParam1, card.OpParam2) : card.OpParam1;
                int maximum = System.Math.Max(card.OpParam1, card.OpParam2);
                minimumSum += minimum;
                maximumSum += maximum;
                smallestMinimum = System.Math.Min(smallestMinimum, minimum);
            }
            return IsValidGreaterSum(minimumSum, maximumSum, smallestMinimum, sum);
        }

        public IList<ClientCard> FindSumSelection(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, bool exactEqual)
        {
            if (!exactEqual)
            {
                long minimumSum = 0;
                long maximumSum = 0;
                int smallestMinimum = int.MaxValue;
                foreach (ClientCard card in mandatoryCards)
                {
                    int minimum = card.OpParam2 > 0 ? System.Math.Min(card.OpParam1, card.OpParam2) : card.OpParam1;
                    minimumSum += minimum;
                    maximumSum += System.Math.Max(card.OpParam1, card.OpParam2);
                    smallestMinimum = System.Math.Min(smallestMinimum, minimum);
                }

                IList<ClientCard> result = new List<ClientCard>();
                long[] remainingMaximums = new long[cards.Count + 1];
                for (int i = cards.Count - 1; i >= 0; --i)
                {
                    remainingMaximums[i] = remainingMaximums[i + 1]
                        + System.Math.Max(cards[i].OpParam1, cards[i].OpParam2);
                }
                return TrySelectGreaterSum(cards, remainingMaximums, sum, 0, minimumSum, maximumSum,
                    smallestMinimum, mandatoryCards.Count, result) ? result : null;
            }

            HashSet<long> mandatorySums = new HashSet<long> { 0 };
            foreach (ClientCard card in mandatoryCards)
            {
                HashSet<long> nextSums = new HashSet<long>();
                foreach (long current in mandatorySums)
                {
                    if (current + card.OpParam1 <= sum)
                        nextSums.Add(current + card.OpParam1);
                    if (card.OpParam2 > 0 && card.OpParam2 != card.OpParam1 && current + card.OpParam2 <= sum)
                        nextSums.Add(current + card.OpParam2);
                }
                mandatorySums = nextSums;
            }

            HashSet<long> optionalSums = new HashSet<long>(mandatorySums.Select(value => (long)sum - value));
            long maximumOptionalSum = optionalSums.Count > 0 ? optionalSums.Max() : -1;
            int maximumCount = System.Math.Min(max, cards.Count);
            for (int count = min; count <= maximumCount; ++count)
            {
                IList<ClientCard> result = new List<ClientCard>();
                var failed = new HashSet<System.Tuple<int, int, long>>();
                if (TrySelectCardsBySum(cards, optionalSums, maximumOptionalSum, 0, count, 0, result, failed))
                    return result;
            }
            return null;
        }

        private bool TrySelectCardsBySum(IList<ClientCard> cards, ISet<long> targetSums, long maximumTarget,
            int index, int remainingCount, long currentSum, IList<ClientCard> result,
            ISet<System.Tuple<int, int, long>> failed)
        {
            if (remainingCount == 0)
                return targetSums.Contains(currentSum);
            if (currentSum > maximumTarget || cards.Count - index < remainingCount)
                return false;

            var state = System.Tuple.Create(index, remainingCount, currentSum);
            if (failed.Contains(state))
                return false;

            ClientCard card = cards[index];
            result.Add(card);
            if (card.OpParam2 > 0 && card.OpParam2 != card.OpParam1
                && TrySelectCardsBySum(cards, targetSums, maximumTarget, index + 1, remainingCount - 1,
                    currentSum + card.OpParam2, result, failed))
                return true;
            if (TrySelectCardsBySum(cards, targetSums, maximumTarget, index + 1, remainingCount - 1,
                currentSum + card.OpParam1, result, failed))
                return true;
            result.RemoveAt(result.Count - 1);

            if (TrySelectCardsBySum(cards, targetSums, maximumTarget, index + 1, remainingCount, currentSum, result, failed))
                return true;

            failed.Add(state);
            return false;
        }

        private bool TrySelectGreaterSum(IList<ClientCard> cards, IList<long> remainingMaximums,
            int sum, int index, long minimumSum, long maximumSum, int smallestMinimum,
            int selectedCount, IList<ClientCard> result)
        {
            if (selectedCount > 0 && IsValidGreaterSum(minimumSum, maximumSum, smallestMinimum, sum))
                return true;
            if (selectedCount > 0 && minimumSum - smallestMinimum >= sum)
                return false;
            if (index >= cards.Count || maximumSum + remainingMaximums[index] < sum)
                return false;

            ClientCard card = cards[index];
            int minimum = card.OpParam2 > 0 ? System.Math.Min(card.OpParam1, card.OpParam2) : card.OpParam1;
            result.Add(card);
            if (TrySelectGreaterSum(cards, remainingMaximums, sum, index + 1, minimumSum + minimum,
                maximumSum + System.Math.Max(card.OpParam1, card.OpParam2),
                System.Math.Min(smallestMinimum, minimum), selectedCount + 1, result))
                return true;
            result.RemoveAt(result.Count - 1);

            return TrySelectGreaterSum(cards, remainingMaximums, sum, index + 1, minimumSum, maximumSum,
                smallestMinimum, selectedCount, result);
        }

        private bool IsValidGreaterSum(long minimumSum, long maximumSum, int smallestMinimum, int sum)
        {
            return maximumSum >= sum && minimumSum - smallestMinimum < sum;
        }

        /// <summary>
        /// Called when the AI has to tribute one or more cards.
        /// </summary>
        /// <param name="cards">List of available cards.</param>
        /// <param name="min">Minimum tribute value.</param>
        /// <param name="max">Maximum tribute value.</param>
        /// <param name="hint">The hint message of the select.</param>
        /// <param name="cancelable">True if you can return an empty list.</param>
        /// <returns>A new list containing the tributed cards.</returns>
        public IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            IList<ClientCard> selected = Executor.OnSelectTribute(cards, min, max, hint, cancelable);
            bool validCancellation = selected != null && cancelable && selected.Count == 0;
            bool validSelection = selected != null
                && selected.Distinct().Count() == selected.Count
                && selected.All(card => cards.Contains(card))
                && IsValidTributeSelection(selected, min, max);
            if (validCancellation || validSelection)
                return Chosen(selected, "callback");
            if (selected != null)
                Log?.Event("warning", new { code = "INVALID_SELECTION", selected }, "Invalid tribute selection");

            List<ClientCard> sorted = new List<ClientCard>();
            sorted.AddRange(cards);
            sorted.Sort(CardContainer.CompareCardAttack);

            if (Log != null) Log.Source = "default";
            IList<ClientCard> result = FindTributeSelection(sorted, min, max);
            if (result != null)
                return result;

            Log?.Event("error", "Fail to select tribute.");
            Logger.WriteErrorLine("Fail to select tribute.");
            return new List<ClientCard>();
        }

        public bool IsValidTributeSelection(IList<ClientCard> selected, int min, int max)
        {
            return selected != null && selected.All(card => card != null)
                && CanReachSum(selected, 0, 0, min, max);
        }

        public IList<ClientCard> FindTributeSelection(IList<ClientCard> cards, int min, int max, bool preferMaximumCount = false)
        {
            ISet<long> targetSums = new HashSet<long>();
            for (int value = min; value <= max; ++value)
                targetSums.Add(value);

            int maximumCount = System.Math.Min(max, cards.Count);
            for (int offset = 0; offset <= maximumCount; ++offset)
            {
                int count = preferMaximumCount ? maximumCount - offset : offset;
                IList<ClientCard> selected = new List<ClientCard>();
                ISet<System.Tuple<int, int, long>> failed = new HashSet<System.Tuple<int, int, long>>();
                if (TrySelectCardsBySum(cards, targetSums, max, 0, count, 0, selected, failed))
                    return selected;
            }
            return null;
        }

        /// <summary>
        /// Called when the AI has to select yes or no.
        /// </summary>
        /// <param name="desc">Id of the question.</param>
        /// <returns>True for yes, false for no.</returns>
        public bool OnSelectYesNo(int desc)
        {
            int selected = m_yesno;
            Log?.Consume("yesno");
            m_yesno = -1;
            if (selected != -1)
                return Chosen(selected > 0, "preselected");
            return Chosen(Executor.OnSelectYesNo(desc), "callback");
        }

        /// <summary>
        /// Called when the AI has to select if to continue attacking when replay.
        /// </summary>
        /// <returns>True for yes, false for no.</returns>
        public bool OnSelectBattleReplay()
        {
            ClearPendingAttack();
            ClientField bot = Duel.Fields[0];
            ClientField enemy = Duel.Fields[1];
            ClientCard attacker = bot.BattlingMonster;
            enemy.BattlingMonster = null;
            enemy.UnderAttack = false;
            if (attacker == null || attacker.Controller != 0 || !bot.MonsterZone.Contains(attacker) || attacker.IsFacedown())
                return Chosen(false, "invalid_attacker");

            // TODO: Prompt 30 omits direct attack eligibility, and the previous flag may be stale after the field changes.
            // Assume direct attacks are unavailable while defenders remain. This can miss a legal direct attack, but avoids committing to an unfavorable battle before prompt 31.
            attacker.CanDirectAttack = enemy.GetMonsterCount() == 0;
            attacker.IsLastAttacker = !bot.GetMonsters().Any(c => c != attacker && !c.Attacked &&
                (c.IsAttack() || c.IsMonsterAttackWhileInDefPos()));
            bool replay = Executor.OnSelectBattleReplay();
            if (!replay)
                ClearPendingAttack();
            return Chosen(replay, "callback");
        }

        /// <summary>
        /// Called when the AI has to decide whether the pending attack should be a direct attack.
        /// </summary>
        public bool OnSelectBattleDirectAttack()
        {
            ClientCard attacker = _pendingAttacker ?? Duel.Fields[0].BattlingMonster;
            if (attacker != null)
                attacker.CanDirectAttack = true;
            bool preselectedAnswer = _pendingAttackTarget == null;
            return Chosen(Executor.OnSelectBattleDirectAttack(attacker, preselectedAnswer), "callback");
        }

        /// <summary>
        /// Called when the AI has to declare a card.
        /// </summary>
        /// <param name="avail">Available card's ids.</param>
        /// <returns>Id of the selected card.</returns>
        public int OnAnnounceCard(IList<int> avail)
        {
            int announced = m_announce;
            Log?.Consume("announce");
            m_announce = 0;

            int selected = Executor.OnAnnounceCard(avail);
            if (avail.Contains(selected))
                return Chosen(selected, "callback");
            if (avail.Contains(announced))
                return Chosen(announced, "preselected");
            else if (announced > 0)
            {
                Log?.Event("warning", new { code = "PRESELECT_MISS", announced }, "Pre-announced card unavailable");
                Logger.WriteErrorLine("Pre-announced card cant be used: " + announced);
            }
            return Chosen(avail[0], "default");
        }

        // _ Others functions _
        // Those functions are used by the AI behavior.

        
        private CardSelector m_materialSelector;
        private int m_materialSelectorHint;
        private int m_place;
        private int m_option;
        private int m_number;
        private int m_announce;
        private int m_yesno;
        private IList<CardAttribute> m_attributes = new List<CardAttribute>();
        private IList<CardSelector> m_selector = new List<CardSelector>();
        private IList<CardPosition> m_position = new List<CardPosition>();
        private int m_selector_pointer = -1;
        private IList<CardRace> m_races = new List<CardRace>();

        private void AddSelection(CardSelector selector, bool insert = false)
        {
            if (!insert)
                m_selector_pointer = m_selector.Count;
            m_selector.Insert(m_selector_pointer, selector);
            selector.Track(Log, m_selector_pointer, false);
        }

        public void SelectCard(ClientCard card)
        {
            AddSelection(new CardSelector(card));
        }

        public void SelectCard(IList<ClientCard> cards)
        {
            AddSelection(new CardSelector(cards));
        }

        public void SelectCard(int cardId)
        {
            AddSelection(new CardSelector(cardId));
        }

        public void SelectCard(IList<int> ids)
        {
            AddSelection(new CardSelector(ids));
        }

        public void SelectCard(params int[] ids)
        {
            AddSelection(new CardSelector(ids));
        }

        public void SelectCard(CardLocation loc)
        {
            AddSelection(new CardSelector(loc));
        }

        public void SelectNextCard(ClientCard card)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(card), true);
        }

        public void SelectNextCard(IList<ClientCard> cards)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(cards), true);
        }

        public void SelectNextCard(int cardId)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(cardId), true);
        }

        public void SelectNextCard(IList<int> ids)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(ids), true);
        }

        public void SelectNextCard(params int[] ids)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(ids), true);
        }

        public void SelectNextCard(CardLocation loc)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectNextCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(loc), true);
        }

        public void SelectThirdCard(ClientCard card)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(card), true);
        }

        public void SelectThirdCard(IList<ClientCard> cards)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(cards), true);
        }

        public void SelectThirdCard(int cardId)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(cardId), true);
        }

        public void SelectThirdCard(IList<int> ids)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(ids), true);
        }

        public void SelectThirdCard(params int[] ids)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(ids), true);
        }

        public void SelectThirdCard(CardLocation loc)
        {
            if (m_selector_pointer == -1)
            {
                //Logger.WriteErrorLine("Called SelectThirdCard() before SelectCard()");
                m_selector_pointer = 0;
            }
            AddSelection(new CardSelector(loc), true);
        }

        public void SelectMaterials(ClientCard card, int hint = 0)
        {
            SetMaterialSelector(new CardSelector(card), hint);
        }

        public void SelectMaterials(IList<ClientCard> cards, int hint = 0)
        {
            SetMaterialSelector(new CardSelector(cards), hint);
        }

        public void SelectMaterials(int cardId, int hint = 0)
        {
            SetMaterialSelector(new CardSelector(cardId), hint);
        }

        public void SelectMaterials(IList<int> ids, int hint = 0)
        {
            SetMaterialSelector(new CardSelector(ids), hint);
        }

        public void SelectMaterials(CardLocation loc, int hint = 0)
        {
            SetMaterialSelector(new CardSelector(loc), hint);
        }

        private void SetMaterialSelector(CardSelector selector, int hint)
        {
            selector.Track(Log, -1, true, m_materialSelector?.SelectionId ?? 0);
            m_materialSelector = selector;
            m_materialSelectorHint = hint;
        }

        public void CleanSelectMaterials()
        {
            if (m_materialSelector != null)
                Log?.Event("preselection", new { stage = "clear", selectionId = m_materialSelector.SelectionId, reason = Game.CurrentSTOCMessage });
            m_materialSelector = null;
            m_materialSelectorHint = 0;
        }

        public bool HaveSelectedCards()
        {
            return m_selector.Count > 0 || m_materialSelector != null;
        }

        public bool HaveSelectedPosition()
        {
            return m_position.Count > 0;
        }

        public CardSelector GetSelectedCards()
        {
            CardSelector selected = null;
            if (m_selector.Count > 0)
            {
                selected = m_selector[m_selector.Count - 1];
                Log?.Event("preselection", new { stage = "pop", selectionId = selected.SelectionId });
                m_selector.RemoveAt(m_selector.Count - 1);
            }
            return selected;
        }

        public CardPosition GetSelectedPosition()
        {
            CardPosition selected = CardPosition.FaceUpAttack;
            if (m_position.Count > 0)
            {
                selected = m_position[0];
                Log?.Consume("position");
                m_position.RemoveAt(0);
            }
            return selected;
        }

        public void SelectPosition(CardPosition pos)
        {
            Log?.Queue("position", pos, true);
            m_position.Add(pos);
        }

        public void SelectPlace(int zones)
        {
            m_place = zones;
            Log?.Queue("place", m_place);
        }

        public void SelectOption(int opt)
        {
            m_option = opt;
            Log?.Queue("option", m_option);
        }

        public void SelectNumber(int number)
        {
            m_number = number;
            Log?.Queue("number", m_number);
        }

        public void SelectAttribute(CardAttribute attribute)
        {
            m_attributes.Clear();
            m_attributes.Add(attribute);
            Log?.Queue("attributes", m_attributes);
        }

        public void SelectAttributes(CardAttribute[] attributes)
        {
            m_attributes.Clear();
            foreach (CardAttribute attribute in attributes)
                m_attributes.Add(attribute);
            Log?.Queue("attributes", m_attributes);
        }

        public void SelectRace(CardRace race)
        {
            m_races.Clear();
            m_races.Add(race);
            Log?.Queue("races", m_races);
        }

        public void SelectRaces(CardRace[] races)
        {
            m_races.Clear();
            foreach (CardRace race in races)
                m_races.Add(race);
            Log?.Queue("races", m_races);
        }

        public void SelectAnnounceID(int id)
        {
            m_announce = id;
            Log?.Queue("announce", m_announce);
        }

        public void SelectYesNo(bool opt)
        {
            m_yesno = opt ? 1 : 0;
            Log?.Queue("yesno", m_yesno);
        }

        /// <summary>
        /// Called when the AI has to declare a number.
        /// </summary>
        /// <param name="numbers">List of available numbers.</param>
        /// <returns>Index of the selected number.</returns>
        public int OnAnnounceNumber(IList<int> numbers)
        {
            int selected = m_number;
            Log?.Consume("number");
            m_number = -1;
            if (numbers.Contains(selected))
                return Chosen(numbers.IndexOf(selected), "preselected");

            return Chosen(Program.Rand.Next(0, numbers.Count), "random"); // Returns a random number.
        }

        /// <summary>
        /// Called when the AI has to declare one or more attributes.
        /// </summary>
        /// <param name="count">Quantity of attributes to declare.</param>
        /// <param name="attributes">List of available attributes.</param>
        /// <returns>A list of the selected attributes.</returns>
        public virtual IList<CardAttribute> OnAnnounceAttrib(int count, IList<CardAttribute> attributes)
        {
            IList<CardAttribute> foundAttributes = m_attributes.Where(attributes.Contains).Distinct().Take(count).ToList();
            if (Log != null) Log.Source = foundAttributes.Count > 0 ? "preselected" : "default";
            Log?.Consume("attributes");
            m_attributes.Clear();
            foreach (CardAttribute attribute in attributes)
            {
                if (foundAttributes.Count >= count)
                    break;
                if (!foundAttributes.Contains(attribute))
                    foundAttributes.Add(attribute);
            }

            return foundAttributes;
        }

        /// <summary>
        /// Called when the AI has to declare one or more races.
        /// </summary>
        /// <param name="count">Quantity of races to declare.</param>
        /// <param name="races">List of available races.</param>
        /// <returns>A list of the selected races.</returns>
        public virtual IList<CardRace> OnAnnounceRace(int count, IList<CardRace> races)
        {
            IList<CardRace> foundRaces = m_races.Where(races.Contains).Distinct().Take(count).ToList();
            if (Log != null) Log.Source = foundRaces.Count > 0 ? "preselected" : "default";
            Log?.Consume("races");
            m_races.Clear();
            foreach (CardRace race in races)
            {
                if (foundRaces.Count >= count)
                    break;
                if (!foundRaces.Contains(race))
                    foundRaces.Add(race);
            }

            return foundRaces;
        }

        public BattlePhaseAction Attack(ClientCard attacker, ClientCard defender)
        {
            if (defender != null)
            {
                string cardName = defender.Name ?? "monster";
                _dialogs.SendAttack(attacker.Name, cardName);
            }
            else
            {
                _dialogs.SendDirectAttack(attacker.Name);
            }
            Log?.Queue("attack", new { attacker, defender });
            _pendingAttacker = attacker;
            _pendingAttackTarget = defender;
            return new BattlePhaseAction(BattlePhaseAction.BattleAction.Attack, attacker.ActionIndex);
        }

        public BattlePhaseAction ToEndPhase()
        {
            _dialogs.SendEndTurn();
            return new BattlePhaseAction(BattlePhaseAction.BattleAction.ToEndPhase);
        }
        public BattlePhaseAction ToMainPhase2()
        {
            return new BattlePhaseAction(BattlePhaseAction.BattleAction.ToMainPhaseTwo);
        }

        private T Chosen<T>(T value, string source)
        {
            if (Log != null) Log.Source = source;
            return value;
        }

        private bool Evaluate(CardExecutor exec, ClientCard card = null, int desc = -1, int aiIndex = -1)
        {
            if (Log == null || Log.RequestId == 0)
                return exec.Func == null || exec.Func();
            int rule = Log.Number(exec);
            Log.Rule = rule;
            Log.CandidateIndex = aiIndex;
            try
            {
                bool result = exec.Func == null || exec.Func();
                Log.Check(card, desc, aiIndex, rule, result, exec.Func == null);
                if (result) Log.Source = "executor";
                return result;
            }
            finally
            {
                Log.Rule = 0;
                Log.CandidateIndex = -1;
            }
        }

        private bool ShouldExecute(CardExecutor exec, ClientCard card, ExecutorType type, int desc = -1, int timing = -1, int aiIndex = -1)
        {
            Executor.SetCard(type, card, desc, timing);
            if (card.Id != 0 && type == ExecutorType.Activate)
            {
                int activated;
                bool limited = _activatedCards.TryGetValue(card.Id, out activated) && activated >= 9 &&
                    (activated >= 27 || !System.Enum.IsDefined(typeof(HighActivationLimit), card.Id));
                if (Log != null) Log.CandidateIndex = aiIndex;
                try
                {
                    if (limited || !Executor.OnPreActivate(card))
                    {
                        if (Log != null && exec.Type == type && (exec.CardId == -1 || card.Id == exec.CardId))
                        {
                            Log.Check(card, desc, aiIndex, Log.Number(exec), blocked: limited ? "ACTIVATION_LIMIT" : "OnPreActivate");
                            if (limited) Log.Event("warning", new { code = "ACTIVATION_LIMIT", card }, "Activation limit");
                        }
                        return false;
                    }
                }
                finally
                {
                    if (Log != null) Log.CandidateIndex = -1;
                }
            }
            bool result = card != null && exec.Type == type &&
                (exec.CardId == -1 || card.Id == exec.CardId) &&
                Evaluate(exec, card, desc, aiIndex);
            if (card.Id != 0 && type == ExecutorType.Activate && result)
            {
                int count = card.IsDisabled() ? 3 : 1;
                if (!_activatedCards.ContainsKey(card.Id))
                {
                    _activatedCards.Add(card.Id, count);
                }
                else
                {
                    _activatedCards[card.Id] += count;
                }
            }
            return result;
        }
    }
}
