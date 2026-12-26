using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Blackwing", "AI_Blackwing")]
    class BlackwingExecutor : DefaultExecutor
    {
        private class CardId
        {
            public const int Gorz = 44330098; // 冥府之使者 格斯
            public const int ThunderKing = 71564252; // 雷王
            public const int Trunade = 42703248; // 飓风
            public const int Typhoon = 5318639; // 旋风
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int Torrential = 53582587; // 激流葬
            public const int Bottomless = 29401950; // 奈落的落穴
            public const int Judgment = 41420027; // 神之宣告
            public const int Dustshoot = 64697231; // 滑槽
            public const int Prison = 70342110; // 次元幽闭
            public const int Trishula = 52687916; // 冰结界之龙 三叉龙
            public const int BlackRose = 73580471; // 黑蔷薇龙
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Stardust = 44508094; // 星尘龙
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int DarkArmed = 65192027; // 暗黑武装龙
            public const int Sirocco = 75498415; // 黑羽-晓之希洛克
            public const int Shura = 58820853; // 黑羽-苍炎之修罗
            public const int Bora = 49003716; // 黑羽-黑枪之布拉斯特
            public const int Kalut = 85215458; // 黑羽-月影之卡鲁特
            public const int Gale = 2009101; // 黑羽-疾风之盖尔
            public const int Blizzard = 22835145; // 黑羽-极北之布利扎德
            public const int Breeze = 89258906; // 黑羽-微风之布利兹
            public const int Vayu = 72714392; // 黑羽-大旆之伐由
            public const int Whirlwind = 91351370; // 黑旋风
            public const int Allure = 1475311; // 暗之诱惑
            public const int Storm = 19613556; // 大风暴
            public const int Book = 14087893; // 月之书
            public const int Icarus = 53567095; // 神鸟攻击
            public const int BlackWingedDragon = 9012916; // 黑翼龙
            public const int Colossal = 23693634; // 巨人斗士
            public const int Silverwind = 33236860; // 黑羽-孤高之银风鸦
            public const int ArmorMaster = 69031175; // 黑羽-铠翼鸦
            public const int ArmedWing = 76913983; // 黑羽-兵翼鸦
            public const int Goyo = 7391448; // 御用守护者
            public const int Android = 43385557; // 魔力人造人
        }

        public BlackwingExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.ThunderKing, () => Duel.SummoningCards.Any(c => c.Controller == 1 && (c.Attack >= Card.Attack || c.IsExtraCard())));
            AddExecutor(ExecutorType.Activate, CardId.Kalut, Kalut);
            AddExecutor(ExecutorType.Activate, CardId.Icarus, Icarus);
            AddExecutor(ExecutorType.Activate, CardId.Shura, Shura);
            AddExecutor(ExecutorType.Activate, CardId.Blizzard, () =>
            {
                AI.SelectCard(CardId.Shura, CardId.Bora, CardId.Kalut, CardId.Gale, CardId.Vayu);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.ArmorMaster);
            AddExecutor(ExecutorType.Activate, CardId.Stardust, DefaultStardustDragonEffect);
            AddExecutor(ExecutorType.Activate, CardId.Storm, () => Enemy.GetSpellCount() >= 2 && DefaultHeavyStorm());
            AddExecutor(ExecutorType.Activate, CardId.Dustshoot);
            AddExecutor(ExecutorType.Activate, CardId.Judgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Trunade, DefaultGiantTrunade);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.Book, DefaultBookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.Prison, () => !Util.HasChainedTrap(0) && Enemy.BattlingMonster != null);
            AddExecutor(ExecutorType.Activate, CardId.Whirlwind, () => Card.IsFaceup() && Card.Location == CardLocation.SpellZone ||
                Bot.Hand.Any(c => c.HasSetcode(0x33) && (c.Level <= 4 || Enemy.GetMonsterCount() > 0)) && !Bot.HasInMonstersZone(CardId.ThunderKing, true, false, true) &&
                !Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true));
            AddExecutor(ExecutorType.Activate, CardId.Breeze);
            AddExecutor(ExecutorType.SpSummon, CardId.DarkArmed);
            AddExecutor(ExecutorType.Activate, CardId.DarkArmed, DarkArmed);
            AddExecutor(ExecutorType.Activate, CardId.Allure, Allure);
            AddExecutor(ExecutorType.Activate, CardId.Gale, Gale);
            AddExecutor(ExecutorType.Activate, CardId.BlackWingedDragon, Gale);
            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, BlackwingSynchro);
            AddExecutor(ExecutorType.Summon, CardId.Sirocco, () => Bot.GetMonsterCount() == 0 && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, CardId.Shura, () => Bot.HasInSpellZone(CardId.Whirlwind) || Enemy.GetFaceupMonsters().Any(c => c.GetDefensePower() < Card.Attack));
            AddExecutor(ExecutorType.Summon, CardId.Blizzard, () => Bot.GetGraveyardMonsters().Any(c => c.HasSetcode(0x33) && c.Level <= 4 && !c.IsTuner()));
            AddExecutor(ExecutorType.Summon, CardId.Shura);
            AddExecutor(ExecutorType.SpSummon, CardId.Gale, () => !Util.IsTurn1OrMain2() ||
                Bot.GetFaceupMonsters().Any(c => !c.IsTuner() && c.Level >= 3) || Bot.HasInHand(CardId.Bora));
            AddExecutor(ExecutorType.SpSummon, CardId.Bora, () => !Util.IsTurn1OrMain2() ||
                Bot.GetFaceupMonsters().Any(c => c.IsTuner() && !c.IsCode(CardId.Vayu)) ||
                Bot.HasInHand(CardId.Gale) || Bot.GetMonsterCount() == 1 && Bot.HasInHandOrInSpellZone(CardId.Icarus));
            AddExecutor(ExecutorType.Summon, CardId.Breeze, () => Bot.HasInHand(CardId.Bora) && Bot.HasInExtra(CardId.ArmorMaster));
            AddExecutor(ExecutorType.Summon, CardId.Blizzard, () => Bot.HasInHand(CardId.Bora) && !Bot.HasInHand(CardId.Gale));
            AddExecutor(ExecutorType.Summon, CardId.Bora, () => Bot.HasInSpellZone(CardId.Whirlwind) || Bot.HasInHand(CardId.Kalut) || Bot.HasInHand(CardId.Gale));
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing, () => !Bot.HasInSpellZone(CardId.Whirlwind));
            AddExecutor(ExecutorType.Summon, CardId.Bora);
            AddExecutor(ExecutorType.Summon, CardId.Gale);
            AddExecutor(ExecutorType.Activate, CardId.Vayu, () =>
            {
                AI.SelectCard(CardId.ArmorMaster, CardId.ArmedWing, CardId.Sirocco);
                return true;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Silverwind, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Stardust, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Colossal, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackWingedDragon, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ArmorMaster, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, () => Bot.Hand.Count > 0 && Util.GetBestPower(Enemy) >= 2300 && BlackwingSynchro());
            AddExecutor(ExecutorType.SpSummon, CardId.Goyo, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ArmedWing, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, BlackwingSynchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Android, BlackwingSynchro);
            AddExecutor(ExecutorType.Activate, CardId.Trishula);
            AddExecutor(ExecutorType.Activate, CardId.BlackRose);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.Activate, CardId.Goyo);
            AddExecutor(ExecutorType.Activate, CardId.Android);
            AddExecutor(ExecutorType.Activate, CardId.Colossal, () =>
            {
                AI.SelectCard(CardId.Colossal);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Silverwind, Silverwind);
            AddExecutor(ExecutorType.Activate, CardId.Sirocco, Sirocco);
            AddExecutor(ExecutorType.Summon, CardId.Kalut, () => Bot.HasInSpellZone(CardId.Whirlwind) || Bot.HasInHand(CardId.Bora) || Bot.Hand.Count(c => c.IsCode(CardId.Kalut)) > 1);
            AddExecutor(ExecutorType.Summon, CardId.Blizzard, () => Bot.HasInSpellZone(CardId.Whirlwind));
            AddExecutor(ExecutorType.Summon, CardId.Breeze, () => Bot.HasInSpellZone(CardId.Whirlwind));
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing);
            AddExecutor(ExecutorType.Summon, CardId.Kalut, UseLastBlackwing);
            AddExecutor(ExecutorType.MonsterSet, CardId.Vayu);
            AddExecutor(ExecutorType.MonsterSet, CardId.Blizzard, UseLastBlackwing);
            AddExecutor(ExecutorType.MonsterSet, CardId.Breeze, UseLastBlackwing);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            AddExecutor(ExecutorType.SpellSet, () => (Bot.GetFieldCount() > 0 || !Bot.HasInHand(CardId.Gorz) || Card.IsCode(CardId.Dustshoot)) &&
                DefaultLimitedSpellSet());
        }

        private bool UseLastBlackwing()
        {
            return Bot.GetMonsterCount() == 0 && (Bot.GetSpellCount() > 0 || !Bot.HasInHand(CardId.Gorz) || Bot.HasInHand(CardId.Icarus));
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (solving == null || solving.ActivatePlayer != 0 || min != 1 || max != 1 || cards.Count == 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            if (solving.IsActivateCode(CardId.Allure) && hint == HintMsg.Remove)
                return cards.OrderBy(c => c.HasSetcode(0x33) && c.Level <= 4 && Bot.GetMonsterCount() == 0 &&
                        Bot.HasInHandOrInSpellZone(new[] { CardId.Whirlwind, CardId.Icarus }) &&
                        !Bot.Hand.Any(h => h != c && h.HasSetcode(0x33) && h.Level <= 4))
                    .ThenByDescending(c => Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode) > 1)
                    .ThenByDescending(c => c.IsCode(CardId.Breeze, CardId.Vayu))
                    .ThenByDescending(c => c.IsCode(CardId.Sirocco) && (Bot.GetMonsterCount() > 0 || Enemy.GetMonsterCount() == 0))
                    .ThenBy(c => c.IsCode(CardId.Gale, CardId.Kalut, CardId.DarkArmed, CardId.Shura)).Take(1).ToList();

            if (solving.IsActivateCode(CardId.Whirlwind) && hint == HintMsg.AddToHand)
            {
                // 多张黑旋风在同一连锁依次处理，后续检索要考虑刚拿到的手牌。
                bool levelFour = Bot.GetFaceupMonsters().Any(c => c.HasSetcode(0x33) && c.Level == 4 && !c.IsTuner());
                // 上一个黑旋风刚检索的微风，要等整条连锁处理完才能发动特召。
                bool breezePending = Bot.HasInHand(CardId.Breeze) && Duel.CurrentChainInfo.Skip(Duel.SolvingChainIndex)
                    .Any(info => info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Whirlwind));
                bool needsTuner = levelFour && !breezePending && Util.IsTurn1OrMain2() && Bot.HasInExtra(CardId.ArmorMaster) &&
                    !Bot.HasInHand(CardId.Gale) && !Bot.HasInHandOrInSpellZone(CardId.Icarus) && !Bot.GetFaceupMonsters().Any(c => c.IsTuner());
                int tuner = cards.Any(c => c.IsCode(CardId.Breeze)) ? CardId.Breeze : CardId.Gale;
                return cards.OrderByDescending(c => c.IsCode(CardId.Gale) && !Bot.HasInHand(CardId.Gale) && Util.GetBestPower(Enemy) >= 1700)
                    .ThenByDescending(c => needsTuner && c.IsCode(tuner))
                    .ThenByDescending(c => c.IsCode(CardId.Kalut) && !Bot.HasInHand(CardId.Kalut))
                    .ThenByDescending(c => c.IsCode(CardId.Bora) && !Bot.HasInHand(CardId.Bora))
                    .ThenByDescending(c => c.IsCode(CardId.Breeze) && levelFour && !Bot.HasInHand(CardId.Gale) && !Bot.HasInHand(CardId.Breeze))
                    .ThenByDescending(c => c.IsCode(CardId.Gale, CardId.Blizzard) && !Bot.Hand.Any(h => h.CurrentCode == c.CurrentCode))
                    .ThenByDescending(c => c.IsCode(CardId.Kalut, CardId.Shura)).ThenByDescending(c => c.Attack).Take(1).ToList();
            }
            // 滑槽和三叉龙结算时，由 base.OnSelectCard 分别选择返回牌组的怪兽和要除外的卡。
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        private bool Shura()
        {
            if (Enemy.GetMonsterCount() == 0 && Enemy.LifePoints <= 1400)
                AI.SelectCard(CardId.Kalut, CardId.Gale, CardId.Breeze, CardId.Vayu);
            else if (Bot.HasInExtra(CardId.ArmorMaster))
                AI.SelectCard(CardId.Breeze, CardId.Gale, CardId.Vayu, CardId.Kalut);
            else
                AI.SelectCard(CardId.Vayu, CardId.Gale, CardId.Kalut);
            AI.SelectPosition(CardPosition.FaceUpAttack);
            return true;
        }

        private bool BlackwingSynchro()
        {
            bool trishula = Card.IsCode(CardId.Trishula);
            bool silverwind = Card.IsCode(CardId.Silverwind);
            // 微风只能用于黑羽同调。大旆通常不能作素材，但被修罗拉出时自身限制也会无效。
            List<ClientCard> materials = Util.GetSynchroMaterials(Bot.GetFaceupMonsters(), Card.Level, 1, trishula || silverwind ? 2 : 1,
                tunerFilter: c => (!c.IsCode(CardId.Breeze) || Card.HasSetcode(0x33)) && (!c.IsCode(CardId.Vayu) || c.IsDisabled()))
                .OrderBy(group => group.Sum(c => c.IsAttack() ? c.Attack : 0)).ThenBy(group => group.Count).FirstOrDefault();
            if (materials == null)
                return false;
            int enemyField = Enemy.GetFieldCount();
            if (trishula)
            {
                if (enemyField == 0 && (Enemy.Graveyard.Count == 0 || Enemy.Hand.Count == 0))
                    return false;
            }
            else if (Card.IsCode(CardId.BlackRose))
            {
                if (enemyField <= Bot.GetFieldCount() - materials.Count + 1 || !Util.IsOneEnemyBetter() && enemyField <= Bot.GetFieldCount())
                    return false;
            }
            else if (silverwind)
            {
                if (Duel.Phase != DuelPhase.Main1 || GetSilverwindTargets().Count() < 2)
                    return false;
            }
            else
            {
                if (materials.Any(c => c.Attack >= Card.Attack))
                    return false;
                if (!Util.IsTurn1OrMain2() && materials.Where(c => c.IsAttack()).Sum(c => c.Attack) > Card.Attack &&
                    !materials.Any(c => c.IsAttack() && c.Attack <= Util.GetBestPower(Enemy)))
                    return false;
            }
            AI.SelectMaterials(materials);
            return true;
        }

        private IEnumerable<ClientCard> GetSilverwindTargets()
        {
            return Enemy.GetFaceupMonsters()
                .Where(c => c.Defense < Card.Attack && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
        }

        private bool Silverwind()
        {
            List<ClientCard> targets = GetSilverwindTargets().OrderByDescending(c => c.Attack).Take(2).ToList();
            if (targets.Count < 2)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        private bool Gale()
        {
            ClientCard target = Util.GetBestEnemyMonster(Enemy.GetFaceupMonsters().Where(c => !c.IsShouldNotBeMonsterTarget()), true, true);
            if (target == null || Card.IsDisabled())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Kalut()
        {
            ClientCard own = Bot.BattlingMonster;
            ClientCard enemy = Enemy.BattlingMonster;
            if (own == null || !own.IsAttack())
                return false;
            int pending = Duel.CurrentChainInfo.Count(info => info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Kalut));
            int power = own.Attack + pending * 1400;
            int boosted = power + Bot.Hand.Count(c => c.IsCode(CardId.Kalut)) * 1400;
            if (enemy == null)
                return power < Enemy.LifePoints && boosted >= Enemy.LifePoints;
            int opposingPower = enemy.GetDefensePower();
            bool piercing = enemy.IsDefense() && own.IsCode(CardId.Bora, CardId.ArmedWing) && !own.IsDisabled();
            return power <= opposingPower && boosted >= opposingPower ||
                (enemy.IsAttack() || piercing) && power - opposingPower < Enemy.LifePoints && boosted - opposingPower >= Enemy.LifePoints;
        }

        private bool Icarus()
        {
            if (Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0))
                return false;
            ClientCard cost = Bot.GetMonsters().Where(c => c.HasRace(CardRace.WindBeast))
                .OrderByDescending(c => Util.IsChainTarget(c)).ThenBy(c => c.Attack).FirstOrDefault();
            if (cost == null)
                return false;
            List<ClientCard> targets = Enemy.GetMonsters().Concat(Enemy.GetSpells())
                .Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget() &&
                    (c.IsFacedown() || c.IsMonster() || c.HasType(CardType.Continuous | CardType.Equip | CardType.Field)))
                .OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.Attack).Take(2).ToList();
            if (targets.Count != 2)
                return false;
            bool disrupt = Duel.Player == 1 && targets.All(c => c.IsMonster() && c.IsFaceup()) &&
                (cost.Attack <= 1800 || targets.Any(c => c.IsFloodgate()));
            if (!disrupt && cost.Attack >= 1700 && !Util.IsChainTarget(cost) && !Util.IsChainTarget(Card) && !Util.IsOneEnemyBetter())
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(targets);
            return true;
        }

        private bool Sirocco()
        {
            if (Util.IsTurn1OrMain2() || !Util.IsOneEnemyBetter() || Enemy.GetMonsterCount() > 1)
                return false;
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c.HasSetcode(0x33) && c.IsAttack())
                .OrderByDescending(c => c.IsCode(CardId.Bora)).ThenByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || Bot.GetFaceupMonsters().Count(c => c.HasSetcode(0x33)) < 2)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Allure()
        {
            if (Bot.Deck.Count <= 2 || Bot.Hand.Count(c => c.IsMonster() && c.HasAttribute(CardAttribute.Dark)) == 1 &&
                Bot.HasInHandOrInSpellZone(new[] { CardId.Whirlwind, CardId.Icarus }) && Bot.Hand.Any(c => c.HasSetcode(0x33) && c.Level <= 4))
                return false;
            int darkCount = Bot.GetGraveyardMonsters().Count(c => c.HasAttribute(CardAttribute.Dark));
            return Bot.Hand.Any(c => c.HasAttribute(CardAttribute.Dark) && c.IsMonster() &&
                (!c.IsCode(CardId.Gale, CardId.Kalut) || Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode) > 1) &&
                (!c.IsCode(CardId.DarkArmed) || darkCount < 2 || darkCount > 3));
        }

        private bool DarkArmed()
        {
            List<ClientCard> monsters = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            ClientCard target = Util.GetProblematicEnemyCard(monsters, Enemy.GetSpells(), canBeTarget: true)
                ?? Util.GetBestEnemySpell(canBeTarget: true) ?? Util.GetBestEnemyMonster(monsters);
            if (target == null)
                return false;
            AI.SelectCard(CardId.Kalut, CardId.Blizzard, CardId.Breeze, CardId.Bora, CardId.Shura, CardId.Sirocco);
            AI.SelectNextCard(target);
            return true;
        }

        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            return attackers.FirstOrDefault(c => c.IsCode(CardId.Shura) && !c.IsDisabled() && defenders.Any(d => d.GetDefensePower() < c.Attack));
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.HasSetcode(0x33) && Bot.HasInHand(CardId.Kalut) && !defender.IsMonsterHasPreventActivationEffectInBattle())
                attacker.RealPower += 1400 * Bot.Hand.Count(c => c.IsCode(CardId.Kalut));
            if (attacker.IsCode(CardId.ArmedWing) && defender.IsDefense() && !attacker.IsDisabled())
                attacker.RealPower += 500;
            return base.OnPreBattleBetween(attacker, defender);
        }
    }
}
