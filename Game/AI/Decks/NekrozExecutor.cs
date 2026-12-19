using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Nekroz", "AI_Nekroz")]
    public class NekrozExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Brionac = 26674724;
            public const int Unicore = 89463537;
            public const int Clausolas = 99185129;
            public const int Shurit = 90307777;
            public const int Manju = 95492061;
            public const int Senju = 23401839;
            public const int Trishula = 52068432;
            public const int Valkyrus = 25857246;
            public const int Gungnir = 74122412;
            public const int MaxxC = 23434538;
            public const int Kaleidoscope = 51124303;
            public const int Cycle = 97211663;
            public const int Mirror = 14735698;
            public const int Preparation = 96729612;
            public const int Reinforcement = 32807846;
            public const int Hole = 53129443;
            public const int Typhoon = 5318639;
            public const int Herald = 79606837;
            public const int MistBird = 15240238;
            public const int Gaia = 97204936;
            public const int BlackRose = 73580471;
            public const int Scrap = 76774528;
            public const int Atomic = 92361635;
            public const int StarEater = 41517789;
            public const int Quasar = 35952884;
            public const int Castel = 82633039;
            public const int Dweller = 21044178;
            public const int IceBarrier = 52687916;
        }

        public NekrozExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, CardId.Trishula, () => Card.Location == CardLocation.MonsterZone || Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.Valkyrus, ValkyrusEffect);
            AddExecutor(ExecutorType.Activate, CardId.Gungnir, GungnirEffect);
            AddExecutor(ExecutorType.Activate, CardId.Hole, DefaultDarkHole);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.Shurit);
            AddExecutor(ExecutorType.Activate, CardId.Herald);
            AddExecutor(ExecutorType.Activate, CardId.Reinforcement);
            AddExecutor(ExecutorType.Summon, CardId.Manju);
            AddExecutor(ExecutorType.Summon, CardId.Senju);
            AddExecutor(ExecutorType.Activate, CardId.Manju);
            AddExecutor(ExecutorType.Activate, CardId.Senju);
            AddExecutor(ExecutorType.Activate, CardId.Preparation);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, () => Card.Location == CardLocation.Hand ||
                Enemy.GetFaceupMonsters().Any(c => c.LastLocation == CardLocation.Extra && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()));
            AddExecutor(ExecutorType.Activate, CardId.Clausolas, () => Card.Location == CardLocation.Hand ||
                Enemy.GetFaceupMonsters().Any(c => c.LastLocation == CardLocation.Extra && c.Attack > 0 && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()));
            AddExecutor(ExecutorType.Activate, CardId.Kaleidoscope, () => Card.Location == CardLocation.Grave || Bot.HasInHand(CardId.Unicore));
            AddExecutor(ExecutorType.Activate, CardId.Cycle);
            AddExecutor(ExecutorType.Activate, CardId.Mirror);
            AddExecutor(ExecutorType.Activate, CardId.Kaleidoscope);
            AddExecutor(ExecutorType.Activate, CardId.Unicore, Recover);
            AddExecutor(ExecutorType.SpSummon, CardId.Castel, () => !Bot.HasInMonstersZone(CardId.Unicore) && DefaultCastelTheSkyblasterMusketeerSummon());
            AddExecutor(ExecutorType.Activate, CardId.Castel, DefaultCastelTheSkyblasterMusketeerEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.Dweller, () => Bot.GetMonsters().Count(c => c.IsCode(CardId.Senju, CardId.Manju)) >= 2);
            AddExecutor(ExecutorType.Activate, CardId.Dweller, () => Duel.Player == 1);
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        private bool TrishulaLive => Enemy.GetHandCount() > 0 && Enemy.GetFieldCount() > 0 && Enemy.Graveyard.Count > 0;

        private bool Recover()
        {
            if (Bot.Hand.Count(c => c.IsCode(CardId.Unicore)) == 1 && !Bot.HasInMonstersZone(CardId.Unicore))
                return false;
            AI.SelectCard(CardId.Brionac, CardId.Shurit, CardId.Clausolas, CardId.Kaleidoscope, CardId.Cycle, CardId.Mirror, CardId.Trishula, CardId.Valkyrus, CardId.Gungnir);
            return true;
        }

        private bool ValkyrusEffect()
        {
            if (Card.Location == CardLocation.Hand)
                return true;
            ClientCard cost = Bot.GetMonsters().Concat(Bot.Hand).FirstOrDefault(c => c.IsCode(CardId.Shurit) ||
                c.Location == CardLocation.MonsterZone && c.IsCode(CardId.Manju, CardId.Senju));
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool GungnirEffect()
        {
            if (Card.Location == CardLocation.Hand)
            {
                ClientCard protect = Bot.GetMonsters().FirstOrDefault(c => c.HasType(CardType.Ritual) &&
                    (Duel.ChainTargets.Contains(c) || c == Bot.BattlingMonster && Duel.Player == 1));
                if (protect == null)
                    return false;
                AI.SelectCard(protect);
                return true;
            }
            return Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
        }

        public override IList<ClientCard> OnSelectRitualTribute(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, bool exactEqual)
        {
            ClientCard cost = cards.FirstOrDefault(c => c.IsCode(CardId.Shurit) && (c.OpParam1 == sum || c.OpParam2 == sum));
            if (cost != null && min <= 1 && max >= 1)
                return new[] { cost };
            return null;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0 && source.IsCode(CardId.Gungnir) && source.Location == CardLocation.MonsterZone)
            {
                if (hint == HintMsg.Discard)
                    return cards.OrderByDescending(c => c.IsSpell()).ThenBy(c => c.IsCode(CardId.Trishula, CardId.Valkyrus)).Take(min).ToList();
                if (hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c.Controller).ThenByDescending(c => c == Util.GetBestEnemyCard(false, true)).Take(min).ToList();
            }
            if (source != null && source.Controller == 0 && source.Location == CardLocation.MonsterZone &&
                (source.IsCode(CardId.Brionac) && hint == HintMsg.ToDeck || source.IsCode(CardId.Clausolas) && hint == HintMsg.Target))
                return cards.Where(c => c.Controller == 1).OrderByDescending(c => c.Attack).Take(max).ToList();

            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info == null || info.ActivatePlayer != 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);
            if (info.IsActivateCode(CardId.Trishula) && hint == HintMsg.Remove)
                return cards.OrderByDescending(c => c == Util.GetBestEnemyCard()).ThenByDescending(c => c.Attack).Take(min).ToList();
            if (info.IsActivateCode(CardId.Kaleidoscope) && hint == HintMsg.Release)
                return cards.OrderByDescending(c => c.IsCode(CardId.Herald)).ThenByDescending(c => c.Location == CardLocation.Extra)
                    .ThenByDescending(c => c.Level).Take(1).ToList();
            if (info.IsActivateCode(CardId.Kaleidoscope, CardId.Mirror, CardId.Cycle) && hint == HintMsg.SpSummon)
                return cards.OrderByDescending(c => c.IsCode(CardId.Trishula) && TrishulaLive)
                    .ThenByDescending(c => c.IsCode(CardId.Unicore) && !Bot.HasInMonstersZone(CardId.Unicore)).ThenByDescending(c => c.Attack).Take(1).ToList();
            if (hint == HintMsg.AddToHand && info.IsActivateCode(CardId.Reinforcement))
                return cards.OrderByDescending(c => c.IsCode(Bot.HasInHand(CardId.Shurit) ? CardId.Clausolas : CardId.Shurit)).Take(min).ToList();
            if (hint == HintMsg.AddToHand && info.IsActivateCode(CardId.Manju, CardId.Senju, CardId.Shurit, CardId.Herald, CardId.Brionac, CardId.Clausolas, CardId.Preparation, CardId.Mirror, CardId.Cycle, CardId.Kaleidoscope))
            {
                bool needUnicore = !Bot.HasInHandOrHasInMonstersZone(CardId.Unicore);
                bool needMirror = !Bot.HasInHand(CardId.Kaleidoscope) && !Bot.HasInHand(CardId.Clausolas) && !Bot.HasInMonstersZone(CardId.Unicore);
                bool needRitualSpell = !needUnicore && !needMirror && !Bot.HasInHand(new[] { CardId.Cycle, CardId.Mirror, CardId.Clausolas })
                    && (Bot.HasInHand(CardId.Shurit) || Bot.HasInHand(CardId.Trishula));
                int[] priority = { needUnicore ? CardId.Unicore : 0, needMirror ? CardId.Kaleidoscope : 0, needMirror ? CardId.Clausolas : 0,
                    needRitualSpell ? CardId.Cycle : 0, needRitualSpell ? CardId.Clausolas : 0,
                    Bot.HasInHand(CardId.Brionac) ? 0 : CardId.Brionac, TrishulaLive && !Bot.HasInHand(CardId.Trishula) ? CardId.Trishula : 0,
                    Bot.HasInHand(CardId.Shurit) ? 0 : CardId.Shurit, Bot.HasInHand(CardId.Cycle) ? CardId.Mirror : CardId.Cycle, CardId.Valkyrus, CardId.Gungnir, CardId.Clausolas };
                foreach (int id in priority)
                {
                    ClientCard match = cards.FirstOrDefault(c => id != 0 && c.IsCode(id));
                    if (match != null && min == 1)
                        return new[] { match };
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
