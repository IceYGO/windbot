using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("DebrisPlant", "AI_DebrisPlant")]
    class DebrisPlantExecutor : DefaultExecutor
    {
        private class CardId
        {
            public const int Gorz = 44330098; // 冥府之使者 格斯
            public const int Tomato = 83011277; // 杀人番茄
            public const int OneForOne = 2295440; // 一对一
            public const int Judgment = 41420027; // 神之宣告
            public const int Call = 97077563; // 活死人的呼声
            public const int ThunderKing = 71564252; // 雷王
            public const int DarkHole = 53129443; // 黑洞
            public const int Reborn = 83764718; // 死者苏生
            public const int Typhoon = 5318639; // 旋风
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int Torrential = 53582587; // 激流葬
            public const int Bottomless = 29401950; // 奈落的落穴
            public const int Warning = 84749824; // 神之警告
            public const int Dustshoot = 64697231; // 滑槽
            public const int Trishula = 52687916; // 冰结界之龙 三叉龙
            public const int BlackRose = 73580471; // 黑蔷薇龙
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Stardust = 44508094; // 星尘龙
            public const int ScrapDragon = 76774528; // 废铁龙
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int Caius = 9748752; // 邪帝 盖乌斯
            public const int Sorcerer = 9596126; // 混沌巫师
            public const int Debris = 14943837; // 星骸龙
            public const int Lyla = 22624373; // 光道魔术师 丽拉
            public const int Junk = 63977008; // 废品同调士
            public const int Trooper = 85087012; // 卡片炮击士
            public const int Sangan = 26202165; // 三眼怪
            public const int Lonefire = 48686504; // 孤火花
            public const int Dandy = 15341821; // 蒲公英狮
            public const int Doppel = 53855409; // 二重身战士
            public const int Ryko = 21502796; // 光道猎犬 雷光
            public const int Bulb = 67441435; // 成长的鳞茎
            public const int Spore = 11747708; // 孢子
            public const int Veiler = 97268402; // 效果遮蒙者
            public const int Foolish = 81439173; // 愚蠢的埋葬
            public const int Charge = 94886282; // 光之援军
            public const int Avarice = 67169062; // 贪欲之壶
            public const int Librarian = 90953320; // 科技属 超图书馆员
            public const int Formula = 50091196; // 方程式同调士
            public const int ChainDragon = 19974580; // 链·锁环龙
            public const int AncientFairy = 25862681; // 古代妖精龙
            public const int ArmoryArm = 29071332; // 武器手套
            public const int Colossal = 23693634; // 巨人斗士
        }

        private bool bulbUsed;

        public override void OnChaining(int player, ClientCard card)
        {
            base.OnChaining(player, card);
            if (player == 0 && card.IsCode(CardId.Bulb) && card.Location == CardLocation.Grave)
                bulbUsed = true;
        }

        private static readonly int[] DebrisNonTuners = { CardId.Dandy, CardId.Lonefire, CardId.Trooper, CardId.Ryko };

        public DebrisPlantExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.Veiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.Doppel);
            AddExecutor(ExecutorType.Activate, CardId.Debris, ReviveMaterial);
            AddExecutor(ExecutorType.Activate, CardId.Junk, ReviveMaterial);
            AddExecutor(ExecutorType.Activate, CardId.Trishula);
            AddExecutor(ExecutorType.Activate, CardId.BlackRose, BlackRose);
            AddExecutor(ExecutorType.Activate, CardId.Stardust, DefaultStardustDragonEffect);
            AddExecutor(ExecutorType.Activate, CardId.Colossal, () =>
            {
                AI.SelectCard(CardId.Colossal);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Formula, Formula);
            AddExecutor(ExecutorType.Activate, CardId.AncientFairy, AncientFairy);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.Activate, CardId.ScrapDragon, ScrapDragon);
            AddExecutor(ExecutorType.Activate, CardId.Dustshoot);
            AddExecutor(ExecutorType.Activate, CardId.Warning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Judgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.Tomato, () =>
            {
                AI.SelectCard(CardId.Sangan, CardId.Junk, CardId.Doppel);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, DefaultDarkHole);
            AddExecutor(ExecutorType.Activate, CardId.ArmoryArm, () =>
            {
                if (Card.Location != CardLocation.MonsterZone || Util.IsTurn1OrMain2())
                    return false;
                ClientCard attacker = Bot.GetFaceupMonsters().Where(c => c != Card && c.IsAttack()).OrderByDescending(c => c.Attack).FirstOrDefault();
                if (attacker == null || !Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack < attacker.Attack + 1000))
                    return false;
                AI.SelectCard(attacker);
                return true;
            });

            AddExecutor(ExecutorType.Repos, CardId.Ryko, () => Card.IsFacedown() && Util.GetBestEnemyCard() != null);
            AddExecutor(ExecutorType.Activate, CardId.Trooper, Trooper);
            AddExecutor(ExecutorType.Activate, CardId.Lyla, Lyla);
            AddExecutor(ExecutorType.Activate, CardId.Charge, Charge);
            AddExecutor(ExecutorType.Activate, CardId.Foolish, Foolish);
            AddExecutor(ExecutorType.Activate, CardId.Lonefire, Lonefire);
            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, () => Enemy.GetFieldCount() > 0 && PlantSynchro(true));
            AddExecutor(ExecutorType.Activate, CardId.OneForOne, OneForOne);
            AddExecutor(ExecutorType.Summon, CardId.Lonefire, () => Bot.HasInHand(CardId.Reborn) && Bot.HasInDeck(CardId.Dandy) && Bot.HasInDeck(CardId.Bulb));
            AddExecutor(ExecutorType.Summon, CardId.Caius, () => Util.IsOneEnemyBetter() && Bot.GetMonsters().Any(c =>
                c.HasType(CardType.Token) || c.IsCode(CardId.Dandy, CardId.Sangan)) && Caius());
            AddExecutor(ExecutorType.Summon, CardId.Debris, () => Bot.HasInGraveyard(DebrisNonTuners));
            AddExecutor(ExecutorType.Summon, CardId.Junk, () => Bot.GetGraveyardMonsters().Any(c => c.Level <= 2 && (!c.IsTuner() || Bot.HasInHand(CardId.Doppel))));
            AddExecutor(ExecutorType.Summon, CardId.Caius, Caius);
            AddExecutor(ExecutorType.Summon, CardId.Lonefire, () => Bot.HasInDeck(CardId.Dandy, CardId.Bulb, CardId.Spore));
            AddExecutor(ExecutorType.Summon, CardId.Trooper);
            AddExecutor(ExecutorType.Summon, CardId.Lyla);
            AddExecutor(ExecutorType.Activate, CardId.Call, PlantReborn);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, PlantReborn);
            AddExecutor(ExecutorType.SpSummon, CardId.Sorcerer, SummonSorcerer);
            AddExecutor(ExecutorType.Activate, CardId.Sorcerer, Sorcerer);

            // 孤火花、鳞茎和两只绵毛衍生物应先出方程式，再用孤火花做图书馆员，最后起跳鳞茎再抽两张。
            AddExecutor(ExecutorType.SpSummon, CardId.Formula, () => Bot.HasInMonstersZone(CardId.Lonefire, faceUp: true) &&
                Bot.GetFaceupMonsters().Count(c => !c.IsTuner() && c.Level == 1) >= 2 && PlantSynchro());
            AddExecutor(ExecutorType.SpSummon, CardId.Librarian, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Formula, PlantSynchro);
            AddExecutor(ExecutorType.Activate, CardId.Bulb, Bulb);
            AddExecutor(ExecutorType.Activate, CardId.Spore, Spore);
            AddExecutor(ExecutorType.SpSummon, CardId.ScrapDragon, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Stardust, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Colossal, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.AncientFairy, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ChainDragon, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, PlantSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ArmoryArm, PlantSynchro);
            AddExecutor(ExecutorType.Activate, CardId.Avarice, Avarice);
            AddExecutor(ExecutorType.Summon, CardId.Junk, () => CanTune(3));
            AddExecutor(ExecutorType.Summon, CardId.Debris, () => CanTune(4, true));
            AddExecutor(ExecutorType.Summon, CardId.Bulb, () => CanTune(1));
            AddExecutor(ExecutorType.Summon, CardId.Spore, () => CanTune(1));
            AddExecutor(ExecutorType.Summon, CardId.Veiler, () => CanTune(1) &&
                (Bot.Hand.Count(c => c.IsCode(CardId.Veiler)) > 1 || Util.IsOneEnemyBetter()));
            AddExecutor(ExecutorType.Summon, CardId.Doppel, () => CanUsePartner(Card));
            AddExecutor(ExecutorType.Summon, CardId.Sangan, () => CanUsePartner(Card));
            AddExecutor(ExecutorType.Summon, CardId.Ryko, () => CanUsePartner(Card));
            AddExecutor(ExecutorType.Summon, CardId.Dandy, () => CanUsePartner(Card) ||
                !bulbUsed && Bot.HasInGraveyard(CardId.Bulb) && Bot.HasInExtra(CardId.ArmoryArm));
            AddExecutor(ExecutorType.MonsterSet, CardId.Ryko);
            AddExecutor(ExecutorType.MonsterSet, CardId.Tomato);
            AddExecutor(ExecutorType.MonsterSet, CardId.Sangan);
            AddExecutor(ExecutorType.MonsterSet, CardId.Dandy);
            AddExecutor(ExecutorType.Summon, CardId.Junk, () => !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, CardId.Lonefire, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Junk, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Debris, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Doppel, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Bulb, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Spore, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, () => DefaultLimitedSpellSet() &&
                !(Bot.HasInHand(CardId.Gorz) && Bot.GetFieldCount() == 0 && Card.IsCode(CardId.Typhoon, CardId.Call)));
        }

        private bool CanTune(int tunerLevel, bool debris = false, ClientCard tribute = null)
        {
            // 调整尚未上场，按剩余等级只枚举非调整，排除孤火花即将解放的素材。
            List<ClientCard> partners = Bot.GetFaceupMonsters()
                .Where(c => c != tribute && !c.IsTuner() && (!debris || c.Level != 4)).ToList();
            foreach (ClientCard target in Bot.ExtraDeck.Where(c => c.HasType(CardType.Synchro) && (!debris || c.HasRace(CardRace.Dragon))))
            {
                bool trishula = target.IsCode(CardId.Trishula);
                if (Util.GetSynchroMaterials(partners, target.Level - tunerLevel, 0, trishula ? 2 : 1, checkZone: false)
                    .Any(group => CanUseMaterials(target, group)))
                    return true;
            }
            return false;
        }

        private bool CanUsePartner(ClientCard partner)
        {
            if (partner.IsTuner() || partner.Level <= 0)
                return false;
            List<ClientCard> monsters = Bot.GetFaceupMonsters();
            if (!monsters.Any(c => c.IsTuner()))
                return false;
            monsters.Add(partner);
            foreach (ClientCard target in Bot.ExtraDeck.Where(c => c.HasType(CardType.Synchro)))
            {
                bool trishula = target.IsCode(CardId.Trishula);
                if (Util.GetSynchroMaterials(monsters, target.Level, 1, trishula ? 2 : 1, checkZone: false)
                    .Any(group => group.Contains(partner) && CanUseMaterials(target, group)))
                    return true;
            }
            return false;
        }

        private bool ReviveMaterial()
        {
            if (Card.IsCode(CardId.Debris))
            {
                if (Bot.HasInGraveyard(DebrisNonTuners))
                    AI.SelectCard(DebrisNonTuners);
                else if (Bot.HasInHand(CardId.Doppel) || CanTune(1))
                    AI.SelectCard(CardId.Veiler, CardId.Bulb, CardId.Spore, CardId.Formula);
                else
                    return false;
            }
            else if (Bot.HasInHand(CardId.Doppel))
                AI.SelectCard(CardId.Bulb, CardId.Spore, CardId.Veiler, CardId.Ryko);
            else
                AI.SelectCard(CardId.Doppel, CardId.Ryko, CardId.Bulb, CardId.Spore, CardId.Veiler);
            return true;
        }

        private bool Trooper()
        {
            if (Card.IsDisabled() || Bot.Deck.Count <= 4)
                return false;
            AI.SelectNumber(3);
            return true;
        }

        private bool Lyla()
        {
            if (Card.IsDisabled())
                return false;
            ClientCard target = Util.GetBestEnemySpell(canBeTarget: true);
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Charge()
        {
            if (Bot.Deck.Count <= 5 || Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true))
                return false;
            if (Util.GetBestEnemySpell(canBeTarget: true) != null)
                AI.SelectCard(CardId.Lyla, CardId.Ryko);
            else
                AI.SelectCard(CardId.Ryko, CardId.Lyla);
            return true;
        }

        private bool Foolish()
        {
            if (Duel.MainPhase.SummonableCards.Any(c => c.IsCode(CardId.Lonefire)) && Bot.HasInHand(CardId.Reborn) && Bot.HasInDeck(CardId.Dandy))
                return false;
            bool junkDoppel = Bot.HasInHand(CardId.Junk) && Bot.HasInHand(CardId.Doppel) && !Bot.GetGraveyardMonsters().Any(c => c.Level == 1);
            if (Bot.HasInDeck(CardId.Bulb) && (junkDoppel || Bot.HasInHand(CardId.Dandy)))
                AI.SelectCard(CardId.Bulb);
            else if (Bot.HasInHand(CardId.Junk) && !Bot.HasInHand(CardId.Debris) && Bot.HasInDeck(CardId.Doppel) &&
                !Bot.GetGraveyardMonsters().Any(c => c.Level <= 2 && !c.IsTuner()))
                AI.SelectCard(CardId.Doppel);
            else if (Bot.HasInDeck(CardId.Dandy) && Bot.GetMonsterCountWithoutExtraMonster() <= 3)
                AI.SelectCard(CardId.Dandy);
            else if (Bot.HasInHand(CardId.Junk) && Bot.HasInDeck(CardId.Doppel))
                AI.SelectCard(CardId.Doppel);
            else if (Bot.HasInDeck(CardId.Bulb, CardId.Spore))
                AI.SelectCard(CardId.Bulb, CardId.Spore);
            else
                return false;
            return true;
        }

        private bool OneForOne()
        {
            ClientCard cost = Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Dandy));
            if (cost == null)
            {
                if (Duel.MainPhase.SummonableCards.Any(c => c.IsCode(CardId.Junk)) && !Bot.GetGraveyardMonsters().Any(c => c.Level <= 2))
                    cost = Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Doppel)) ?? Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Ryko));
                if (cost == null && CanTune(1))
                {
                    bool dandy = Bot.HasInMonstersZone(CardId.Dandy, faceUp: true);
                    cost = Bot.Hand.Where(c => c.IsMonster() && !c.IsCode(CardId.Gorz, CardId.Debris) && (dandy || !c.IsCode(CardId.Veiler)))
                        .OrderByDescending(c => c.IsCode(CardId.Spore, CardId.Bulb))
                        .ThenByDescending(c => Bot.Hand.Count(h => h.Id == c.Id) > 1)
                        .ThenBy(c => c.IsCode(CardId.Veiler)).FirstOrDefault();
                }
            }
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(CardId.Bulb, CardId.Spore, CardId.Veiler);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool Lonefire()
        {
            if (Card.IsDisabled())
                return false;
            ClientCard dandy = Bot.GetFaceupMonsters().FirstOrDefault(c => c.IsCode(CardId.Dandy));
            bool tune = dandy != null || CanTune(1, tribute: Card);
            if (!Bot.HasInDeck(CardId.Lonefire, CardId.Dandy) && !tune)
                return false;
            AI.SelectCard(dandy ?? Card);
            if (tune)
                AI.SelectNextCard(CardId.Lonefire, CardId.Bulb, CardId.Spore, CardId.Dandy);
            else
                AI.SelectNextCard(CardId.Lonefire, CardId.Dandy, CardId.Spore, CardId.Bulb);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool Bulb()
        {
            if (Bot.Deck.Count <= 2 || !CanTune(1) || Bot.GetFaceupMonsters().Any(c => c.IsTuner() && c.Level == 1))
                return false;
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool Spore()
        {
            ClientCard cost = Bot.Graveyard.Where(c => c.IsCode(CardId.Lonefire, CardId.Dandy, CardId.Bulb))
                .OrderByDescending(c => c.IsCode(CardId.Lonefire)).ThenBy(c => c.IsCode(CardId.Dandy) && Bot.HasInHand(CardId.Debris))
                .FirstOrDefault(c => CanTune(c.Level + 1));
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool PlantReborn()
        {
            bool call = Card.IsCode(CardId.Call);
            List<ClientCard> grave = Bot.GetGraveyardMonsters().Where(c => c.IsCanRevive()).ToList();
            if (call && (Duel.Player != 0 || Duel.CurrentChain.Count != 0 || Duel.Phase != DuelPhase.Main1 && Duel.Phase != DuelPhase.Main2))
            {
                // 连锁对方的后场去除，让呼声离场时破坏被苏生的怪兽，触发送墓效果。
                if (Duel.LastChainPlayer == 1 && Util.IsChainTarget(Card) && grave.Any(c => c.IsCode(CardId.Dandy, CardId.Sangan, CardId.Trooper)))
                    AI.SelectCard(CardId.Dandy, CardId.Sangan, CardId.Trooper);
                else if (Duel.Player == 1 && Duel.CurrentChain.Count == 0 && Enemy.BattlingMonster != null && Bot.GetMonsterCount() == 0)
                {
                    ClientCard blocker = grave.Where(c => c.Attack > Enemy.BattlingMonster.Attack).OrderByDescending(c => c.Attack).FirstOrDefault();
                    if (blocker == null)
                        return false;
                    AI.SelectCard(blocker);
                }
                else
                    return false;
                return true;
            }

            ClientCard target = grave.FirstOrDefault(c => c.IsCode(CardId.Lonefire) &&
                (Bot.HasInDeck(CardId.Dandy) || Bot.HasInMonstersZone(CardId.Dandy, faceUp: true) && Bot.HasInDeck(CardId.Bulb, CardId.Spore)))
                ?? grave.Where(c => c.IsCode(CardId.Dandy, CardId.Doppel, CardId.Sangan, CardId.Trooper, CardId.Ryko))
                    .OrderByDescending(c => c.IsCode(CardId.Dandy, CardId.Doppel)).FirstOrDefault(CanUsePartner)
                ?? grave.FirstOrDefault(c => c.IsTuner() && !c.IsCode(CardId.Debris) && CanTune(c.Level));
            if (call)
            {
                target = target ?? grave.Where(c => c.Attack >= 1800).OrderByDescending(c => c.Attack).FirstOrDefault();
                if (target == null)
                    return false;
                AI.SelectCard(target);
                return true;
            }
            if (target == null)
                return DefaultMonsterReborn();
            AI.SelectCard(target);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool SummonSorcerer()
        {
            List<ClientCard> grave = Bot.GetGraveyardMonsters();
            ClientCard light = grave.Where(c => c.HasAttribute(CardAttribute.Light)).OrderBy(c => c.IsCode(CardId.Ryko)).FirstOrDefault();
            ClientCard dark = grave.Where(c => c.HasAttribute(CardAttribute.Dark)).OrderBy(c => c.IsCode(CardId.Doppel)).FirstOrDefault();
            // 服务器已给出合法特召候选。墓地属性不足以预选时，交给实际的除外候选处理。
            if (light != null && dark != null)
            {
                AI.SelectCard(light);
                AI.SelectNextCard(dark);
            }
            return true;
        }

        private bool Sorcerer()
        {
            ClientCard target = Util.GetBestEnemyMonster(Enemy.GetFaceupMonsters().Where(c => !c.IsShouldNotBeMonsterTarget()), true, true);
            if (target == null || Duel.Phase == DuelPhase.Main1 && target.GetDefensePower() < Card.Attack && !target.IsMonsterDangerous() && !target.IsMonsterInvincible() && Enemy.GetMonsterCount() == 1)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Caius()
        {
            return Bot.GetMonsters().Any(c => c.Attack < 1800) &&
                Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
        }

        public override IList<ClientCard> OnSelectTribute(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min == 1 && max >= 1 && cards.Count > 0)
                return cards.OrderByDescending(c => c.IsCode(CardId.Sangan, CardId.Dandy)).ThenBy(c => c.Attack).Take(1).ToList();
            return base.OnSelectTribute(cards, min, max, hint, cancelable);
        }

        private bool CanUseMaterials(ClientCard target, IList<ClientCard> group)
        {
            // 星骸龙只能用于龙族同调，且其余素材不能是四星。服务器允许召唤不代表任一组等星素材都合法。
            if (group.Any(c => c.IsCode(CardId.Debris)) && (!target.HasRace(CardRace.Dragon) || group.Any(c => !c.IsTuner() && c.Level == 4)))
                return false;
            if (target.IsCode(CardId.Trishula))
                return Enemy.GetFieldCount() > 0 || Enemy.Graveyard.Count > 0;
            if (target.IsCode(CardId.BlackRose) && Enemy.GetFieldCount() >= 2)
                return true;
            // 保留图书馆员和方程式的对手回合同调，避免为小幅提升打点提前消耗抽卡引擎。
            if (target.Level <= 7 && group.Any(c => c.IsCode(CardId.Librarian) && !c.IsDisabled()) && !Util.IsOneEnemyBetter() &&
                (Util.IsTurn1OrMain2() || Bot.HasInMonstersZone(CardId.Formula, true, false, true)))
                return false;
            return target.IsCode(CardId.Formula) || group.All(c => c.Attack < target.Attack || c.IsCode(CardId.Trooper));
        }

        private bool PlantSynchro()
        {
            return PlantSynchro(false);
        }

        private bool PlantSynchro(bool clearOnly)
        {
            bool trishula = Card.IsCode(CardId.Trishula);
            List<ClientCard> materials = Util.GetSynchroMaterials(Bot.GetFaceupMonsters(), Card.Level, 1, trishula ? 2 : 1)
                .Where(group => CanUseMaterials(Card, group))
                .OrderBy(group => group.Sum(c => c.IsAttack() ? c.Attack : 0))
                .ThenByDescending(group => group.Count(c => c.IsCode(CardId.Doppel, CardId.Dandy, CardId.Sangan)))
                .FirstOrDefault();
            if (materials == null)
                return false;

            if (Card.IsCode(CardId.BlackRose))
            {
                int enemyField = Enemy.GetFieldCount();
                int remaining = Bot.GetFieldCount() - materials.Count;
                bool clear = enemyField > remaining && (enemyField >= 2 || Util.GetBestPower(Enemy) >= 2400);
                if (!clear && (clearOnly || Util.IsTurn1OrMain2() || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials)))
                    return false;
                if (!clear && Bot.HasInExtra(CardId.AncientFairy) && Bot.HasInHand(new[] { CardId.Bulb, CardId.Spore }) && Util.IsAllEnemyBetter())
                    return false;
            }
            else if (!trishula && !Card.IsCode(CardId.Formula))
            {
                if (materials.Sum(c => c.Attack) > Card.Attack + 1000 && !Util.IsOneEnemyBetter())
                    return false;
                if (Card.IsCode(CardId.Librarian) && Util.GetBestPower(Enemy) >= 2400 &&
                    Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(CardId.Catastor)))
                    return false;
                if (Card.IsCode(CardId.ScrapDragon) && !Bot.GetMonsters().Except(materials).Any(c => c.Attack < 1500) && Util.GetBestPower(Enemy) < 2500)
                    return false;
            }
            AI.SelectMaterials(materials);
            if (Card.IsCode(CardId.Formula) || Card.IsCode(CardId.AncientFairy) && (Util.IsTurn1OrMain2() || Util.GetBestPower(Enemy) >= Card.Attack))
                AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool BlackRose()
        {
            if (ActivateDescription != Util.GetStringId(CardId.BlackRose, 1))
                return Enemy.GetFieldCount() >= Bot.GetFieldCount() && (Enemy.GetFieldCount() >= 2 || Util.GetBestPower(Enemy) >= 2400);
            ClientCard target = Enemy.GetMonsters().Where(c => c.IsDefense()).OrderByDescending(c => c.Defense).FirstOrDefault();
            if (target == null || Util.IsTurn1OrMain2())
                return false;
            AI.SelectCard(CardId.Lonefire, CardId.Dandy, CardId.Bulb, CardId.Spore);
            AI.SelectNextCard(target);
            return true;
        }

        private bool AncientFairy()
        {
            if (ActivateDescription == Util.GetStringId(CardId.AncientFairy, 1))
                return Enemy.GetFieldSpellCard() != null;
            // 从手牌特召要跳过战斗阶段，仅在首回合或全场都打不穿时换取八星同调。
            if (Duel.Turn != 1 && !Util.IsAllEnemyBetter() || !Bot.HasInExtra(CardId.Stardust) &&
                !Bot.HasInExtra(CardId.ScrapDragon) && !Bot.HasInExtra(CardId.Colossal))
                return false;
            ClientCard tuner = Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Spore, CardId.Bulb));
            if (tuner == null || Bot.GetFaceupMonsters().Any(c => c.Level == 1 && c.IsTuner()))
                return false;
            AI.SelectCard(tuner);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool Formula()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription != Util.GetStringId(CardId.Formula, 1))
                return Bot.Deck.Count > 1;
            bool threatened = Util.IsChainTarget(Card);
            if (Enemy.GetFieldCount() < 2 && !threatened)
                return false;

            // 连锁中途同调可能错过三叉龙和黑蔷薇龙的召唤诱发时点。
            List<int> choices = new List<int>();
            if (Duel.CurrentChain.Count == 0)
            {
                choices.Add(CardId.Trishula);
                if (Enemy.GetFieldCount() >= 2 && Enemy.GetFieldCount() >= Bot.GetFieldCount())
                    choices.Add(CardId.BlackRose);
            }
            choices.AddRange(new[] { CardId.Stardust, CardId.ScrapDragon, CardId.Colossal, CardId.Catastor, CardId.Librarian, CardId.Brionac });
            if (threatened)
                choices.AddRange(new[] { CardId.AncientFairy, CardId.BlackRose, CardId.ChainDragon, CardId.ArmoryArm, CardId.Trishula });

            List<ClientCard> monsters = Bot.GetFaceupMonsters();
            List<int> available = choices.Where(id => Bot.ExtraDeck.Any(c => c.IsCode(id) &&
                Util.GetSynchroMaterials(monsters, c.Level, 1, id == CardId.Trishula ? 2 : 1, tunerFilter: t => t == Card).Count > 0)).ToList();
            if (available.Count == 0)
                return false;
            AI.SelectCard(available);
            return true;
        }

        private bool ScrapDragon()
        {
            ClientCard target = Util.GetBestEnemyMonster(Enemy.GetMonsters().Where(c => !c.IsShouldNotBeMonsterTarget()), canBeTarget: true)
                ?? Util.GetBestEnemySpell(canBeTarget: true);
            ClientCard cost = Bot.GetMonsters().Where(c => c != Card && c.Attack < 1500)
                .OrderByDescending(c => c.IsCode(CardId.Dandy, CardId.Sangan)).ThenBy(c => c.Attack).FirstOrDefault();
            // 同调素材离场后，失去对象的活死人的呼声仍留在场上。
            cost = Bot.GetSpells().FirstOrDefault(c => c.IsCode(CardId.Call) && c.IsFaceup() && c.TargetCards.Count == 0) ?? cost;
            if (cost == null || target == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool Avarice()
        {
            List<ClientCard> targets = Bot.GetGraveyardMonsters()
                .OrderByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.IsCode(CardId.Lonefire, CardId.Debris, CardId.Sangan))
                .ThenBy(c => c.IsCode(CardId.Dandy, CardId.Bulb, CardId.Spore, CardId.Doppel)).Take(5).ToList();
            if (targets.Count < 5)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        public override bool OnSelectYesNo(int desc)
        {
            if (desc == Util.GetStringId(CardId.Ryko, 1))
                return Enemy.GetMonsterCount() + Enemy.GetSpellCount() > 0;
            return base.OnSelectYesNo(desc);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min != 1 || max != 1 || cards.Count == 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            ClientCard chain = Duel.GetCurrentChainCard();
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (chain != null && chain.Controller == 0 && chain.IsCode(CardId.Caius) && hint == HintMsg.Remove)
                return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c.HasAttribute(CardAttribute.Dark) && Enemy.LifePoints <= 1000)
                    .ThenByDescending(c => c.Attack).Take(1).ToList();
            if (solving != null && solving.ActivatePlayer == 0)
            {
                if (solving.IsActivateCode(CardId.Ryko) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.Attack).Take(1).ToList();
                if (solving.IsActivateCode(CardId.Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Debris) && Bot.HasInGraveyard(CardId.Dandy))
                        .ThenByDescending(c => c.IsCode(CardId.Junk) && Bot.GetGraveyardMonsters().Any(g => g.Level <= 2 && !g.IsTuner()))
                        .ThenByDescending(c => c.IsCode(CardId.Lonefire, CardId.Trooper)).ThenByDescending(c => c.IsCode(CardId.Veiler)).Take(1).ToList();
            }
            // 滑槽和三叉龙结算时，由 base.OnSelectCard 分别选择返回牌组的怪兽和要除外的卡。
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
