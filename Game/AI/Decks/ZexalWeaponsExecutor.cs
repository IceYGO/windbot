using System.Linq;
using System.Collections.Generic;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Zexal Weapons", "AI_ZexalWeapons")]
    class ZexalWeaponsExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int CyberDragon = 70095154;
            public const int ZwTornadoBringer = 81471108;
            public const int ZwLightningBlade = 45082499;
            public const int ZwAsuraStrike = 40941889;
            public const int SolarWindJammer = 33911264;
            public const int PhotonTrasher = 65367484;
            public const int StarDrawing = 24610207;
            public const int SacredCrane = 30914564;
            public const int Goblindbergh = 25259669;
            public const int Honest = 37742478;
            public const int Kagetokage = 94656263;
            public const int HeroicChallengerExtraSword = 34143852;
            public const int TinGoldfish = 18063928;
            public const int SummonerMonk = 423585;
            public const int InstantFusion = 1845204;
            public const int Raigeki = 12580477;
            public const int ReinforcementOfTheArmy = 32807846;
            public const int DarkHole = 53129443;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int BreakthroughSkill = 78474168;
            public const int SolemnWarning = 84749824;
            public const int SolemnStrike = 40605147;
            public const int XyzChangeTactics = 11705261;

            public const int FlameSwordsman = 45231177;
            public const int DarkfireDragon = 17881964;
            public const int GaiaDragonTheThunderCharger = 91949988;
            public const int ZwLionArms = 60992364;
            public const int AdreusKeeperOfArmageddon = 94119480;
            public const int Number61Volcasaurus = 29669359;
            public const int GemKnightPearl = 71594310;
            public const int UtopiaDouble = 62517849;
            public const int DoubleOrNothing = 94770493;
            public const int Number39Utopia = 84013237;
            public const int NumberS39UtopiaOne = 86532744;
            public const int NumberS39UtopiatheLightning = 56832966;
            public const int MaestrokeTheSymphonyDjinn = 25341652;
            public const int GagagaCowboy = 12014404;
        }

        private ClientCard doubleOrNothingTarget;

        public ZexalWeaponsExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // Quick spells
            AddExecutor(ExecutorType.Activate, CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);

            // Spell cards
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DefaultDarkHole);
            AddExecutor(ExecutorType.Activate, CardId.Raigeki, DefaultRaigeki);
            AddExecutor(ExecutorType.Activate, CardId.ReinforcementOfTheArmy, ReinforcementOfTheArmy);
            AddExecutor(ExecutorType.Activate, CardId.XyzChangeTactics, XyzChangeTactics);

            // XYZ summons
            AddExecutor(ExecutorType.SpSummon, CardId.UtopiaDouble, UtopiaDoubleSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Number39Utopia);
            AddExecutor(ExecutorType.SpSummon, CardId.NumberS39UtopiaOne, UpgradeUtopia);
            AddExecutor(ExecutorType.SpSummon, CardId.NumberS39UtopiatheLightning, UpgradeUtopia);
            AddExecutor(ExecutorType.SpSummon, CardId.Number61Volcasaurus, Number61Volcasaurus);
            AddExecutor(ExecutorType.SpSummon, CardId.ZwLionArms);
            AddExecutor(ExecutorType.SpSummon, CardId.AdreusKeeperOfArmageddon);

            // XYZ effects
            AddExecutor(ExecutorType.Activate, CardId.UtopiaDouble, UtopiaDoubleEffect);
            AddExecutor(ExecutorType.Activate, CardId.DoubleOrNothing, DoubleOrNothingEffect);
            AddExecutor(ExecutorType.Activate, CardId.Number39Utopia, Number39Utopia);
            AddExecutor(ExecutorType.Activate, CardId.NumberS39UtopiatheLightning, DefaultNumberS39UtopiaTheLightningEffect);
            AddExecutor(ExecutorType.Activate, CardId.ZwLionArms, ZwLionArms);
            AddExecutor(ExecutorType.Activate, CardId.AdreusKeeperOfArmageddon);
            AddExecutor(ExecutorType.Activate, CardId.Number61Volcasaurus);

            // Weapons
            AddExecutor(ExecutorType.Activate, CardId.ZwTornadoBringer, ZwWeapon);
            AddExecutor(ExecutorType.Activate, CardId.ZwLightningBlade, ZwWeapon);
            AddExecutor(ExecutorType.Activate, CardId.ZwAsuraStrike, ZwWeapon);


            // Special summons
            AddExecutor(ExecutorType.SpSummon, CardId.PhotonTrasher);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.SolarWindJammer, SolarWindJammer);

            AddExecutor(ExecutorType.Activate, CardId.InstantFusion, InstantFusion);

            // Normal summons
            AddExecutor(ExecutorType.Summon, CardId.Goblindbergh, GoblindberghFirst);
            AddExecutor(ExecutorType.Summon, CardId.TinGoldfish, GoblindberghFirst);
            AddExecutor(ExecutorType.Summon, CardId.SummonerMonk, SummonerMonkSummonFirst);
            AddExecutor(ExecutorType.Summon, CardId.StarDrawing);
            AddExecutor(ExecutorType.Summon, CardId.SacredCrane);
            AddExecutor(ExecutorType.Summon, CardId.HeroicChallengerExtraSword);
            AddExecutor(ExecutorType.Summon, CardId.Goblindbergh);
            AddExecutor(ExecutorType.Summon, CardId.TinGoldfish);
            AddExecutor(ExecutorType.Summon, CardId.SummonerMonk);
            AddExecutor(ExecutorType.Summon, CardId.ZwAsuraStrike, ZwAsuraStrikeSummon);
            AddExecutor(ExecutorType.Summon, CardId.Honest);

            // Summons: Effects
            AddExecutor(ExecutorType.Activate, CardId.Goblindbergh, GoblindberghEffect);
            AddExecutor(ExecutorType.Activate, CardId.TinGoldfish, GoblindberghEffect);
            AddExecutor(ExecutorType.Activate, CardId.Kagetokage, KagetokageEffect);
            AddExecutor(ExecutorType.Activate, CardId.SummonerMonk, SummonerMonkEffect);
            AddExecutor(ExecutorType.Activate, CardId.Honest, HonestEffect);

            // Reposition
            AddExecutor(ExecutorType.Repos, MonsterRepos);

            // Spummon GaiaDragonTheThunderCharger if Volcasaurus or ZwLionArms had been used
            AddExecutor(ExecutorType.SpSummon, CardId.GaiaDragonTheThunderCharger);

            // Set and activate traps
            AddExecutor(ExecutorType.SpellSet, SpellSet);

            AddExecutor(ExecutorType.Activate, CardId.BreakthroughSkill, DefaultBreakthroughSkill);
            AddExecutor(ExecutorType.Activate, CardId.SolemnWarning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.SolemnStrike, DefaultSolemnStrike);
        }

        public override bool OnSelectHand()
        {
            return false;
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.DoubleOrNothing) && !Duel.IsCurrentSolvingChainNegated())
                doubleOrNothingTarget = info.Targets.FirstOrDefault();
        }

        public override void OnNewPhase()
        {
            base.OnNewPhase();
            doubleOrNothingTarget = null;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // 翻倍机会在第二次攻击的伤害步骤才改变攻击力，选目标时手牌中的魔法已被消耗。
            if (attacker == doubleOrNothingTarget || CanUseDoubleOrNothing(attacker) && IsDoubleOrNothingLethal(defender, attacker.Attack))
                attacker.RealPower = attacker.Attack * 2;
            else if (!defender.IsMonsterHasPreventActivationEffectInBattle() && attacker.Attribute == (int)CardAttribute.Light && Bot.HasInHand(CardId.Honest))
                attacker.RealPower += defender.Attack;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override IList<ClientCard> OnSelectXyzMaterial(IList<ClientCard> cards, int min, int max)
        {
            IList<ClientCard> result = Util.SelectPreferredCards(new[] {
                CardId.StarDrawing,
                CardId.SolarWindJammer,
                CardId.Goblindbergh
            }, cards, min, max);
            return Util.CheckSelectCount(result, cards, min, max);
        }

        private bool UtopiaDoubleSummon()
        {
            return Duel.Phase == DuelPhase.Main1 && Duel.MainPhase.CanBattlePhase && Bot.HasInDeck(CardId.DoubleOrNothing) &&
                Bot.HasInExtra(CardId.Number39Utopia) && Bot.GetSpellCountWithoutField() < 5 &&
                Enemy.GetMonsters().Any(c => IsDoubleOrNothingLethal(c, 5000));
        }

        private bool IsDoubleOrNothingLethal(ClientCard defender, int attack)
        {
            return defender.IsFaceup() && defender.IsAttack() && attack * 2 - defender.Attack >= Enemy.LifePoints &&
                !defender.IsMonsterDangerous() && !defender.IsMonsterHasPreventActivationEffectInBattle();
        }

        private bool CanUseDoubleOrNothing(ClientCard attacker)
        {
            return Duel.Player == 0 && attacker.IsCode(CardId.Number39Utopia) && attacker.HasXyzMaterial() &&
                !DefaultCheckWhetherCardIsNegated(attacker) && Bot.GetSpellCountWithoutField() < 5 && !DefaultSpellMustSetFirst() &&
                Bot.Hand.Any(c => c.IsCode(CardId.DoubleOrNothing) && !DefaultSpellWillBeNegated(c));
        }

        private bool UtopiaDoubleEffect()
        {
            if (Card.IsDisabled() || !Bot.HasInExtra(CardId.Number39Utopia))
                return false;
            AI.SelectCard(Card.Overlays.ToList());
            AI.SelectNextCard(CardId.DoubleOrNothing);
            AI.SelectThirdCard(CardId.Number39Utopia);
            AI.SelectPosition(CardPosition.FaceUpAttack);
            return true;
        }

        private bool DoubleOrNothingEffect()
        {
            return Duel.Player == 0;
        }

        private bool KeepDoubleOrNothing()
        {
            return Duel.Phase == DuelPhase.Main1 && Duel.MainPhase.CanBattlePhase && Bot.HasInHand(CardId.DoubleOrNothing) &&
                Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Number39Utopia) && c.Overlays.Contains(CardId.UtopiaDouble));
        }

        private bool UpgradeUtopia()
        {
            // 翻倍拉出的霍普必须保留到战斗阶段，才能主动无效自己的攻击。
            return !KeepDoubleOrNothing();
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            if (attacker == doubleOrNothingTarget || CanUseDoubleOrNothing(attacker))
                defenders = defenders.OrderByDescending(c => IsDoubleOrNothingLethal(c, attacker.Attack))
                    .ThenByDescending(c => c.IsFaceup() && c.IsAttack()).ThenBy(c => c.Attack).ToList();
            return base.OnSelectAttackTarget(attacker, defenders);
        }

        private bool Number39Utopia()
        {
            if (Duel.Player == 0)
                return Bot.BattlingMonster == Card && CanUseDoubleOrNothing(Card) &&
                    Enemy.BattlingMonster != null && Enemy.BattlingMonster.IsAttack();
            if (!Util.HasChainedTrap(0) && Duel.Player == 1 && Duel.Phase == DuelPhase.BattleStart && Card.HasXyzMaterial(2))
                return true;
            return false;
        }

        private bool Number61Volcasaurus()
        {
            return Util.IsOneEnemyBetterThanValue(2000, false);
        }

        private bool ZwLionArms()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (ActivateDescription == Util.GetStringId(CardId.ZwLionArms, 0))
            {
                AI.SelectCard(Card.Overlays.ToList());
                AI.SelectNextCard(Bot.HasInHand(CardId.ZwTornadoBringer) ? CardId.ZwLightningBlade : CardId.ZwTornadoBringer,
                    CardId.ZwLightningBlade, CardId.ZwAsuraStrike);
                return true;
            }
            if (Card.Location == CardLocation.SpellZone)
                return Enemy.GetMonsterCount() > 0;
            return ZwWeapon();
        }

        private bool ZwWeapon()
        {
            if (DefaultCheckWhetherCardIsNegated(Card) || Bot.GetSpellCountWithoutField() >= 4 && KeepDoubleOrNothing())
                return false;
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c.HasSetcode(0x107f))
                .OrderByDescending(c => c.IsCode(CardId.NumberS39UtopiatheLightning))
                .ThenByDescending(c => c.Attack).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool ReinforcementOfTheArmy()
        {
            bool starter = Bot.Hand.Any(c => c.IsCode(CardId.Goblindbergh, CardId.TinGoldfish, CardId.SummonerMonk));
            if (Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.PhotonTrasher) &&
                (starter || Bot.HasInHand(CardId.InstantFusion)))
                AI.SelectCard(CardId.PhotonTrasher, CardId.Goblindbergh);
            else
                AI.SelectCard(CardId.Goblindbergh, CardId.PhotonTrasher);
            return true;
        }

        private bool InstantFusion()
        {
            if (Bot.LifePoints <= 1000)
                return false;
            int count4 = 0;
            int count5 = 0;
            foreach (ClientCard card in Bot.GetMonsters())
            {
                if (card.Level == 5)
                    ++count5;
                if (card.Level == 4)
                    ++count4;
            }
            if (count5 == 1 && Bot.HasInExtra(CardId.FlameSwordsman) && (count4 != 1 || !Bot.HasInExtra(CardId.DarkfireDragon)))
            {
                AI.SelectCard(CardId.FlameSwordsman);
                return true;
            }
            else if (count4 == 1 && Bot.HasInExtra(CardId.DarkfireDragon))
            {
                AI.SelectCard(CardId.DarkfireDragon);
                return true;
            }
            return false;
        }

        private bool XyzChangeTactics()
        {
            if (Card.Location == CardLocation.Hand && Bot.GetSpellCountWithoutField() >= 4 && KeepDoubleOrNothing())
                return false;
            return Bot.LifePoints > 500 && Bot.Deck.Count > 1 &&
                (Card.Location == CardLocation.SpellZone || !Bot.HasInHand(CardId.SummonerMonk) ||
                 Bot.Hand.Count(c => c.IsSpell()) > 1 || Bot.GetMonsterCount() > 0);
        }

        private bool GoblindberghFirst()
        {
            foreach (ClientCard card in Bot.Hand.GetMonsters())
            {
                if (!card.Equals(Card) && card.Level == 4)
                    return true;
            }
            return false;
        }

        private bool GoblindberghEffect()
        {
            AI.SelectCard(
                CardId.SacredCrane,
                CardId.HeroicChallengerExtraSword,
                CardId.StarDrawing,
                CardId.SummonerMonk,
                CardId.Goblindbergh,
                CardId.TinGoldfish,
                CardId.ZwAsuraStrike,
                CardId.Honest
                );
            return true;
        }

        private bool KagetokageEffect()
        {
            var lastChainCard = Util.GetLastChainCard();
            if (lastChainCard == null) return true;
            return !lastChainCard.IsCode(CardId.Goblindbergh, CardId.TinGoldfish);
        }

        private bool SummonerMonkSummonFirst()
        {
            return Bot.Hand.Any(CanDiscardForSummonerMonk);
        }

        private bool CanDiscardForSummonerMonk(ClientCard card)
        {
            return card.IsSpell() && (!card.IsCode(CardId.DoubleOrNothing) || !KeepDoubleOrNothing());
        }

        private bool SummonerMonkEffect()
        {
            ClientCard cost = Bot.Hand.Where(CanDiscardForSummonerMonk)
                .OrderByDescending(c => c.IsCode(CardId.XyzChangeTactics) && Bot.HasInSpellZone(CardId.XyzChangeTactics))
                .ThenByDescending(c => c.IsCode(CardId.DarkHole, CardId.MysticalSpaceTyphoon)).FirstOrDefault();
            if (cost == null || Card.IsDisabled())
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(CardId.SacredCrane, CardId.StarDrawing, CardId.Goblindbergh, CardId.TinGoldfish);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool ZwAsuraStrikeSummon()
        {
            return Bot.HasInHand(new[] { CardId.Kagetokage, CardId.InstantFusion }) ||
                Bot.GetFaceupMonsters().Any(c => c.Level == 4) || Bot.GetMonsterCount() == 0;
        }

        private bool HonestEffect()
        {
            return !Card.IsDisabled() && DefaultHonestEffect();
        }

        private bool SolarWindJammer()
        {
            // 画星宝宝已有四阶搭档时，保留帆船，除非简易融合能另做五阶。
            bool canFuse = Bot.HasInHand(CardId.InstantFusion) && Bot.LifePoints > 1000 && Bot.HasInExtra(CardId.FlameSwordsman);
            if (!canFuse && (!Bot.HasInHand(CardId.StarDrawing) ||
                Bot.HasInHand(new[] { CardId.Goblindbergh, CardId.TinGoldfish, CardId.Kagetokage })))
                return false;
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool SpellSet()
        {
            return (!Card.IsCode(CardId.DoubleOrNothing) || Util.IsTurn1OrMain2()) && DefaultSpellSet();
        }

        private bool MonsterRepos()
        {
            if (Card.IsCode(CardId.NumberS39UtopiatheLightning) && Card.IsAttack())
                return false;
            return base.DefaultMonsterRepos();
        }
    }
}
