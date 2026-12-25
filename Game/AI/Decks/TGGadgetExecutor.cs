using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("TGGadget", "AI_TGGadget")]
    class TGGadgetExecutor : DefaultExecutor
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
            public const int Trishula = 52687916; // 冰结界之龙 三叉龙
            public const int BlackRose = 73580471; // 黑蔷薇龙
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int Green = 41172955; // 绿色零件
            public const int Red = 86445415; // 红色零件
            public const int Yellow = 13839120; // 黄色零件
            public const int Striker = 1315120; // 科技属 突击兵
            public const int Warwolf = 293542; // 科技属 狼人
            public const int Offering = 80604091; // 血之代偿
            public const int Avarice = 67169062; // 贪欲之壶
            public const int Barkion = 2956282; // 自然木鳞龙
            public const int Wonder = 98558751; // 科技属 奇妙魔术师
            public const int Librarian = 90953320; // 科技属 超图书馆员
            public const int Merrowgeist = 76372778; // 邪遗式人鱼风灵
            public const int Fortress = 79229522; // 嵌合要塞龙
        }

        public TGGadgetExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.Green);
            AddExecutor(ExecutorType.Activate, CardId.Red);
            AddExecutor(ExecutorType.Activate, CardId.Yellow);
            AddExecutor(ExecutorType.Activate, CardId.Warwolf, Warwolf);
            AddExecutor(ExecutorType.Activate, CardId.Striker);
            AddExecutor(ExecutorType.Activate, CardId.Barkion, Barkion);
            AddExecutor(ExecutorType.Activate, CardId.Roach, () => Duel.SummoningCards.Any(c => c.Controller == 1));
            AddExecutor(ExecutorType.Activate, CardId.Utopia, () => Duel.Player == 1 && Duel.LastChainPlayer != 0 &&
                Enemy.BattlingMonster != null && (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, CardId.Merrowgeist);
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

            AddExecutor(ExecutorType.Activate, CardId.Avarice, Avarice);
            AddExecutor(ExecutorType.SpSummon, CardId.Striker);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.Fortress, () => Enemy.GetFaceupMonsters().Any(c => c.HasRace(CardRace.Machine)));
            AddExecutor(ExecutorType.Summon, CardId.Green, () => Bot.HasInDeck(CardId.Red));
            AddExecutor(ExecutorType.Summon, CardId.Red, () => Bot.HasInDeck(CardId.Yellow));
            AddExecutor(ExecutorType.Summon, CardId.Yellow, () => Bot.HasInDeck(CardId.Green));
            AddExecutor(ExecutorType.Summon, CardId.Striker, () => Bot.GetFaceupMonsters().Any(c => c.Level == 3 || c.Level == 4));
            AddExecutor(ExecutorType.Summon, CardId.Warwolf, () => Bot.HasInMonstersZone(CardId.Striker));
            AddExecutor(ExecutorType.Summon, CardId.Green);
            AddExecutor(ExecutorType.Summon, CardId.Red);
            AddExecutor(ExecutorType.Summon, CardId.Yellow);

            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, TrishulaSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, BlackRoseSummon);
            AddExecutor(ExecutorType.Activate, CardId.Trishula);
            AddExecutor(ExecutorType.Activate, CardId.BlackRose);
            AddExecutor(ExecutorType.Activate, CardId.Offering, Offering);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, DefaultMonsterReborn);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, () => Util.GetBestPower(Enemy) >= Card.Attack && DefaultBrionacSummon());
            AddExecutor(ExecutorType.SpSummon, CardId.Barkion, BarkionSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Wonder, WonderSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, () =>
                (DefaultHasCatastorTarget(Card.Attack) || !Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(CardId.Librarian))) &&
                DefaultCatastorSummon());
            AddExecutor(ExecutorType.SpSummon, CardId.Librarian, LibrarianSummon);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.Pearl, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Roach, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, RankFour);
            AddExecutor(ExecutorType.SpSummon, CardId.Merrowgeist, RankFour);
            AddExecutor(ExecutorType.Activate, CardId.Duality, Duality);
            AddExecutor(ExecutorType.MonsterSet, CardId.Striker, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.MonsterSet, CardId.Warwolf, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, CardId.Offering, () => !Bot.HasInSpellZone(CardId.Offering));
            AddExecutor(ExecutorType.SpellSet, () => !Card.IsCode(CardId.Offering) && DefaultLimitedSpellSet());
        }

        private bool Warwolf()
        {
            if (Card.Location == CardLocation.Grave)
                return true;
            if (Duel.Player == 1 && Bot.HasInHand(CardId.Gorz) && Bot.GetFieldCount() == 0)
                return false;
            AI.SelectPosition(Duel.Player == 0 && !Util.IsTurn1OrMain2() ? CardPosition.FaceUpAttack : CardPosition.FaceUpDefence);
            return true;
        }

        private bool Offering()
        {
            if (Bot.LifePoints <= 500 || Duel.CurrentChain.Count > 0 || Bot.GetMonstersInMainZone().Count >= 5)
                return false;
            bool ownMain = Duel.Player == 0 && (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2);
            bool defend = Duel.Player == 1 && Duel.Phase == DuelPhase.BattleStart && Bot.GetMonsterCount() == 0;
            if (!ownMain && !defend)
                return false;

            ClientCard next = Bot.Hand.Where(c => c.IsCode(CardId.Green, CardId.Red, CardId.Yellow))
                .OrderByDescending(c => Bot.HasInDeck(c.IsCode(CardId.Green) ? CardId.Red : c.IsCode(CardId.Red) ? CardId.Yellow : CardId.Green))
                .ThenByDescending(c => c.Attack).FirstOrDefault();
            if (ownMain && !Bot.HasInMonstersZone(CardId.Striker) && Bot.GetFaceupMonsters().Any(c => c.Level == 4) &&
                (Bot.HasInMonstersZone(CardId.Warwolf) && Bot.HasInExtra(CardId.Trishula) ||
                    Enemy.GetSpellCount() >= 2 && Bot.Graveyard.Count >= 2 && Bot.HasInExtra(CardId.Barkion) ||
                    Util.GetBestPower(Enemy) >= 2600 && Bot.HasInExtra(CardId.Brionac) && Bot.Hand.Count > 1))
                next = Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Striker)) ?? next;
            if (next == null || defend && Bot.LifePoints <= 1500)
                return false;
            if (Bot.GetMonsterCount() >= 3 && (Util.IsTurn1OrMain2() || Bot.LifePoints <= 2000))
                return false;
            if (ownMain && !Util.IsTurn1OrMain2() && Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints)
                return false;

            // 单纯翻开永续陷阱没有选卡请求。等对方战斗阶段或己方主要阶段另开连锁，再逐次追加召唤。
            if (Card.IsFacedown() && ActivateDescription != Util.GetStringId(CardId.Offering, 0))
                return true;
            AI.SelectCard(next);
            AI.SelectPosition(CardPosition.FaceUpAttack);
            return true;
        }

        private bool TrishulaSummon()
        {
            if (Enemy.GetFieldCount() == 0 && (Enemy.Graveyard.Count == 0 || Enemy.Hand.Count == 0))
                return false;
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials(nonTunerCount: 2);
            if (materials == null)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool BlackRoseSummon()
        {
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials();
            if (materials == null || Enemy.GetFieldCount() <= Bot.GetFieldCount() - materials.Count + 1)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool BarkionSummon()
        {
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials(
                tunerFilter: c => c.HasAttribute(CardAttribute.Earth), nonTunerFilter: c => c.HasAttribute(CardAttribute.Earth));
            if (materials == null || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool WonderSummon()
        {
            if (Util.GetBestEnemySpell(canBeTarget: true) == null)
                return false;
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials(nonTunerFilter: c => c.HasSetcode(0x27));
            if (materials == null || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool LibrarianSummon()
        {
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials();
            if (materials == null || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool RankFour()
        {
            List<ClientCard> materials = Bot.GetFaceupMonsters().Where(c => c.Level == 4)
                .OrderBy(c => c.Attack).Take(2).ToList();
            if (materials.Count < 2)
                return false;
            int power = Util.GetBestPower(Enemy);
            bool extend = Bot.HasInSpellZone(CardId.Offering, true, true) && Bot.Hand.Any(c => c.IsCode(CardId.Green, CardId.Red, CardId.Yellow));
            if ((!extend || Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints) &&
                !Util.IsTurn1OrMain2() && power < materials[0].Attack && materials.Sum(c => c.Attack) > Card.Attack)
                return false;
            if (Card.IsCode(CardId.Pearl) && (power < 2400 || power >= Card.Attack))
                return false;
            if (Card.IsCode(CardId.Roach))
            {
                if (power >= Card.Attack || Bot.HasInMonstersZone(CardId.Roach) || !Util.IsTurn1OrMain2())
                    return false;
                if (Duel.Phase == DuelPhase.Main2 && Bot.GetSpellCount() >= 2 && Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(CardId.Utopia)))
                    return false;
            }
            AI.SelectMaterials(materials);
            return true;
        }

        private bool Barkion()
        {
            if (Duel.LastChainPlayer != 1)
                return false;
            AI.SelectCard(Bot.Graveyard.OrderBy(c => c.IsMonster()).Take(2).ToList());
            return true;
        }

        private bool Avarice()
        {
            List<ClientCard> targets = Bot.GetGraveyardMonsters()
                .OrderByDescending(c => c.IsCode(CardId.Green, CardId.Red, CardId.Yellow) && !Bot.HasInDeck(c.Id))
                .ThenByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.IsCode(CardId.Striker)).Take(5).ToList();
            if (targets.Count != 5)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        private bool Duality()
        {
            if (Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true))
                return false;
            int[] gadgets = { CardId.Green, CardId.Red, CardId.Yellow };
            int[] picks = !Bot.HasInHandOrInSpellZone(CardId.Offering)
                ? new[] { CardId.Offering, CardId.DarkHole, CardId.Green, CardId.Red, CardId.Yellow, CardId.Warning }
                : new[] { CardId.DarkHole, CardId.Striker, CardId.Green, CardId.Red, CardId.Yellow, CardId.Reborn, CardId.Prison };
            IEnumerable<int> priority = picks.Concat(new[] { CardId.Reborn, CardId.Warning, CardId.Prison, CardId.MirrorForce, CardId.Torrential,
                CardId.Bottomless, CardId.Judgment, CardId.Typhoon, CardId.Striker, CardId.Warwolf, CardId.CyberDragon, CardId.Gorz,
                CardId.Trunade, CardId.Avarice, CardId.Dustshoot, CardId.Duality, CardId.Offering }).Distinct();
            if (Bot.HasInHand(gadgets))
                priority = priority.OrderBy(id => gadgets.Contains(id));
            AI.SelectCard(priority.ToList());
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 0 && chain.IsCode(CardId.Wonder) && hint == HintMsg.Destroy && min == 1 && max == 1 && cards.Count > 0)
                return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c.IsFloodgate()).Take(1).ToList();
            // 滑槽和三叉龙结算时，由 base.OnSelectCard 分别选择返回牌组的怪兽和要除外的卡。
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
