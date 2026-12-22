using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Evilswarm", "AI_Evilswarm")]
    public class EvilswarmExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Heliotrope = 77542832; // 入魔鬼·血石
            public const int Ketos = 40921545; // 入魔鲸人
            public const int Castor = 79785958; // 入魔鬼·北河二
            public const int Juragedo = 59546797; // 妖形杵
            public const int Mandragora = 8814959; // 入魔曼德拉草
            public const int Kerykeion = 4756629; // 入魔双蛇杖使
            public const int Olantern = 72429240; // 入魔鬼灯人
            public const int Rabbit = 85138716;
            public const int MaxxC = 23434538;
            public const int Veiler = 97268402;
            public const int Dai = 911883;
            public const int Allure = 1475311;
            public const int Duster = 18144506;
            public const int Reinforcement = 32807846;
            public const int InfestationPandemic = 27541267;
            public const int XyzReborn = 26708437;
            public const int Emptiness = 5851097;
            public const int Infection = 35419032; // 侵略的侵食感染
            public const int Fragrance = 58921041;
            public const int SolemnJudgment = 41420027;
            public const int SolemnWarning = 84749824;
            public const int SolemnStrike = 40605147;
            public const int Coach = 88754763;
            public const int Diamond = 9272381;
            public const int Lightning = 56832966;
            public const int UtopiaPrime = 86532744;
            public const int Bahamut = 36757171;
            public const int Rhapsody = 93568288;
            public const int Dweller = 21044178;
            public const int Ophion = 91279700;
            public const int Exciton = 46772449;
            public const int Castel = 82633039;
            public const int Utopia = 84013237;
            public const int Beetle = 76067258;
            public const int Nightmare = 359563;
            public const int CycleReader = 8233522;
            public const int Typhoon = 5318639;
            public const int DarkSwords = 12923641;
            public const int MysticPlasmaZone = 18161786;
            public const int Universe = 11109820;
            public const int Compulsory = 94192409;
            public const int DarkHole = 53129443;
            public const int Raigeki = 12580477;
            public const int Torrential = 53582587;
            public const int MirrorForce = 44095762;
            public const int Bottomless = 29401950;
            public const int DimensionalPrison = 70342110;
            public const int AquariumStage = 29047353;
            public const int Ronintoadin = 1357146;
            public const int ToadallyAwesome = 90809975;
            public const int Minerva = 30100551;
            public const int SalamangreatRage = 14934922;
            public const int StormingMirrorForce = 5650082;
            public const int UpstartGoblin = 70368879;
            public const int MonsterReborn = 83764718;
        }

        public EvilswarmExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.InfestationPandemic, Pandemic);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, CardId.Veiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.CycleReader, () =>
            {
                List<ClientCard> targets = Enemy.Graveyard.Where(c => c.HasAttribute(CardAttribute.Light))
                    .OrderByDescending(Util.IsChainTarget).ThenByDescending(c => c.Attack).Take(2).ToList();
                if (targets.Count < 2 && !targets.Any(Util.IsChainTarget))
                    return false;
                AI.SelectCard(targets);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Diamond, () => Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.SolemnStrike, DefaultSolemnStrike);
            AddExecutor(ExecutorType.Activate, CardId.SolemnWarning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.SolemnJudgment, () => DefaultSolemnJudgment() &&
                Duel.GetCurrentChainCard()?.IsCode(CardId.UpstartGoblin) != true);
            AddExecutor(ExecutorType.Activate, CardId.Emptiness, () => Duel.Player == 1 && !DefaultIsEffectLikelyToBeNegated(Card) &&
                Duel.LastChainPlayer != 0 && (Bot.GetMonsterCount() > 0 && !Util.IsOneEnemyBetter() ||
                Duel.GetCurrentChainCard()?.IsCode(CardId.MonsterReborn, CardId.Ronintoadin) == true));
            AddExecutor(ExecutorType.Activate, CardId.Fragrance, () => Duel.Player == 1 &&
                !Bot.HasInSpellZone(CardId.Fragrance, true, true) && !DefaultIsEffectLikelyToBeNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.Nightmare, () => !DefaultIsEffectLikelyToBeNegated(Card) &&
                Duel.LastSummonedCards.Any(c => c.Controller == 1 && c.IsFaceup() && !c.HasType(CardType.Link) && !c.HasType(CardType.Token)));
            AddExecutor(ExecutorType.Activate, CardId.Dweller, () => !DefaultIsEffectLikelyToBeNegated(Card) && (Duel.Player == 1 ||
                Duel.Phase == DuelPhase.Main1 && Enemy.GetFaceupMonsters().Any(c => c.IsCode(CardId.Minerva, CardId.ToadallyAwesome))));
            AddExecutor(ExecutorType.Activate, CardId.Juragedo, BattleBoost);
            AddExecutor(ExecutorType.Activate, CardId.Lightning, () => Enemy.BattlingMonster != null && DefaultNumberS39UtopiaTheLightningEffect());
            AddExecutor(ExecutorType.Activate, CardId.Utopia, () => Duel.Player == 1 && Enemy.BattlingMonster != null &&
                (Bot.BattlingMonster == null || Enemy.BattlingMonster.Attack >= Bot.BattlingMonster.GetDefensePower()));
            AddExecutor(ExecutorType.Activate, CardId.UtopiaPrime, () => Bot.LifePoints > 10 && !DefaultIsEffectLikelyToBeNegated(Card) &&
                !Util.IsTurn1OrMain2() && Enemy.GetSpellCount() == 0 && Enemy.GetMonsters().All(c => c.IsFaceup() && c.IsSpecialSummoned) &&
                Enemy.LifePoints <= Util.GetTotalAttackingMonsterAttack(0) + 300 * Enemy.GetMonsterCount());
            AddExecutor(ExecutorType.Activate, CardId.Exciton, () => Duel.LastChainPlayer != 0 && DefaultEvilswarmExcitonKnightEffect());
            AddExecutor(ExecutorType.Activate, CardId.XyzReborn, Revive);
            AddExecutor(ExecutorType.Activate, CardId.Infection, Infection);
            AddExecutor(ExecutorType.Activate, CardId.Compulsory, DefaultCompulsoryEvacuationDevice);
            AddExecutor(ExecutorType.Activate, CardId.Typhoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.DarkSwords, () => Enemy.GetFaceupMonsters().Any(c => c.GetDefensePower() >= 1950 || c.IsFloodgate()));
            AddExecutor(ExecutorType.Activate, CardId.MysticPlasmaZone, () => !Bot.HasInSpellZone(CardId.MysticPlasmaZone, true, true));
            AddExecutor(ExecutorType.Activate, CardId.Universe, Universe);

            AddExecutor(ExecutorType.Activate, CardId.Duster, () => Enemy.GetSpellCount() > 0 && !DefaultIsEffectLikelyToBeNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.Reinforcement, () => Bot.HasInDeck(CardId.Castor) && !DefaultIsEffectLikelyToBeNegated(Card));
            AddExecutor(ExecutorType.Activate, CardId.Ophion, () => !DefaultIsEffectLikelyToBeNegated(Card) &&
                (Card.Overlays.Count > 1 || Bot.GetFaceupMonsters().Any(c => c != Card && c.IsCode(CardId.Ophion) && c.HasXyzMaterial() && !c.IsDisabled())));
            AddExecutor(ExecutorType.Activate, CardId.Allure, () => Bot.Deck.Count >= 2 && !DefaultIsEffectLikelyToBeNegated(Card) &&
                (Bot.Hand.Count(c => c.HasAttribute(CardAttribute.Dark)) >= 3 ||
                Bot.Hand.Any(c => c.HasAttribute(CardAttribute.Dark)) && !HasOpening() &&
                !Bot.GetFaceupMonsters().Any(c => c.Level == 4) && !(Bot.HasInHand(CardId.Mandragora) &&
                    Enemy.GetMonsterCount() > Bot.GetMonsterCount() && Bot.Hand.Count(c => c.HasSetcode(0xa)) >= 2)));
            AddExecutor(ExecutorType.SpSummon, CardId.Mandragora, () => !enemyResolvedEffectIdList.Contains(CardId.MaxxC) || Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.Activate, CardId.Dai, () => !DefaultIsEffectLikelyToBeNegated(Card) &&
                !(Bot.HasInHand(CardId.Rabbit) && Bot.GetCardCountInDeck(CardId.Heliotrope) == 2));
            AddExecutor(ExecutorType.Activate, CardId.Rabbit, () => !DefaultIsEffectLikelyToBeNegated(Card, leavesFieldAsCost: true));
            AddExecutor(ExecutorType.Summon, CardId.Rabbit, () => Bot.GetCardCountInDeck(CardId.Heliotrope) >= 2 &&
                !Bot.HasInSpellZone(CardId.Emptiness, true, true) && !Enemy.HasInSpellZone(CardId.Emptiness, true, true) &&
                !DefaultWouldCardBeNegatedOnField(Card, leavesFieldAsCost: true) && !enemyResolvedEffectIdList.Contains(CardId.MaxxC));
            AddExecutor(ExecutorType.Activate, CardId.Kerykeion, Kerykeion);
            AddExecutor(ExecutorType.Summon, CardId.Kerykeion, () => Bot.Graveyard.Count(c => c.HasSetcode(0xa)) >= 2);
            AddExecutor(ExecutorType.Summon, CardId.Castor, () => Bot.Hand.Any(c => c != Card && c.HasSetcode(0xa)));
            AddExecutor(ExecutorType.Summon, CardId.Ketos, () => PrioritySpell() != null);
            AddExecutor(ExecutorType.Summon, CardId.Olantern, () => GetOlanternTarget() != null);
            AddExecutor(ExecutorType.Summon, CardId.Heliotrope);
            AddExecutor(ExecutorType.Summon, CardId.Castor);
            AddExecutor(ExecutorType.Summon, CardId.Ketos);
            AddExecutor(ExecutorType.Summon, CardId.Olantern);
            AddExecutor(ExecutorType.Summon, CardId.Mandragora);
            AddExecutor(ExecutorType.Summon, CardId.Kerykeion);
            AddExecutor(ExecutorType.Activate, CardId.Ketos, () =>
            {
                ClientCard target = PrioritySpell();
                if (target == null)
                    return false;
                AI.SelectCard(target);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Olantern, () =>
            {
                ClientCard target = GetOlanternTarget();
                if (target == null || Bot.GetFaceupMonsters().Count(c => c.Level == 4) >= 2)
                    return false;
                AI.SelectCard(target);
                return true;
            });

            AddExecutor(ExecutorType.Activate, CardId.Bahamut, () => !DefaultIsEffectLikelyToBeNegated(Card) &&
                Enemy.GetFaceupMonsters().Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()));
            AddExecutor(ExecutorType.Activate, CardId.Castel, () =>
            {
                if (DefaultIsEffectLikelyToBeNegated(Card) || ActivateDescription != Util.GetStringId(CardId.Castel, 1))
                    return false;
                var monsters = Enemy.GetMonsters().Where(DefaultFaceUpAndCanBeMonsterTarget).ToList();
                ClientCard target = PrioritySpell() ?? Util.GetProblematicEnemyMonster(monsters, 1950) ??
                    Util.GetBestEnemyMonster(monsters) ?? Enemy.GetSpells().FirstOrDefault(DefaultFaceUpAndCanBeMonsterTarget);
                if (target == null)
                    return false;
                AI.SelectCard(0);
                AI.SelectNextCard(target);
                return true;
            });
            AddExecutor(ExecutorType.Activate, CardId.Beetle, ProtectLock);
            AddExecutor(ExecutorType.Activate, CardId.Rhapsody, Rhapsody);
            AddExecutor(ExecutorType.SpSummon, CardId.UtopiaPrime, () => Bot.HasInMonstersZone(CardId.Utopia));
            AddExecutor(ExecutorType.SpSummon, CardId.Lightning);
            // 电光皇封住战斗中的诱发效果，尤其适合处理密涅瓦、饼蛙等战破后仍能赚卡的怪兽。
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, () => !Util.IsTurn1OrMain2() && Bot.HasInExtra(CardId.Lightning) &&
                !Enemy.HasInMonstersZone(CardId.Lightning, true, true, true) &&
                Enemy.GetFaceupMonsters().Any(c => c.IsCode(CardId.Minerva, CardId.ToadallyAwesome) ||
                    c.IsAttack() && (5000 - c.Attack >= Enemy.LifePoints || c.Attack <= 1800 &&
                        Enemy.GetMonsterCount() == 1 && Enemy.Graveyard.Any(g => g.HasSetcode(0x38) || g.HasSetcode(0x119)))));
            AddExecutor(ExecutorType.SpSummon, CardId.Exciton, () => Enemy.GetMonsterCount() + Enemy.GetSpellCount() >= 3 &&
                DefaultEvilswarmExcitonKnightSummon());
            AddExecutor(ExecutorType.SpSummon, CardId.Bahamut, () => Bot.Hand.Any(c => c.HasSetcode(0xa)) &&
                Enemy.GetFaceupMonsters().Any(c => c.Attack >= 2200 && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()));
            AddExecutor(ExecutorType.SpSummon, CardId.Castel, () => PrioritySpell() != null ||
                Util.GetProblematicEnemyMonster(Enemy.GetFaceupMonsters().Where(DefaultFaceUpAndCanBeMonsterTarget), 2550) != null);
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, () => Bot.HasInExtra(CardId.Lightning) &&
                Enemy.GetFaceupMonsters().Any(c => c.GetDefensePower() >= 2550));
            AddExecutor(ExecutorType.SpellSet, CardId.Emptiness, () => !Bot.HasInSpellZone(CardId.Emptiness) &&
                (Util.IsTurn1OrMain2() || Bot.GetFaceupMonsters().Count(c => c.Level == 4) >= 2));
            AddExecutor(ExecutorType.SpSummon, CardId.Beetle, () => Bot.HasInSpellZone(CardId.Emptiness) && OverlayNow());
            // 俄菲翁封不住低阶超量。对方已展示青蛙展开时，优先盖住素材。
            AddExecutor(ExecutorType.SpSummon, CardId.Nightmare, () => Util.IsTurn1OrMain2() &&
                Enemy.GetFaceupMonsters().Concat(Enemy.Graveyard).Any(c => c.HasSetcode(0x12) ||
                    c.IsCode(CardId.Ronintoadin, CardId.ToadallyAwesome) || c.Rank == 2));
            AddExecutor(ExecutorType.SpSummon, CardId.Ophion, () => !Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Ophion) &&
                !c.IsDisabled() && c.HasXyzMaterial()) && OverlayNow());
            AddExecutor(ExecutorType.SpSummon, CardId.Nightmare, Util.IsTurn1OrMain2);
            AddExecutor(ExecutorType.SpSummon, CardId.Rhapsody, () => Bot.GetFaceupMonsters().Any(c =>
                c.HasType(CardType.Xyz) && c.IsAttack() && c.Attack <= Util.GetBestPower(Enemy) && c.Attack + 1200 > Util.GetBestPower(Enemy)));
            AddExecutor(ExecutorType.SpSummon, CardId.Ophion, OverlayNow);
            AddExecutor(ExecutorType.SpSummon, CardId.Dweller, () => Util.IsTurn1OrMain2() && Enemy.Graveyard.Count > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Utopia, () => OverlayNow() && Util.GetBestPower(Enemy) >= 1900);
            AddExecutor(ExecutorType.Repos, () => Card.IsCode(CardId.Nightmare) ? Card.IsAttack() : DefaultMonsterRepos());
            AddExecutor(ExecutorType.GoToBattlePhase, () => Bot.HasAttackingMonster());
            AddExecutor(ExecutorType.SpellSet, CardId.InfestationPandemic, () => !Bot.HasInSpellZone(CardId.InfestationPandemic));
            AddExecutor(ExecutorType.SpellSet, () => !Card.IsCode(CardId.InfestationPandemic) &&
                (!Card.IsCode(CardId.XyzReborn) || !Bot.HasInSpellZone(CardId.XyzReborn) &&
                    Bot.GetFaceupMonsters().Concat(Bot.Graveyard).Any(c => c.HasType(CardType.Xyz))) &&
                (!Card.IsCode(CardId.Fragrance) || !Bot.HasInSpellZone(CardId.Fragrance)) && DefaultSpellSet());
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (cardId == CardId.Nightmare && positions.Contains(CardPosition.FaceUpDefence) && !AI.HaveSelectedPosition())
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }

        private ClientCard GetOlanternTarget()
        {
            return Util.GetProblematicEnemyMonster(Enemy.GetMonsters().Where(c => !c.IsShouldNotBeMonsterTarget()), 1950, true);
        }

        private ClientCard PrioritySpell()
        {
            var spells = Enemy.GetSpells().Where(DefaultFaceUpAndCanBeMonsterTarget);
            return spells.GetFloodgate() ?? spells.FirstOrDefault(c => !c.IsDisabled() && c.IsCode(CardId.AquariumStage));
        }

        private bool HasOpening()
        {
            return Bot.HasInHand(CardId.Rabbit) && Bot.GetCardCountInDeck(CardId.Heliotrope) >= 2 ||
                Bot.HasInHand(CardId.Castor) && Bot.Hand.Count(c => c.HasSetcode(0xa)) >= 2 ||
                Bot.HasInHand(CardId.Kerykeion) && Bot.Graveyard.Count(c => c.HasSetcode(0xa)) >= 2;
        }

        private bool OverlayNow()
        {
            if (Util.IsTurn1OrMain2())
                return !enemyResolvedEffectIdList.Contains(CardId.MaxxC) ||
                    Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Heliotrope) && c.IsSpecialSummoned) >= 2;
            // 空场先用两只下级打完，再在主要阶段二叠放。
            return Enemy.GetMonsterCount() > 0 && (Enemy.GetSpellCount() > 0 || Util.GetBestPower(Enemy) >= 1550);
        }

        private bool Kerykeion()
        {
            if (DefaultIsEffectLikelyToBeNegated(Card))
                return false;
            if (ActivateDescription == Util.GetStringId(CardId.Kerykeion, 1))
            {
                AI.SelectCard(CardId.Castor, CardId.Heliotrope, CardId.Ketos, CardId.Olantern, CardId.Mandragora, CardId.Kerykeion);
                return true;
            }

            // 超量怪兽只能回额外，优先把它作为除外代价，留下能追加召唤的下级。
            List<ClientCard> grave = Bot.Graveyard.Where(c => c.HasSetcode(0xa)).ToList();
            ClientCard recover = grave.Where(c => !c.IsExtraCard()).OrderByDescending(c => c.IsCode(CardId.Castor) &&
                Bot.Hand.Any(h => h.HasSetcode(0xa))).ThenByDescending(c => c.Attack).FirstOrDefault();
            ClientCard cost = grave.Where(c => c != recover).OrderBy(c => c.IsCode(CardId.Ophion) && Bot.HasInHandOrInSpellZone(CardId.XyzReborn))
                .ThenByDescending(c => c.IsExtraCard()).ThenBy(c => c.Attack).FirstOrDefault();
            if (recover == null || cost == null)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(recover);
            return true;
        }

        private bool Pandemic()
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source == null || source.Controller != 1 || !(source.IsSpell() || source.IsTrap()) || DefaultIsEffectLikelyToBeNegated(Card) ||
                Duel.CurrentChain.Any(c => c.Controller == 0 && c.IsCode(CardId.InfestationPandemic)))
                return false;
            List<ClientCard> swarm = Bot.GetFaceupMonsters().Where(c => c.HasSetcode(0xa)).ToList();
            if (swarm.Any(Util.IsChainTarget) || swarm.Count > 0 && DefaultOnBecomeTarget() &&
                !Bot.HasInSpellZone(CardId.SolemnJudgment))
                return true;
            if (source.IsCode(CardId.DarkHole, CardId.Raigeki, CardId.Torrential, CardId.DarkSwords, CardId.SalamangreatRage))
                return swarm.Count > 0;
            if (source.IsCode(CardId.Bottomless))
                return swarm.Any(c => Duel.LastSummonedCards.Contains(c));
            return source.IsCode(CardId.MirrorForce, CardId.DimensionalPrison, CardId.StormingMirrorForce) && swarm.Any(c => c.IsAttack());
        }

        private bool Infection()
        {
            if (Card.IsFacedown())
                return !DefaultIsEffectLikelyToBeNegated(Card);
            // 翻开永续陷阱时，询问是否同时使用效果（94）之前，陷阱自身已经加入连锁。
            int chainCount = Duel.CurrentChainInfo.Count;
            if (ActivateDescription == 94 && chainCount > 0)
                chainCount--;
            ChainInfo source = chainCount > 0 ? Duel.CurrentChainInfo[chainCount - 1] : null;
            ClientCard cost = source != null && source.ActivatePlayer == 1
                ? Bot.GetFaceupMonsters().FirstOrDefault(c => c.HasSetcode(0xa) && source.Targets.Contains(c))
                : null;
            if (cost == null)
            {
                if (chainCount != 0 || Duel.Player == 1 && Duel.Phase != DuelPhase.End || HasOpening())
                    return false;
                cost = Bot.Hand.Where(c => c.HasSetcode(0xa)).OrderByDescending(c => c.IsCode(CardId.Heliotrope) &&
                    Bot.HasInHand(CardId.Rabbit)).ThenBy(c => c.Attack).FirstOrDefault();
            }
            if (cost == null)
                return false;
            int search = Bot.Graveyard.Count(c => c.HasSetcode(0xa)) >= 2 && Bot.HasInDeck(CardId.Kerykeion) ? CardId.Kerykeion :
                cost.IsCode(CardId.Heliotrope) && Bot.HasInHand(CardId.Rabbit) && Bot.HasInDeck(CardId.Castor) ? CardId.Castor :
                Bot.Hand.Any(c => c != cost && c.HasSetcode(0xa)) && Bot.HasInDeck(CardId.Castor) ? CardId.Castor :
                Enemy.GetMonsterCount() > Bot.GetMonsterCount() && Bot.HasInDeck(CardId.Mandragora) ? CardId.Mandragora : CardId.Heliotrope;
            if (cost.Location == CardLocation.Hand && (cost.IsCode(search) || !Bot.HasInDeck(search)))
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(search, CardId.Castor, CardId.Kerykeion, CardId.Heliotrope);
            return true;
        }

        private bool Revive()
        {
            if (Duel.LastChainPlayer == 0 || DefaultIsEffectLikelyToBeNegated(Card))
                return false;
            ClientCard target = Bot.Graveyard.Where(c => c.HasType(CardType.Xyz) && c.IsCanRevive())
                .OrderByDescending(c => c.IsCode(CardId.Ophion) && !Bot.HasInMonstersZone(CardId.Ophion, true, false, true))
                .ThenByDescending(c => c.IsCode(CardId.Exciton) && DefaultEvilswarmExcitonKnightSummon())
                .ThenByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || target.Attack < 1500 && !target.IsCode(CardId.Nightmare) && Enemy.BattlingMonster == null)
                return false;
            AI.SelectCard(target);
            AI.SelectPosition(target.Attack < 1500 ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack);
            return true;
        }

        private bool BattleBoost()
        {
            ClientCard attacker = Bot.BattlingMonster;
            ClientCard enemy = Enemy.BattlingMonster;
            if (Card.Location == CardLocation.Hand)
            {
                if (Duel.Player == 1 && enemy == null)
                    return false;
                AI.SelectPosition(Duel.Player == 0 || enemy.Attack < Card.Attack ? CardPosition.FaceUpAttack : CardPosition.FaceUpDefence);
                return true;
            }
            if (!ShouldBoost(attacker, enemy, Card))
                return false;
            AI.SelectCard(attacker);
            return true;
        }

        private bool ShouldBoost(ClientCard attacker, ClientCard enemy, ClientCard juragedo)
        {
            if (attacker == null || attacker == juragedo || !attacker.IsAttack() || juragedo.IsDisabled())
                return false;
            if (enemy == null)
                return attacker.Attack < Enemy.LifePoints && attacker.Attack + 1000 >= Enemy.LifePoints;
            if (enemy.IsMonsterHasPreventActivationEffectInBattle())
                return false;
            if (enemy.IsDefense() && enemy.HasAttribute(CardAttribute.Water) &&
                Enemy.HasInSpellZone(CardId.AquariumStage, true, true) && !attacker.HasAttribute(CardAttribute.Water))
                return false;
            // 电光皇在伤害计算时将攻击力变为 5000，会覆盖妖形杵的加成。
            if (attacker.IsCode(CardId.Lightning) && !attacker.IsDisabled() && attacker.HasXyzMaterial(2, CardId.Utopia) && attacker.Attack < 5000)
                return false;
            int power = enemy.GetDefensePower();
            return attacker.Attack <= power && attacker.Attack + 1000 >= power;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (!base.OnPreBattleBetween(attacker, defender))
                return false;
            if (Bot.GetFaceupMonsters().Any(c => c.IsCode(CardId.Juragedo) && ShouldBoost(attacker, defender, c)))
                attacker.RealPower = System.Math.Max(attacker.RealPower, attacker.Attack + 1000);
            return true;
        }

        private bool ProtectLock()
        {
            // 霸键甲虫的代破询问也走发动回调，没有取除素材的步骤。
            if (ActivateDescription == 96)
            {
                AI.SelectCard(CardId.Infection, CardId.Fragrance, CardId.Emptiness);
                return true;
            }
            ClientCard target = Bot.GetSpells().Where(c => c.IsCode(CardId.Emptiness, CardId.Fragrance, CardId.Infection) &&
                !Card.TargetCards.Contains(c)).OrderByDescending(c => c.IsCode(CardId.Emptiness)).FirstOrDefault();
            if (target == null || DefaultIsEffectLikelyToBeNegated(Card))
                return false;
            AI.SelectCard(0);
            AI.SelectNextCard(target);
            return true;
        }

        private bool Rhapsody()
        {
            if (ActivateDescription == Util.GetStringId(CardId.Rhapsody, 1))
            {
                AI.SelectCard(0);
                AI.SelectNextCard(Enemy.Graveyard.OrderByDescending(c => c.Attack).ToList());
                return true;
            }
            ClientCard target = Bot.GetFaceupMonsters().Where(c => c != Card && c.HasType(CardType.Xyz) && c.IsAttack())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (target == null || Card.HasXyzMaterial() && Enemy.Graveyard.Any())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Universe()
        {
            List<ClientCard> enemies = Enemy.GetFaceupMonsters().Where(c => c.HasType(CardType.Xyz) && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget())
                .OrderByDescending(c => c.Attack).ToList();
            foreach (ClientCard first in enemies)
            {
                foreach (ClientCard second in enemies.Concat(Bot.GetFaceupMonsters().Where(c => c.HasType(CardType.Xyz) &&
                    (!c.HasXyzMaterial() || Util.IsChainTarget(c)))))
                {
                    if (first == second)
                        continue;
                    int rank = first.Rank + second.Rank;
                    int summon = rank == 9 || rank == 10 ? CardId.Coach : rank == 5 || rank == 6 ? CardId.Diamond :
                        rank == 4 ? CardId.Ophion : 0;
                    if (summon == 0 || !Bot.HasInExtra(summon))
                        continue;
                    AI.SelectCard(first);
                    AI.SelectNextCard(second);
                    AI.SelectThirdCard(summon);
                    return true;
                }
            }
            return false;
        }

        public override IList<ClientCard> OnSelectXyzMaterial(IList<ClientCard> cards, int min, int max)
        {
            return cards.OrderByDescending(c => c.IsCode(CardId.Heliotrope) && c.IsSpecialSummoned)
                .ThenBy(c => c.Attack).Take(min).ToList();
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            // 霍普一叠上去后有四个素材，第一次先取除两只下级，保留第二次升攻所需的霍普。
            if (hint == HintMsg.RemoveXyz && source != null && source.Controller == 0 && source.IsCode(CardId.Lightning))
                return cards.OrderBy(c => c.IsCode(CardId.Utopia)).ThenBy(c => c.IsCode(CardId.UtopiaPrime)).Take(min).ToList();
            if (min == 1 && max == 1)
            {
                if (hint == HintMsg.Control && source != null && source.Controller == 0 && source.IsCode(CardId.Bahamut))
                    return cards.OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.Attack).Take(1).ToList();

                ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
                if (solving != null && solving.ActivatePlayer == 0)
                {
                    if (solving.IsActivateCode(CardId.Ophion) && hint == HintMsg.AddToHand)
                        return cards.OrderByDescending(c => c.IsCode(CardId.InfestationPandemic) !=
                            Bot.HasInHandOrInSpellZone(CardId.InfestationPandemic)).Take(1).ToList();
                    if (solving.IsActivateCode(CardId.Allure) && hint == HintMsg.Remove ||
                        solving.IsActivateCode(CardId.Bahamut) && hint == HintMsg.Discard)
                        return cards.OrderByDescending(c => Bot.Hand.Count(h => h.CurrentCode == c.CurrentCode) > 1)
                            .ThenBy(c => c.IsCode(CardId.Kerykeion) && Bot.Graveyard.Count(g => g.HasSetcode(0xa)) >= 2)
                            .ThenBy(c => c.IsCode(CardId.Castor)).ThenBy(c => c.Attack).Take(1).ToList();
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
