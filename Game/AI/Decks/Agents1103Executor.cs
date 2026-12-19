using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Agents1103", "AI_Agents1103")]
    class Agents1103Executor : AgentsExecutor
    {
        public Agents1103Executor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            RegisterAgentOpening(() =>
            {
                if (!DefaultDarkHole())
                    return false;
                if (Enemy.GetMonsterCount() != 1 || !Duel.MainPhase.CanBattlePhase)
                    return true;
                ClientCard enemy = Enemy.GetMonsters().First();
                if (enemy.IsFacedown() || enemy.IsFloodgate() || enemy.IsMonsterDangerous() || enemy.IsMonsterInvincible())
                    return true;
                // 先让电子龙利用对方场上的怪兽特召，能战破时保留黑洞。
                return !Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(CardId.CyberDragon) && c.Attack > enemy.GetDefensePower()) &&
                    !Duel.MainPhase.SummonableCards.Any(c => c.IsCode(CardId.ThunderKing, CardId.Venus, CardId.Earth) && c.Attack > enemy.GetDefensePower());
            });
            RegisterAgentPlays();
            RegisterAgentFinish();
            AddExecutor(ExecutorType.Summon, CardId.Honest, SummonHonest);
            AddExecutor(ExecutorType.SpellSet, () => DefaultLimitedSpellSet() &&
                !(Bot.IsFieldEmpty() && Bot.HasInHand(CardId.Gorz) && Bot.LifePoints > 3000 && Bot.LifePoints > Util.GetTotalAttackingMonsterAttack(1) &&
                    Card.IsCode(CardId.Typhoon, CardId.Prison)));
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Duality) && !Duel.IsCurrentSolvingChainNegated())
                resolvedEffectIdList.Add(CardId.Duality);
        }
    }

    abstract class AgentsExecutor : DefaultExecutor
    {
        protected static class CardId
        {
            public const int Hyperion = 55794644; // 主宰者·许珀里翁
            public const int Kristya = 59509952; // 大天使 克里斯提亚
            public const int Gorz = 44330098; // 冥府之使者 格斯
            public const int ThunderKing = 71564252; // 雷王
            public const int CyberDragon = 70095154; // 电子龙
            public const int Honest = 37742478; // 欧尼斯特
            public const int Venus = 64734921; // 创造之代行者 维纳斯
            public const int Earth = 91188343; // 神秘之代行者 厄斯
            public const int Ball = 39552864; // 神圣球体
            public const int OrangeLight = 17266660; // 朱光之宣告者
            public const int Trunade = 42703248; // 飓风
            public const int DarkHole = 53129443; // 黑洞
            public const int Reborn = 83764718; // 死者苏生
            public const int Duality = 98645731; // 强欲而谦虚之壶
            public const int Typhoon = 5318639; // 旋风
            public const int MirrorForce = 44095762; // 神圣防护罩 -反射镜力-
            public const int Torrential = 53582587; // 激流葬
            public const int Bottomless = 29401950; // 奈落的落穴
            public const int Prison = 70342110; // 次元幽闭
            public const int Warning = 84749824; // 神之警告
            public const int Judgment = 41420027; // 神之宣告
            public const int Dustshoot = 64697231; // 滑槽
            public const int Trishula = 52687916; // 冰结界之龙 三叉龙
            public const int Stardust = 44508094; // 星尘龙
            public const int ScrapDragon = 76774528; // 废铁龙
            public const int ColossalFighter = 23693634; // 巨人斗士
            public const int BlackRose = 73580471; // 黑蔷薇龙
            public const int AncientSacredWyvern = 25958491; // 古代圣翼龙
            public const int Brionac = 50321796; // 冰结界之龙 光枪龙
            public const int Librarian = 90953320; // 科技属 超图书馆员
            public const int Catastor = 26593852; // 正义盟军 灾亡虫
            public const int ArmoryArm = 29071332; // 武器手套
            public const int Phoenix = 2766877; // 大薰风凤凰
            public const int Gachi = 10002346; // 硬邦邦岩铁
            public const int ShineElf = 97170107; // 光辉精灵
            public const int Leviair = 95992081; // 虚空海龙 利维艾尔
        }

        protected AgentsExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Gorz);
            AddExecutor(ExecutorType.Activate, CardId.Honest, Honest);
            AddExecutor(ExecutorType.Activate, CardId.ThunderKing, () => Duel.SummoningCards.Any(c => c.Controller == 1 && (c.IsExtraCard() || c.Attack >= Card.Attack)));
            AddExecutor(ExecutorType.Activate, CardId.OrangeLight, OrangeLight);
            AddExecutor(ExecutorType.Activate, CardId.Dustshoot);
            AddExecutor(ExecutorType.Activate, CardId.Warning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.Judgment, () => Bot.LifePoints > 1 && DefaultSolemnJudgment());
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Prison, () => !Util.HasChainedTrap(0) && Enemy.BattlingMonster != null);
            AddExecutor(ExecutorType.Activate, CardId.Gachi);
            AddExecutor(ExecutorType.Activate, CardId.ShineElf);
            AddExecutor(ExecutorType.Activate, CardId.Stardust, DefaultStardustDragonEffect);
        }

        protected void RegisterAgentOpening(System.Func<bool> darkHole = null)
        {
            AddExecutor(ExecutorType.Activate, CardId.Trunade, () => Enemy.GetSpellCount() >= 2 && Duel.Turn > 1 &&
                (Bot.GetMonsterCount() > 0 || Bot.Hand.Any(c => c.IsCode(CardId.Earth, CardId.Venus, CardId.Hyperion, CardId.Reborn, CardId.CyberDragon, CardId.ThunderKing))));
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkHole, darkHole ?? DefaultDarkHole);
            AddExecutor(ExecutorType.SpSummon, CardId.CyberDragon);
            AddExecutor(ExecutorType.Activate, CardId.Hyperion, Destroy);
            AddExecutor(ExecutorType.Activate, CardId.Earth);
            AddExecutor(ExecutorType.Activate, CardId.Venus, Venus);
            AddExecutor(ExecutorType.SpSummon, CardId.Trishula, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRose, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Kristya);
            AddExecutor(ExecutorType.Summon, CardId.Venus, () => !resolvedEffectIdList.Contains(CardId.Duality) &&
                Bot.LifePoints > 1000 && Bot.GetCardCountInDeck(CardId.Ball) + Bot.Hand.Count(c => c.IsCode(CardId.Ball)) >= 2);
        }

        protected void RegisterAgentPlays()
        {
            AddExecutor(ExecutorType.Summon, CardId.Earth, () => !Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true) && !Bot.HasInMonstersZone(CardId.ThunderKing, true, false, true));
            AddExecutor(ExecutorType.SpSummon, CardId.Hyperion, SummonHyperion);
            AddExecutor(ExecutorType.Activate, CardId.Reborn, Reborn);
            AddExecutor(ExecutorType.SpSummon, CardId.Phoenix, RankTwo);
            AddExecutor(ExecutorType.SpSummon, CardId.ShineElf, RankTwo);
            AddExecutor(ExecutorType.SpSummon, CardId.Gachi, RankTwo);
            AddExecutor(ExecutorType.Activate, CardId.Phoenix, Phoenix);
            AddExecutor(ExecutorType.SpSummon, CardId.Leviair, SummonLeviair);
            AddExecutor(ExecutorType.Activate, CardId.Leviair);
            // 在盖放球体之前检查能否用小怪补足直击伤害。
            AddExecutor(ExecutorType.Summon, () =>
            {
                if (!Card.IsCode(CardId.Ball, CardId.OrangeLight, CardId.Honest) || !Duel.MainPhase.CanBattlePhase || Enemy.GetMonsterCount() != 0)
                    return false;
                int remaining = Enemy.LifePoints - Util.GetTotalAttackingMonsterAttack(0);
                return remaining > 0 && Card.Attack >= remaining;
            });
        }

        protected void RegisterAgentFinish()
        {
            AddExecutor(ExecutorType.SpSummon, CardId.ScrapDragon, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Stardust, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ColossalFighter, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.AncientSacredWyvern, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Brionac, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Catastor, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.Librarian, Synchro);
            AddExecutor(ExecutorType.SpSummon, CardId.ArmoryArm, Synchro);
            AddExecutor(ExecutorType.Activate, CardId.Trishula);
            AddExecutor(ExecutorType.Activate, CardId.BlackRose);
            AddExecutor(ExecutorType.Activate, CardId.AncientSacredWyvern, () => Bot.LifePoints > 1000 && Bot.LifePoints - 1000 >= Enemy.LifePoints);
            AddExecutor(ExecutorType.Activate, CardId.ArmoryArm, ArmoryArm);
            AddExecutor(ExecutorType.Activate, CardId.ColossalFighter, () =>
            {
                AI.SelectCard(CardId.ColossalFighter);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.ScrapDragon, Destroy);
            AddExecutor(ExecutorType.Activate, CardId.Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.Activate, CardId.Duality, Duality);
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing);
            AddExecutor(ExecutorType.Summon, CardId.Venus);
            AddExecutor(ExecutorType.Summon, CardId.Earth);
            AddExecutor(ExecutorType.MonsterSet, CardId.Ball, () => Bot.GetMonsterCount() == 0 && !Bot.HasInHand(CardId.Gorz));
            AddExecutor(ExecutorType.Repos, () => Card.IsCode(CardId.Gachi) ? Card.IsAttack() : DefaultMonsterRepos());
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        public override bool OnPreActivate(ClientCard card)
        {
            // 睡梦貘无效的是守备怪兽发动的效果，维纳斯本身没有 Disabled 标记，仍会反复支付生命值。
            if (card.Location == CardLocation.MonsterZone && card.IsDefense() && !card.IsCode(CardId.Gachi) &&
                DefaultCheckWhetherNumber41IsActive())
                return false;
            return base.OnPreActivate(card);
        }

        protected virtual bool Venus()
        {
            if (Card.IsDisabled() || Bot.LifePoints <= 500)
                return false;
            int balls = Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Ball));
            // 第三颗球只在有其他二星素材或能补足斩杀伤害时拉出，避免白付生命值。
            int available = Bot.GetCardCountInDeck(CardId.Ball) + Bot.Hand.Count(c => c.IsCode(CardId.Ball));
            int damage = Util.GetTotalAttackingMonsterAttack(0);
            bool lethal = Duel.Turn > 1 && Duel.Phase == DuelPhase.Main1 && Enemy.GetMonsterCount() == 0 &&
                damage < Enemy.LifePoints && damage + 500 >= Enemy.LifePoints;
            bool partner = Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Earth, CardId.OrangeLight));
            if (balls >= 2 || balls == 0 && !partner && !lethal && (available < 2 || Bot.LifePoints <= 1000 || Bot.GetMonstersInMainZone().Count >= 4))
                return false;
            AI.SelectCard(Bot.HasInDeck(CardId.Ball) ? CardLocation.Deck : CardLocation.Hand);
            AI.SelectPosition(lethal ? CardPosition.FaceUpAttack : CardPosition.FaceUpDefence);
            return true;
        }

        private bool RankTwo()
        {
            List<ClientCard> materials = Bot.GetFaceupMonsters().Where(c => c.Level == 2 && c.IsCode(CardId.Ball, CardId.Earth, CardId.OrangeLight))
                .OrderByDescending(c => c.IsCode(CardId.Ball)).Take(2).ToList();
            if (materials.Count < 2)
                return false;
            int otherDamage = Bot.GetFaceupMonsters().Except(materials).Where(c => c.IsAttack()).Sum(c => c.Attack);
            if (Card.IsCode(CardId.Phoenix) && (Duel.Turn == 1 || Duel.Phase != DuelPhase.Main1 || Enemy.GetMonsterCount() > 0 || Enemy.LifePoints > 3000 + otherDamage))
                return false;
            if (Card.IsCode(CardId.ShineElf) && (Enemy.GetMonsterCount() > 0 || Duel.Turn == 1 || !Bot.HasInHand(CardId.Hyperion)))
                return false;
            AI.SelectMaterials(materials);
            AI.SelectPosition(Card.IsCode(CardId.Gachi) ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack);
            return true;
        }

        private bool Phoenix()
        {
            if (Duel.Turn == 1 || Duel.Phase != DuelPhase.Main1)
                return false;
            AI.SelectCard(CardLocation.Overlay);
            AI.SelectNextCard(Card);
            return true;
        }

        private bool SummonHyperion()
        {
            // 先攻空场没有破坏目标，把厄斯检索的维纳斯留给下回合，等墓地有代行者再出主宰者。
            if (Duel.Turn == 1 && !Bot.HasInGraveyard(CardId.Earth) && !Bot.HasInGraveyard(CardId.Venus))
                return false;
            // 五个主怪兽区都被占用时，必须用主怪兽区的代行者腾出位置。
            List<ClientCard> main = Bot.GetMonstersInMainZone();
            ClientCard agent = (main.Count == 5 ? main.Where(c => c.IsFaceup()) : Bot.Graveyard.Concat(Bot.Hand).Concat(Bot.GetFaceupMonsters()))
                .FirstOrDefault(c => c.IsCode(CardId.Earth, CardId.Venus));
            if (agent != null && agent.Location == CardLocation.MonsterZone && Duel.Phase == DuelPhase.Main1 && Duel.Turn > 1 &&
                Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints)
                return false;
            if (agent == null || agent.Location == CardLocation.MonsterZone && agent.IsCode(CardId.Venus) &&
                !Bot.Graveyard.Any(c => c.HasRace(CardRace.Fairy)) && Util.GetBestPower(Enemy) < agent.Attack &&
                (Duel.Turn == 1 || Util.GetTotalAttackingMonsterAttack(0) - agent.Attack + Card.Attack < Enemy.LifePoints))
                return false;
            // 墓地唯一的天使留作破坏代价，优先除外手里多余的代行者。
            if (agent.Location == CardLocation.Grave && Bot.Graveyard.Count(c => c.HasRace(CardRace.Fairy) && c.HasAttribute(CardAttribute.Light)) == 1 &&
                Enemy.GetMonsterCount() + Enemy.GetSpellCount() > 0)
                agent = Bot.Hand.FirstOrDefault(c => c.IsCode(CardId.Earth, CardId.Venus)) ?? agent;
            AI.SelectCard(agent);
            return true;
        }

        protected virtual bool SummonLeviair()
        {
            return Bot.Banished.Any(c => c.IsCode(CardId.Earth, CardId.Venus));
        }

        protected bool CanBoostUtopiaLightning(ClientCard monster)
        {
            return monster.IsCode(_CardId.NumberS39UtopiaTheLightning) && monster.IsAttack() && !monster.IsDisabled() &&
                monster.HasXyzMaterial(2, _CardId.Number39Utopia);
        }

        private bool Destroy()
        {
            List<ClientCard> monsters = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            List<ClientCard> spells = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            ClientCard target = Util.GetProblematicEnemyCard(monsters, spells) ??
                monsters.FirstOrDefault(c => c.IsFaceup() && CanBoostUtopiaLightning(c)) ??
                Util.GetBestEnemySpell(canBeTarget: true) ?? Util.GetBestEnemyMonster(monsters);
            List<ClientCard> targets = monsters.Concat(spells)
                .OrderByDescending(c => c == target).ThenByDescending(c => c.GetDefensePower()).ToList();
            if (targets.Count == 0)
                return false;
            if (Card.IsCode(CardId.Hyperion))
                AI.SelectCard(CardId.Ball, CardId.OrangeLight, CardId.Honest, CardId.Hyperion, CardId.Kristya, CardId.Earth, CardId.Venus);
            else
            {
                ClientCard cost = Bot.GetMonsters().FirstOrDefault(c => c.IsCode(CardId.Ball) || c.IsCode(CardId.Gachi) && c.HasXyzMaterial() && !c.IsShouldNotBeTarget());
                if (cost == null)
                    return false;
                AI.SelectCard(cost);
            }
            // 装备等效果可能使首选怪兽无法成为对象。只预选它时，自动补选可能把主宰者自己炸掉。
            AI.SelectNextCard(targets);
            return true;
        }

        private bool Reborn()
        {
            List<ClientCard> targets = Bot.GetGraveyardMonsters().Concat(Enemy.GetGraveyardMonsters())
                .Where(c => c.IsCanRevive())
                .OrderByDescending(c => c.IsCode(CardId.Hyperion) && Bot.Graveyard.Any(g => g != c && g.HasRace(CardRace.Fairy)))
                .ThenByDescending(c => c.IsCode(CardId.Venus) && Bot.GetCardCountInDeck(CardId.Ball) >= 2)
                .ThenByDescending(c => c.Attack).ToList();
            ClientCard target = targets.FirstOrDefault();
            if (target == null || target.Attack < 1600 && !target.IsCode(CardId.Earth) || target.Attack < 2000 && Duel.Turn == 1)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        protected virtual List<ClientCard> SynchroCandidates()
        {
            return Bot.GetFaceupMonsters();
        }

        private bool Synchro()
        {
            bool trishula = Card.IsCode(CardId.Trishula);
            List<ClientCard> materials = Util.GetSynchroMaterials(SynchroCandidates(), Card.Level, 1, trishula ? 2 : 1)
                .OrderBy(group => group.Sum(c => c.Attack)).FirstOrDefault();
            if (materials == null)
                return false;
            if (trishula)
            {
                if (Enemy.GetMonsterCount() + Enemy.GetSpellCount() == 0 && Enemy.Graveyard.Count == 0)
                    return false;
            }
            else if (Card.IsCode(CardId.BlackRose))
            {
                if (Enemy.GetMonsterCount() + Enemy.GetSpellCount() <= Bot.GetMonsterCount() - materials.Count + Bot.GetSpellCount() + 1)
                    return false;
            }
            else if (Card.IsCode(CardId.AncientSacredWyvern))
            {
                if (Card.Attack + Bot.LifePoints - Enemy.LifePoints <= materials.Sum(c => c.Attack))
                    return false;
            }
            else if (materials.Any(c => c.Attack >= Card.Attack) || materials.Sum(c => c.Attack) > Card.Attack + 600)
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool ArmoryArm()
        {
            if (Card.Location != CardLocation.MonsterZone || Duel.Phase != DuelPhase.Main1)
                return false;
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c != Card && c.IsAttack()).OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || !Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack >= target.Attack && c.Attack < target.Attack + 1000))
                return false;
            AI.SelectCard(target);
            return true;
        }

        protected override IEnumerable<ClientCard> GetBrionacCosts()
        {
            return Bot.Hand.OrderByDescending(c => c.IsCode(CardId.Ball)).ThenBy(c => c.Attack);
        }

        private bool Duality()
        {
            if (Bot.HasInMonstersZone(CardId.ThunderKing, true, false, true) || Enemy.HasInMonstersZone(CardId.ThunderKing, true, false, true))
                return false;
            AI.SelectCard(CardId.Reborn, CardId.DarkHole, CardId.Earth, CardId.Venus, CardId.Hyperion, CardId.ThunderKing,
                CardId.Warning, CardId.Honest, CardId.Prison, CardId.MirrorForce, CardId.Torrential, CardId.Bottomless,
                CardId.Judgment, CardId.Typhoon, CardId.CyberDragon, CardId.Gorz, CardId.OrangeLight, CardId.Trunade,
                CardId.Kristya, CardId.Dustshoot, CardId.Duality, CardId.Ball);
            return true;
        }

        protected virtual bool OrangeLight()
        {
            if (Duel.LastChainPlayer != 1 || Duel.GetCurrentChainCard() == null)
                return false;
            AI.SelectCard(CardId.Ball, CardId.OrangeLight, CardId.Kristya, CardId.Earth, CardId.Venus, CardId.Hyperion, CardId.Honest);
            return true;
        }

        protected bool SummonHonest()
        {
            return Duel.MainPhase.CanBattlePhase && Enemy.GetMonsterCount() == 0 &&
                Util.GetTotalAttackingMonsterAttack(0) < Enemy.LifePoints;
        }

        private bool Honest()
        {
            if (Card.Location == CardLocation.MonsterZone)
                return Duel.Phase == DuelPhase.Main2 && !Card.IsDisabled();
            ClientCard own = Bot.BattlingMonster;
            ClientCard enemy = Enemy.BattlingMonster;
            return Card.Location == CardLocation.Hand && own != null && own.IsAttack() && enemy != null && enemy.Attack > 0 &&
                (own.Attack <= enemy.GetDefensePower() || enemy.IsAttack() && own.Attack - enemy.Attack < Enemy.LifePoints && own.Attack >= Enemy.LifePoints);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.HasAttribute(CardAttribute.Light) && Bot.HasInHand(CardId.Honest) && !defender.IsMonsterHasPreventActivationEffectInBattle())
                attacker.RealPower += defender.Attack;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            if (min != 1 || max != 1 || cards.Count == 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            ClientCard chain = Duel.GetCurrentChainCard();
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            // 虚空海龙先取除素材，再从双方除外区选目标。只在第二次请求中给可特召的怪兽排序。
            if (hint == HintMsg.SpSummon && chain != null && chain.Controller == 0 && chain.IsCode(CardId.Leviair))
                return cards.OrderByDescending(c => c.IsCode(CardId.Venus) && Bot.LifePoints > 1000 &&
                    Bot.GetCardCountInDeck(CardId.Ball) + Bot.Hand.Count(h => h.IsCode(CardId.Ball)) >= 2 && Bot.GetMonstersInMainZone().Count <= 2)
                    .ThenByDescending(c => c.Attack).Take(1).ToList();
            if (hint == HintMsg.AddToHand && chain != null && chain.Controller == 0 && chain.IsCode(CardId.Kristya))
                return cards.OrderByDescending(c => c.IsCode(CardId.Honest)).ThenByDescending(c => c.IsCode(CardId.Earth)).ThenByDescending(c => c.Attack).Take(1).ToList();
            if (solving != null && solving.ActivatePlayer == 0)
            {
                if (solving.IsActivateCode(CardId.Dustshoot) && hint == HintMsg.ToDeck)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Gorz, CardId.Honest)).ThenByDescending(c => c.IsMonsterDangerous()).ThenByDescending(c => c.Attack).Take(1).ToList();
                if (solving.IsActivateCode(CardId.Trishula) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.Attack).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
