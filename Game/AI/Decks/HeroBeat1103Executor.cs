using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI.Decks
{
    [Deck("HeroBeat1103", "AI_HeroBeat1103")]
    class HeroBeat1103Executor : DefaultExecutor
    {
        private const int HeroSetcode = 0x8;
        private const int ElementalHeroSetcode = 0x3008;

        public class CardId
        {
            public const int GorzTheEmissaryOfDarkness = 44330098; // 冥府之使者 格斯
            public const int ElementalHERONeosAlius = 69884162; // 元素英雄 次新宇侠
            public const int ThunderKingRaiOh = 71564252; // 雷王
            public const int ElementalHEROStratos = 40044918; // 元素英雄 天空侠
            public const int Honest = 37742478; // 欧尼斯特
            public const int ElementalHEROBubbleman = 79979666; // 元素英雄 水泡侠
            public const int EEmergencyCall = 213326; // E-紧急呼唤
            public const int ReinforcementOfTheArmy = 32807846; // 增援
            public const int MiracleFusion = 45906428; // 奇迹融合
            public const int DarkHole = 53129443; // 黑洞
            public const int MonsterReborn = 83764718; // 死者苏生
            public const int PotOfDuality = 98645731; // 强欲而谦虚之壶
            public const int MysticalSpaceTyphoon = 5318639; // 旋风
            public const int BookOfMoon = 14087893; // 月之书
            public const int ForbiddenLance = 27243130; // 禁忌的圣枪
            public const int GeminiSpark = 33846209; // 二重电光
            public const int SuperPolymerization = 48130397; // 超融合
            public const int BottomlessTrapHole = 29401950; // 奈落的落穴
            public const int HeroBlast = 37412656; // 英雄爆破
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int TorrentialTribute = 53582587; // 激流葬
            public const int DimensionalPrison = 70342110; // 次元幽闭
            public const int SolemnJudgment = 41420027; // 神之宣告
            public const int SolemnWarning = 84749824; // 神之警告
            public const int TrapDustshoot = 64697231; // 滑槽
            public const int StardustDragon = 44508094; // 星尘龙
            public const int GachiGachiGantetsu = 10002346; // 硬邦邦岩铁
            public const int CyberDragon = 70095154; // 电子龙
            public const int DragonKnightDracoEquiste = 14017402; // 波动龙骑士
            public const int ChimeratechOverdragon = 64599569; // 嵌合超载龙
            public const int ElementalHEROGreatTornado = 3642509; // 元素英雄 大龙卷侠
            public const int ElementalHERONovaMaster = 1945387; // 元素英雄 新星主
            public const int ElementalHEROTheShining = 22061412; // 元素英雄 闪光侠
            public const int ElementalHEROEscuridao = 33574806; // 元素英雄 幽冥女郎
            public const int ElementalHEROAbsoluteZero = 40854197; // 元素英雄 绝对零度侠
            public const int ChimeratechFortressDragon = 79229522; // 嵌合要塞龙
            public const int ElementalHEROGaia = 16304628; // 元素英雄 大地侠
            public const int TrishulaDragonOfTheIceBarrier = 52687916; // 冰结界之龙 三叉龙
            public const int BrionacDragonOfTheIceBarrier = 50321796; // 冰结界之龙 光枪龙
            public const int GemKnightPearl = 71594310; // 宝石骑士·珍珠
            public const int Number39Utopia = 84013237; // No.39 希望皇 霍普
            public const int EvigishkiMerrowgeist = 76372778; // 邪遗式人鱼风灵
        }

        public HeroBeat1103Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.GorzTheEmissaryOfDarkness);
            AddExecutor(ExecutorType.Activate, CardId.Honest, () => DefaultHonestEffect() ||
                Card.Location == CardLocation.Hand && Bot.BattlingMonster != null && Bot.BattlingMonster.IsAttack() &&
                Enemy.BattlingMonster != null && Enemy.BattlingMonster.IsAttack() && Enemy.BattlingMonster.Attack > 0 &&
                Bot.BattlingMonster.Attack == Enemy.BattlingMonster.Attack && !DefaultCheckWhetherCardIsNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.ThunderKingRaiOh, ThunderKingRaiOhActivate);

            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DarkHoleActivate);
            AddExecutor(ExecutorType.Activate, CardId.EEmergencyCall, SearchHeroActivate);
            AddExecutor(ExecutorType.Activate, CardId.ReinforcementOfTheArmy, SearchHeroActivate);
            AddExecutor(ExecutorType.Activate, CardId.MonsterReborn, MonsterRebornActivate);
            AddExecutor(ExecutorType.Activate, CardId.MiracleFusion, MiracleFusionActivate);

            AddExecutor(ExecutorType.SpSummon, CardId.ElementalHEROBubbleman, BubblemanSpSummon);

            AddExecutor(ExecutorType.Summon, CardId.ElementalHERONeosAlius, () => NeosAliusSummon() &&
                Bot.HasInHandOrInSpellZone(CardId.GeminiSpark));
            AddExecutor(ExecutorType.Summon, CardId.ElementalHEROStratos);
            AddExecutor(ExecutorType.Summon, CardId.ThunderKingRaiOh);
            AddExecutor(ExecutorType.Summon, CardId.ElementalHERONeosAlius, NeosAliusSummon);
            AddExecutor(ExecutorType.Summon, CardId.ElementalHEROBubbleman, BubblemanSummon);
            AddExecutor(ExecutorType.MonsterSet, CardId.ElementalHEROBubbleman);

            AddExecutor(ExecutorType.Activate, CardId.ElementalHEROStratos, StratosEffect);
            AddExecutor(ExecutorType.Activate, CardId.ElementalHEROBubbleman);
            AddExecutor(ExecutorType.Activate, CardId.ElementalHEROGreatTornado);
            AddExecutor(ExecutorType.Activate, CardId.ElementalHERONovaMaster);
            AddExecutor(ExecutorType.Activate, CardId.ElementalHEROTheShining, ElementalHEROTheShiningActivate);
            AddExecutor(ExecutorType.Activate, CardId.ElementalHEROGaia);
            AddExecutor(ExecutorType.Activate, CardId.Number39Utopia, Number39UtopiaActivate);
            AddExecutor(ExecutorType.Activate, CardId.EvigishkiMerrowgeist);

            AddExecutor(ExecutorType.SpSummon, CardId.ChimeratechFortressDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.GemKnightPearl, GemKnightPearlSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.EvigishkiMerrowgeist, EvigishkiMerrowgeistSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Number39Utopia, Number39UtopiaSummon);

            AddExecutor(ExecutorType.Activate, CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.BookOfMoon, BookOfMoonActivate);
            AddExecutor(ExecutorType.Activate, CardId.ForbiddenLance, ForbiddenLanceActivate);
            AddExecutor(ExecutorType.Activate, CardId.PotOfDuality, PotOfDualityActivate);

            AddExecutor(ExecutorType.Activate, CardId.HeroBlast, HeroBlastActivate);
            AddExecutor(ExecutorType.Activate, CardId.BottomlessTrapHole, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, MirrorForceActivate);
            AddExecutor(ExecutorType.Activate, CardId.DimensionalPrison, () => Duel.LastChainPlayer != 0 && !IsCardAlreadyHandledInCurrentChain(Enemy.BattlingMonster));
            AddExecutor(ExecutorType.Activate, CardId.TorrentialTribute, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.GeminiSpark, GeminiSparkActivate);
            AddExecutor(ExecutorType.Activate, CardId.SuperPolymerization, SuperPolymerizationActivate);

            AddExecutor(ExecutorType.Activate, CardId.SolemnJudgment, DefaultSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.SolemnWarning, DefaultSolemnWarning);

            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override IList<ClientCard> OnSelectCard(
            IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.HeroBlast) &&
                hint == HintMsg.Destroy && min == 1 && max == 1 && cards.Count > 0)
                return cards.OrderBy(IsCardAlreadyHandledInCurrentChain)
                    .ThenByDescending(c => c.IsMonsterDangerous())
                    .ThenByDescending(c => c.Attack).Take(1).ToList();

            ClientCard currentChainCard = Duel.GetCurrentChainCard();
            if (currentChainCard != null &&
                currentChainCard.Controller == 0 &&
                currentChainCard.IsCode(CardId.ElementalHEROGaia) &&
                hint == HintMsg.Faceup)
            {
                ClientCard target = Util.GetBestEnemyMonster(true, true);
                List<ClientCard> targets = new List<ClientCard>();
                if (target != null && cards.Contains(target))
                    targets.Add(target);
                targets.AddRange(cards
                    .Where(card => !targets.Contains(card))
                    .OrderByDescending(card => card.GetDefensePower()));
                return Util.CheckSelectCount(targets, cards, min, max);
            }

            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (!defender.IsMonsterHasPreventActivationEffectInBattle() &&
                attacker.HasAttribute(CardAttribute.Light) &&
                Bot.HasInHand(CardId.Honest))
            {
                attacker.RealPower += defender.Attack;
            }
            return base.OnPreBattleBetween(attacker, defender);
        }

        private bool IsElementalHero(ClientCard card)
        {
            return card != null && card.IsMonster() && card.HasSetcode(ElementalHeroSetcode);
        }

        private List<int> GetHeroSearchPriority()
        {
            return new[] { CardId.ElementalHEROStratos, CardId.ElementalHERONeosAlius, CardId.ElementalHEROBubbleman }
                .Where(id => Bot.HasInDeck(id)).ToList();
        }

        private bool TryGetFusion(IList<ClientCard> materials, bool requireEnemyMaterial,
            out int fusionId, out IList<ClientCard> fusionMaterials,
            ClientCard requiredMaterial = null)
        {
            fusionId = 0;
            fusionMaterials = null;

            List<ClientCard> available = materials
                .Where(card => card != null && card.IsMonster())
                .ToList();
            if (requireEnemyMaterial && Bot.HasInExtra(CardId.DragonKnightDracoEquiste))
            {
                foreach (ClientCard dragonSynchro in available
                    .Where(card => card.HasType(CardType.Synchro) && card.HasRace(CardRace.Dragon))
                    .OrderByDescending(card => card.Controller))
                {
                    ClientCard warrior = available
                        .Where(card =>
                            !card.Equals(dragonSynchro) &&
                            card.HasRace(CardRace.Warrior) &&
                            (dragonSynchro.Controller == 1 || card.Controller == 1) &&
                            (requiredMaterial == null ||
                                dragonSynchro.Equals(requiredMaterial) ||
                                card.Equals(requiredMaterial)))
                        .OrderByDescending(card => card.Controller)
                        .FirstOrDefault();
                    if (warrior == null)
                        continue;

                    fusionId = CardId.DragonKnightDracoEquiste;
                    fusionMaterials = new List<ClientCard> { dragonSynchro, warrior };
                    return true;
                }
            }

            // 嵌合超载龙会在融合召唤后把自己的其他场上卡送墓，只在不会亏掉己方场面时使用。
            if (requireEnemyMaterial &&
                Bot.HasInExtra(CardId.ChimeratechOverdragon) &&
                Bot.GetMonsters().Count == 0 &&
                Bot.GetSpells().All(card => card.Equals(Card)))
            {
                ClientCard cyberDragon = available
                    .Where(card => card.Controller == 1 && card.IsCode(CardId.CyberDragon))
                    .FirstOrDefault();
                if (cyberDragon != null)
                {
                    List<ClientCard> machineMaterials = available
                        .Where(card =>
                            card.Controller == 1 &&
                            !card.Equals(cyberDragon) &&
                            card.HasRace(CardRace.Machine))
                        .ToList();
                    if (machineMaterials.Count > 0)
                    {
                        List<ClientCard> selectedMaterials = new List<ClientCard> { cyberDragon };
                        selectedMaterials.AddRange(machineMaterials);
                        if (requiredMaterial == null || selectedMaterials.Contains(requiredMaterial))
                        {
                            fusionId = CardId.ChimeratechOverdragon;
                            fusionMaterials = selectedMaterials;
                            return true;
                        }
                    }
                }
            }

            int[] fusionPriority;
            CardAttribute[] requiredAttributes;
            if (Enemy.GetMonsters().Count(card => card.IsFaceup()) >= 2)
            {
                fusionPriority = new[]
                {
                    CardId.ElementalHEROGreatTornado,
                    CardId.ElementalHEROGaia,
                    CardId.ElementalHEROTheShining,
                    CardId.ElementalHEROAbsoluteZero,
                    CardId.ElementalHERONovaMaster,
                    CardId.ElementalHEROEscuridao
                };
                requiredAttributes = new[]
                {
                    CardAttribute.Wind,
                    CardAttribute.Earth,
                    CardAttribute.Light,
                    CardAttribute.Water,
                    CardAttribute.Fire,
                    CardAttribute.Dark
                };
            }
            else
            {
                fusionPriority = new[]
                {
                    CardId.ElementalHEROTheShining,
                    CardId.ElementalHEROAbsoluteZero,
                    CardId.ElementalHEROGreatTornado,
                    CardId.ElementalHEROGaia,
                    CardId.ElementalHERONovaMaster,
                    CardId.ElementalHEROEscuridao
                };
                requiredAttributes = new[]
                {
                    CardAttribute.Light,
                    CardAttribute.Water,
                    CardAttribute.Wind,
                    CardAttribute.Earth,
                    CardAttribute.Fire,
                    CardAttribute.Dark
                };
            }

            for (int i = 0; i < fusionPriority.Length; ++i)
            {
                if (!Bot.HasInExtra(fusionPriority[i]))
                    continue;

                foreach (ClientCard hero in available
                    .Where(IsElementalHero)
                    .OrderByDescending(card => requireEnemyMaterial && card.Controller == 1))
                {
                    ClientCard attributeMaterial = available
                        .Where(card =>
                            !card.Equals(hero) &&
                            card.HasAttribute(requiredAttributes[i]) &&
                            (!requireEnemyMaterial || hero.Controller == 1 || card.Controller == 1) &&
                            (requiredMaterial == null ||
                                hero.Equals(requiredMaterial) ||
                                card.Equals(requiredMaterial)))
                        .OrderByDescending(card => requireEnemyMaterial && card.Controller == 1)
                        .FirstOrDefault();
                    if (attributeMaterial == null)
                        continue;

                    fusionId = fusionPriority[i];
                    fusionMaterials = new List<ClientCard> { hero, attributeMaterial };
                    return true;
                }
            }
            return false;
        }

        private bool ThunderKingRaiOhActivate()
        {
            ClientCard summonedCard = Duel.SummoningCards
                .FirstOrDefault(card => card.Controller == 1);
            return summonedCard != null &&
                (summonedCard.IsExtraCard() ||
                    summonedCard.IsMonsterDangerous() ||
                    summonedCard.Attack >= Card.Attack);
        }

        private bool DarkHoleActivate()
        {
            if (Enemy.HasInMonstersZone(CardId.StardustDragon, true, false, true))
                return false;
            // 岩铁能用素材代破，不能为了拔一层素材清掉自己的场。
            List<ClientCard> targets = Enemy.GetMonsters().Where(c => !c.IsCode(CardId.GachiGachiGantetsu) ||
                !c.HasXyzMaterial() || c.IsDisabled()).ToList();
            int ownCount = Bot.GetMonsterCount();
            if (targets.Count == 0 || targets.Count < ownCount)
                return false;
            if (targets.Count > 1 && targets.Count > ownCount)
                return true;
            if (targets.Count == 1 && targets[0].IsFacedown())
                return ownCount == 0 && Duel.Turn > 1;
            int power = Util.GetBestAttack(Bot);
            if (Duel.MainPhase.SummonableCards.Any(c => c.IsCode(CardId.ThunderKingRaiOh, CardId.ElementalHERONeosAlius)))
                power = Math.Max(power, 1900);
            return targets.Any(c => c.IsFaceup() && (c.IsFloodgate() || c.IsMonsterDangerous() || c.GetDefensePower() >= power));
        }

        private bool SearchBlocked()
        {
            return Bot.HasInMonstersZone(CardId.ThunderKingRaiOh, true, false, true) ||
                Enemy.HasInMonstersZone(CardId.ThunderKingRaiOh, true, false, true);
        }

        private bool SearchHeroActivate()
        {
            if (SearchBlocked())
                return false;
            List<int> priority = GetHeroSearchPriority();
            if (priority.Count == 0)
                return false;
            if (Bot.HasInHandOrInSpellZone(CardId.GeminiSpark) && !Bot.HasInHandOrHasInMonstersZone(CardId.ElementalHERONeosAlius) &&
                priority.Contains(CardId.ElementalHERONeosAlius))
                AI.SelectCard(CardId.ElementalHERONeosAlius);
            else if (Bot.HasInHand(CardId.ElementalHEROStratos) || Bot.HasInHand(CardId.ElementalHERONeosAlius) ||
                priority[0] == CardId.ElementalHEROBubbleman && Bot.GetMonsterCount() == 0 && Bot.Hand.Count > 1)
                return false;
            else
                AI.SelectCard(priority);
            return true;
        }

        private bool NeosAliusSummon()
        {
            // 再度召唤只会把卡名变成「元素英雄 新宇侠」，不会解锁二重电光。
            return Card.Location == CardLocation.Hand;
        }

        private bool StratosEffect()
        {
            List<ClientCard> enemySpells = Enemy.GetSpells();
            ClientCard floodgate = Enemy.SpellZone.GetFloodgate();
            List<int> searchPriority = SearchBlocked() ? new List<int>() : GetHeroSearchPriority();
            int otherHeroCount = Bot.GetMonsters().Count(card =>
                !card.Equals(Card) && card.IsFaceup() && card.HasSetcode(HeroSetcode));
            if (otherHeroCount > 0 && enemySpells.Count > 0 &&
                (searchPriority.Count == 0 || floodgate != null || enemySpells.Count >= 2))
            {
                AI.SelectOption(0);
                List<ClientCard> targets = new List<ClientCard>();
                if (floodgate != null)
                    targets.Add(floodgate);
                targets.AddRange(enemySpells.Where(card => card.IsFacedown() && !targets.Contains(card)));
                targets.AddRange(enemySpells.Where(card => !targets.Contains(card)));
                AI.SelectCard(targets);
                return true;
            }

            if (searchPriority.Count == 0)
                return false;

            AI.SelectOption(1);
            AI.SelectCard(searchPriority);
            return true;
        }

        private bool BubblemanSpSummon()
        {
            return Bot.IsFieldEmpty() ||
                Enemy.GetMonsterCount() == 0 ||
                Bot.GetMonsters().Any(card =>
                    card.IsFaceup() &&
                    card.Level == 4 &&
                    !card.IsCode(CardId.ThunderKingRaiOh));
        }

        private bool BubblemanSummon()
        {
            return Bot.Hand.Count == 1 && Bot.IsFieldEmpty() ||
                Enemy.GetMonsterCount() == 0 ||
                Bot.GetMonsters().Any(card =>
                    card.IsFaceup() &&
                    card.Level == 4 &&
                    !card.IsCode(CardId.ThunderKingRaiOh));
        }

        private bool ElementalHEROTheShiningActivate()
        {
            AI.SelectCard(
                CardId.ElementalHEROStratos,
                CardId.ElementalHERONeosAlius,
                CardId.ElementalHEROBubbleman,
                CardId.ElementalHEROAbsoluteZero,
                CardId.ElementalHEROGreatTornado,
                CardId.ElementalHERONovaMaster,
                CardId.ElementalHEROGaia,
                CardId.ElementalHEROEscuridao,
                CardId.ElementalHEROTheShining);
            return true;
        }

        private bool Number39UtopiaActivate()
        {
            if (Duel.Player != 1 || Enemy.BattlingMonster == null)
                return false;

            return Bot.BattlingMonster == null ||
                Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower();
        }

        private bool BookOfMoonActivate()
        {
            ClientCard newlySummonedFloodgate = Duel.LastSummonedCards.FirstOrDefault(card =>
                card.Controller == 1 &&
                card.IsFaceup() &&
                card.IsFloodgate() &&
                !card.HasType(CardType.Link) &&
                !card.IsShouldNotBeTarget() &&
                !card.IsShouldNotBeSpellTrapTarget() &&
                !IsCardAlreadyHandledInCurrentChain(card));
            if (newlySummonedFloodgate != null)
            {
                AI.SelectCard(newlySummonedFloodgate);
                return true;
            }

            return Duel.Phase > DuelPhase.Main1 &&
                Duel.Phase < DuelPhase.Main2 &&
                DefaultBookOfMoon();
        }

        private bool GeminiSparkActivate()
        {
            if (Duel.LastChainPlayer == 0 || Bot.Deck.Count == 0 || Enemy.HasInMonstersZone(CardId.StardustDragon, true, false, true))
                return false;
            ClientCard cost = Bot.GetFaceupMonsters().Where(c => c.IsCode(CardId.ElementalHERONeosAlius))
                .OrderByDescending(c => Util.IsChainTarget(c)).FirstOrDefault();
            if (cost == null)
                return false;

            ClientCard chain = Duel.GetCurrentChainCard();
            bool threatened = Util.IsChainTarget(cost) || Util.IsChainTarget(Card) ||
                chain != null && (chain.IsCode(CardId.DarkHole, CardId.BottomlessTrapHole, CardId.TorrentialTribute) ||
                    cost.IsAttack() && chain.IsCode(CardId.MirrorForce, _CardId.QuakingMirrorForce,
                        _CardId.DrowningMirrorForce, _CardId.StormingMirrorForce, _CardId.BlazingMirrorForce));
            ClientCard target = Enemy.GetMonsters().Concat(Enemy.GetSpells())
                .Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() && !IsCardAlreadyHandledInCurrentChain(c) &&
                    (c.IsMonster() || c.IsFacedown() || c.HasType(CardType.Continuous | CardType.Equip | CardType.Field)) &&
                    !(c.IsCode(CardId.GachiGachiGantetsu) && c.HasXyzMaterial() && !c.IsDisabled()))
                .OrderByDescending(c => c.IsFloodgate() || c.IsMonsterDangerous())
                .ThenByDescending(c => c.GetDefensePower()).FirstOrDefault();
            if (target == null)
                return false;

            bool disrupt = Duel.Player == 1 && Duel.Phase == DuelPhase.Main1 && Enemy.GetFaceupMonsters().Count >= 2;
            if (!threatened && !target.IsFloodgate() && !target.IsMonsterDangerous() &&
                !(target.IsFaceup() && target.IsMonster() && (target.GetDefensePower() >= cost.Attack || disrupt)))
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool MiracleFusionActivate()
        {
            int fusionId;
            IList<ClientCard> fusionMaterials;
            // 留下能攻击或支付二重电光的怪兽，只有墓地凑不齐素材时才考虑动用场上资源。
            if (!TryGetFusion(Bot.Graveyard, false, out fusionId, out fusionMaterials))
            {
                List<ClientCard> materials = Bot.Graveyard.Concat(Bot.GetMonsters()).ToList();
                if (!TryGetFusion(materials, false, out fusionId, out fusionMaterials))
                    return false;
                if (!Util.IsOneEnemyBetter() && !fusionMaterials.Any(c => c.IsCode(CardId.ElementalHEROBubbleman)) &&
                    (fusionMaterials.All(c => c.Location == CardLocation.MonsterZone) || Util.IsTurn1OrMain2() ||
                    Enemy.LifePoints > 3200 && Enemy.GetMonsterCount() == 0))
                    return false;
            }

            AI.SelectCard(fusionId);
            AI.SelectMaterials(fusionMaterials);
            return true;
        }

        private bool SuperPolymerizationActivate()
        {
            if (Duel.LastChainPlayer == 0)
                return false;
            ClientCard problem = Util.GetProblematicEnemyMonster();
            if (problem == null && (Util.IsChainTarget(Card) || Bot.GetFaceupMonsters().Any(c => IsElementalHero(c) && Util.IsChainTarget(c)) ||
                Duel.Player == 1 && Duel.Phase == DuelPhase.Main1 && Enemy.GetFaceupMonsters().Count >= 2))
                problem = Util.GetBestEnemyMonster(true);
            if (problem == null ||
                IsCardAlreadyHandledInCurrentChain(problem))
            {
                return false;
            }

            IList<ClientCard> materials = Bot.GetMonsters()
                .Concat(Enemy.GetMonsters())
                .Where(card => card.IsFaceup())
                .ToList();
            int fusionId;
            IList<ClientCard> fusionMaterials;
            if (!TryGetFusion(
                materials, true, out fusionId, out fusionMaterials, problem))
            {
                return false;
            }

            AI.SelectCard(
                CardId.GorzTheEmissaryOfDarkness,
                CardId.SuperPolymerization,
                CardId.PotOfDuality,
                CardId.EEmergencyCall,
                CardId.ReinforcementOfTheArmy,
                CardId.HeroBlast,
                CardId.BottomlessTrapHole,
                CardId.DimensionalPrison,
                CardId.MysticalSpaceTyphoon,
                CardId.ElementalHEROBubbleman,
                CardId.TrapDustshoot,
                CardId.GeminiSpark,
                CardId.ThunderKingRaiOh,
                CardId.ElementalHERONeosAlius,
                CardId.ForbiddenLance,
                CardId.BookOfMoon,
                CardId.MirrorForce,
                CardId.TorrentialTribute,
                CardId.SolemnWarning,
                CardId.SolemnJudgment,
                CardId.Honest,
                CardId.ElementalHEROStratos,
                CardId.DarkHole,
                CardId.MiracleFusion,
                CardId.MonsterReborn);
            AI.SelectNextCard(fusionId);
            AI.SelectMaterials(fusionMaterials);
            return true;
        }

        private bool GemKnightPearlSummon()
        {
            int bestBotPower = Util.GetBestPower(Bot);
            bool shouldSummon = Enemy.GetMonsters().Any(card =>
                card.IsFaceup() &&
                card.GetDefensePower() >= bestBotPower &&
                card.GetDefensePower() < 2600);
            if (shouldSummon)
                SelectRank4Materials();
            return shouldSummon;
        }

        private bool EvigishkiMerrowgeistSummon()
        {
            bool shouldSummon = Duel.Phase == DuelPhase.Main2 &&
                Bot.GetMonsters().Count(card =>
                    card.IsFaceup() &&
                    card.Level == 4 &&
                    !card.IsCode(CardId.ThunderKingRaiOh)) >= 2 &&
                Enemy.GetMonsters().Any(card =>
                    card.IsFaceup() &&
                    card.IsMonsterDangerous() &&
                    card.GetDefensePower() < 2100);
            if (shouldSummon)
                SelectRank4Materials();
            return shouldSummon;
        }

        private bool Number39UtopiaSummon()
        {
            bool shouldSummon = Util.IsTurn1OrMain2() &&
                Bot.GetMonsters().Count(card =>
                    card.IsFaceup() &&
                    card.Level == 4 &&
                    !card.IsCode(CardId.ThunderKingRaiOh)) >= 2 &&
                (Enemy.GetMonsterCount() == 0 || Util.GetBestPower(Enemy) <= 2500);
            if (shouldSummon)
                SelectRank4Materials();
            return shouldSummon;
        }

        private void SelectRank4Materials()
        {
            AI.SelectMaterials(new[]
            {
                CardId.ElementalHEROBubbleman,
                CardId.ElementalHEROStratos,
                CardId.ElementalHERONeosAlius,
                CardId.Honest,
                CardId.ThunderKingRaiOh
            });
        }

        private bool MonsterRebornActivate()
        {
            List<ClientCard> targets = Bot.Graveyard
                .Concat(Enemy.Graveyard)
                .Where(card => card.IsMonster() && card.IsCanRevive())
                .OrderByDescending(card =>
                    card.Attack + (card.IsCode(CardId.ElementalHEROStratos) ? 1500 : 0))
                .ToList();
            if (targets.Count == 0 || targets[0].Attack < 1800 && !targets[0].IsCode(CardId.ElementalHEROStratos) &&
                (Util.IsTurn1OrMain2() || targets[0].Attack < Enemy.LifePoints))
                return false;

            AI.SelectCard(targets);
            return true;
        }

        private bool PotOfDualityActivate()
        {
            List<int> priority = new List<int>();
            if (Enemy.Hand.Count >= 4 && !Bot.HasInHandOrInSpellZone(CardId.TrapDustshoot))
                priority.Add(CardId.TrapDustshoot);
            if (Enemy.SpellZone.GetFloodgate() != null)
                priority.Add(CardId.MysticalSpaceTyphoon);
            if (Util.IsOneEnemyBetter())
            {
                priority.Add(CardId.DarkHole);
                priority.Add(CardId.BookOfMoon);
                priority.Add(CardId.DimensionalPrison);
            }
            if (!Bot.Hand.Any(IsElementalHero) && !Bot.HasInHand(CardId.ThunderKingRaiOh))
                priority.AddRange(GetHeroSearchPriority().Where(id => id != CardId.ElementalHEROBubbleman));
            if (Bot.HasInHandOrHasInMonstersZone(CardId.ElementalHERONeosAlius))
                priority.Add(CardId.GeminiSpark);
            if (Bot.Graveyard.Any(IsElementalHero) && !Bot.HasInHand(CardId.MiracleFusion))
                priority.Add(CardId.MiracleFusion);
            priority.Add(CardId.MonsterReborn);
            priority.Add(CardId.Honest);
            priority.AddRange(new[]
            {
                CardId.EEmergencyCall,
                CardId.ReinforcementOfTheArmy,
                CardId.ThunderKingRaiOh,
                CardId.ElementalHERONeosAlius,
                CardId.Honest,
                CardId.GeminiSpark,
                CardId.MiracleFusion,
                CardId.ForbiddenLance,
                CardId.SolemnJudgment,
                CardId.SolemnWarning,
                CardId.BottomlessTrapHole,
                CardId.HeroBlast,
                CardId.MirrorForce,
                CardId.DimensionalPrison,
                CardId.TorrentialTribute,
                CardId.MysticalSpaceTyphoon,
                CardId.BookOfMoon,
                CardId.DarkHole,
                CardId.MonsterReborn,
                CardId.SuperPolymerization,
                CardId.ElementalHEROBubbleman,
                CardId.GorzTheEmissaryOfDarkness,
                CardId.PotOfDuality
            });
            AI.SelectCard(priority);
            return true;
        }

        private bool ForbiddenLanceActivate()
        {
            ClientCard lastChainCard = Util.GetLastChainCard();
            if (lastChainCard != null && lastChainCard.Controller == 1 &&
                (lastChainCard.IsSpell() || lastChainCard.IsTrap()))
            {
                ClientCard protectedMonster = Duel.ChainTargets.FirstOrDefault(card =>
                    card.Controller == 0 &&
                    card.Location == CardLocation.MonsterZone &&
                    card.IsFaceup());
                if (protectedMonster == null &&
                    lastChainCard.IsCode(
                        CardId.DarkHole,
                        CardId.BottomlessTrapHole,
                        CardId.MirrorForce,
                        CardId.TorrentialTribute))
                {
                    protectedMonster = Bot.GetMonsters()
                        .Where(card => card.IsFaceup())
                        .OrderByDescending(card => card.Attack)
                        .FirstOrDefault();
                }
                if (protectedMonster != null)
                {
                    AI.SelectCard(protectedMonster);
                    return true;
                }
            }

            if (Duel.Phase == DuelPhase.BattleStep || Duel.Phase == DuelPhase.Damage)
            {
                if (Bot.BattlingMonster != null &&
                    Enemy.BattlingMonster != null &&
                    Enemy.BattlingMonster.IsAttack() &&
                    Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower() &&
                    Enemy.BattlingMonster.Attack - 800 < Bot.BattlingMonster.GetDefensePower() &&
                    !Enemy.BattlingMonster.IsShouldNotBeTarget() &&
                    !Enemy.BattlingMonster.IsShouldNotBeSpellTrapTarget())
                {
                    AI.SelectCard(Enemy.BattlingMonster);
                    return true;
                }
            }
            return false;
        }

        private bool HeroBlastActivate()
        {
            // 英雄爆破结算时才选破坏对象，避免抢走二重电光的目标导致无法抽牌。
            if (Duel.LastChainPlayer == 0 || Duel.CurrentChainInfo.Any(info => info.ActivatePlayer == 0 && info.IsActivateCode(CardId.GeminiSpark)))
                return false;
            bool destroy = Enemy.GetFaceupMonsters().Any(c => c.Attack <= 1900 && !IsCardAlreadyHandledInCurrentChain(c));
            if (!destroy && !Util.IsChainTarget(Card) &&
                (Bot.HasInHandOrHasInMonstersZone(CardId.ElementalHERONeosAlius) || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1))
                return false;
            AI.SelectCard(CardId.ElementalHERONeosAlius);
            return true;
        }

        private bool MirrorForceActivate()
        {
            if (Duel.LastChainPlayer == 0 || !DefaultTrap())
                return false;

            int attackerCount = Enemy.GetMonsters().Count(card => card.IsAttack());
            return attackerCount >= 2 || !Bot.HasInSpellZone(CardId.DimensionalPrison);
        }

    }
}
