using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Gravekeeper", "AI_Gravekeeper")]
    public class GravekeeperExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Descendant = 30213599;
            public const int Guard = 37101832;
            public const int Spy = 24317029;
            public const int Commandant = 17393207;
            public const int Assailant = 25262697;
            public const int ThunderKing = 71564252;
            public const int MorphingJar = 33508719;
            public const int Stele = 99523325;
            public const int Book = 14087893;
            public const int Duality = 98645731;
            public const int Valley = 47355498;
            public const int Tribute = 72405967;
            public const int Typhoon = 5318639;
            public const int Bribe = 77538567;
            public const int Bottomless = 29401950;
            public const int MirrorForce = 44095762;
            public const int Judgment = 41420027;
            public const int Prison = 70342110;
            public const int Torrential = 53582587;
            public const int StarlightRoad = 58120309;
            public const int Stardust = 44508094;
        }

        public GravekeeperExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.StarlightRoad, () => Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.Stardust, DefaultStardustDragonEffect);
            AddExecutor(ExecutorType.Activate, CardId.ThunderKing, () => Duel.SummoningCards.Any(c =>
                c.Controller == 1 && (c.IsExtraCard() || c.Attack >= Card.Attack || c.IsFloodgate())));
            AddExecutor(ExecutorType.Activate, CardId.Bribe, () => Duel.LastChainPlayer == 1 && !Util.IsChainTargetOnly(Card) &&
                Duel.GetCurrentChainCard()?.IsCode(CardId.Duality) != true && DefaultTrap());
            AddExecutor(ExecutorType.Activate, CardId.Judgment, DefaultConservativeSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, CardId.Torrential, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0) &&
                Enemy.GetMonsters().Count(c => c.IsAttack()) > 1);
            AddExecutor(ExecutorType.Activate, CardId.Prison, () => !Util.HasChainedTrap(0) && Enemy.BattlingMonster != null &&
                !IsCardAlreadyHandledInCurrentChain(Enemy.BattlingMonster));
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, () => !Util.HasChainedTrap(0));
            AddExecutor(ExecutorType.Activate, CardId.Book, BookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.Assailant, () =>
            {
                ClientCard target = Enemy.BattlingMonster;
                if (target == null || !ShouldSwitchPosition(Card, target))
                    return false;
                AI.SelectCard(target);
                return true;
            });

            AddExecutor(ExecutorType.Activate, CardId.Commandant, () => !HaveValley && !SearchBlocked && Bot.HasInDeck(CardId.Valley));
            AddExecutor(ExecutorType.Activate, CardId.Valley, () => !Bot.HasInSpellZone(CardId.Valley, faceUp: true));
            AddExecutor(ExecutorType.Repos, CardId.Guard, () => Card.IsFacedown() && Enemy.GetMonsterCount() > 0);
            // 强谦壶会封锁当回合的特殊召唤，先翻开上回合盖下的侦察者。
            AddExecutor(ExecutorType.Repos, CardId.Spy, () => Card.IsFacedown() && !resolvedEffectIdList.Contains(CardId.Duality) &&
                Bot.GetMonstersInMainZone().Count < 5 && Bot.HasInDeck(SpyTargets));
            AddExecutor(ExecutorType.Activate, CardId.Descendant, Destroy);
            AddExecutor(ExecutorType.Activate, CardId.Duality, () => !SearchBlocked && !DefaultSpellWillBeNegated());
            AddExecutor(ExecutorType.Summon, CardId.Descendant, () => Enemy.GetFieldCount() > 0 &&
                Bot.GetFaceupMonsters().Any(c => c.HasSetcode(0x2e)));
            AddExecutor(ExecutorType.MonsterSet, CardId.Spy);
            AddExecutor(ExecutorType.Summon, CardId.Assailant, () => ActiveValley && Duel.MainPhase.CanBattlePhase &&
                Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack >= 2000 && c.Defense < 2000 && CanSwitchPosition(c)));
            AddExecutor(ExecutorType.Summon, CardId.ThunderKing);
            AddExecutor(ExecutorType.MonsterSet, CardId.Guard, () => !Duel.MainPhase.CanBattlePhase || Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Summon, CardId.Commandant, () => ActiveValley || !Bot.HasInDeck(CardId.Valley));
            AddExecutor(ExecutorType.Summon, CardId.Assailant);
            AddExecutor(ExecutorType.Summon, CardId.Descendant);
            AddExecutor(ExecutorType.MonsterSet, CardId.Guard);
            AddExecutor(ExecutorType.MonsterSet, CardId.MorphingJar, () => Bot.Deck.Count >= 5 && Bot.Hand.Count <= 4);

            // 先把怪兽放到场上再发动牲祭，石板留到弃牌之后回收。
            AddExecutor(ExecutorType.Activate, CardId.Tribute, RoyalTribute);
            AddExecutor(ExecutorType.Activate, CardId.Stele, () => !DefaultSpellWillBeNegated());
            AddExecutor(ExecutorType.SpellSet, CardId.StarlightRoad, () => Bot.GetSpellCount() > 0 && DefaultSpellSet());
            AddExecutor(ExecutorType.SpellSet, () => (Bot.HasInSpellZone(CardId.StarlightRoad) ||
                Bot.HasInMonstersZone(CardId.MorphingJar)) ? DefaultSpellSet() : DefaultLimitedSpellSet());
            AddExecutor(ExecutorType.Repos, CardId.MorphingJar, () => Card.IsFacedown() && Bot.Deck.Count >= 5 &&
                (Bot.Hand.Count <= 1 || Enemy.Hand.Count >= Bot.Hand.Count + 2));
            AddExecutor(ExecutorType.Repos, () => Card.IsFaceup() && DefaultMonsterRepos());
        }

        private static readonly int[] SpyTargets = { CardId.Descendant, CardId.Assailant, CardId.Spy, CardId.Guard };
        private bool ActiveValley => Bot.HasInSpellZone(CardId.Valley, true, true);
        private bool HaveValley => ActiveValley || Bot.HasInHand(CardId.Valley);
        private bool SearchBlocked => Bot.HasInMonstersZone(CardId.ThunderKing, notDisabled: true, faceUp: true) ||
            Enemy.HasInMonstersZone(CardId.ThunderKing, notDisabled: true, faceUp: true);

        public override bool OnSelectHand()
        {
            return true;
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Duality, CardId.Tribute) &&
                !Duel.IsCurrentSolvingChainNegated())
                resolvedEffectIdList.Add(info.ActivateId);
        }

        private bool RoyalTribute()
        {
            if (resolvedEffectIdList.Contains(CardId.Tribute) || DefaultSpellWillBeNegated())
                return false;
            var losses = Bot.Hand.Where(c => c.IsMonster()).ToList();
            if (losses.Count == 0)
                return Enemy.Hand.Count >= 2;
            if (losses.Count <= 2 && Bot.HasInHand(CardId.Stele) && losses.All(c => c.HasSetcode(0x2e)) &&
                (losses.Count == 2 || Bot.Graveyard.Any(c => c.IsMonster() && c.HasSetcode(0x2e))))
                return Enemy.Hand.Count >= 3;
            return losses.Count == 1 && Enemy.Hand.Count >= 4;
        }

        private bool Destroy()
        {
            if (Card.IsDisabled())
                return false;
            ClientCard cost = Bot.GetFaceupMonsters().Where(c => c != Card && c.HasSetcode(0x2e))
                .OrderByDescending(c => c.IsCode(CardId.Guard, CardId.Spy)).ThenBy(c => c.Attack).FirstOrDefault();
            if (cost == null)
                return false;
            var monsters = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            var spells = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            ClientCard target = Util.GetProblematicEnemyCard(monsters, spells, Card.Attack)
                ?? spells.FirstOrDefault(c => c.IsFaceup() && c.HasType(CardType.Continuous | CardType.Field))
                ?? monsters.FirstOrDefault(c => c.IsFacedown() || c.GetDefensePower() >= Card.Attack);
            if (target == null && (cost.IsCode(CardId.Guard, CardId.Spy) || Bot.HasInHand(CardId.Stele)))
                target = spells.FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool BookOfMoon()
        {
            if (Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0) || DefaultSpellWillBeNegated())
                return false;
            if (Duel.Player == 1 && Enemy.BattlingMonster != null)
            {
                ClientCard attacker = Enemy.BattlingMonster;
                if (!attacker.HasType(CardType.Link) && !attacker.IsShouldNotBeTarget() && !attacker.IsShouldNotBeSpellTrapTarget() &&
                    (Bot.BattlingMonster == null || attacker.Attack > Bot.BattlingMonster.GetDefensePower()))
                {
                    AI.SelectCard(attacker);
                    return true;
                }
            }
            if (Duel.Player == 1 && Duel.Phase == DuelPhase.End && Duel.CurrentChain.Count == 0)
            {
                ClientCard flip = Bot.GetFaceupMonsters().FirstOrDefault(c => c.IsCode(CardId.Spy) && Bot.HasInDeck(SpyTargets) ||
                    c.IsCode(CardId.Guard) && Enemy.GetMonsterCount() > 0);
                if (flip != null)
                {
                    AI.SelectCard(flip);
                    return true;
                }
            }
            return DefaultBookOfMoon();
        }

        private static bool CanSwitchPosition(ClientCard target)
        {
            return target.IsFaceup() && !target.HasType(CardType.Link) && !target.IsShouldNotBeTarget() &&
                !target.IsShouldNotBeMonsterTarget() && !target.IsMonsterHasPreventActivationEffectInBattle();
        }

        private static bool ShouldSwitchPosition(ClientCard attacker, ClientCard target)
        {
            return CanSwitchPosition(target) && (target.IsAttack()
                ? target.Attack >= attacker.Attack && target.Defense < attacker.Attack
                : target.Attack < attacker.Attack);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.IsCode(CardId.Assailant) && !attacker.IsDisabled() && ActiveValley && ShouldSwitchPosition(attacker, defender))
                defender.RealPower = defender.IsAttack() ? defender.Defense : defender.Attack;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (SpyTargets.Contains(cardId) && Duel.Player == 1 && positions.Contains(CardPosition.FaceUpDefence))
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0)
            {
                if (source.IsCode(CardId.Guard) && hint == HintMsg.ReturnToHand)
                    return cards.OrderByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Stele) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => !HaveValley && c.IsCode(CardId.Commandant))
                        .ThenByDescending(c => c.IsCode(CardId.Spy)).ThenByDescending(c => c.IsCode(CardId.Descendant)).Take(min).ToList();
            }

            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info == null || info.ActivatePlayer != 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);
            if (info.IsActivateCode(CardId.Spy) && hint == HintMsg.SpSummon)
            {
                int preferred = Duel.Player == 1 ? CardId.Spy : Enemy.GetFieldCount() > 0 && !Bot.HasInMonstersZone(CardId.Descendant)
                    ? CardId.Descendant : CardId.Assailant;
                return cards.OrderByDescending(c => c.IsCode(preferred)).ThenByDescending(c => c.IsCode(CardId.Descendant))
                    .ThenByDescending(c => c.Attack).Take(min).ToList();
            }
            if (info.IsActivateCode(CardId.Duality) && hint == HintMsg.AddToHand)
            {
                bool needValley = !HaveValley && !Bot.HasInHand(CardId.Commandant);
                int[] priority = { needValley ? CardId.Valley : 0, needValley ? CardId.Commandant : 0,
                    !needValley && Enemy.Hand.Count >= 4 && !Bot.HasInHand(CardId.Tribute) ? CardId.Tribute : 0,
                    !Bot.Hand.Any(c => c.IsMonster()) ? CardId.Spy : 0, CardId.ThunderKing, CardId.Spy,
                    CardId.Judgment, CardId.Bottomless, CardId.Prison, CardId.MirrorForce, CardId.Book, CardId.Descendant };
                return priority.Where(id => id != 0).SelectMany(id => cards.Where(c => c.IsCode(id)))
                    .Concat(cards).Distinct().Take(min).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
