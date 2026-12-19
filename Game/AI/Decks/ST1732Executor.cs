using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("ST1732", "AI_ST1732")]
    public class ST1732Executor : DefaultExecutor
    {
        public class CardId
        {
            public const int Linkslayer = 35595518;
            public const int BootStagguard = 70950698;
            public const int RomCloudia = 44956694;
            public const int RamClouder = 9190563;
            public const int CardTrooper = 85087012;
            public const int SupplySquad = 17626381;
            public const int UnitedWeStand = 56747793;
            public const int DarkHole = 53129443;
            public const int MonsterReborn = 83764718;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int SolemnStrike = 40605147;
            public const int TorrentialTribute = 53582587;
            public const int BottomlessTrapHole = 29401950;
            public const int MirrorForce = 44095762;
            public const int CompulsoryEvacuationDevice = 94192409;
            public const int PotOfDuality = 98645731;
            public const int LinkSpider = 98978921;
            public const int Honeybot = 34472920;
            public const int DecodeTalker = 1861629;
            public const int EncodeTalker = 6622715;
            public const int TriGateWizard = 32617464;
        }

        public ST1732Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.SolemnStrike, DefaultSolemnStrike);
            AddExecutor(ExecutorType.Activate, CardId.TorrentialTribute, TorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.BottomlessTrapHole, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, DefaultUniqueTrap);
            AddExecutor(ExecutorType.Activate, CardId.CompulsoryEvacuationDevice, CompulsoryEvacuationDevice);

            AddExecutor(ExecutorType.Activate, CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.SupplySquad);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, () => DefaultDarkHole() ||
                Enemy.GetMonsterCount() > 0 && Bot.GetMonsters().All(ReplacesItself));
            AddExecutor(ExecutorType.SpSummon, CardId.Linkslayer);
            AddExecutor(ExecutorType.Activate, CardId.Linkslayer, Linkslayer);
            AddExecutor(ExecutorType.Activate, CardId.BootStagguard);
            AddExecutor(ExecutorType.Activate, CardId.RomCloudia, RomCloudia);
            AddExecutor(ExecutorType.Activate, CardId.RamClouder, RamClouder);
            AddExecutor(ExecutorType.Activate, CardId.CardTrooper, CardTrooper);

            AddExecutor(ExecutorType.Activate, CardId.MonsterReborn, () => Bot.GetMonsterCount() == 0 && DefaultMonsterReborn());
            AddExecutor(ExecutorType.Activate, CardId.PotOfDuality, PotOfDuality);
            AddExecutor(ExecutorType.Summon, CardId.RomCloudia, () => Bot.HasInGraveyard(CardId.BootStagguard) ||
                Bot.HasInGraveyard(CardId.Linkslayer) || Bot.HasInGraveyard(CardId.RamClouder));
            AddExecutor(ExecutorType.Summon, CardId.CardTrooper, () => !Bot.HasInHand(CardId.BootStagguard));
            AddExecutor(ExecutorType.Summon, CardId.RomCloudia);
            AddExecutor(ExecutorType.Summon, CardId.RamClouder);
            AddExecutor(ExecutorType.Summon, CardId.CardTrooper);
            AddExecutor(ExecutorType.Summon, CardId.BootStagguard, () => Bot.GetMonsters().Any(c => c.HasType(CardType.Token)));
            AddExecutor(ExecutorType.Summon, CardId.Linkslayer, () => Bot.GetMonsters().Any(c => c.HasType(CardType.Token)));
            AddExecutor(ExecutorType.Activate, CardId.MonsterReborn, DefaultMonsterReborn);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.Activate, CardId.UnitedWeStand, UnitedWeStand);
            AddExecutor(ExecutorType.SpSummon, CardId.LinkSpider, LinkSpider);
            AddExecutor(ExecutorType.SpSummon, CardId.Honeybot, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.DecodeTalker, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.EncodeTalker, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.TriGateWizard, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.DecodeTalker);
            AddExecutor(ExecutorType.Activate, CardId.EncodeTalker);
            AddExecutor(ExecutorType.SpellSet, CardId.SolemnStrike, SetBackrow);
            AddExecutor(ExecutorType.SpellSet, CardId.TorrentialTribute, SetBackrow);
            AddExecutor(ExecutorType.SpellSet, () => Card.IsTrap() && SetBackrow());
            AddExecutor(ExecutorType.SpellSet, SetBackrow);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        private bool SetBackrow()
        {
            if (!DefaultSpellSet())
                return false;
            // 留一轮后场防清场，同名陷阱尽量分回合盖放。
            return Bot.Hand.Count > 6 || Bot.GetSpells().Count(c => c.IsFacedown()) < 2 && !Bot.HasInSpellZone(Card.Id);
        }

        private bool PotOfDuality()
        {
            // 雌羊回收的鹿赶不上本次召唤，雄羊则能直接苏生墓地的鹿。
            bool cyberse = Bot.HasInHand(CardId.RomCloudia) || Bot.HasInHand(CardId.RamClouder);
            if (cyberse && Bot.HasInHand(CardId.BootStagguard) ||
                Bot.HasInHand(CardId.RamClouder) && Bot.HasInGraveyard(CardId.BootStagguard))
                return false;

            var priority = new List<int>();
            if (Enemy.GetMonsterCount() > Bot.GetMonsterCount())
                priority.Add(CardId.DarkHole);
            if (!cyberse && !Bot.HasInHand(CardId.CardTrooper))
                priority.AddRange(new[] { CardId.RomCloudia, CardId.CardTrooper, CardId.RamClouder });
            if (Enemy.GetSpellCount() > 0)
                priority.Add(CardId.MysticalSpaceTyphoon);
            if (Bot.LifePoints > 1500 && !Bot.HasInHandOrInSpellZone(CardId.SolemnStrike))
                priority.Add(CardId.SolemnStrike);
            priority.AddRange(new[] { CardId.TorrentialTribute, CardId.SupplySquad, CardId.BottomlessTrapHole,
                CardId.MirrorForce, CardId.CompulsoryEvacuationDevice, CardId.MonsterReborn, CardId.UnitedWeStand,
                CardId.RomCloudia, CardId.CardTrooper, CardId.RamClouder, CardId.Linkslayer,
                CardId.DarkHole, CardId.MysticalSpaceTyphoon, CardId.BootStagguard, CardId.PotOfDuality, CardId.SolemnStrike });
            AI.SelectCard(priority.Distinct().ToList());
            return true;
        }

        private bool ReplacesItself(ClientCard card)
        {
            return card.IsCode(CardId.CardTrooper) || card.IsCode(CardId.RomCloudia) && Bot.HasInDeck(CardId.RamClouder);
        }

        private bool TorrentialTribute()
        {
            if (Util.HasChainedTrap(0) || Duel.LastChainPlayer == 0)
                return false;
            // 单只小怪发动召唤成功效果时先等展开，激流葬无法阻止已发动的效果。
            var source = Duel.GetCurrentChainCard();
            if (Enemy.GetMonsterCount() == 1 && source != null && source.Controller == 1 &&
                source.Location == CardLocation.MonsterZone && source.Attack < 1500 && !Util.IsChainTarget(Card))
                return false;

            int losses = Bot.GetMonsters().Count(c => !ReplacesItself(c) && !c.HasType(CardType.Token));
            return Enemy.GetMonsterCount() > losses || DefaultTorrentialTribute();
        }

        private bool CompulsoryEvacuationDevice()
        {
            if (Util.HasChainedTrap(0))
                return false;
            if (Util.IsChainTarget(Card) || Duel.Player == 0 || Duel.Phase == DuelPhase.BattleStart || Duel.Phase == DuelPhase.BattleStep)
                return DefaultCompulsoryEvacuationDevice();

            var target = Enemy.GetFaceupMonsters()
                .Where(c => (c.IsExtraCard() || c.IsFloodgate() || c.IsMonsterDangerous()) &&
                    !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() && !IsCardAlreadyHandledInCurrentChain(c))
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Linkslayer()
        {
            var targets = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget()).OrderByDescending(c => c.IsFacedown()).Take(2).ToList();
            var costs = Bot.Hand.Where(c => c.IsCode(CardId.Linkslayer))
                .Concat(Bot.Hand.GroupBy(c => c.Id).SelectMany(group => group.Skip(1)))
                .Distinct().Take(targets.Count).ToList();
            if (costs.Count == 0)
                return false;
            AI.SelectCard(costs);
            AI.SelectNextCard(targets.Take(costs.Count).ToList());
            return true;
        }

        private bool RomCloudia()
        {
            if (Card.Location == CardLocation.MonsterZone)
                AI.SelectCard(CardId.BootStagguard, CardId.Linkslayer, CardId.RamClouder);
            else
                AI.SelectCard(CardId.RamClouder);
            return true;
        }

        private bool RamClouder()
        {
            var tribute = Bot.GetFaceupMonsters().OrderBy(c => c.Attack).FirstOrDefault();
            var target = Bot.GetGraveyardMonsters().Where(c => c.HasRace(CardRace.Cyberse) && c.IsCanRevive())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || tribute == null || tribute.Attack >= target.Attack)
                return false;
            AI.SelectCard(tribute);
            AI.SelectNextCard(target);
            return true;
        }

        private bool CardTrooper()
        {
            if (Card.Location != CardLocation.MonsterZone)
                return true;
            if (Bot.Deck.Count < 6 || Util.IsTurn1OrMain2() && Bot.HasInGraveyard(CardId.BootStagguard))
                return false;
            AI.SelectNumber(3);
            return true;
        }

        private bool LinkSpider()
        {
            if (!Duel.MainPhase.CanBattlePhase || Enemy.GetMonsterCount() != 0)
                return false;
            int missing = Enemy.LifePoints - Util.GetTotalAttackingMonsterAttack(0);
            if (missing <= 0 || missing > Card.Data.Attack)
                return false;
            var token = Bot.GetFaceupMonsters().FirstOrDefault(c => c.HasType(CardType.Token) && c.Attack == 0);
            if (token == null)
                return false;
            AI.SelectMaterials(token);
            return true;
        }

        private bool LinkSummon()
        {
            if (!Duel.MainPhase.CanBattlePhase)
                return false;

            // 只为打过当前场上的怪兽消耗素材，不预支解码语者的连接区加攻。
            var blocker = Enemy.GetFaceupMonsters().OrderByDescending(c => c.GetDefensePower()).FirstOrDefault();
            var monsters = Bot.GetFaceupMonsters();
            if (blocker == null || blocker.IsMonsterInvincible() || blocker.IsMonsterDangerous() ||
                blocker.GetDefensePower() >= Card.Data.Attack || monsters.Any(c => c.Attack > blocker.GetDefensePower()))
                return false;

            var materials = Util.GetLinkMaterials(monsters, Card.Data.Level, 2, materialFilter: c =>
                Card.IsCode(CardId.DecodeTalker) ? c.HasType(CardType.Effect) :
                Card.IsCode(CardId.TriGateWizard) ? !c.HasType(CardType.Token) : c.HasRace(CardRace.Cyberse))
                .OrderBy(group => group.Sum(c => c.Attack)).FirstOrDefault();
            if (materials == null)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool UnitedWeStand()
        {
            if (Util.IsTurn1OrMain2())
                return false;
            var attacker = Bot.GetFaceupMonsters().Where(c => c.IsAttack())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (attacker == null)
                return false;
            int boost = 800 * Bot.GetFaceupMonsters().Count * Bot.Hand.Count(c => c.IsCode(CardId.UnitedWeStand));
            if (Enemy.GetMonsterCount() == 1 && attacker.Attack + boost <= Util.GetBestAttack(Enemy))
                return false;
            AI.SelectCard(attacker);
            return true;
        }
    }
}
