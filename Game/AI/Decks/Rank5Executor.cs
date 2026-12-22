using System.Collections.Generic;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Rank V", "AI_Rank5")]
    public class Rank5Executor : DefaultExecutor
    {
        public class CardId
        {
            public const int MistArchfiend = 28601770;
            public const int CyberDragon = 70095154;
            public const int ZWEagleClaw = 29353756;
            public const int SolarWindJammer = 33911264;
            public const int QuickdrawSynchron = 20932152;
            public const int WindUpSoldier = 12299841;
            public const int StarDrawing = 24610207;
            public const int ChronomalyGoldenJet = 88552992;

            public const int InstantFusion = 1845204;
            public const int DoubleSummon = 43422537;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int BookOfMoon = 14087893;
            public const int XyzUnit = 13032689;
            public const int XyzReborn = 26708437;
            public const int MirrorForce = 44095762;
            public const int TorrentialTribute = 53582587;
            public const int XyzVeil = 96457619;

            public const int PanzerDragon = 72959823;
            public const int GaiaDragonTheThunderCharger = 91949988;
            public const int CyberDragonInfinity = 10443957;
            public const int TirasKeeperOfGenesis = 31386180;
            public const int Number61Volcasaurus = 29669359;
            public const int SharkFortress = 50449881;
            public const int CyberDragonNova = 58069384;
        }

        private bool NormalSummoned = false;
        private bool InstantFusionUsed = false;
        private bool DoubleSummonUsed = false;
        private bool CyberDragonInfinitySummoned = false;
        private bool Number61VolcasaurusUsed = false;

        public Rank5Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // Quick spells
            AddExecutor(ExecutorType.Activate, CardId.BookOfMoon, DefaultBookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);

            // Cyber Dragon Infinity first
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragonNova, CyberDragonNovaSummon);
            AddExecutor(ExecutorType.Activate, CardId.CyberDragonNova, CyberDragonNovaEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragonInfinity, CyberDragonInfinitySummon);
            AddExecutor(ExecutorType.Activate, CardId.CyberDragonInfinity, CyberDragonInfinityEffect);

            // Level 5 monsters without side effects
            AddExecutor(ExecutorType.SpSummon, CardId.SolarWindJammer, SolarWindJammerSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.ZWEagleClaw);
            AddExecutor(ExecutorType.Summon, CardId.ChronomalyGoldenJet, NormalSummon);
            AddExecutor(ExecutorType.Activate, CardId.ChronomalyGoldenJet, ChronomalyGoldenJetEffect);
            AddExecutor(ExecutorType.Summon, CardId.StarDrawing, NormalSummon);
            AddExecutor(ExecutorType.Summon, CardId.WindUpSoldier, NormalSummon);
            AddExecutor(ExecutorType.Activate, CardId.WindUpSoldier, WindUpSoldierEffect);

            // XYZ Monsters: Summon
            AddExecutor(ExecutorType.SpSummon, CardId.Number61Volcasaurus, Number61VolcasaurusSummon);
            AddExecutor(ExecutorType.Activate, CardId.Number61Volcasaurus, Number61VolcasaurusEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.TirasKeeperOfGenesis);
            AddExecutor(ExecutorType.Activate, CardId.TirasKeeperOfGenesis);
            AddExecutor(ExecutorType.SpSummon, CardId.SharkFortress);
            AddExecutor(ExecutorType.Activate, CardId.SharkFortress);

            AddExecutor(ExecutorType.SpSummon, CardId.GaiaDragonTheThunderCharger, GaiaDragonTheThunderChargerSummon);


            // Level 5 monsters with side effects
            AddExecutor(ExecutorType.SpSummon, CardId.QuickdrawSynchron, QuickdrawSynchronSummon);
            AddExecutor(ExecutorType.Summon, CardId.MistArchfiend, MistArchfiendSummon);
            AddExecutor(ExecutorType.Activate, CardId.InstantFusion, InstantFusionEffect);

            // Useful spells
            AddExecutor(ExecutorType.Activate, CardId.DoubleSummon, DoubleSummonEffect);
            AddExecutor(ExecutorType.Activate, CardId.XyzUnit, XyzUnitEffect);


            AddExecutor(ExecutorType.Activate, CardId.XyzReborn, XyzRebornEffect);

            AddExecutor(ExecutorType.Activate, CardId.PanzerDragon, PanzerDragonEffect);

            // Reposition
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);

            // Set and activate traps
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);

            AddExecutor(ExecutorType.Activate, CardId.XyzVeil, XyzVeilEffect);
            AddExecutor(ExecutorType.Activate, CardId.TorrentialTribute, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, DefaultTrap);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        public override IList<ClientCard> OnSelectCard(
            IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard currentChainCard = Duel.GetCurrentChainCard();
            // 超量组件可以代替取除素材，此时直接收到破坏目标的请求。
            if (currentChainCard != null && currentChainCard.Controller == 0 && currentChainCard.IsCode(CardId.Number61Volcasaurus) &&
                min == 1 && max == 1 && cards.Count > 0)
            {
                if (hint == HintMsg.RemoveXyz)
                    return cards.OrderByDescending(c => c.IsCode(CardId.CyberDragon)).Take(1).ToList();
                if (hint == HintMsg.Destroy)
                {
                    ClientCard preferred = GetVolcasaurusTarget(cards);
                    return cards.OrderByDescending(c => c == preferred)
                        .ThenBy(c => c.IsShouldNotBeTarget() || c.IsShouldNotBeMonsterTarget())
                        .ThenByDescending(c => c.BaseAttack).Take(1).ToList();
                }
            }
            // 吸收怪兽也使用超量素材提示，普通预选会被素材回调跳过并残留到下一次取除素材。
            if (currentChainCard != null && currentChainCard.Controller == 0 && currentChainCard.IsCode(CardId.CyberDragonInfinity) &&
                hint == HintMsg.XyzMaterial && min == 1 && max == 1)
                return cards.OrderByDescending(c => c.Controller == 1)
                    .ThenBy(c => c.IsShouldNotBeTarget() || c.IsShouldNotBeMonsterTarget())
                    .ThenByDescending(c => c.Controller == 1 ? c.Attack : -c.Attack).Take(1).ToList();
            if (currentChainCard != null &&
                currentChainCard.Controller == 0 &&
                currentChainCard.IsCode(CardId.TirasKeeperOfGenesis) &&
                hint == HintMsg.Destroy)
            {
                ClientCard target = Util.GetProblematicEnemyCard();
                if (target == null || !cards.Contains(target))
                    target = Util.GetBestEnemyCard();
                if (target != null && cards.Contains(target))
                    return Util.CheckSelectCount(
                        new List<ClientCard> { target }, cards, min, max);
            }

            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override void OnNewTurn()
        {
            NormalSummoned = false;
            InstantFusionUsed = false;
            DoubleSummonUsed = false;
            CyberDragonInfinitySummoned = false;
            Number61VolcasaurusUsed = false;
            base.OnNewTurn();
        }

        public override IList<ClientCard> OnSelectXyzMaterial(IList<ClientCard> cards, int min, int max)
        {
            IList<ClientCard> result = Util.SelectPreferredCards(new[] {
                CardId.MistArchfiend,
                CardId.PanzerDragon,
                CardId.SolarWindJammer,
                CardId.StarDrawing
            }, cards, min, max);
            return Util.CheckSelectCount(result, cards, min, max);
        }

        private bool NormalSummon()
        {
            NormalSummoned = true;
            return true;
        }

        private bool SolarWindJammerSummon()
        {
            if (!NeedLV5(Card))
                return false;
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool QuickdrawSynchronSummon()
        {
            if (!NeedLV5(Card))
                return false;
            AI.SelectCard(
                CardId.QuickdrawSynchron,
                CardId.ZWEagleClaw,
                CardId.SolarWindJammer,
                CardId.CyberDragon,
                CardId.MistArchfiend,
                CardId.WindUpSoldier,
                CardId.StarDrawing,
                CardId.ChronomalyGoldenJet
                );
            return true;
        }

        private bool MistArchfiendSummon()
        {
            if (!NeedLV5(Card))
                return false;
            AI.SelectOption(1);
            NormalSummoned = true;
            return true;
        }

        private bool InstantFusionEffect()
        {
            if (Bot.LifePoints <= 1000) return false;
            if (!NeedLV5(null))
                return false;
            InstantFusionUsed = true;
            return true;
        }

        private bool NeedLV5(ClientCard currentCard)
        {
            if (HaveOtherLV5OnField(currentCard))
                return true;
            if (Util.GetBotAvailZonesFromExtraDeck() == 0)
                return false;
            int lv5Count = 0;
            foreach (ClientCard card in Bot.Hand)
            {
                if (card.IsCode(CardId.SolarWindJammer) && Bot.GetMonsterCount() == 0)
                    ++lv5Count;
                if (card.IsCode(CardId.ZWEagleClaw) && Enemy.LifePoints - Bot.LifePoints >= 2000 && !Bot.HasInMonstersZone(CardId.ZWEagleClaw))
                    ++lv5Count;
                if (card.IsCode(CardId.InstantFusion) && !InstantFusionUsed)
                    ++lv5Count;
                if (card.IsCode(CardId.QuickdrawSynchron) && Bot.Hand.Count(c => c != currentCard && c.Level == 4) >= 2)
                    ++lv5Count;
                if (card.IsCode(CardId.MistArchfiend, CardId.WindUpSoldier, CardId.StarDrawing, CardId.ChronomalyGoldenJet) && !NormalSummoned)
                    ++lv5Count;
                if (card.IsCode(CardId.DoubleSummon) && UseDoubleSummon())
                    ++lv5Count;
            }
            if (lv5Count >= 2)
                return true;
            return false;
        }

        private bool WindUpSoldierEffect()
        {
            return HaveOtherLV5OnField(Card);
        }

        private bool ChronomalyGoldenJetEffect()
        {
            return Card.Level == 4;
        }

        private bool UseDoubleSummon()
        {
            return NormalSummoned && !DoubleSummonUsed && Bot.HasInHand(new[]
            {
                CardId.WindUpSoldier,
                CardId.StarDrawing,
                CardId.ChronomalyGoldenJet,
                CardId.MistArchfiend
            });
        }

        private bool DoubleSummonEffect()
        {
            if (!UseDoubleSummon())
                return false;
            NormalSummoned = false;
            DoubleSummonUsed = true;
            return true;
        }

        private bool CyberDragonNovaSummon()
        {
            return !CyberDragonInfinitySummoned;
        }

        private bool CyberDragonNovaEffect()
        {
            if (ActivateDescription == Util.GetStringId(CardId.CyberDragonNova, 0))
            {
                return true;
            }
            else if (Card.Location == CardLocation.Grave)
            {
                AI.SelectPosition(CardPosition.FaceUpDefence);
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool CyberDragonInfinitySummon()
        {
            CyberDragonInfinitySummoned = true;
            return true;
        }

        private bool CyberDragonInfinityEffect()
        {
            if (Duel.CurrentChain.Count > 0)
                return Duel.LastChainPlayer == 1;
            return Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && !c.HasType(CardType.Token) &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
        }

        private bool Number61VolcasaurusSummon()
        {
            return Util.IsOneEnemyBetterThanValue(2000, false);
        }

        private ClientCard GetVolcasaurusTarget(IEnumerable<ClientCard> cards)
        {
            List<ClientCard> targets = cards.Where(c => c.IsFaceup() && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            return targets.GetFloodgate() ?? targets.GetDangerousMonster() ?? targets.GetInvincibleMonster()
                ?? targets.FirstOrDefault(c => c.IsAttack() && c.Attack >= 2000);
        }

        private bool Number61VolcasaurusEffect()
        {
            if (GetVolcasaurusTarget(Enemy.GetMonsters()) == null)
                return false;
            Number61VolcasaurusUsed = true;
            return true;
        }

        private bool GaiaDragonTheThunderChargerSummon()
        {
            if (Number61VolcasaurusUsed && Bot.HasInMonstersZone(CardId.Number61Volcasaurus))
            {
                AI.SelectMaterials(CardId.Number61Volcasaurus);
                return true;
            }
            foreach (ClientCard monster in Bot.GetMonsters())
            {
                if (monster.HasType(CardType.Xyz) && !monster.HasXyzMaterial())
                {
                    AI.SelectMaterials(monster);
                    return true;
                }
            }
            return false;
        }

        private bool XyzRebornEffect()
        {
            if (!UniqueFaceupSpell())
                return false;
            AI.SelectCard(
                CardId.CyberDragonInfinity,
                CardId.CyberDragonNova,
                CardId.TirasKeeperOfGenesis,
                CardId.SharkFortress,
                CardId.Number61Volcasaurus,
                CardId.GaiaDragonTheThunderCharger
                );
            return true;
        }

        private bool XyzUnitEffect()
        {
            if (Card.EquipTarget != null)
                return !Card.EquipTarget.HasXyzMaterial();
            foreach (ClientCard monster in Bot.GetMonsters())
            {
                if (monster.IsFaceup() && monster.HasType(CardType.Xyz) && !monster.IsShouldNotBeTarget())
                {
                    AI.SelectCard(monster);
                    return true;
                }
            }
            return false;
        }

        private bool PanzerDragonEffect()
        {
            ClientCard target = Util.GetBestEnemyCard();
            if (target != null)
            {
                AI.SelectCard(target);
                return true;
            }
            return false;
        }

        private bool XyzVeilEffect()
        {
            if (!UniqueFaceupSpell())
                return false;
            foreach (ClientCard monster in Bot.GetMonsters())
            {
                if (monster.HasType(CardType.Xyz))
                    return true;
            }
            return false;
        }

        private bool HaveOtherLV5OnField(ClientCard card)
        {
            foreach (ClientCard monster in Bot.GetMonsters())
            {
                if (monster.HasType(CardType.Monster) &&
                    !monster.HasType(CardType.Xyz) &&
                    Util.GetBotAvailZonesFromExtraDeck(monster) > 0 &&
                    (monster.Level == 5
                    || monster.IsCode(CardId.StarDrawing)
                    || monster.IsCode(CardId.WindUpSoldier) && !monster.Equals(card)))
                    return true;
            }
            return false;
        }
    }
}
