using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("RabbitBeat", "AI_RabbitBeat")]
    class RabbitBeatExecutor : DefaultExecutor
    {
        private class CardId
        {
            public const int Gorz = 44330098; // 冥府之使者 格斯
            public const int CyberDragon = 70095154; // 电子龙
            public const int ThunderKing = 71564252; // 雷王
            public const int Trunade = 42703248; // 飓风
            public const int DarkHole = 53129443; // 黑洞
            public const int Reborn = 83764718; // 死者苏生
            public const int Typhoon = 5318639; // 旋风
            public const int Lance = 27243130; // 禁忌的圣枪
            public const int Duality = 98645731; // 强欲而谦虚之壶
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int Torrential = 53582587; // 激流葬
            public const int Bottomless = 29401950; // 奈落的落穴
            public const int Warning = 84749824; // 神之警告
            public const int Judgment = 41420027; // 神之宣告
            public const int Dustshoot = 64697231; // 滑槽
            public const int Prison = 70342110; // 次元幽闭
            public const int Utopia = 84013237; // No.39 希望皇 霍普
            public const int Pearl = 71594310; // 宝石骑士·珍珠
            public const int Roach = 37926346; // 侵入魔鬼·蟑蠊
            public const int Saber = 37265642; // 剑角龙
            public const int Warwolf = 69247929; // 基因狼人
            public const int Breaker = 71413901; // 魔导战士 破坏者
            public const int Rabbit = 85138716; // 救援兔
            public const int WarriorLady = 7572887; // 异次元的女战士
            public const int Book = 14087893; // 月之书
            public const int Laggia = 74294676; // 进化帝·半鸟龙
            public const int Merrowgeist = 76372778; // 邪遗式人鱼风灵
            public const int ShockMaster = 54719828; // No.16 色之支配者
            public const int Disigma = 39987164; // 双西格马大日
            public const int Zenmaister = 68597372; // 发条机甲 发条大师
            public const int Tiras = 31386180; // 始祖守护者 提拉斯
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Fortress = 79229522; // 嵌合要塞龙
        }

        public RabbitBeatExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.Laggia, Negate);
            AddExecutor(ExecutorType.Activate, CardId.Roach, () => Duel.SummoningCards.Any(c => c.Controller == 1));
            AddExecutor(ExecutorType.Activate, CardId.Utopia, () => Duel.Player == 1 && Duel.LastChainPlayer != 0 &&
                Enemy.BattlingMonster != null && (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, CardId.Merrowgeist);
            AddExecutor(ExecutorType.Activate, CardId.ThunderKing, () => Duel.SummoningCards.Any(c => c.Controller == 1 && (c.Attack >= Card.Attack || c.IsExtraCard())));
            AddExecutor(ExecutorType.Activate, CardId.WarriorLady, () => Enemy.BattlingMonster != null &&
                (Enemy.BattlingMonster.GetDefensePower() >= Card.Attack || Enemy.BattlingMonster.IsMonsterInvincible()));
            AddExecutor(ExecutorType.Activate, CardId.Lance, DefaultForbiddenLance);
            // 滑槽结算时由基类 DefaultExecutor.OnSelectCard 选择返回牌组的怪兽。
            AddExecutor(ExecutorType.Activate, CardId.Dustshoot);
            AddExecutor(ExecutorType.Activate, CardId.Warning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.Judgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Trunade, DefaultGiantTrunade);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DefaultDarkHole);
            AddExecutor(ExecutorType.Activate, CardId.Prison, () => !Util.HasChainedTrap(0) && Enemy.BattlingMonster != null);
            AddExecutor(ExecutorType.Activate, CardId.Book, DefaultBookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.Disigma, () => !DefaultIsEffectLikelyToBeNegated(Card) && DisigmaTarget() != null);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);

            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.Fortress, () => Enemy.GetFaceupMonsters().Any(c => c.HasRace(CardRace.Machine)));
            AddExecutor(ExecutorType.Activate, CardId.Rabbit, Rabbit);
            AddExecutor(ExecutorType.Summon, CardId.Rabbit, () => !resolvedEffectIdList.Contains(CardId.Duality) && !DefaultWouldCardBeNegatedOnField(Card, leavesFieldAsCost: true) &&
                (Bot.GetCardCountInDeck(CardId.Saber) >= 2 || Bot.GetCardCountInDeck(CardId.Warwolf) >= 2));
            AddExecutor(ExecutorType.Activate, CardId.Breaker, Breaker);
            AddExecutor(ExecutorType.Summon, CardId.Breaker, () => Util.GetBestEnemySpell(canBeTarget: true) != null);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, DefaultMonsterReborn);
            AddExecutor(ExecutorType.Activate, CardId.Duality, Duality);
            AddExecutor(ExecutorType.Summon, CardId.WarriorLady, () => Util.GetBestPower(Enemy) > 2000);
            AddExecutor(ExecutorType.Summon, CardId.Warwolf, () => Util.GetBestPower(Enemy) == 1900);
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing);
            AddExecutor(ExecutorType.Summon, CardId.Saber, () => Bot.HasInMonstersZone(CardId.Saber));
            AddExecutor(ExecutorType.Summon, CardId.Warwolf);
            AddExecutor(ExecutorType.Summon, CardId.Saber);
            AddExecutor(ExecutorType.Summon, CardId.Breaker);
            AddExecutor(ExecutorType.MonsterSet, CardId.WarriorLady);

            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, DefaultBrionacSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Tiras, () =>
            {
                var materials = Bot.GetFaceupMonsters().Where(c => c.Level == 5 && !c.HasType(CardType.Token))
                    .OrderBy(c => c.Attack).Take(2).ToList();
                if (materials.Count < 2 || DefaultCanDealMoreDamageSeparately(materials))
                    return false;
                AI.SelectMaterials(materials);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Disigma, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Laggia, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.ShockMaster, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Pearl, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Roach, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Zenmaister, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Merrowgeist, RankFour);
            // 宣言怪兽也会封住自己的兔子和半鸟龙，等展开结束再决定。
            AddExecutor(ExecutorType.Activate, CardId.ShockMaster, () =>
            {
                if (DefaultIsEffectLikelyToBeNegated(Card) || !Util.IsTurn1OrMain2())
                    return false;
                AI.SelectOption(Bot.HasInMonstersZone(CardId.Laggia, true, true, true) ||
                    Bot.HasInMonstersZone(CardId.Roach, true, true, true) || Bot.HasInMonstersZone(CardId.ThunderKing, notDisabled: true, faceUp: true) ? 1 : 0);
                return true;
            });
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, DefaultLimitedSpellSet);
        }

        private bool Rabbit()
        {
            if (DefaultIsEffectLikelyToBeNegated(Card, leavesFieldAsCost: true))
                return false;
            bool push = !Util.IsTurn1OrMain2() && (Util.GetBestPower(Enemy) == 1900 ||
                Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) - Card.Attack + 4000 >= Enemy.LifePoints);
            if (push || Bot.GetCardCountInDeck(CardId.Saber) < 2)
                AI.SelectCard(CardId.Warwolf, CardId.Saber);
            else
                AI.SelectCard(CardId.Saber, CardId.Warwolf);
            return true;
        }

        private ClientCard DisigmaTarget()
        {
            return Util.GetBestEnemyMonster(Enemy.GetFaceupMonsters().Where(c => c.IsAttack() && c.HasType(CardType.Effect) &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()), true);
        }

        private bool RankFour()
        {
            int required = Card.IsCode(CardId.Disigma, CardId.ShockMaster) ? 3 : 2;
            List<ClientCard> materials = Bot.GetFaceupMonsters()
                .Where(c => c.Level == 4 && !c.HasType(CardType.Token) && (!Card.IsCode(CardId.Laggia) || c.HasRace(CardRace.Dinosaur)))
                .OrderByDescending(c => c.LastLocation == CardLocation.Deck && c.HasType(CardType.Normal))
                .ThenBy(c => c.IsCode(CardId.ThunderKing)).ThenBy(c => c.Attack).Take(required).ToList();
            if (materials.Count < required)
                return false;

            int power = Util.GetBestPower(Enemy);
            bool temporary = materials.Any(c => c.LastLocation == CardLocation.Deck && c.HasType(CardType.Normal));
            if (Card.IsCode(CardId.Disigma))
            {
                ClientCard target = DisigmaTarget();
                if (Bot.GetSpellCountWithoutField() >= 5 || target == null ||
                    target.Attack < 2600 && !target.IsFloodgate() && !target.IsMonsterInvincible())
                    return false;
            }
            if (Card.IsCode(CardId.ShockMaster) && (!temporary || !Util.IsTurn1OrMain2() || power >= Card.Attack ||
                materials.Any(c => c.IsCode(CardId.ThunderKing) && !c.IsDisabled())))
                return false;
            // 兔子拉出的两只怪兽可先分别攻击，主要阶段二再叠放，避开结束阶段的破坏。
            if (!Card.IsCode(CardId.Disigma) && !Util.IsTurn1OrMain2() && power < materials.Min(c => c.Attack) &&
                (!Card.IsCode(CardId.Laggia) || Enemy.GetSpellCount() == 0))
                return false;
            if (Card.IsCode(CardId.Laggia) && power >= Card.Attack && power < 2600 && Bot.HasInExtra(CardId.Pearl) &&
                !Bot.HasInHand(CardId.Lance) && !Bot.HasInSpellZone(CardId.Lance))
                return false;
            if (Card.IsCode(CardId.Pearl) && (power < 2400 || power >= Card.Attack))
                return false;
            if (Card.IsCode(CardId.Roach) && (!temporary || power >= Card.Attack))
                return false;
            if (Card.IsCode(CardId.Utopia, CardId.Zenmaister) && !temporary && power < materials.Max(c => c.Attack))
                return false;
            if (Card.IsCode(CardId.Merrowgeist) && !temporary)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0 && min == 1 && max == 1)
            {
                if (source.IsCode(CardId.Disigma) && hint == HintMsg.Equip)
                {
                    ClientCard target = DisigmaTarget();
                    return cards.OrderByDescending(c => c == target).ThenByDescending(c => c.Attack).Take(1).ToList();
                }
                if (source.IsCode(CardId.Tiras) && hint == HintMsg.Destroy)
                {
                    ClientCard target = Util.GetProblematicEnemyCard() ?? Util.GetBestEnemyCard();
                    return cards.OrderByDescending(c => c == target).ThenByDescending(c => c.Attack).Take(1).ToList();
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        private bool Negate()
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain == null)
                return Duel.SummoningCards.Any(c => c.Controller == 1);
            if (chain.Controller != 1 || !chain.IsSpell() && !chain.IsTrap())
                return false;
            if (chain.IsCode(CardId.Typhoon))
                return Bot.GetSpells().Any(c => Util.IsChainTarget(c) && c.IsCode(CardId.Warning, CardId.Judgment, CardId.MirrorForce));
            return !chain.IsCode(CardId.Duality) || Enemy.Hand.Count <= 1;
        }

        private bool Breaker()
        {
            if (ActivateDescription == Util.GetStringId(CardId.Breaker, 0))
                return true;
            ClientCard target = Util.GetBestEnemySpell(canBeTarget: true);
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Duality) && !Duel.IsCurrentSolvingChainNegated())
                resolvedEffectIdList.Add(CardId.Duality);
        }

        private bool Duality()
        {
            if (Bot.HasInMonstersZone(CardId.ThunderKing, true, false, true) || Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true))
                return false;
            AI.SelectCard(CardId.Rabbit, CardId.DarkHole, CardId.ThunderKing, CardId.Warwolf, CardId.Breaker, CardId.Warning, CardId.Prison,
                CardId.Reborn, CardId.MirrorForce, CardId.Torrential, CardId.Bottomless, CardId.Judgment, CardId.Lance, CardId.Book,
                CardId.Typhoon, CardId.Saber, CardId.WarriorLady, CardId.CyberDragon, CardId.Gorz, CardId.Trunade, CardId.Dustshoot, CardId.Duality);
            return true;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.IsCode(CardId.WarriorLady) && !attacker.IsDisabled() && !defender.IsMonsterHasPreventActivationEffectInBattle() &&
                defender.RealPower - attacker.Attack < Bot.LifePoints)
                defender.RealPower = 0;
            else if (Bot.HasInHandOrInSpellZone(CardId.Lance) && DefaultCanWinBattleWithForbiddenLance(attacker.Attack, defender))
                defender.RealPower -= 800;
            return base.OnPreBattleBetween(attacker, defender);
        }
    }
}
