using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("TourGuideRabbit", "AI_TourGuideRabbit")]
    class TourGuideRabbitExecutor : DefaultExecutor
    {
        private class CardId
        {
            public const int Gorz = 44330098; // 冥府之使者 格斯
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
            public const int Utopia = 84013237; // No.39 希望皇 霍普
            public const int Pearl = 71594310; // 宝石骑士·珍珠
            public const int Roach = 37926346; // 侵入魔鬼·蟑蠊
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int Kabazauls = 51934376; // 打大喷嚏的河马龙
            public const int Saber = 37265642; // 剑角龙
            public const int Veiler = 97268402; // 效果遮蒙者
            public const int Guaiba = 11012887; // 朱罗纪瓜巴龙
            public const int Rabbit = 85138716; // 救援兔
            public const int Sangan = 26202165; // 三眼怪
            public const int Guide = 10802915; // 由魔界到现世的死亡导游
            public const int Book = 14087893; // 月之书
            public const int Storm = 19613556; // 大风暴
            public const int Avarice = 67169062; // 贪欲之壶
            public const int Smashing = 97169186; // 地碎
            public const int Fiendish = 50078509; // 魔族之链
            public const int Prison = 70342110; // 次元幽闭
            public const int Break = 4178474; // 雷破
            public const int Laggia = 74294676; // 进化帝·半鸟龙
            public const int Dolkka = 42752141; // 进化帝·蛙颌翼龙
            public const int Leviair = 95992081; // 虚空海龙 利维艾尔
            public const int Zenmaines = 78156759; // 发条机雷 发条雷
            public const int Leviathan = 69610924; // No.17 海恶龙
            public const int Ray = 56840427; // 混沌No.39 希望皇 霍普雷
        }

        private bool _rabbitUsed;

        public TourGuideRabbitExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.Dolkka, () => DefaultShouldNegateLastChain() && !DefaultIsEffectLikelyToBeNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.Lance, DefaultForbiddenLance);
            AddExecutor(ExecutorType.Activate, CardId.Laggia, Laggia);
            AddExecutor(ExecutorType.Activate, CardId.Roach, () => Duel.SummoningCards.Any(c => c.Controller == 1));
            AddExecutor(ExecutorType.Activate, CardId.Utopia, () => Duel.Player == 1 && Duel.LastChainPlayer != 0 &&
                Enemy.BattlingMonster != null && (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, CardId.Zenmaines);
            AddExecutor(ExecutorType.Activate, CardId.Veiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.Fiendish, Fiendish);
            AddExecutor(ExecutorType.Activate, CardId.Storm, () => Enemy.GetSpellCount() >= 2 && DefaultHeavyStorm());
            AddExecutor(ExecutorType.Activate, CardId.Warning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.Judgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.Prison, () => Enemy.GetMonsters().Count(c => c.IsAttack()) == 1 && Prison());
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => Duel.LastChainPlayer != 0 && !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Prison, Prison);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DefaultDarkHole);
            AddExecutor(ExecutorType.Activate, CardId.Book, DefaultBookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.Break, RaigekiBreak);
            AddExecutor(ExecutorType.Activate, CardId.Guaiba);
            AddExecutor(ExecutorType.Activate, CardId.Avarice, Avarice);
            AddExecutor(ExecutorType.Activate, CardId.Rabbit, () =>
            {
                if (DefaultIsEffectLikelyToBeNegated(Card, leavesFieldAsCost: true))
                    return false;
                // 首回合直接叠放时先用河马龙，保留剑角龙的打点。某一组只剩两只时优先用掉，免得再抽一只就断掉下一轮。
                int sabers = Bot.GetCardCountInDeck(CardId.Saber);
                int hippos = Bot.GetCardCountInDeck(CardId.Kabazauls);
                if (hippos >= 2 && (sabers < 2 || sabers == 3 && (hippos == 2 || Util.IsTurn1OrMain2())))
                    AI.SelectCard(CardId.Kabazauls);
                else
                    AI.SelectCard(CardId.Saber);
                _rabbitUsed = true;
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Guide, () => !DefaultIsEffectLikelyToBeNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.Leviair, () => !DefaultIsEffectLikelyToBeNegated(Card) && LeviairTarget() != null);
            AddExecutor(ExecutorType.Activate, CardId.Leviathan, () => Card.Overlays.Count > 1 ||
                Util.GetBestPower(Enemy) >= Card.Attack && Util.GetBestPower(Enemy) < Card.Attack + 500);
            AddExecutor(ExecutorType.Activate, CardId.Ray, () => !Util.IsTurn1OrMain2());
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);

            AddExecutor(ExecutorType.SpSummon, CardId.Leviair, RankThree);
            AddExecutor(ExecutorType.Summon, CardId.Guide, () => Bot.HasInBanished(CardId.Rabbit) && Bot.HasInExtra(CardId.Leviair) &&
                CanUseRabbit() && CanUseGuide());
            AddExecutor(ExecutorType.Summon, CardId.Rabbit, CanUseRabbit);
            AddExecutor(ExecutorType.Summon, CardId.Guaiba, () => !Util.IsTurn1OrMain2() && Bot.HasInDeck(CardId.Guaiba) &&
                Enemy.GetFaceupMonsters().Any(c => CanDefeatWithGuaiba(Card, c)));
            AddExecutor(ExecutorType.Summon, CardId.Guide, CanUseGuide);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, Revive);
            AddExecutor(ExecutorType.Activate, CardId.Smashing, () => DefaultSmashingGround() &&
                (Duel.MainPhase.SummonableCards.Count == 0 || Enemy.GetFaceupMonsters().Any(c =>
                    c.GetDefensePower() >= 1700 || c.IsMonsterDangerous() || c.IsFloodgate())));
            AddExecutor(ExecutorType.Activate, CardId.Duality, () =>
            {
                // 兔、导游、苏生先行动。场上能叠放或瓜巴龙能战破时，也要保留特召。
                if (Bot.GetFaceupMonsters().Any(c => c.Level == 4) &&
                    (Duel.MainPhase.SummonableCards.Any(c => c.Level == 4) || Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsExtraCard())))
                    return false;
                if (!Util.IsTurn1OrMain2() && Bot.HasInDeck(CardId.Guaiba) &&
                    Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Guaiba) && Enemy.GetMonsters().Any(d => CanDefeatWithGuaiba(c, d))))
                    return false;
                List<int> picks = new List<int>();
                if (CanUseRabbit())
                {
                    if (Bot.HasInBanished(CardId.Rabbit) && Bot.GetCardCountInDeck(CardId.Guide) > 1)
                        picks.Add(CardId.Guide);
                    picks.Add(CardId.Rabbit);
                }
                if (Bot.GetCardCountInDeck(CardId.Guide) > 1 || Bot.HasInDeck(CardId.Sangan))
                    picks.Add(CardId.Guide);
                if (Util.IsOneEnemyBetter())
                    picks.AddRange(new[] { CardId.DarkHole, CardId.Smashing, CardId.Prison });
                picks.AddRange(new[] { CardId.Reborn, CardId.Storm, CardId.Warning, CardId.Lance, CardId.Judgment,
                    CardId.Bottomless, CardId.MirrorForce, CardId.Prison, CardId.Saber, CardId.Guaiba, CardId.Veiler,
                    CardId.Torrential, CardId.Book, CardId.Fiendish, CardId.Typhoon, CardId.DarkHole, CardId.Smashing,
                    CardId.Sangan, CardId.Gorz, CardId.Kabazauls, CardId.Avarice, CardId.Duality, CardId.Guide, CardId.Rabbit });
                AI.SelectCard(picks);
                return true;
            });
            AddExecutor(ExecutorType.Summon, CardId.Saber);
            AddExecutor(ExecutorType.Summon, CardId.Guaiba);
            AddExecutor(ExecutorType.Summon, CardId.Kabazauls);
            AddExecutor(ExecutorType.Summon, CardId.Veiler, () => DefaultHasCatastorTarget(2400) &&
                Bot.GetFaceupMonsters().Any(c => c.Level == 4 && !c.IsTuner()) && Bot.HasInExtra(CardId.Catastor));
            AddExecutor(ExecutorType.SpSummon, CardId.Ray, () => Bot.LifePoints <= 1000 && !Util.IsTurn1OrMain2());
            AddExecutor(ExecutorType.SpSummon, CardId.Pearl, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Dolkka, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Laggia, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Roach, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Leviathan, RankThree);
            AddExecutor(ExecutorType.SpSummon, CardId.Zenmaines, RankThree);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, DefaultBrionacSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, DefaultCatastorSummon);
            AddExecutor(ExecutorType.MonsterSet, CardId.Sangan);
            AddExecutor(ExecutorType.MonsterSet, CardId.Guide, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Rabbit, () => !CanUseRabbit() && Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, DefaultLimitedSpellSet);
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _rabbitUsed = false;
        }

        private bool CanUseRabbit()
        {
            return !_rabbitUsed && !DefaultWouldCardBeNegatedOnField(CardId.Rabbit, leavesFieldAsCost: true) && (Bot.GetCardCountInDeck(CardId.Saber) >= 2 || Bot.GetCardCountInDeck(CardId.Kabazauls) >= 2);
        }

        private bool CanUseGuide()
        {
            return !DefaultWouldCardBeNegatedOnField(Card) && (Bot.HasInDeck(CardId.Guide, CardId.Sangan) ||
                Bot.HasInHand(CardId.Sangan) || Bot.Hand.Count(c => c.IsCode(CardId.Guide)) > 1);
        }

        private bool CanDefeatWithGuaiba(ClientCard attacker, ClientCard defender)
        {
            if (defender.IsMonsterInvincible() || defender.IsMonsterDangerous())
                return false;
            return defender.GetDefensePower() < attacker.Attack ||
                Bot.HasInHandOrInSpellZone(CardId.Lance) && DefaultCanWinBattleWithForbiddenLance(attacker.Attack, defender);
        }

        private ClientCard LeviairTarget()
        {
            // 兔子已经用过或恐龙不足时，海龙仍可拉回被除外的打手，包括对方公开的怪兽。
            bool rabbit = CanUseRabbit();
            return Bot.Banished.Concat(Enemy.Banished)
                .Where(c => c.IsFaceup() && c.IsMonster() && c.Level > 0 && c.Level <= 4 &&
                    (c.IsCode(CardId.Rabbit) && rabbit || c.Attack >= 1700))
                .OrderByDescending(c => c.IsCode(CardId.Rabbit)).ThenByDescending(c => c.Attack).FirstOrDefault();
        }

        private bool Laggia()
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (DefaultIsEffectLikelyToBeNegated(Card))
                return false;
            if (chain == null)
            {
                // 半鸟龙一次耗尽两个素材。小型通常怪兽能直接战破时，留给后续的超量召唤或解场。
                return Duel.SummoningCards.Any(c => c.Controller == 1 &&
                    (c.IsExtraCard() || c.HasType(CardType.Effect) || c.Attack >= Card.Attack));
            }
            if (!DefaultShouldNegateLastChain() || !chain.IsSpell() && !chain.IsTrap())
                return false;
            if (chain.IsCode(CardId.Typhoon))
                return Bot.GetSpells().Any(c => Util.IsChainTarget(c) && c.IsCode(CardId.Warning, CardId.Judgment, CardId.MirrorForce));
            return !chain.IsCode(CardId.Duality) || Enemy.Hand.Count <= 1;
        }

        private bool RankThree()
        {
            List<ClientCard> pair = Bot.GetFaceupMonsters().Where(c => c.Level == 3 && !c.HasType(CardType.Token))
                .OrderByDescending(c => c.Owner == 1).ThenBy(c => c.Attack).Take(2).ToList();
            if (pair.Count != 2)
                return false;
            if (Card.IsCode(CardId.Leviair))
            {
                // 海龙占一个格子，复活的兔子除外后还须有两个主怪兽区放同名恐龙。
                ClientCard target = LeviairTarget();
                if (target == null || Bot.GetMonstersInMainZone().Except(pair).Count() > (target.IsCode(CardId.Rabbit) ? 2 : 3))
                    return false;
            }
            else
            {
                bool attack = !Util.IsTurn1OrMain2();
                int power = Util.GetBestPower(Enemy);
                if (attack && Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints && pair.All(c => c.Owner != 1))
                    return false;
                if (Card.IsCode(CardId.Leviathan) && (!attack || power >= 2500))
                    return false;
                if (Card.IsCode(CardId.Zenmaines) && attack && power < pair.Min(c => c.Attack) && pair.All(c => c.Owner != 1))
                    return false;
            }
            AI.SelectMaterials(pair);
            bool attackWithZenmaines = Card.IsCode(CardId.Zenmaines) && !Util.IsTurn1OrMain2() &&
                Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack >= 2500 && c.Attack < Bot.LifePoints);
            AI.SelectPosition(Card.IsCode(CardId.Zenmaines) && !attackWithZenmaines ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack);
            return true;
        }

        private bool RankFour()
        {
            bool evolzar = Card.IsCode(CardId.Laggia, CardId.Dolkka);
            List<ClientCard> pair = Bot.GetFaceupMonsters()
                .Where(c => c.Level == 4 && !c.HasType(CardType.Token) && (!evolzar || c.HasRace(CardRace.Dinosaur)))
                .OrderByDescending(c => c.Owner == 1).ThenByDescending(c => c.LastLocation == CardLocation.Deck && c.HasType(CardType.Normal))
                .ThenBy(c => c.Attack).Take(2).ToList();
            if (pair.Count != 2)
                return false;

            int power = Util.GetBestPower(Enemy);
            if (Bot.LifePoints <= 1000 && !Util.IsTurn1OrMain2() && Bot.HasInExtra(CardId.Utopia) &&
                Bot.HasInExtra(CardId.Ray) && power >= 2500 && !Card.IsCode(CardId.Utopia))
                return false;
            if (Card.IsCode(CardId.Pearl) && (power < 2400 || power >= Card.Attack ||
                pair.All(c => c.HasRace(CardRace.Dinosaur)) && Bot.HasInHandOrInSpellZone(CardId.Lance) && Bot.HasInExtra(CardId.Laggia)))
                return false;
            if (Card.IsCode(CardId.Roach) && (!Util.IsTurn1OrMain2() || power >= Card.Attack))
                return false;
            if (!Util.IsTurn1OrMain2() && power < pair.Min(c => c.Attack) && pair.All(c => c.Owner != 1) && Enemy.GetSpellCount() == 0)
                return false;

            if (Card.IsCode(CardId.Dolkka) && Bot.HasInExtra(CardId.Laggia))
            {
                // 优先补齐缺少的无效手段。对方有后场时先护住展开，手中有圣枪时可由蛙颌翼龙拦截怪兽效果。
                bool protectedByLaggia = Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Laggia) && !c.IsDisabled() && c.HasXyzMaterial(2));
                bool monsterNegate = Bot.HasInHand(CardId.Veiler) || Bot.HasInSpellZone(CardId.Fiendish) ||
                    Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Dolkka) && !c.IsDisabled() && c.HasXyzMaterial());
                bool protection = Bot.HasInHand(CardId.Lance) || Bot.HasInSpellZone(CardId.Lance) ||
                    Bot.HasInHand(CardId.Judgment) || Bot.HasInSpellZone(CardId.Judgment);
                if (!protectedByLaggia && (monsterNegate || power >= Card.Attack || !protection && Enemy.GetSpellCount() > 0))
                    return false;
            }
            AI.SelectMaterials(pair);
            AI.SelectPosition(CardPosition.FaceUpAttack);
            return true;
        }

        private bool Prison()
        {
            return Duel.LastChainPlayer != 0 && Enemy.BattlingMonster != null &&
                !IsCardAlreadyHandledInCurrentChain(Enemy.BattlingMonster);
        }

        private bool Fiendish()
        {
            if (Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0))
                return false;
            ClientCard target = DefaultGetDisableMonsterTarget();
            if (target == null && Duel.Player == 1 && Enemy.BattlingMonster != null &&
                !Enemy.BattlingMonster.IsShouldNotBeTarget() && !Enemy.BattlingMonster.IsShouldNotBeSpellTrapTarget())
                target = Enemy.BattlingMonster;
            if (target == null || !target.HasType(CardType.Effect) || target.IsDisabled())
                return false;
            if (target == Enemy.BattlingMonster && Bot.BattlingMonster != null && target.Attack < Bot.BattlingMonster.GetDefensePower())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool RaigekiBreak()
        {
            if (Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0))
                return false;
            List<ClientCard> monsters = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget()).ToList();
            List<ClientCard> spells = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget()).ToList();
            ClientCard target = Util.GetProblematicEnemyCard(monsters, spells);
            if (target != null && !target.IsExtraCard() && !target.IsFloodgate() && !Util.IsChainTarget(Card) &&
                (Enemy.BattlingMonster == null || target != Enemy.BattlingMonster))
                return false;
            if (target == null && monsters.Contains(Enemy.BattlingMonster) && (Util.IsChainTarget(Card) || Enemy.BattlingMonster.Attack >= Bot.LifePoints))
                target = Enemy.BattlingMonster;
            if (target == null && Util.IsChainTarget(Card))
                target = Util.GetBestEnemyMonster(monsters) ?? spells.FirstOrDefault();
            ClientCard cost = Bot.Hand.Where(c => c != Card).OrderByDescending(c => c.HasType(CardType.Normal))
                .ThenByDescending(c => Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode)).ThenByDescending(c => c.IsCode(CardId.Sangan)).FirstOrDefault();
            if (target == null || cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool Avarice()
        {
            List<ClientCard> targets = Bot.GetGraveyardMonsters()
                .OrderByDescending(c => c.IsCode(CardId.Saber, CardId.Kabazauls) && Bot.GetCardCountInDeck(c.Id) < 2)
                .ThenByDescending(c => c.IsCode(CardId.Saber)).ThenByDescending(c => c.IsCode(CardId.Guide, CardId.Guaiba))
                .ThenByDescending(c => c.IsExtraCard()).Take(5).ToList();
            if (targets.Count < 5)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        private bool Revive()
        {
            if (CanUseRabbit() && Bot.HasInGraveyard(CardId.Rabbit) && Bot.GetMonstersInMainZone().Count <= 3)
            {
                AI.SelectCard(CardId.Rabbit);
                return true;
            }
            if (Bot.GetFaceupMonsters().Count(c => c.Level == 4 && c.HasRace(CardRace.Dinosaur)) == 1 &&
                Bot.Graveyard.Any(c => c.IsCode(CardId.Saber, CardId.Kabazauls, CardId.Guaiba)))
            {
                AI.SelectCard(CardId.Saber, CardId.Guaiba, CardId.Kabazauls);
                return true;
            }
            return DefaultMonsterReborn();
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min != 1 || max != 1 || cards.Count == 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 0)
            {
                if (chain.IsCode(CardId.Leviair) && hint == HintMsg.SpSummon)
                {
                    ClientCard target = LeviairTarget();
                    return cards.OrderByDescending(c => c == target).ThenByDescending(c => c.Attack).Take(1).ToList();
                }
                if (chain.IsCode(CardId.Zenmaines) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c.IsFloodgate())
                        .ThenByDescending(c => c.Controller == 1 ? c.Attack : -c.Attack).Take(1).ToList();
            }
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (solving != null && solving.ActivatePlayer == 0)
            {
                if (solving.IsActivateCode(CardId.Guide) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Deck).ThenByDescending(c => c.IsCode(CardId.Sangan)).Take(1).ToList();
                if (solving.IsActivateCode(CardId.Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Guide) && Bot.HasInBanished(CardId.Rabbit) && Bot.GetCardCountInDeck(CardId.Guide) > 1)
                        .ThenByDescending(c => c.IsCode(CardId.Rabbit) && (Bot.GetCardCountInDeck(CardId.Saber) >= 2 || Bot.GetCardCountInDeck(CardId.Kabazauls) >= 2))
                        .ThenByDescending(c => c.IsCode(CardId.Guide) && Bot.GetCardCountInDeck(CardId.Guide) > 1)
                        .ThenByDescending(c => c.IsCode(CardId.Veiler)).Take(1).ToList();
                if (solving.IsActivateCode(CardId.Ray) && hint == HintMsg.Faceup)
                    return cards.OrderByDescending(c => c.Attack).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            if (Bot.HasInDeck(CardId.Guaiba))
                return attackers.FirstOrDefault(c => c.IsCode(CardId.Guaiba) && !c.IsDisabled() && defenders.Any(d => CanDefeatWithGuaiba(c, d)));
            return base.OnSelectAttacker(attackers, defenders);
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            BattlePhaseAction attack = base.OnSelectAttackTarget(attacker, defenders);
            if (attack != null || !attacker.IsCode(CardId.Zenmaines) || !attacker.HasXyzMaterial() || attacker.IsDisabled())
                return attack;

            // 发条雷可用素材代破，结束阶段再处理大怪。优先撞伤害最小的攻击表示怪兽。
            ClientCard target = defenders.Where(c => c.IsFaceup() && c.IsAttack() && c.Attack >= attacker.Attack &&
                !c.IsMonsterDangerous() && !c.IsMonsterHasPreventActivationEffectInBattle() &&
                c.Attack - attacker.Attack + 1500 < Bot.LifePoints)
                .OrderBy(c => c.Attack).FirstOrDefault();
            if (target != null && defenders.Any(c => c.IsFaceup() && c.Attack >= 2500 &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()))
                return AI.Attack(attacker, target);
            return null;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (Bot.HasInHandOrInSpellZone(CardId.Lance) && DefaultCanWinBattleWithForbiddenLance(attacker.Attack, defender))
                defender.RealPower -= 800;
            return base.OnPreBattleBetween(attacker, defender);
        }
    }
}
