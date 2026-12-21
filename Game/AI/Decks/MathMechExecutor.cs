using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("MathMech", "AI_Mathmech")]
    public class MathmechExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Circular = 36521307;
            public const int Sigma = 27182739;
            public const int Diameter = 17946349;
            public const int Addition = 80965043;
            public const int Subtraction = 16360142;
            public const int Nabla = 53577438;
            public const int Multiplication = 52354896;
            public const int Mining = 57160136;
            public const int Equation = 14025912;
            public const int Superfactorial = 87804365;
            public const int Desires = 35261759;
            public const int Duster = 18144507;
            public const int Raigeki = 12580477;
            public const int Cosmic = 8267140;
            public const int Strike = 40605147;
            public const int Compulsory = 94192409;
            public const int Alembertian = 85692042;
            public const int Laplacian = 88021907;
            public const int FinalSigma = 42632209;
            public const int Splash = 59859086;
            public const int Heatsoul = 61245672;
            public const int Transcode = 46947713;
            public const int Accesscode = 86066372;
        }

        public MathmechExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Strike, DefaultSolemnStrike);
            AddExecutor(ExecutorType.Activate, CardId.Compulsory, DefaultCompulsoryEvacuationDevice);
            AddExecutor(ExecutorType.Activate, CardId.Superfactorial, SuperfactorialEffect);
            AddExecutor(ExecutorType.Activate, CardId.Laplacian, () => ActivateDescription != Util.GetStringId(CardId.Diameter, 1) || Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.Alembertian, AlembertianEffect);
            AddExecutor(ExecutorType.Activate, CardId.Heatsoul, () => Bot.LifePoints > 1500 && Bot.Deck.Count > 1);
            AddExecutor(ExecutorType.Activate, CardId.Accesscode, AccesscodeEffect);
            AddExecutor(ExecutorType.Activate, CardId.Cosmic, DefaultCosmicCyclone);
            AddExecutor(ExecutorType.Activate, CardId.Raigeki, DefaultRaigeki);
            AddExecutor(ExecutorType.Activate, CardId.Duster, DefaultHarpiesFeatherDusterFirst);
            AddExecutor(ExecutorType.Activate, CardId.Circular);
            AddExecutor(ExecutorType.Activate, CardId.Mining, () => !Bot.HasInHandOrHasInMonstersZone(CardId.Circular) && Bot.HasInDeck(CardId.Circular));
            AddExecutor(ExecutorType.Activate, CardId.Sigma);
            AddExecutor(ExecutorType.Activate, CardId.Diameter);
            AddExecutor(ExecutorType.Activate, CardId.Multiplication, Multiply);
            AddExecutor(ExecutorType.Activate, CardId.Nabla, NablaEffect);
            AddExecutor(ExecutorType.Activate, CardId.FinalSigma);
            AddExecutor(ExecutorType.SpSummon, CardId.FinalSigma, () => Duel.MainPhase.CanBattlePhase && HasExtraZoneForFinalSigma);
            AddExecutor(ExecutorType.Summon, CardId.Nabla, () => Duel.MainPhase.CanBattlePhase && Bot.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Alembertian, () => !Bot.HasInMonstersZone(CardId.Alembertian) && !_searched);
            AddExecutor(ExecutorType.Summon, CardId.Diameter, () => Bot.Graveyard.Any(c => c.Level == 4));
            AddExecutor(ExecutorType.Activate, CardId.Splash);
            AddExecutor(ExecutorType.SpSummon, CardId.Transcode, () => Duel.MainPhase.CanBattlePhase && Enemy.GetFieldCount() > 0 && CanSummonTranscode);
            AddExecutor(ExecutorType.SpSummon, CardId.Heatsoul, () => CanLinkClimb && Bot.HasInMonstersZone(CardId.Splash) && !Bot.HasInMonstersZone(CardId.Heatsoul));
            AddExecutor(ExecutorType.SpSummon, CardId.Splash, () => CanLinkClimb && Bot.HasInMonstersZone(CardId.Alembertian) && !Bot.HasInMonstersZone(CardId.Splash));
            AddExecutor(ExecutorType.Activate, CardId.Desires, DefaultPotOfDesires);
            AddExecutor(ExecutorType.Activate, CardId.Equation);
            AddExecutor(ExecutorType.Activate, CardId.Addition, Extend);
            AddExecutor(ExecutorType.Activate, CardId.Subtraction, Extend);
            AddExecutor(ExecutorType.Summon, CardId.Diameter);
            AddExecutor(ExecutorType.Summon, CardId.Nabla);
            AddExecutor(ExecutorType.Summon, CardId.Multiplication);
            AddExecutor(ExecutorType.Summon, CardId.Addition);
            AddExecutor(ExecutorType.Summon, CardId.Subtraction);
            AddExecutor(ExecutorType.SpSummon, CardId.Laplacian, () => Enemy.GetFieldCount() > 0);
            AddExecutor(ExecutorType.SpSummon, CardId.Transcode, () => CanSummonTranscode);
            AddExecutor(ExecutorType.Activate, CardId.Transcode);
            AddExecutor(ExecutorType.SpSummon, CardId.Accesscode, () => CanLinkClimb && Duel.MainPhase.CanBattlePhase &&
                Enemy.GetFieldCount() > 0 && Bot.HasInMonstersZone(new[] { CardId.Transcode, CardId.Heatsoul }));
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        // A second Link climb can consume the boosted Accesscode or Final Sigma before it attacks.
        private bool CanLinkClimb => !Bot.HasInMonstersZone(CardId.Accesscode, notDisabled: true, faceUp: true) &&
            !Bot.HasInMonstersZone(CardId.FinalSigma, notDisabled: true, faceUp: true);
        private bool HasExtraZoneForFinalSigma => (Util.GetBotAvailZonesFromExtraDeck(CardType.Synchro) & Zones.ExtraMonsterZones) != 0;
        private bool CanSummonTranscode => CanLinkClimb && Bot.HasInMonstersZone(CardId.Splash) && !Bot.HasInMonstersZone(CardId.Transcode);

        public override bool OnSelectHand()
        {
            return true;
        }

        private static readonly int[] Names = { CardId.Diameter, CardId.Circular, CardId.Sigma, CardId.Addition, CardId.Subtraction, CardId.Nabla, CardId.Multiplication };
        private bool _searched;
        private bool _usedCircular;
        private int _banishedAttributes;

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _searched = false;
            _usedCircular = false;
            _banishedAttributes = 0;
        }

        public override void OnChaining(int player, ClientCard card)
        {
            base.OnChaining(player, card);
            if (player == 0 && card != null && card.IsCode(CardId.Circular) && card.Location == CardLocation.Hand)
                _usedCircular = true;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            ClientCard source = Duel.GetCurrentChainCard();
            if (previousControler == 0 && currentLocation == (int)CardLocation.Removed &&
                source != null && source.Controller == 0 && source.IsCode(CardId.Accesscode) && card != null)
                _banishedAttributes |= card.Data?.Attribute ?? card.Attribute;
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // 圆武的自肃会让第一只攻击怪兽独占战斗阶段，不能按默认顺序让低攻怪兽先直击。
            if (_usedCircular && defenders.Count == 0 && attackers.Count > 0)
                return AI.Attack(attackers.OrderByDescending(c => c.GetAttackPower()).First(), null);
            ClientCard sigma = attackers.FirstOrDefault(c => c.IsCode(CardId.FinalSigma) && c.Sequence >= 5);
            if (sigma != null && defenders.Count > 0)
                return OnSelectAttackTarget(sigma, defenders.OrderByDescending(c => c.IsAttack()).ThenBy(c => c.Attack).ToList());
            return base.OnBattle(attackers, defenders);
        }

        private bool AlembertianEffect()
        {
            if (ActivateDescription == Util.GetStringId(CardId.Diameter, 1))
                return Duel.LastChainPlayer == 1;
            if (ActivateDescription == Util.GetStringId(CardId.Alembertian, 3))
                return false;
            _searched = true;
            return true;
        }

        private bool SuperfactorialEffect()
        {
            return Duel.Player == 1 && (Enemy.GetMonsterCount() > 0 || DefaultOnBecomeTarget() ||
                Duel.Phase == DuelPhase.End && Enemy.GetFieldHandCount() > 0) &&
                Bot.Graveyard.Where(c => c.IsCode(Names)).Select(c => c.CurrentCode).Distinct().Count() >= 3 &&
                Bot.GetMonstersInMainZone().Count <= 2 && Bot.ExtraDeck.Any(c => c.IsCode(CardId.Laplacian));
        }

        private bool Extend()
        {
            ClientCard target = Card.IsCode(CardId.Addition) ? Bot.GetMonsters().Where(c => c.IsFaceup()).OrderByDescending(c => c.Attack).FirstOrDefault()
                : Enemy.GetMonsters().Where(c => c.IsFaceup() && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                    .OrderByDescending(c => c.Attack).FirstOrDefault() ??
                    Bot.GetMonsters().FirstOrDefault(c => c.Level == 4 && c.IsFaceup());
            if (target == null || Bot.HasInMonstersZone(CardId.FinalSigma) || Bot.HasInMonstersZone(CardId.Heatsoul) && Duel.Turn == 1)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool NablaEffect()
        {
            if (Card.Location == CardLocation.Grave)
                return true;
            ClientCard cost = Bot.GetMonsters().FirstOrDefault(c => c != Card && (c.IsCode(CardId.Alembertian) || !c.IsExtraCard()));
            if (cost == null || !Bot.HasInDeck(CardId.Multiplication) || !Duel.MainPhase.CanBattlePhase)
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(CardId.Multiplication);
            return true;
        }

        private bool Multiply()
        {
            if (Card.Location == CardLocation.Grave)
                return true;
            if (!Bot.HasInMonstersZone(new[] { CardId.Nabla, CardId.Diameter, CardId.Sigma }) || !Duel.MainPhase.CanBattlePhase)
                return false;
            AI.SelectCard(Card);
            return true;
        }

        private bool AccesscodeEffect()
        {
            if (Card.IsDisabled())
                return false;
            if (ActivateDescription != Util.GetStringId(CardId.Accesscode, 1))
                return true;
            return Enemy.GetFieldCount() > 0 && Bot.Graveyard.Any(c => c.HasType(CardType.Link) &&
                ((c.Data?.Attribute ?? c.Attribute) & _banishedAttributes) == 0);
        }

        public override int OnSelectPlace(int cardId, int player, CardLocation location, int available)
        {
            if (player == 0 && location == CardLocation.MonsterZone && cardId == CardId.FinalSigma && (available & Zones.ExtraMonsterZones) != 0)
                return (available & Zones.z5) != 0 ? Zones.z5 : available & Zones.z6;
            return base.OnSelectPlace(cardId, player, location, available);
        }

        public override int OnSelectOption(IList<int> options)
        {
            int xyz = options.IndexOf(Util.GetStringId(CardId.Superfactorial, 1));
            if (xyz >= 0)
                return xyz;
            int monster = options.IndexOf(Util.GetStringId(CardId.Laplacian, 1));
            return monster >= 0 ? monster : base.OnSelectOption(options);
        }

        public override bool OnSelectYesNo(int desc)
        {
            return desc != Util.GetStringId(CardId.Heatsoul, 1) && base.OnSelectYesNo(desc);
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0)
            {
                if (source.IsCode(CardId.Accesscode) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Grave).ThenBy(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Accesscode) && hint == HintMsg.Target)
                    return cards.OrderByDescending(c => c.LinkCount).Take(min).ToList();
                if (source.IsCode(CardId.Circular) && hint == HintMsg.ToGrave)
                    return cards.OrderByDescending(c => c.IsCode(Bot.HasInGraveyard(CardId.Sigma) ? CardId.Diameter : CardId.Sigma)).Take(1).ToList();
                if (source.IsCode(CardId.Superfactorial) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Diameter)).GroupBy(c => c.CurrentCode).Select(g => g.First()).Take(max).ToList();
                if (source.IsCode(CardId.Laplacian) && hint == HintMsg.RemoveXyz)
                    return cards.Take(max).ToList();
                if (source.IsCode(CardId.Mining) && hint == HintMsg.Discard)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Sigma)).ThenBy(c => c.IsCode(CardId.Diameter, CardId.Superfactorial)).Take(min).ToList();
            }
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0)
            {
                if (info.IsActivateCode(CardId.Accesscode) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c == Util.GetBestEnemyCard()).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (info.IsActivateCode(CardId.Superfactorial) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Laplacian)).Take(min).ToList();
                if (info.IsActivateCode(CardId.Laplacian) && hint == HintMsg.ToGrave)
                    return cards.OrderByDescending(c => c == Util.GetBestEnemyCard()).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (info.IsActivateCode(CardId.Circular, CardId.Mining, CardId.Alembertian, CardId.FinalSigma) && hint == HintMsg.AddToHand)
                {
                    int search;
                    if (info.IsActivateCode(CardId.Mining, CardId.FinalSigma))
                        search = CardId.Circular;
                    else if (info.IsActivateCode(CardId.Circular))
                        search = Bot.HasInHandOrInSpellZone(CardId.Superfactorial) ? CardId.Equation : CardId.Superfactorial;
                    else if (!_usedCircular && !Bot.HasInHand(CardId.Circular) && Bot.HasInDeck(CardId.Circular))
                        search = CardId.Circular;
                    else if (!Bot.HasInHandOrInSpellZone(CardId.Superfactorial))
                        search = CardId.Superfactorial;
                    else if (Duel.Turn > 1 && HasExtraZoneForFinalSigma)
                        search = CardId.Nabla;
                    else
                        search = Bot.HasInHand(CardId.Diameter) ? CardId.Addition : CardId.Diameter;
                    return cards.OrderByDescending(c => c.IsCode(search)).ThenByDescending(c => c.IsCode(CardId.Equation, CardId.Diameter)).Take(min).ToList();
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
