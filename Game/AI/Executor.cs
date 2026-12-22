using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using YGOSharp.OCGWrapper.Enums;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI
{
    public abstract class Executor
    {
        public string Deck { get; set; }
        public Duel Duel { get; private set; }
        public IList<CardExecutor> Executors { get; private set; }
        public GameAI AI { get; private set; }
        public AIUtil Util { get; private set; }

        protected ExecutorType Type { get; private set; }
        protected ClientCard Card { get; private set; }
        protected int ActivateDescription { get; private set; }
        protected int CurrentTiming { get; private set; }

        protected ClientField Bot { get; private set; }
        protected ClientField Enemy { get; private set; }

        protected Executor(GameAI ai, Duel duel)
        {
            Duel = duel;
            AI = ai;
            Util = new AIUtil(duel);
            Executors = new List<CardExecutor>();

            Bot = Duel.Fields[0];
            Enemy = Duel.Fields[1];
        }

        public virtual int OnRockPaperScissors()
        {
            return Program.Rand.Next(1, 4);
        }

        /// <summary>
        /// Go first as default behavior
        /// </summary>
        public virtual bool OnSelectHand()
        {
            return true;
        }

        /// <summary>
        /// Called when the AI has to decide if it should attack
        /// </summary>
        /// <param name="attackers">List of monsters that can attcack.</param>
        /// <param name="defenders">List of monsters of enemy.</param>
        /// <returns>A new BattlePhaseAction containing the action to do.</returns>
        public virtual BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // For overriding
            return null;
        }

        /// <summary>
        /// Called when the AI has to decide which card to attack first
        /// </summary>
        /// <param name="attackers">List of monsters that can attcack.</param>
        /// <param name="defenders">List of monsters of enemy.</param>
        /// <returns>The card to attack first.</returns>
        public virtual ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // For overriding
            return null;
        }

        public virtual BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            // Overrided in DefaultExecutor
            return null;
        }

        public virtual bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // Overrided in DefaultExecutor
            return true;
        }

        public virtual bool OnPreActivate(ClientCard card)
        {
            // Overrided in DefaultExecutor
            return true;
        }

        public virtual void OnChaining(int player, ClientCard card)
        {
            // For overriding
        }

        public virtual void OnChainSolved(int chainIndex)
        {
            // For overriding
        }

        public virtual void OnChainEnd()
        {
            // For overriding
        }

        public virtual void OnReceivingAnnouce(int player, int data)
        {
            // For overriding
        }

        public virtual void OnNewPhase()
        {
            // Some AI need do something on new phase
        }
        public virtual void OnNewTurn()
        {
            // Some AI need do something on new turn
        }
		
        public virtual void OnDraw(int player)
        {
            // Some AI need do something on draw
        }

        /// <summary>
        /// Called when a PlayerHint is received (e.g. effect description add/remove; can be used to track "once per turn" usage).
        /// </summary>
        /// <param name="player">Player index</param>
        /// <param name="hintType">Hint type, see PlayerHintType (DescAdd=6, DescRemove=7)</param>
        /// <param name="description">Effect description id (peffect->description)</param>
        public virtual void OnPlayerHint(int player, int hintType, int description)
        {
            // For overriding
        }

        /// <summary>
        /// Called when a zone hint is received.
        /// </summary>
        /// <param name="player">Player index.</param>
        /// <param name="zone">Zone data (hinted zones, bit field).</param>
        public virtual void OnHintZone(int player, int zone)
        {
            // For overriding
        }

        public virtual void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            // Some AI need do something on card's moving
        }

        /// <summary>
        /// Called when a card's battle position changes without leaving its zone (MSG_POS_CHANGE).
        /// </summary>
        /// <param name="card">The card whose position changed.</param>
        /// <param name="previousPosition">Position flags before the change.</param>
        /// <param name="currentPosition">Position flags after the change.</param>
        public virtual void OnPosChange(ClientCard card, int previousPosition, int currentPosition)
        {
            // For overriding
        }

        public virtual IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectSum(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, int hint, bool exactEqual)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectFusionMaterial(IList<ClientCard> cards, int min, int max)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectSynchroMaterial(IList<ClientCard> cards,
            IList<ClientCard> mandatoryCards, int sum, int min, int max)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectXyzMaterial(IList<ClientCard> cards, int min, int max)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectLinkMaterial(IList<ClientCard> cards, int min, int max)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectRitualTribute(IList<ClientCard> cards,
            IList<ClientCard> mandatoryCards, int sum, int min, int max, bool exactEqual)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnSelectPendulumSummon(IList<ClientCard> cards, int min, int max)
        {
            // For overriding
            return null;
        }

        public virtual IList<ClientCard> OnCardSorting(IList<ClientCard> cards)
        {
            // For overriding
            return null;
        }

        public virtual void OnSelectChain(IList<ClientCard> cards)
        {
            return;
        }

        public virtual bool OnSelectYesNo(int desc)
        {
            return true;
        }

        public virtual int OnSelectOption(IList<int> options)
        {
            return -1;
        }

        public virtual int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            // For overriding
            return 0;
        }

        /// <summary>
        /// Selects zones from a full-field protocol bitmap. 
        /// Bits 0-6 and 8-15 represent this client's monster and spell/trap zones; 
        /// bits 16-22 and 24-31 represent the opponent's corresponding zones.
        /// Bits 7 and 23 are unused.
        /// 
        /// Despite the name, this callback is not limited to effects that disable zones.
        /// YGOPro card scripts also use Duel.SelectDisableField as a general zone picker because
        /// it does not expose a dedicated API for every kind of placement. Override this method
        /// when a card's movement or placement effect needs to control the selected zone.
        /// </summary>
        /// <returns>
        /// Zero to use the default selection; otherwise exactly Math.Max(1, count) available
        /// zone bits. The mirrored extra monster zone pairs (5, 22) and (6, 21) cannot both be selected.
        /// </returns>
        public virtual uint OnSelectDisfield(int hint, int count, uint available)
        {
            // For overriding
            return 0u;
        }

        public virtual CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            // Overrided in DefaultExecutor
            return 0;
        }

        public virtual bool OnSelectBattleReplay()
        {
            // Overrided in DefaultExecutor
            return false;
        }

        /// <summary>
        /// Called when the AI has to decide whether the pending attack should be a direct attack.
        /// </summary>
        /// <param name="attacker">The monster selected to attack.</param>
        /// <param name="preselectedAnswer">Whether the preceding battle decision preselected a direct attack.</param>
        public virtual bool OnSelectBattleDirectAttack(ClientCard attacker, bool preselectedAnswer)
        {
            return preselectedAnswer;
        }

        /// <summary>
        /// Called when the executor type is SummonOrSet
        /// </summary>
        /// <returns>True if select to set the monster.</returns>
        public virtual bool OnSelectMonsterSummonOrSet(ClientCard card)
        {
            // Overrided in DefaultExecutor
            return false;
        }

        /// <summary>
        /// Called when bot is going to annouce a card
        /// </summary>
        /// <param name="avail">Available card's ids.</param>
        /// <returns>Card's id to annouce.</returns>
        public virtual int OnAnnounceCard(IList<int> avail)
        {
            // For overriding
            return 0;
        }

        /// <summary>
        /// Called when card is successfully special summoned.
        /// Used on monsters that can only special summoned once per turn.
        /// </summary>
        public virtual void OnSpSummoned()
        {
            // For overriding
            return;
        }

        /// <summary>
        /// Called when a monster's special summon is attempted.
        /// </summary>
        public virtual void OnSpSummoning()
        {
            // For overriding
            return;
        }

        /// <summary>
        /// Called when a monster's normal summon is attempted.
        /// </summary>
        public virtual void OnSummoning()
        {
            // For overriding
            return;
        }

        /// <summary>
        /// Set global variables Type, Card, ActivateDescription for Executor
        /// </summary>
        public void SetCard(ExecutorType type, ClientCard card, int description, int timing = -1)
        {
            Type = type;
            Card = card;
            ActivateDescription = description;
            CurrentTiming = timing;
        }

        /// <summary>
        /// Do the action for the card if func return true.
        /// </summary>
        public void AddExecutor(ExecutorType type, int cardId, Func<bool> func, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Executors.Add(new CardExecutor(type, cardId, func, file, line));
        }

        /// <summary>
        /// Do the action for the card if available.
        /// </summary>
        public void AddExecutor(ExecutorType type, int cardId, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Executors.Add(new CardExecutor(type, cardId, null, file, line));
        }

        /// <summary>
        /// Do the action for every card if func return true.
        /// </summary>
        public void AddExecutor(ExecutorType type, Func<bool> func, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Executors.Add(new CardExecutor(type, -1, func, file, line));
        }

        /// <summary>
        /// Do the action for every card if no other Executor is added to it.
        /// </summary>
        public void AddExecutor(ExecutorType type, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Executors.Add(new CardExecutor(type, -1, DefaultNoExecutor, file, line));
        }

        private bool DefaultNoExecutor()
        {
            return Executors.All(exec => exec.Type != Type || !Card.IsOriginalCode(exec.CardId));
        }
    }
}
