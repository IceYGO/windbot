using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("ChaosAgents", "AI_ChaosAgents")]
    class ChaosAgentsExecutor : AgentsExecutor
    {
        private new class CardId
        {
            public const int Kristya = 59509952; // 大天使 克里斯提亚
            public const int Envoy = 72989439; // 混沌战士 -开辟的使者-
            public const int Trooper = 85087012; // 卡片炮击士
            public const int Birdman = 64034255; // 盟军·次世代鸟人兵
            public const int OrangeLight = 17266660; // 朱光之宣告者
            public const int Honest = 37742478; // 欧尼斯特
            public const int Hyperion = 55794644; // 主宰者·许珀里翁
            public const int MaxxC = 23434538; // 增殖的G
            public const int Sangan = 26202165; // 三眼怪
            public const int Venus = 64734921; // 创造之代行者 维纳斯
            public const int Earth = 91188343; // 神秘之代行者 厄斯
            public const int Guide = 10802915; // 由魔界到现世的死亡导游
            public const int Tragoedia = 98777036; // 特拉戈迪亚
            public const int Ball = 39552864; // 神圣球体
            public const int Book = 14087893; // 月之书
            public const int HeavyStorm = 19613556; // 大风暴
            public const int Reborn = 83764718; // 死者苏生
            public const int MindControl = 37520316; // 精神操作
            public const int Call = 97077563; // 活死人的呼声
            public const int Dustshoot = 64697231; // 滑槽
            public const int Bottomless = 29401950; // 奈落的落穴
            public const int Prison = 70342110; // 次元幽闭
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int ThunderKing = 71564252; // 雷王
            public const int SpiritReaper = 23205979; // 削魂的死灵
            public const int Rabbit = 85138716; // 救援兔
            public const int Typhoon = 5318639; // 旋风
            public const int AncientFairy = 25862681; // 古代妖精龙
            public const int BlackRose = 73580471; // 黑蔷薇龙
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int Stardust = 44508094; // 星尘龙
            public const int Trishula = 52687916; // 冰结界之龙 三叉龙
            public const int Gachi = 10002346; // 硬邦邦岩铁
            public const int Leviair = 95992081; // 虚空海龙 利维艾尔
            public const int Leviathan = 69610924; // No.17 海恶龙
            public const int Utopia = 84013237; // No.39 希望皇 霍普
        }

        private readonly HashSet<ClientCard> guideSummons = new HashSet<ClientCard>();

        public ChaosAgentsExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, CardId.Tragoedia, Tragoedia);
            AddExecutor(ExecutorType.Activate, CardId.Utopia, () => Duel.Player == 1 && Duel.LastChainPlayer != 0 &&
                Enemy.BattlingMonster != null && (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, CardId.HeavyStorm, () =>
            {
                List<ClientCard> spells = Bot.GetSpells();
                if (spells.Any(c => c.IsCode(CardId.Call) && c.TargetCards.Any(m => m.Controller == 0 && m.Attack >= 2400)))
                    return false;
                int losses = spells.Count(c => c != Card && !(c.IsCode(CardId.Dustshoot) && Enemy.Hand.Count < 3) &&
                    !(c.IsCode(CardId.Call) && c.IsFaceup() && c.TargetCards.Count == 0));
                return Enemy.GetSpellCount() > losses || Enemy.GetSpellCount() == losses && losses >= 2;
            });
            AddExecutor(ExecutorType.Activate, CardId.Book, Book);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, () =>
            {
                if (Duel.Player != 1 || Duel.Phase != DuelPhase.End || Duel.CurrentChain.Count > 0 || DefaultIsEffectLikelyToBeNegated(Card))
                    return false;
                ClientCard set = Enemy.GetSpells().FirstOrDefault(c => c.IsFacedown() && !c.IsShouldNotBeTarget());
                if (set == null)
                    return false;
                AI.SelectCard(set);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Call, Call);
            AddExecutor(ExecutorType.Activate, CardId.Trooper, () =>
            {
                if (Card.Location == CardLocation.Grave)
                    return true;
                if (DefaultIsEffectLikelyToBeNegated(Card) || Bot.Deck.Count <= 3 ||
                    Bot.HasInHand(CardId.Kristya) && Bot.Graveyard.Count(c => c.HasRace(CardRace.Fairy)) == 4)
                    return false;
                AI.SelectNumber(3);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, () =>
            {
                if (Duel.Turn != 1 || Enemy.Hand.Count == 0 || Bot.HasInMonstersZone(CardId.Venus, false, false, true))
                    return false;
                List<ClientCard> materials = Bot.GetFaceupMonsters().Where(c => c.IsCode(CardId.Birdman, CardId.Ball)).ToList();
                if (materials.Count != 4 || materials.Count(c => c.IsCode(CardId.Ball)) != 3)
                    return false;
                AI.SelectMaterials(materials);
                return true;
            });
            RegisterAgentOpening(() =>
            {
                if (!DefaultDarkHole())
                    return false;
                if (Enemy.GetMonsterCount() != 1 || !Duel.MainPhase.CanBattlePhase)
                    return true;
                ClientCard defender = Enemy.GetMonsters().First();
                if (defender.IsFacedown() || defender.IsFloodgate() || defender.IsMonsterDangerous() || defender.IsMonsterInvincible())
                    return true;
                // 单只可战破的怪留给导游或维纳斯处理。通召被阻止后再判断是否需要清场。
                return !Duel.MainPhase.SummonableCards.Any(c =>
                    c.IsCode(CardId.Guide) && Bot.HasInDeck(CardId.Guide, CardId.Sangan) && Bot.HasInExtra(CardId.Leviathan) &&
                        defender.GetDefensePower() < 2500 ||
                    c.IsCode(CardId.Venus, CardId.Earth) && c.Attack > defender.GetDefensePower() ||
                    c.IsCode(CardId.Venus) && Bot.LifePoints > 1000 && Bot.GetCardCountInDeck(CardId.Ball) + Bot.Hand.Count(h => h.IsCode(CardId.Ball)) >= 2 &&
                        Bot.HasInExtra(CardId.Gachi) && defender.GetDefensePower() < 2000);
            });
            // 没有凑齐四天使时也可解放两只小怪封锁特殊召唤。
            AddExecutor(ExecutorType.Summon, CardId.Kristya, () =>
                Bot.GetMonsters().Count(c => c.Attack < 2000 && c.Owner != 1) >= 2 &&
                (Util.GetBestPower(Enemy) < Card.Attack || Bot.HasInHand(CardId.Honest) || Bot.HasInHand(CardId.Book)) &&
                (Util.IsTurn1OrMain2() || Enemy.GetMonsterCount() > 0 || Util.GetTotalAttackingMonsterAttack(0) < 2800));
            // 维纳斯和两个球体在场时，通召厄斯可以直接同调三叉龙。
            AddExecutor(ExecutorType.Summon, CardId.Earth, () => Bot.HasInExtra(CardId.Trishula) &&
                Bot.HasInMonstersZone(CardId.Venus, true, false, true) &&
                Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Ball)) == 2);
            AddExecutor(ExecutorType.Activate, CardId.Guide, () =>
            {
                AI.SelectPosition(Util.IsTurn1OrMain2() ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack);
                return true;
            });
            AddExecutor(ExecutorType.Summon, CardId.Earth, () => Bot.HasInDeck(CardId.Venus) &&
                (Duel.Turn == 1 || Bot.HasInHand(CardId.Hyperion)) && !Bot.HasInHand(CardId.Venus) &&
                !Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true));
            AddExecutor(ExecutorType.Summon, CardId.Guide, () => !DefaultWouldCardBeNegatedOnField(Card) &&
                (Bot.HasInDeck(CardId.Sangan, CardId.Guide) || Bot.HasInHand(CardId.Sangan) || Bot.Hand.Count(c => c.IsCode(CardId.Guide)) > 1));
            AddExecutor(ExecutorType.MonsterSet, CardId.Trooper, () => Duel.Turn == 1 &&
                !Bot.Hand.Any(c => c.IsCode(CardId.Envoy, CardId.Hyperion, CardId.Kristya, CardId.Call, CardId.Reborn)));
            AddExecutor(ExecutorType.Summon, CardId.Trooper, () => !Bot.HasInDeck(CardId.Venus) ||
                Bot.HasInHand(CardId.Venus) || Bot.HasInHand(CardId.Envoy) || Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true));
            AddExecutor(ExecutorType.Activate, CardId.Birdman, Birdman);
            AddExecutor(ExecutorType.Summon, CardId.Birdman, SummonForMindControl);
            AddExecutor(ExecutorType.Summon, CardId.OrangeLight, SummonForMindControl);
            AddExecutor(ExecutorType.Summon, CardId.Honest, SummonForMindControl);
            AddExecutor(ExecutorType.Summon, CardId.Birdman, () => Bot.HasInExtra(CardId.Brionac) &&
                Bot.Hand.Count > 1 && Bot.GetFaceupMonsters().Any(c => c.Level == 3 && !c.IsTuner()) && Util.GetBestPower(Enemy) >= 2300);
            AddExecutor(ExecutorType.SpSummon, CardId.Envoy, SummonEnvoy);
            AddExecutor(ExecutorType.Activate, CardId.Envoy, EnvoyEffect);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, () =>
            {
                if (Bot.LifePoints <= 1000 || Bot.GetCardCountInDeck(CardId.Ball) < 2 ||
                    !Bot.HasInGraveyard(CardId.Venus) || Bot.HasInMonstersZone(CardId.Venus) ||
                    Bot.GetMonstersInMainZone().Count > 2 || Bot.HasInGraveyard(CardId.Kristya))
                    return false;
                AI.SelectCard(CardId.Venus);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Stardust, () =>
            {
                List<ClientCard> materials = Util.GetSynchroMaterials(SynchroCandidates(), 8, 1, 1)
                    .FirstOrDefault(g => g.Any(c => c.IsCode(CardId.Birdman)) && g.Any(c => c.IsCode(CardId.Ball)));
                if (materials == null)
                    return false;
                AI.SelectMaterials(materials);
                return true;
            });
            RegisterAgentPlays();
            AddExecutor(ExecutorType.Activate, CardId.MindControl, MindControl);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, () =>
            {
                List<ClientCard> group = Util.GetSynchroMaterials(SynchroCandidates(), 6, 1, 1)
                    .FirstOrDefault(g => g.Any(c => c.Owner == 1));
                if (group == null)
                    return false;
                AI.SelectMaterials(group);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Leviathan, () => Card.Overlays.Count > 1 ||
                Util.GetBestPower(Enemy) >= Card.Attack && Util.GetBestPower(Enemy) < Card.Attack + 500);
            AddExecutor(ExecutorType.SpSummon, CardId.Gachi, () =>
            {
                if (!Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Tragoedia) && c.Level == 2 && c.Attack < 2000))
                    return false;
                AI.SelectPosition(CardPosition.FaceUpDefence);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia);
            AddExecutor(ExecutorType.SpSummon, CardId.Leviathan, RankThree);
            AddExecutor(ExecutorType.Activate, CardId.AncientFairy, () =>
            {
                if (ActivateDescription == Util.GetStringId(CardId.AncientFairy, 1))
                    return Enemy.GetFieldSpellCard() != null;
                if (!Util.IsTurn1OrMain2() || !Bot.HasInHand(CardId.Venus) || Bot.GetCardCountInDeck(CardId.Ball) < 2)
                    return false;
                AI.SelectCard(CardId.Venus);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.AncientFairy, () =>
            {
                if (!Util.IsTurn1OrMain2() || !Bot.HasInHand(CardId.Venus) || Bot.GetCardCountInDeck(CardId.Ball) < 2)
                    return false;
                AI.SelectPosition(CardPosition.FaceUpDefence);
                return true;
            });
            AddExecutor(ExecutorType.Summon, CardId.Trooper);
            AddExecutor(ExecutorType.Summon, CardId.Ball, SummonWithHonest);
            AddExecutor(ExecutorType.Summon, CardId.OrangeLight, SummonWithHonest);
            AddExecutor(ExecutorType.Summon, CardId.OrangeLight, () => Bot.HasInExtra(CardId.Catastor) &&
                !Bot.Hand.Any(c => c != Card && c.HasRace(CardRace.Fairy)) &&
                Bot.GetFaceupMonsters().Any(c => c.Level == 3 && !c.IsTuner() && c.Attack < 2000));
            AddExecutor(ExecutorType.Summon, CardId.Honest, SummonHonest);
            AddExecutor(ExecutorType.Summon, CardId.Sangan, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, CardId.Sangan);
            AddExecutor(ExecutorType.Summon, CardId.Hyperion, () => Bot.GetMonsters().Count(c => c.Attack < 1800 && c.Owner != 1) >= 2 &&
                Enemy.GetMonsterCount() > 0 && !Bot.HasInHand(CardId.Kristya));
            AddExecutor(ExecutorType.Summon, CardId.Birdman, () => Bot.HasInExtra(CardId.Leviathan) &&
                Bot.GetFaceupMonsters().Any(c => c.Level == 3 && c.Attack < 2000));
            AddExecutor(ExecutorType.MonsterSet, CardId.Honest, () => Bot.GetMonsterCount() == 0 &&
                !Bot.HasInHand(CardId.OrangeLight) && !Bot.HasInHand(CardId.Tragoedia) && Util.GetBestPower(Enemy) <= 1900);
            RegisterAgentFinish();
            AddExecutor(ExecutorType.MonsterSet, CardId.Guide, () => Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, CardId.Birdman, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Tragoedia));
            // 特拉戈迪亚每少一张手牌就减 600 攻，能进战阶时把盖卡留到主要阶段二。
            AddExecutor(ExecutorType.GoToBattlePhase, () => Bot.HasInMonstersZone(CardId.Tragoedia, true, false, true) && Bot.HasAttackingMonster());
            AddExecutor(ExecutorType.SpellSet, DefaultLimitedSpellSet);
        }

        public override bool OnSelectHand()
        {
            // 后手多抽一张，手中的朱光、增殖的G也能在对方展开时干扰。
            return false;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            if (previousLocation == (int)CardLocation.MonsterZone && currentLocation != (int)CardLocation.MonsterZone)
                guideSummons.Remove(card);
            if (currentLocation != (int)CardLocation.MonsterZone || currentControler != 0 ||
                previousLocation != (int)CardLocation.Hand && previousLocation != (int)CardLocation.Deck)
                return;
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Guide))
                guideSummons.Add(card);
        }

        public override void OnPosChange(ClientCard card, int previousPosition, int currentPosition)
        {
            base.OnPosChange(card, previousPosition, currentPosition);
            if (card.IsFacedown())
                guideSummons.Remove(card);
        }

        protected override List<ClientCard> SynchroCandidates()
        {
            // 导游拉出的恶魔不能同调，直至离场或盖放。效果无效的其他怪兽没有这一限制。
            return Bot.GetFaceupMonsters().Except(guideSummons).ToList();
        }

        protected override bool Venus()
        {
            if (Duel.Turn == 1 && enemyResolvedEffectIdList.Contains(CardId.MaxxC))
                return false;
            if (Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Ball)) != 2)
                return base.Venus();
            if (DefaultIsEffectLikelyToBeNegated(Card) || Bot.LifePoints <= 500)
                return false;
            if (Duel.Turn == 1)
            {
                // 鸟人兵回收球体后再拉回来，三星调整和维纳斯、一个球体出星尘龙，剩下两个球体叠岩铁。
                if (!Bot.HasInHand(CardId.Birdman) && !Bot.HasInMonstersZone(CardId.Birdman, true, false, true))
                    return false;
            }
            else if (!Bot.HasInHand(CardId.Birdman) || !Bot.HasInExtra(CardId.Trishula) ||
                Enemy.GetMonsterCount() + Enemy.GetSpellCount() == 0)
                return false;
            AI.SelectCard(Bot.HasInDeck(CardId.Ball) ? CardLocation.Deck : CardLocation.Hand);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool SummonWithHonest()
        {
            return !Util.IsTurn1OrMain2() && Bot.HasInHand(CardId.Honest) &&
                !Bot.GetFaceupMonsters().Any(c => c.HasAttribute(CardAttribute.Light) && c.IsAttack()) &&
                Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack > 0 && !c.IsMonsterDangerous() &&
                    !c.IsMonsterHasPreventActivationEffectInBattle() && c.Attack >= Util.GetBestPower(Bot));
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.MaxxC) && !Duel.IsCurrentSolvingChainNegated())
                resolvedEffectIdList.Add(CardId.MaxxC);
        }

        protected override bool OrangeLight()
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain == null || Duel.LastChainPlayer != 1)
                return false;
            // 增殖的G已经通过时，让第一段特召补牌，朱光留给后续解场效果。
            if (resolvedEffectIdList.Contains(CardId.MaxxC) && Bot.LifePoints > 4000 &&
                chain.IsCode(CardId.Venus, CardId.Guide, CardId.Rabbit))
                return false;
            // 对方已经进墓的效果通常换不到场上的怪，不为一次检索丢掉仅有的展开点。
            if (Duel.LastChainLocation == CardLocation.Grave && !Bot.HasInHand(CardId.Ball) &&
                !Bot.HasInHand(CardId.Kristya) && !Duel.LastChainTargets.Any(c => c.Controller == 0))
                return false;
            ClientCard cost = Bot.Hand.Where(c => c != Card && c.IsMonster() && c.HasRace(CardRace.Fairy))
                .OrderByDescending(c => c.IsCode(CardId.Ball))
                .ThenByDescending(c => Bot.Hand.Any(h => h != c && h.CurrentCode == c.CurrentCode))
                .ThenByDescending(c => c.IsCode(CardId.Kristya) && Bot.HasInHandOrInSpellZone(CardId.Call))
                .ThenBy(c => c.IsCode(CardId.Venus, CardId.Earth) && !Bot.HasInHand(CardId.Hyperion) &&
                    !Bot.HasInHand(CardId.Guide) && !Bot.HasInHand(CardId.Trooper))
                .ThenBy(c => c.IsCode(CardId.Hyperion, CardId.Honest)).ThenBy(c => c.Attack).FirstOrDefault();
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool Birdman()
        {
            if (Duel.Turn == 1 && enemyResolvedEffectIdList.Contains(CardId.MaxxC))
                return false;
            List<ClientCard> field = Bot.GetFaceupMonsters();
            ClientCard venus = field.FirstOrDefault(c => c.IsCode(CardId.Venus));
            int balls = field.Count(c => c.IsCode(CardId.Ball));
            // 导游拉出的恶魔不能同调，但可以和鸟人兵叠放，回收的导游留给下回合。
            ClientCard guide = field.FirstOrDefault(c => c.IsCode(CardId.Guide) && !c.IsDisabled());
            if (guide != null && field.Any(c => c != guide && c.IsCode(CardId.Guide, CardId.Sangan)) &&
                Bot.HasInDeck(CardId.Guide, CardId.Sangan) && Bot.HasInExtra(CardId.Leviathan))
            {
                AI.SelectCard(guide);
                return true;
            }
            if (venus == null || balls < 2)
                return false;
            if (Duel.Turn == 1)
            {
                if (balls != 3)
                    return false;
                if (Bot.HasInHand(CardId.Kristya) && Bot.Graveyard.Count(c => c.HasRace(CardRace.Fairy)) == 1)
                    AI.SelectCard(venus);
                else
                    AI.SelectCard(CardId.Ball);
                return true;
            }
            int enemyCards = Enemy.GetMonsterCount() + Enemy.GetSpellCount();
            if (balls == 3 && Bot.HasInExtra(CardId.Trishula) && enemyCards > 0 ||
                Bot.HasInExtra(CardId.BlackRose) && enemyCards > Bot.GetSpellCount() + Bot.GetMonsterCount() - 2)
                AI.SelectCard(venus);
            else if (Bot.HasInExtra(CardId.Stardust) && (Util.GetBestPower(Enemy) >= 2000 || Bot.HasInHand(CardId.Hyperion)))
                AI.SelectCard(CardId.Ball);
            else
                return false;
            return true;
        }

        protected override bool SummonLeviair()
        {
            if (!Bot.Banished.Concat(Enemy.Banished).Any(c => c.IsFaceup() && c.Level > 0 && c.Level <= 4 && c.Attack >= 1000 && c.IsCanRevive()))
                return false;
            ClientCard leviathan = Duel.MainPhase.SpecialSummonableCards.FirstOrDefault(c => c.IsCode(CardId.Leviathan));
            if (!Duel.MainPhase.CanBattlePhase || leviathan == null)
                return true;
            // 计入岩铁加攻。若只有取除一次素材的海恶龙能战破对方怪兽，留给后面的海恶龙执行器。
            int boost = Bot.GetFaceupMonsters().Where(c => c.IsCode(CardId.Gachi) && !c.IsDisabled()).Sum(c => c.Overlays.Count * 200);
            int best = System.Math.Max(Util.GetBestAttack(Bot), (Card.Data?.Attack ?? Card.Attack) + boost);
            int boostedLeviathan = (leviathan.Data?.Attack ?? leviathan.Attack) + boost + 500;
            return !Enemy.GetFaceupMonsters().Any(c => c.GetDefensePower() >= best && c.GetDefensePower() < boostedLeviathan &&
                !c.IsMonsterDangerous() && !c.IsMonsterInvincible() && !CanBoostUtopiaLightning(c));
        }

        private bool RankThree()
        {
            // 三眼怪作为超量素材送墓无法检索，能靠它续航或对手已通过增殖的G时不急着叠海恶龙。
            if (Duel.Turn == 1 && (enemyResolvedEffectIdList.Contains(CardId.MaxxC) ||
                Bot.HasInMonstersZone(CardId.Sangan) && !Bot.HasInHand(CardId.Envoy) && !Bot.HasInHand(CardId.Call)))
                return false;
            List<ClientCard> pair = Bot.GetFaceupMonsters().Where(c => c.Level == 3)
                .OrderByDescending(c => c.Owner == 1).ThenByDescending(c => c.IsCode(CardId.Guide, CardId.Sangan))
                .ThenBy(c => c.Attack).Take(2).ToList();
            if (pair.Count < 2 || !Util.IsTurn1OrMain2() && pair.All(c => c.Owner != 1) && Util.GetBestPower(Enemy) < pair.Min(c => c.Attack) &&
                pair.Where(c => c.IsAttack()).Sum(c => c.Attack) >= System.Math.Min(2500, Enemy.LifePoints))
                return false;
            AI.SelectMaterials(pair);
            AI.SelectPosition(CardPosition.FaceUpAttack);
            return true;
        }

        private bool Tragoedia()
        {
            if (Card.Location == CardLocation.Hand)
            {
                AI.SelectPosition(CardPosition.FaceUpDefence);
                return true;
            }
            if (ActivateDescription == Util.GetStringId(CardId.Tragoedia, 1))
            {
                foreach (ClientCard enemy in Enemy.GetFaceupMonsters().Where(c => c.Level > 0 && !c.IsShouldNotBeTarget() &&
                    !c.IsShouldNotBeMonsterTarget()).OrderByDescending(c => c.Attack))
                {
                    ClientCard cost = Bot.Hand.Where(c => c.IsMonster() && c.Level == enemy.Level)
                        .OrderByDescending(c => c.IsCode(CardId.Ball, CardId.Trooper, CardId.Sangan)).ThenBy(c => c.Attack).FirstOrDefault();
                    if (cost == null || enemy.Attack < 1500 && !cost.IsCode(CardId.Ball))
                        continue;
                    AI.SelectCard(cost);
                    AI.SelectNextCard(enemy);
                    return true;
                }
                return false;
            }
            if (Card.Attack >= 2400 || ActivateDescription != Util.GetStringId(CardId.Tragoedia, 2))
                return false;
            List<ClientCard> partners = Bot.GetFaceupMonsters().Where(m => m != Card).ToList();
            ClientCard level = Bot.GetGraveyardMonsters().FirstOrDefault(c =>
                partners.Any(m => m.Level == c.Level) &&
                (c.Level == 4 && Bot.HasInExtra(CardId.Utopia) || c.Level == 3 && Bot.HasInExtra(CardId.Leviathan) ||
                 c.Level == 2 && Bot.HasInExtra(CardId.Gachi)));
            if (level == null)
                return false;
            AI.SelectCard(level);
            return true;
        }

        private bool SummonForMindControl()
        {
            if (!Bot.HasInHand(CardId.MindControl) || Bot.GetMonstersInMainZone().Count > 3 || Bot.HasInMonstersZone(CardId.Kristya, true, false, true))
                return false;
            if (Card.IsCode(CardId.OrangeLight) && Bot.Hand.Any(c => c != Card && c.HasRace(CardRace.Fairy)))
                return false;
            return Enemy.GetFaceupMonsters().Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() &&
                CanUseAsMaterial(c, new List<ClientCard> { Card }));
        }

        private bool CanUseAsMaterial(ClientCard target, List<ClientCard> field)
        {
            if (target.Level <= 0)
                return false;
            if (field.Any(c => c.Level == target.Level) && (target.Level == 3 && Bot.HasInExtra(CardId.Leviathan) ||
                target.Level == 4 && Bot.HasInExtra(CardId.Utopia)))
                return true;
            List<ClientCard> materials = field.Except(guideSummons).ToList();
            materials.Add(target);
            return Bot.ExtraDeck.Any(e => e.HasType(CardType.Synchro) && !e.IsCode(CardId.AncientFairy, CardId.BlackRose) &&
                Util.GetSynchroMaterials(materials, e.Level, 1, e.IsCode(CardId.Trishula) ? 2 : 1, checkZone: false).Any(g =>
                    g.Contains(target) && (e.IsCode(CardId.Trishula) || e.IsCode(CardId.Brionac) ||
                    g.All(c => c.Attack < e.Attack) && g.Sum(c => c.Attack) <= e.Attack + 600)));
        }

        private bool MindControl()
        {
            List<ClientCard> field = Bot.GetFaceupMonsters();
            foreach (ClientCard target in Enemy.GetFaceupMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget())
                .OrderByDescending(c => c.GetDefensePower()))
            {
                bool lethal = !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 1 &&
                    Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints;
                if (!lethal && !target.IsFloodgate() && !target.IsCode(CardId.SpiritReaper) &&
                    (Bot.HasInMonstersZone(CardId.Kristya, true, false, true) || !CanUseAsMaterial(target, field)))
                    continue;
                AI.SelectCard(target);
                return true;
            }
            return false;
        }

        private bool Call()
        {
            if (Util.HasChainedTrap(0) || DefaultIsEffectLikelyToBeNegated(Card))
                return false;
            bool threatened = Util.IsChainTarget(Card) || Duel.GetCurrentChainCard()?.IsCode(CardId.HeavyStorm) == true;
            bool defending = Duel.Player == 1 && Enemy.BattlingMonster != null && Bot.BattlingMonster == null;
            List<ClientCard> grave = Bot.GetGraveyardMonsters().Where(c => c.IsCanRevive()).ToList();
            ClientCard target = grave.OrderByDescending(c => threatened && c.IsCode(CardId.Sangan, CardId.Trooper))
                .ThenByDescending(c => c.IsCode(CardId.Kristya) && Duel.Player == 1)
                .ThenByDescending(c => c.IsCode(CardId.Hyperion) && Duel.Player == 0 && grave.Any(g => g != c && g.HasRace(CardRace.Fairy)))
                .ThenByDescending(c => c.IsCode(CardId.Venus) && Duel.Player == 0 && Bot.GetCardCountInDeck(CardId.Ball) >= 2)
                .ThenByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || threatened && !target.IsCode(CardId.Sangan, CardId.Trooper))
                return false;
            if (defending && !threatened && target.Attack < Enemy.BattlingMonster.Attack &&
                !target.IsCode(CardId.Sangan, CardId.Trooper) && Enemy.BattlingMonster.Attack < Bot.LifePoints)
                return false;
            if (target.IsCode(CardId.Kristya) && Duel.Player == 0 && !Util.IsTurn1OrMain2() &&
                Bot.Hand.Any(c => c.IsCode(CardId.Hyperion, CardId.Venus, CardId.Guide, CardId.Envoy)))
                return false;
            if (!threatened && !defending && !target.IsCode(CardId.Kristya) &&
                (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 || Duel.CurrentChain.Count > 0 ||
                 target.Attack < 1800 && !target.IsCode(CardId.Venus, CardId.Trooper)))
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Book()
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 1)
            {
                ClientCard protect = null;
                if (chain.IsCode(CardId.Bottomless))
                    protect = Duel.LastSummonedCards.Where(c => c.Controller == 0 && c.IsFaceup() && c.Attack >= 1500)
                        .OrderByDescending(c => c.Attack).FirstOrDefault();
                else if (chain.IsCode(CardId.MirrorForce))
                    protect = Bot.GetFaceupMonsters().Where(c => c.IsAttack() && !c.HasType(CardType.Link))
                        .OrderByDescending(c => c.IsCode(CardId.Kristya, CardId.Hyperion, CardId.Envoy))
                        .ThenByDescending(c => c.Attack).FirstOrDefault();
                else if (chain.IsCode(CardId.Prison))
                    protect = Bot.BattlingMonster;
                if (protect != null && !protect.HasType(CardType.Link) && !protect.IsShouldNotBeTarget())
                {
                    AI.SelectCard(protect);
                    return true;
                }
            }
            if (Duel.Player == 1 && chain == null && Duel.Phase == DuelPhase.Main1 && Duel.LastSummonPlayer == 1)
            {
                // 让同星素材先盖下去，避免等进化帝等无效系怪兽登场后再交月书。
                List<ClientCard> field = Enemy.GetFaceupMonsters();
                ClientCard material = field.FirstOrDefault(c => Duel.LastSummonedCards.Contains(c) &&
                    (c.Level == 3 || c.Level == 4) && field.Count(m => m.Level == c.Level) == 2 &&
                    !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget());
                if (material != null && (material.IsCode(CardId.Guide, CardId.Sangan) ||
                    field.Count(c => c.Level == material.Level && c.HasType(CardType.Normal)) == 2))
                {
                    AI.SelectCard(material);
                    return true;
                }
            }
            if (Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 && Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true) &&
                (Bot.HasInHand(CardId.Earth) || Bot.HasInHand(CardId.Guide) || Bot.HasInHand(CardId.Venus)))
            {
                AI.SelectCard(Enemy.GetFaceupMonsters().First(c => c.IsCode(CardId.ThunderKing)));
                return true;
            }
            if (Duel.Player == 1 && Enemy.BattlingMonster != null && (Bot.BattlingMonster == null ||
                Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()) && !Enemy.BattlingMonster.HasType(CardType.Link) &&
                !Enemy.BattlingMonster.IsShouldNotBeTarget() && !Enemy.BattlingMonster.IsShouldNotBeSpellTrapTarget())
            {
                AI.SelectCard(Enemy.BattlingMonster);
                return true;
            }
            return Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 && DefaultBookOfMoon();
        }

        private bool SummonEnvoy()
        {
            List<ClientCard> grave = Bot.GetGraveyardMonsters();
            ClientCard light = grave.Where(c => c.HasAttribute(CardAttribute.Light))
                .OrderBy(c => c.IsCode(CardId.Venus, CardId.Earth) && Bot.HasInHand(CardId.Hyperion))
                .ThenByDescending(c => c.IsCode(CardId.Venus) && Bot.HasInExtra(CardId.Leviair) && Bot.GetCardCountInDeck(CardId.Ball) >= 2)
                .ThenBy(c => c.Attack).FirstOrDefault();
            ClientCard dark = grave.Where(c => c.HasAttribute(CardAttribute.Dark)).OrderBy(c => c.Attack).FirstOrDefault();
            if (light == null || dark == null)
                return false;
            AI.SelectMaterials(new[] { light, dark }, HintMsg.Remove);
            return true;
        }

        private bool EnvoyEffect()
        {
            // 战破后的追击可能只有通用提示，不能按除外效果处理。
            if (Duel.Phase != DuelPhase.Main1 && Duel.Phase != DuelPhase.Main2)
                return true;
            List<ClientCard> targets = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            ClientCard target = Util.GetBestEnemyMonster(targets);
            if (target == null || !Util.IsTurn1OrMain2() && target.IsAttack() && target.Attack < Card.Attack &&
                !target.IsMonsterDangerous() && !target.IsMonsterInvincible() && !target.IsFloodgate() && !CanBoostUtopiaLightning(target))
                return false;
            AI.SelectCard(targets.OrderByDescending(c => c == target).ThenByDescending(c => c.GetDefensePower()).ToList());
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min == 1 && max == 1 && cards.Count > 0)
            {
                ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
                if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.Guide) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Deck)
                        .ThenByDescending(c => c.IsCode(CardId.Sangan)).Take(1).ToList();
                if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Earth) && Bot.HasInHand(CardId.Hyperion) && Bot.HasInDeck(CardId.Venus))
                        .ThenByDescending(c => c.IsCode(CardId.Guide) && Bot.GetCardCountInDeck(CardId.Guide) > 1)
                        .ThenByDescending(c => c.IsCode(CardId.Earth) && Bot.HasInDeck(CardId.Venus))
                        .ThenByDescending(c => c.IsCode(CardId.Honest)).ThenByDescending(c => c.IsCode(CardId.OrangeLight)).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
