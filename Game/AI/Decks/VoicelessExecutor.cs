using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("Voiceless", "AI_Voiceless")]
    public class VoicelessExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int Lo = 25801745;
            public const int Diviner = 92919429;
            public const int Trias = 26866984;
            public const int Saffira = 51296484;
            public const int Guardian = 10774240;
            public const int Sauravis = 4810828;
            public const int Sage = 88284599;
            public const int Ash = 14558127;
            public const int MaxxC = 23434538;
            public const int Veiler = 97268402;
            public const int Barrier = 98477480;
            public const int Prayer = 52472775;
            public const int Blessing = 39114494;
            public const int Preparation = 13048472;
            public const int Prosperity = 84211599;
            public const int Extravagance = 49238328;
            public const int Radiance = 86310763;
            public const int Imperm = 10045474;
            public const int Herald = 79606837;
            public const int Ntss = 80532587;
            public const int Borreload = 31833038;
            public const int Accesscode = 86066372;
            public const int Lyna = 9839945;
            public const int Mondo = 73898890;
            public const int LittleKnight = 29301450;
            public const int Linkuriboh = 41999284;
            public const int Gardna = 2220237;
            public const int Anima = 94259633;
            public const int ChaosAngel = 22850702;
            public const int Typhon = 93039339;
        }

        public VoicelessExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, CardId.Sauravis);
            AddExecutor(ExecutorType.Activate, CardId.Ash, DefaultAshBlossomAndJoyousSpring);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, DefaultMaxxC);
            AddExecutor(ExecutorType.Activate, CardId.Imperm, DefaultInfiniteImpermanence);
            AddExecutor(ExecutorType.Activate, CardId.Veiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.Guardian, () => ActivateDescription != Util.GetStringId(CardId.Guardian, 1) || Duel.LastChainPlayer == 1);
            AddExecutor(ExecutorType.Activate, CardId.Radiance, RadianceEffect);
            AddExecutor(ExecutorType.Activate, CardId.Sage);
            AddExecutor(ExecutorType.Activate, CardId.Extravagance, () => !Bot.HasInHand(CardId.Prosperity) && Bot.Deck.Count > 2);
            AddExecutor(ExecutorType.Activate, CardId.Prosperity, () => Bot.Deck.Count > 3);
            AddExecutor(ExecutorType.Activate, CardId.Mondo, () => Duel.Player == 1 || HasEnemyMonsterEffectTarget());
            AddExecutor(ExecutorType.Activate, CardId.ChaosAngel, HasEnemyMonsterEffectTarget);
            AddExecutor(ExecutorType.Activate, CardId.LittleKnight, () => ActivateDescription == Util.GetStringId(CardId.LittleKnight, 1)
                ? Duel.LastChainPlayer == 1 && Enemy.GetFaceupMonsters().Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                : HasEnemyMonsterEffectTarget());
            AddExecutor(ExecutorType.Activate, CardId.Lyna);
            AddExecutor(ExecutorType.Activate, CardId.Anima);
            AddExecutor(ExecutorType.Activate, CardId.Linkuriboh, () => Card.Location == CardLocation.MonsterZone);
            AddExecutor(ExecutorType.Activate, CardId.Borreload, DefaultBorreloadDragonEffect);
            AddExecutor(ExecutorType.Activate, CardId.Accesscode, () => !Card.IsDisabled() &&
                (ActivateDescription != Util.GetStringId(CardId.Accesscode, 1) || Enemy.GetFieldCount() > 0 &&
                    Bot.Graveyard.Any(c => c.HasType(CardType.Link) && ((c.Data?.Attribute ?? c.Attribute) & _banishedAttributes) == 0)));
            AddExecutor(ExecutorType.Activate, CardId.Typhon, () => Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Activate, CardId.Preparation);
            AddExecutor(ExecutorType.Summon, CardId.Lo);
            AddExecutor(ExecutorType.Activate, CardId.Lo);
            AddExecutor(ExecutorType.Activate, CardId.Barrier, () => Card.IsFaceup() && Card.Location == CardLocation.SpellZone || !Bot.HasInSpellZone(CardId.Barrier, faceUp: true));
            AddExecutor(ExecutorType.Summon, CardId.Diviner);
            AddExecutor(ExecutorType.Activate, CardId.Diviner);
            AddExecutor(ExecutorType.Activate, CardId.Trias, () => Bot.HasInMonstersZone(CardId.Diviner, faceUp: true));
            AddExecutor(ExecutorType.Activate, CardId.Ntss, HasEnemyMonsterEffectTarget);
            AddExecutor(ExecutorType.Activate, CardId.Herald);
            AddExecutor(ExecutorType.Activate, CardId.Blessing, BlessingEffect);
            AddExecutor(ExecutorType.Activate, CardId.Saffira, () => Card.Location == CardLocation.Hand || CanRitual());
            AddExecutor(ExecutorType.Activate, CardId.Prayer, () => Card.Location == CardLocation.Grave || CanRitual());
            AddExecutor(ExecutorType.SpSummon, CardId.Sage, () => Bot.Graveyard.Count(c => c.IsSpell()) >= 2 && Bot.HasInGraveyard(CardId.Prayer));
            AddExecutor(ExecutorType.SpSummon, CardId.ChaosAngel, () => !HasGuardian && HasEnemyMonsterEffectTarget());
            AddExecutor(ExecutorType.SpSummon, CardId.Anima, () =>
            {
                ClientCard material = Bot.GetFaceupMonsters().FirstOrDefault(c => c.Level == 1 && CanUseAsMaterial(c));
                if (material == null)
                    return false;
                int zones = Util.GetBotAvailZonesFromExtraDeck(material, CardType.Link);
                foreach (int zone in new[] { 5, 6 })
                {
                    ClientCard target = Enemy.MonsterZone[zone == 5 ? 3 : 1];
                    if ((zones & (1 << zone)) == 0 || target == null || !DefaultFaceUpAndCanBeMonsterTarget(target))
                        continue;
                    AI.SelectMaterials(new[] { material });
                    AI.SelectPlace(1 << zone);
                    return true;
                }
                return false;
            });
            AddExecutor(ExecutorType.SpSummon, CardId.Mondo, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Accesscode, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Borreload, () => DefaultBorrelFallbackSummon(CanUseAsMaterial));
            AddExecutor(ExecutorType.SpSummon, CardId.Lyna, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.LittleKnight, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Linkuriboh, () => !HasGuardian && !Duel.MainPhase.CanBattlePhase &&
                Bot.GetMonsterCount() == 1 && Bot.GetFaceupMonsters().Any(c => c.Level == 1 && CanUseAsMaterial(c)));
            AddExecutor(ExecutorType.SpSummon, CardId.Gardna, () => !HasGuardian && Bot.GetMonsterCount() == 1 &&
                Bot.HasInMonstersZone(CardId.Linkuriboh) && Util.GetBestAttack(Enemy) >= Bot.LifePoints);
            // 提·丰叠放后本回合不能再召唤，留到仪式和连接路线都走完再考虑。
            AddExecutor(ExecutorType.SpSummon, CardId.Typhon, () => !HasGuardian && Enemy.GetMonsterCount() > 0 &&
                Util.GetBestAttack(Bot) < 2900 && Util.GetBestPower(Enemy) >= Util.GetBestAttack(Bot));
            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        private bool CanRitual()
        {
            if (!HasGuardian)
                return true;

            // 追加仪式时，手里唯一的仪式怪兽是召唤对象，不能同时算作解放素材。
            return Bot.HasInHand(CardId.Lo) || Bot.HasInMonstersZone(CardId.Trias) ||
                Bot.GetFaceupMonsters().Count(c => c.IsCode(CardId.Lo)) > (_loRevivalUsed ? 1 : 0) ||
                Bot.Hand.Any(c => c.IsCode(CardId.Sage, CardId.Trias)) ||
                Bot.Hand.Count(c => c.HasType(CardType.Ritual) && c.IsMonster()) >= 2;
        }

        private bool BlessingEffect()
        {
            if (Card.Location == CardLocation.Hand)
                return !Bot.HasInSpellZone(CardId.Blessing);
            if (ActivateDescription == Util.GetStringId(CardId.Blessing, 1))
            {
                AI.SelectCard(CardId.Saffira, CardId.Lo, CardId.Guardian, CardId.Prayer, CardId.Radiance, CardId.Barrier, CardId.Sage);
                return true;
            }
            return CanRitual();
        }

        private int _banishedAttributes;
        private bool _loRevivalUsed;

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _banishedAttributes = 0;
            _loRevivalUsed = false;
        }

        public override void OnChaining(int player, ClientCard card)
        {
            base.OnChaining(player, card);
            if (player == 0 && card != null && card.IsCode(CardId.Lo) && card.Location == CardLocation.Grave)
                _loRevivalUsed = true;
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
            ClientCard source = Duel.GetCurrentChainCard();
            if (card != null && previousControler == 0 && currentLocation == (int)CardLocation.Removed &&
                source != null && source.Controller == 0 && source.IsCode(CardId.Accesscode))
                _banishedAttributes |= card.Data?.Attribute ?? card.Attribute;
        }

        private bool HasGuardian => Bot.HasInMonstersZone(CardId.Guardian, notDisabled: true, faceUp: true);

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (cardId == CardId.Lo && positions.Contains(CardPosition.FaceUpDefence))
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }

        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            if (attacker.IsCode(CardId.Borreload))
            {
                ClientCard target = defenders.Where(c => DefaultCanTakeWithBorreload(attacker, c))
                    .OrderByDescending(c => c.Attack).FirstOrDefault();
                if (target != null)
                    return AI.Attack(attacker, target);
            }
            return base.OnSelectAttackTarget(attacker, defenders);
        }

        private bool CanUseAsMaterial(ClientCard card)
        {
            return card.IsDisabled() || !card.IsCode(CardId.Guardian, CardId.ChaosAngel, CardId.Accesscode, CardId.Borreload,
                CardId.Mondo, CardId.LittleKnight, CardId.Typhon) && !(card.IsCode(CardId.Lo) && HasGuardian);
        }

        private bool LinkSummon()
        {
            bool accesscode = Card.IsCode(CardId.Accesscode);
            if (accesscode && (!Duel.MainPhase.CanBattlePhase || Enemy.GetFieldCount() == 0) ||
                Card.IsCode(CardId.Lyna) && !Enemy.Graveyard.Any(c => c.HasAttribute(CardAttribute.Light) && c.IsCanRevive()) ||
                Card.IsCode(CardId.LittleKnight) && Bot.HasInMonstersZone(CardId.LittleKnight))
                return false;
            var groups = Util.GetLinkMaterials(Bot.GetFaceupMonsters(), accesscode ? 4 : 2, 2, materialFilter: CanUseAsMaterial);
            if (Card.IsCode(CardId.Mondo))
                groups.RemoveAll(g => !g.Any(c => c.HasType(CardType.Ritual)));
            else if (Card.IsCode(CardId.Lyna))
                groups.RemoveAll(g => !g.Any(c => c.HasAttribute(CardAttribute.Light)));
            else
                groups.RemoveAll(g => !g.All(c => c.HasType(CardType.Effect)) ||
                    (accesscode ? !g.Any(c => c.HasType(CardType.Link)) : Duel.MainPhase.CanBattlePhase && !g.Any(c => c.IsExtraCard())));
            var materials = groups.OrderBy(g => g.Sum(c => c.Attack)).FirstOrDefault();
            if (materials == null || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private bool HasEnemyMonsterEffectTarget()
        {
            return Enemy.GetMonsters().Concat(Enemy.GetSpells()).Any(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget());
        }

        private bool RadianceEffect()
        {
            if (Card.IsFacedown())
                return Duel.Player == 0 || Enemy.GetMonsterCount() > 0 || DefaultOnBecomeTarget();
            if (ActivateDescription == Util.GetStringId(CardId.Radiance, 1))
                return Enemy.GetMonsterCount() > 0 || DefaultOnBecomeTarget();
            if (!Bot.HasInMonstersZone(CardId.Lo, faceUp: true))
                return true;
            // 理已经在场时，等仪式卡进墓再换资源，避免连锁萨菲拉洗回手里的始龙。
            return Duel.Player == 0 && Duel.CurrentChain.Count == 0 && !Bot.HasInHand(CardId.Saffira) &&
                Bot.Graveyard.Any(c => c.IsCode(CardId.Prayer, CardId.Guardian, CardId.Sauravis));
        }

        public override int OnSelectOption(IList<int> options)
        {
            foreach (int pot in new[] { CardId.Extravagance, CardId.Prosperity })
            {
                int six = options.IndexOf(Util.GetStringId(pot, 1));
                if (six >= 0)
                    return six;
            }
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Mondo) && options.Contains(1152))
                return options.IndexOf(1152);
            if (options.Contains(1152) && info != null && info.ActivatePlayer == 0 && info.IsActivateCode(CardId.Radiance))
                return options.IndexOf(Bot.HasInMonstersZone(CardId.Lo) ? 1190 : 1152);
            return base.OnSelectOption(options);
        }

        public override IList<ClientCard> OnSelectRitualTribute(IList<ClientCard> cards, IList<ClientCard> mandatoryCards,
            int sum, int min, int max, bool exactEqual)
        {
            ClientCard cost = cards.Where(c => c.IsCode(CardId.Lo) || c.Level >= sum && !c.IsCode(CardId.Guardian))
                .OrderByDescending(c => c.IsCode(CardId.Lo)).ThenByDescending(c => c.Location == CardLocation.MonsterZone).FirstOrDefault();
            if (cost != null && !exactEqual && mandatoryCards.Count == 0 && (cost.OpParam1 >= sum || cost.OpParam2 >= sum))
                return new[] { cost };
            return null;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard source = Duel.GetCurrentChainCard();
            if (source != null && source.Controller == 0)
            {
                if (source.IsCode(CardId.Prosperity) && hint == HintMsg.Remove)
                {
                    // 先除外重复卡和低频连接怪兽，保留神巫需要的两种送墓目标。
                    int[] expendable = { CardId.Gardna, CardId.Borreload, CardId.Linkuriboh, CardId.Lyna, CardId.Anima };
                    return cards.OrderBy(c => c.IsCode(CardId.Herald, CardId.Ntss))
                        .ThenByDescending(c => cards.First(x => x.Id == c.Id) != c)
                        .ThenByDescending(c => c.IsCode(expendable)).Take(min).ToList();
                }
                if (source.IsCode(CardId.Accesscode) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Grave).Take(min).ToList();
                if (source.IsCode(CardId.Accesscode) && hint == HintMsg.Target)
                    return cards.OrderByDescending(c => c.LinkCount).Take(min).ToList();
                if (source.IsCode(CardId.Lyna) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Mondo) && (hint == HintMsg.ToDeck || hint == HintMsg.Target))
                    return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c == Util.GetBestEnemyCard(false, true))
                        .ThenBy(c => c.IsCode(CardId.Guardian) == (hint == HintMsg.ToDeck)).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.LittleKnight, CardId.ChaosAngel) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.Controller == 1).ThenByDescending(c => c == Util.GetBestEnemyCard(false, true))
                        .ThenByDescending(c => c == source).ThenByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Ntss) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c.Controller).ThenByDescending(c => c == Util.GetBestEnemyCard(false, true))
                        .ThenByDescending(c => c.Attack).Take(min).ToList();
                if (source.IsCode(CardId.Trias) && hint == HintMsg.Release)
                    return cards.OrderByDescending(c => c.IsCode(CardId.Diviner)).Take(min).ToList();
                if (source.IsCode(CardId.Radiance) && hint == HintMsg.Destroy)
                    return cards.OrderByDescending(c => c == Util.GetBestEnemyCard(false, true)).ThenByDescending(c => c.Attack).Take(max).ToList();
            }
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info == null || info.ActivatePlayer != 0)
                return base.OnSelectCard(cards, min, max, hint, cancelable);

            int preferred = 0;
            // SelectSubGroup 逐张询问解放素材，不经过 OnSelectRitualTribute。
            if (info.IsActivateCode(CardId.Prayer, CardId.Saffira, CardId.Blessing) && hint == HintMsg.Release)
            {
                return cards.OrderBy(c => c.Location == CardLocation.MonsterZone && c.IsCode(CardId.Guardian))
                    .ThenBy(c => _loRevivalUsed && c.Location == CardLocation.MonsterZone && c.IsCode(CardId.Lo) &&
                        Bot.GetFaceupMonsters().Count(m => m.IsCode(CardId.Lo)) == 1)
                    .ThenByDescending(c => c.IsCode(CardId.Lo))
                    .ThenByDescending(c => c.Level >= 7)
                    .ThenByDescending(c => c.IsCode(CardId.Trias, CardId.Sage))
                    .ThenByDescending(c => c.Level).Take(min).ToList();
            }
            if (info.IsActivateCode(CardId.Prosperity) && hint == HintMsg.AddToHand)
            {
                int[] priority = { Bot.HasInHandOrHasInMonstersZone(CardId.Lo) ? 0 : CardId.Diviner,
                    Bot.HasInHand(CardId.Saffira) ? CardId.Lo : CardId.Saffira, CardId.Barrier, CardId.Preparation,
                    CardId.Lo, CardId.Prayer, CardId.Guardian, CardId.Imperm, CardId.Ash };
                return priority.Select(id => cards.FirstOrDefault(c => c.IsCode(id))).Where(c => c != null)
                    .Concat(cards).Distinct().Take(min).ToList();
            }
            if (info.IsActivateCode(CardId.Typhon) && hint == HintMsg.ReturnToHand ||
                info.IsActivateCode(CardId.Accesscode) && hint == HintMsg.Destroy)
                return cards.OrderByDescending(c => c.Controller).ThenByDescending(c => c.Attack).Take(min).ToList();
            if (info.IsActivateCode(CardId.Lo) && hint == HintMsg.ToField)
                preferred = !Bot.HasInHandOrInSpellZone(CardId.Barrier) ? CardId.Barrier : Bot.HasInHandOrInSpellZone(CardId.Radiance) ? CardId.Blessing : CardId.Radiance;
            if (info.IsActivateCode(CardId.Diviner) && hint == HintMsg.ToGrave)
            {
                bool needLo = !Bot.HasInMonstersZone(CardId.Lo) && Bot.HasInDeck(CardId.Lo);
                bool destroy = HasEnemyMonsterEffectTarget();
                return cards.OrderByDescending(c => needLo && c.IsCode(CardId.Trias))
                    .ThenByDescending(c => destroy && c.IsCode(CardId.Ntss))
                    .ThenByDescending(c => c.IsCode(CardId.Herald)).ThenByDescending(c => c.IsCode(CardId.Trias))
                    .ThenByDescending(c => c.IsCode(CardId.Lo)).Take(min).ToList();
            }
            if (info.IsActivateCode(CardId.Diviner) && hint == HintMsg.SpSummon)
                preferred = CardId.Lo;
            if (info.IsActivateCode(CardId.Barrier) && hint == HintMsg.AddToHand)
                preferred = !Bot.HasInHandOrHasInMonstersZone(CardId.Lo) && !Bot.HasInHand(CardId.Diviner) && !Bot.HasInGraveyard(CardId.Lo)
                    ? CardId.Lo : !Bot.HasInHand(CardId.Saffira) && !Bot.HasInMonstersZone(CardId.Guardian) ? CardId.Saffira :
                    Bot.HasInHand(CardId.Guardian) && !Bot.HasInHand(CardId.Prayer) ? CardId.Prayer : CardId.Radiance;
            if (info.IsActivateCode(CardId.Guardian) && hint == HintMsg.AddToHand)
                preferred = !Bot.HasInMonstersZoneOrInGraveyard(CardId.Lo) ? CardId.Lo : Bot.HasInHand(CardId.Sauravis) ? CardId.Sage : CardId.Sauravis;
            if (info.IsActivateCode(CardId.Saffira, CardId.Preparation, CardId.Herald) && hint == HintMsg.AddToHand)
                preferred = Bot.HasInHandOrHasInMonstersZone(CardId.Guardian) && !Bot.HasInHand(CardId.Sauravis) ? CardId.Sauravis : CardId.Guardian;
            if (info.IsActivateCode(CardId.Prayer, CardId.Saffira, CardId.Blessing, CardId.Sage) && hint == HintMsg.SpSummon)
                preferred = Bot.HasInMonstersZone(CardId.Guardian) ? CardId.Sauravis : CardId.Guardian;
            if (info.IsActivateCode(CardId.Radiance))
            {
                if (hint == HintMsg.ToDeck)
                    return cards.OrderByDescending(c => c.Location == CardLocation.Grave).Take(min).ToList();
                if (hint == HintMsg.OperateCard)
                    preferred = Bot.HasInMonstersZone(CardId.Lo) ? CardId.Saffira : CardId.Lo;
            }
            if (preferred != 0)
                return cards.OrderByDescending(c => c.IsCode(preferred)).ThenByDescending(c => c.IsCode(CardId.Guardian, CardId.Barrier, CardId.Saffira)).Take(min).ToList();
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }
    }
}
