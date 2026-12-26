using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    [Deck("CatSynchro", "AI_CatSynchro")]
    class CatSynchroExecutor : Classic506Executor
    {
        private const int DarkArmed = 65192027;
        private const int Magician = 95621257;
        private const int Spy = 24317029;
        private const int Guard = 37101832;
        private const int Monk = 423585;
        private const int Cat = 14878871;
        private const int Airbellum = 90508760;
        private const int Gale = 2009101;
        private const int Panther = 43237273;
        private const int Otter = 87685879;
        private const int Breeze = 89258906;
        private const int Vayu = 72714392;
        private const int Mind = 37520316;
        private const int Trunade = 42703248;
        private const int Wave = 60682203;
        private const int Avarice = 67169062;
        private const int Sarcophagus = 75500286;
        private const int Reborn = 83764718;
        private const int Brain = 87910978;
        private const int Book = 14087893;
        private const int Compulsory = 94192409;
        private const int Fortress = 79229522;
        private const int MistWurm = 27315304;
        private const int Colossal = 23693634;
        private const int Archfiend = 70780151;
        private const int DarkEnd = 88643579;
        private const int Stardust = 44508094;
        private const int Bomber = 32646477;
        private const int Rose = 73580471;
        private const int Arcanite = 31924889;
        private const int Goyo = 7391448;
        private const int Brionac = 50321796;
        private const int Beast = 33198837;
        private const int Catastor = 26593852;

        private bool _catUsed;
        private bool _waveResolved;
        private bool CatReady => (!UseNerfedCardEffects || !_catUsed) &&
            Bot.GetCardCountInDeck(new[] { Airbellum, Panther, Otter }) >= 2 &&
            (Bot.HasInDeck(Airbellum) || Bot.GetFaceupMonsters().Any(c => c.IsTuner() && (c.Level == 3 || c.Level == 4)));
        private bool CanSummonCat => CatReady && Bot.GetMonsterCountWithoutExtraMonster() <= 3;
        private bool CanAttack => !Util.IsTurn1OrMain2();
        private int SpellCount => Bot.Hand.Count(c => c.IsSpell());
        // 通召僧后还得有两格给猫的两只兽。只有一格时改拉炎狱魔术师做八星。
        private bool MonkReady => SpellCount > 0 && Bot.GetMonsterCountWithoutExtraMonster() <= 3 &&
            (Bot.HasInDeck(Magician) || Bot.GetMonsterCountWithoutExtraMonster() <= 2 && CatReady && Bot.HasInDeck(Cat));

        public CatSynchroExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, Gorz);
            AddExecutor(ExecutorType.Activate, Stardust, DefaultStardustDragonEffect);
            AddExecutor(ExecutorType.Activate, Beast, () => Duel.LastChainPlayer == 1 && Bot.Deck.Count > 2);
            AddExecutor(ExecutorType.Activate, Archfiend, () => Duel.LastChainPlayer == 1 && Bot.LifePoints > 1000);
            AddExecutor(ExecutorType.Activate, Colossal, () => { AI.SelectCard(Card); return true; });
            AddExecutor(ExecutorType.Activate, Goyo);
            AddExecutor(ExecutorType.Activate, Rose, () => ActivateDescription != Util.GetStringId(Rose, 1) && ShouldClear(Bot.GetFieldCount() - 1));
            RegisterDefensiveTraps();
            AddExecutor(ExecutorType.Activate, Compulsory, Disrupt);
            AddExecutor(ExecutorType.Activate, Book, Disrupt);

            AddExecutor(ExecutorType.Activate, Wave, ColdWave);
            AddExecutor(ExecutorType.Activate, HeavyStorm, () => DefaultHeavyStorm() && (!LastMonkCost() || Enemy.GetSpellCount() >= 3));
            AddExecutor(ExecutorType.Activate, Trunade, () => Enemy.GetSpellCount() > 0 && CanAttack && !LastMonkCost() && CanPush());
            AddExecutor(ExecutorType.Activate, Typhoon, () => (Duel.Player == 1 || !LastMonkCost()) && DefaultMysticalSpaceTyphoon());
            AddExecutor(ExecutorType.SpSummon, CyberDragon);
            AddExecutor(ExecutorType.SpSummon, Fortress, FortressSummon);
            AddExecutor(ExecutorType.SpSummon, DarkArmed);
            AddExecutor(ExecutorType.Activate, DarkArmed, Removal);
            AddExecutor(ExecutorType.Activate, Arcanite, Removal);
            AddExecutor(ExecutorType.Activate, DarkEnd, Removal);
            AddExecutor(ExecutorType.Activate, Gale, Weaken);
            AddExecutor(ExecutorType.Activate, Otter, Weaken);
            AddExecutor(ExecutorType.Activate, Brionac, DefaultBrionacEffect);
            AddExecutor(ExecutorType.Activate, Bomber, Launch);
            AddExecutor(ExecutorType.Repos, Spy, () => Card.IsFacedown());
            AddExecutor(ExecutorType.Repos, Guard, () => Card.IsFacedown() && Enemy.GetMonsterCount() > 0);
            AddExecutor(ExecutorType.Activate, Monk, MonkEffect);
            AddExecutor(ExecutorType.Activate, Cat, CatEffect);
            AddExecutor(ExecutorType.Activate, Avarice, Recycle);
            AddExecutor(ExecutorType.Repos, () => Card.IsFacedown() && (CanTune(Card) || CanTuneWithHand(Card) ||
                Card.IsCode(Cat) && CatReady || Card.IsCode(Monk) && SpellCount > 0));
            AddExecutor(ExecutorType.MonsterSet, Spy, () => Duel.Turn == 1);
            AddExecutor(ExecutorType.MonsterSet, Sangan, () => Duel.Turn == 1 && !Bot.HasInHand(Cat));
            AddExecutor(ExecutorType.Activate, Mind, TakeControl);
            AddExecutor(ExecutorType.Activate, Brain, TakeControl);
            AddExecutor(ExecutorType.Summon, Cat, () => CanSummonCat && !IsSanganRestricted(Card) &&
                (Bot.GetFaceupMonsters().Count(c => !c.IsTuner() && c.Level == 4) >= 2 ||
                UseNerfedCardEffects && Enemy.GetMonsterCount() <= 1 && Enemy.GetSpellCount() == 0 && SpellCount <= 1 && Bot.HasInDeck(Panther)));
            AddExecutor(ExecutorType.Summon, Monk, () => MonkReady && !IsSanganRestricted(Card));
            AddExecutor(ExecutorType.Summon, Cat, () => CanSummonCat && !IsSanganRestricted(Card));
            AddExecutor(ExecutorType.SpSummon, MistWurm, () => Enemy.GetFieldCount() >= 2 && Synchro());
            AddExecutor(ExecutorType.SpSummon, Arcanite, () => (Enemy.GetMonsterCount() + (_waveResolved ? 0 : Enemy.GetSpellCount()) >= 2 ||
                Enemy.GetMonsters().Any(c => c.IsFacedown() || c.GetDefensePower() >= 2500 || c.IsMonsterDangerous() || c.IsMonsterInvincible())) && Synchro());
            AddExecutor(ExecutorType.SpSummon, Rose, () => Enemy.GetMonsterCount() >= 3 && Synchro());
            AddExecutor(ExecutorType.SpSummon, DarkEnd, () => Util.GetBestPower(Enemy) >= 2500 && Synchro());
            AddExecutor(ExecutorType.SpSummon, Goyo, () => CanAttack && Util.GetBestPower(Enemy) < 2800 &&
                Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack >= 1600) && Synchro());
            AddExecutor(ExecutorType.SpSummon, Brionac, () => GetBrionacTargets(Card).Any() && Bot.Hand.Count > 0 && Synchro());
            AddExecutor(ExecutorType.SpSummon, Catastor, () => DefaultHasCatastorTarget(2200) && Synchro());
            foreach (int id in new[] { Beast, Goyo, Bomber, Stardust, Colossal, Archfiend, Catastor, Brionac, Arcanite, MistWurm, Rose, DarkEnd })
                AddExecutor(ExecutorType.SpSummon, id, Synchro);
            AddExecutor(ExecutorType.Summon, () => Card.Level <= 4 && CanTune(Card) && !IsSanganRestricted(Card));
            AddExecutor(ExecutorType.Activate, Reborn, Revive);
            AddExecutor(ExecutorType.Activate, Sarcophagus, Search);
            AddExecutor(ExecutorType.Activate, Book, () => Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 &&
                Bot.GetMonsterCount() > 0 && !LastMonkCost() && DefaultBookOfMoon());
            AddExecutor(ExecutorType.Summon, Airbellum, () => CanAttack && Enemy.GetMonsterCount() == 0 && Enemy.Hand.Count > 0);
            AddExecutor(ExecutorType.MonsterSet, Spy);
            AddExecutor(ExecutorType.MonsterSet, Sangan);
            AddExecutor(ExecutorType.MonsterSet, Guard);
            AddExecutor(ExecutorType.Summon, Gale, () => CanAttack && Util.GetBestPower(Enemy) < 2600);
            AddExecutor(ExecutorType.Summon, () => Card.Level <= 4 && Card.Attack >= 1000 && CanAttack && Card.Attack > Util.GetBestPower(Enemy));
            AddExecutor(ExecutorType.MonsterSet, () => Card.Level <= 4 && !Card.IsCode(Cat, Monk) &&
                Bot.GetMonsterCount() == 0 && !Bot.HasInHand(Gorz));
            AddExecutor(ExecutorType.Repos, () => Card.IsFaceup() && (!Card.IsCode(Monk) || CanAttack && Enemy.GetMonsterCount() == 0) &&
                (Card.IsCode(Arcanite) && Card.Attack <= 400 && Duel.Phase == DuelPhase.Main2 ? Card.IsAttack() : DefaultMonsterRepos()));
            AddExecutor(ExecutorType.Repos, () => Card.IsFacedown() && CanAttack && Card.Attack > Util.GetBestPower(Enemy) && !Card.IsCode(Guard));
            AddExecutor(ExecutorType.SpellSet, () => SetBackrow() && !(Card.IsSpell() && LastMonkCost()));
        }

        public override bool OnSelectHand()
        {
            // 后手可以利用对方的怪兽做同调素材，也能在寒波保护下立即进入战斗。
            return false;
        }

        public override void OnNewTurn()
        {
            base.OnNewTurn();
            _catUsed = false;
            _waveResolved = false;
        }

        public override void OnChainSolved(int chainIndex)
        {
            base.OnChainSolved(chainIndex);
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.IsActivateCode(Wave) && !Duel.IsCurrentSolvingChainNegated())
                _waveResolved = true;
        }

        private bool LastMonkCost()
        {
            return Card.Location == CardLocation.Hand && SpellCount == 1 && MonkReady &&
                Duel.MainPhase.SummonableCards.Any(c => c.IsCode(Monk) && !IsSanganRestricted(c));
        }

        private bool Disrupt()
        {
            if (Duel.LastChainPlayer == 0 || Util.HasChainedTrap(0))
                return false;
            ClientCard source = Duel.GetCurrentChainCard();
            if (Card.IsCode(Book) && source != null && source.IsCode(_CardId.EffectVeiler, _CardId.InfiniteImpermanence))
            {
                ClientCard monk = Bot.GetFaceupMonsters().FirstOrDefault(c => c.IsCode(Monk) && Util.IsChainTarget(c) && Duel.CurrentChain.Contains(c));
                if (monk != null)
                {
                    AI.SelectCard(monk);
                    return true;
                }
            }
            if (Card.IsCode(Compulsory) && DefaultCompulsoryEvacuationDevice())
                return true;
            if (Duel.Player == 0)
                return false;
            ClientCard target = Enemy.BattlingMonster;
            if (target == null || !StopAttack())
            {
                if (!Card.IsCode(Book) || Enemy.GetFaceupMonsters().Count < 2)
                    return false;
                target = Enemy.GetFaceupMonsters().FirstOrDefault(c => c.IsTuner() && !c.HasType(CardType.Token));
            }
            if (target == null || target.IsShouldNotBeTarget() || target.IsShouldNotBeSpellTrapTarget() ||
                IsCardAlreadyHandledInCurrentChain(target) || Card.IsCode(Book) && target.HasType(CardType.Link | CardType.Token))
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool CanPush()
        {
            return Bot.GetFaceupMonsters().Any(c => c.IsCode(Bomber) && Enemy.LifePoints <= c.Level * 200 ||
                c.Attack >= 1600 && (Enemy.GetMonsterCount() == 0 || Enemy.GetMonsters().Any(m => m.IsFacedown() ||
                    !m.IsMonsterInvincible() && c.Attack >= m.GetDefensePower()))) ||
                Duel.MainPhase.ActivableCards.Any(c => c.IsCode(DarkArmed, Arcanite, DarkEnd) ||
                    c.IsCode(Cat) && CatReady && !c.IsDisabled() || c.IsCode(Monk) && SpellCount > 1 && !c.IsDisabled()) ||
                Duel.MainPhase.SummonableCards.Any(c => c.IsCode(Cat) && CanSummonCat && !IsSanganRestricted(c) ||
                    c.IsCode(Monk) && MonkReady && SpellCount > 1 && !IsSanganRestricted(c) ||
                    c.IsTuner() && (CanTune(c) || Bot.HasInMonstersZone(Spy) || c.IsCode(Airbellum) && Enemy.GetMonsterCount() == 0 && Enemy.Hand.Count > 0)) ||
                Duel.MainPhase.SpecialSummonableCards.Any(c => c.IsCode(DarkArmed, CyberDragon, Arcanite, DarkEnd, MistWurm));
        }

        // 旧版双轰炸机可以用抢来的四星替代第二只僧。精操本身不能兼作第一只僧的弃牌。
        private ClientCard GetBomberMaterial(IEnumerable<ClientCard> targets)
        {
            if (UseNerfedCardEffects || !CanAttack || SpellCount < 2 || Bot.GetMonsterCountWithoutExtraMonster() > 1 ||
                !Duel.MainPhase.SummonableCards.Any(c => c.IsCode(Monk)) || !Bot.HasInDeck(Cat) ||
                Bot.GetCardCountInDeck(Airbellum) < 2 || Bot.ExtraDeck.Count(c => c.IsCode(Bomber)) < 2)
                return null;
            return targets.FirstOrDefault(c => c.IsFaceup() && c.Level == 4 && !c.IsTuner() && !c.IsMonsterNotBeSynchroMaterial() &&
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget());
        }

        private bool ColdWave()
        {
            // 寒波只在主要阶段开始时可用。封锁后魔法仍可丢给召唤僧，但不能再用精神操作补素材或盖防御牌。
            if (!CanAttack || Enemy.GetSpellCount() == 0 || !CanPush() || LastMonkCost() && !Bot.HasInHand(Cat))
                return false;
            bool monk = Bot.HasInHand(Monk) && SpellCount > 1 && MonkReady;
            bool cat = CanSummonCat && (Bot.HasInHand(Cat) || monk && Bot.HasInDeck(Cat));
            if (Bot.HasInHand(HeavyStorm) && DefaultHeavyStorm() || Bot.HasInHand(Trunade) && !monk)
                return false;
            // 能用飓风开路时留精操做双机。没有清后场手段时，优先用寒波保护展开。
            if ((Bot.HasInHand(Trunade) || !Enemy.GetSpells().Any(c => c.IsFacedown())) &&
                Duel.MainPhase.ActivableCards.Any(c => c.IsCode(Mind) || c.IsCode(Brain) && Bot.LifePoints > 800) &&
                GetBomberMaterial(Enemy.GetMonsters()) != null)
                return false;
            if (Duel.MainPhase.ActivableCards.Any(c => c.IsCode(Avarice) || c.IsCode(Reborn) && (!cat || Bot.HasInGraveyard(Cat)) ||
                c.IsCode(Mind, Brain) && Enemy.GetFaceupMonsters().Any(m => (CanTune(m) || CanTuneWithHand(m)) && (!c.IsCode(Brain) || IsBrainControlTarget(m)))))
                return false;
            if (monk && !UseNerfedCardEffects && SpellCount == 2 && Enemy.GetMonsterCount() == 0 && Enemy.GetSpellCount() == 1)
                return false;
            if (Enemy.GetSpellCount() == 1 && (Bot.HasInHand(Typhoon) || Bot.GetSpellCount() > 0 || Bot.Hand.Any(c => c.IsTrap()) && !cat))
                return false;
            return true;
        }

        private bool MonkEffect()
        {
            if (ActivateDescription == Util.GetStringId(Monk, 0))
                return true;
            ClientCard cost = Bot.Hand.Where(c => c.IsSpell()).OrderBy(c => c.IsCode(Wave) ? 0 :
                c.IsCode(Avarice) && Bot.GetGraveyardMonsters().Count < 3 ? 1 :
                c.IsCode(Sarcophagus, Trunade, HeavyStorm, Mind) ? 2 : c.IsCode(Reborn) ? 5 : 3).FirstOrDefault();
            if (cost == null || Card.IsDisabled())
                return false;
            int target = Magician;
            if (CanSummonCat && Bot.HasInDeck(Cat))
            {
                bool doubleTune = SpellCount >= 2 && (SpellCount > 2 || !Bot.HasInHand(Reborn) || _waveResolved || !UseNerfedCardEffects) &&
                    Bot.HasInDeck(Monk) && Bot.GetCardCountInDeck(Airbellum) >= 2 &&
                    Bot.GetMonsterCountWithoutExtraMonster() <= 2 && !Bot.GetFaceupMonsters().Any(c => c != Card && !c.IsTuner() && c.Level == 4);
                target = doubleTune ? Monk : Cat;
                if (!doubleTune && UseNerfedCardEffects && !CanAttack && Bot.HasInDeck(Magician) && Bot.HasInExtra(Stardust) &&
                    !Bot.GetFaceupMonsters().Any(c => c != Card && c.Level == 4))
                    target = Magician;
            }
            else if (!Bot.HasInDeck(Magician))
                target = Bot.HasInDeck(Spy) ? Spy : Guard;
            if (!Bot.HasInDeck(target))
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool CatEffect()
        {
            if (Card.IsDisabled() || IsSanganRestricted(Card) || !CatReady)
                return false;
            int partners = Bot.GetFaceupMonsters().Count(c => c != Card && !c.IsTuner() && (c.Level == 4 || c.Level == 5));
            bool direct = !UseNerfedCardEffects && CanAttack && Enemy.GetMonsterCount() == 0 && Enemy.Hand.Count > 0;
            // 按卡号预选会一次匹配全部同名卡。需要一调整一非调整时，必须先选只有一张的非调整。
            if (Bot.GetCardCountInDeck(Airbellum) >= 2 && (partners >= 2 || direct || partners == 1 && CanAttack))
                AI.SelectCard(Airbellum);
            else if (Bot.HasInDeck(Otter) && (!CanAttack || !UseNerfedCardEffects && Util.GetBestPower(Enemy) >= 2800 ||
                DefaultHasCatastorTarget(2800) || !Bot.HasInDeck(Panther)))
                AI.SelectCard(Otter, Airbellum, Panther);
            else
                AI.SelectCard(Panther, Airbellum, Otter);
            _catUsed = true;
            return true;
        }

        private bool CanTune(ClientCard material)
        {
            List<ClientCard> field = Bot.GetFaceupMonsters();
            field.Add(material);
            return Bot.ExtraDeck.Any(c => c.HasType(CardType.Synchro) &&
                Groups(c, field).Any(g => g.Contains(material)));
        }

        private bool CanTuneWithHand(ClientCard material)
        {
            return Duel.MainPhase.SummonableCards.Any(h => h.Level <= 4 && h.IsTuner() != material.IsTuner() &&
                Bot.ExtraDeck.Any(s => s.HasType(CardType.Synchro) && s.Level == h.Level + material.Level &&
                    Groups(s, new List<ClientCard> { h, material }).Any()));
        }

        private IEnumerable<List<ClientCard>> Groups(ClientCard target, List<ClientCard> field)
        {
            return Util.GetSynchroMaterials(field, target.Level, 1, target.IsCode(MistWurm) ? 2 : 1,
                // 抢来的微风只能用于黑羽同调，大旆需要先被无效才能作为场上的同调素材。
                tunerFilter: c => !c.IsCode(Breeze) && (!c.IsCode(Vayu) || c.IsDisabled()) &&
                    (!(target.IsCode(Beast) || UseNerfedCardEffects && target.IsCode(Goyo)) || c.HasAttribute(CardAttribute.Earth)),
                nonTunerFilter: c => (!target.IsCode(Arcanite) || c.HasRace(CardRace.SpellCaster)) &&
                    (!target.IsCode(DarkEnd) || c.HasAttribute(CardAttribute.Dark)) &&
                    (!target.IsCode(Beast) || c.HasAttribute(CardAttribute.Earth)));
        }

        private bool ShouldClear(int remaining)
        {
            // 寒波下的后场不妨碍进攻。不能为了炸掉它们，把第二组同调素材一起清掉。
            int threats = Enemy.GetMonsterCount() + (_waveResolved ? 0 : Enemy.GetSpellCount());
            return threats > remaining && (threats >= 2 || Util.GetBestPower(Enemy) >= 2600);
        }

        private bool Synchro()
        {
            List<ClientCard> materials = Groups(Card, Bot.GetFaceupMonsters())
                .OrderByDescending(g => g.Count(c => c.Owner == 1))
                .ThenBy(g => g.Sum(c => c.IsAttack() ? c.Attack : 0)).FirstOrDefault();
            if (materials == null)
                return false;
            bool clear = Card.IsCode(Rose) && ShouldClear(Bot.GetFieldCount() - materials.Count);
            // 轰炸机用尽时也可以用精神操作抢来的怪兽做黑蔷薇龙，保留己方场面。
            if (Card.IsCode(Rose) && !clear && !materials.Any(c => c.Owner == 1))
                return false;
            if (!clear && materials.Any(c => c.Owner != 1 && c.Attack >= 2200 && c.Attack >= Card.Attack) &&
                !(Card.IsCode(MistWurm, DarkEnd, Arcanite) && Enemy.GetMonsterCount() >= 2))
                return false;
            if (CanAttack && Enemy.GetMonsterCount() == 0 && materials.All(c => c.Owner != 1))
            {
                // 旧版轰炸机可在战斗后连续解放，包括最后解放自身。双机直击加两次发射正好 8000。
                bool lethal = !UseNerfedCardEffects && Card.IsCode(Bomber) &&
                    (Bot.HasInMonstersZone(Bomber, faceUp: true) || Bot.GetFaceupMonsters().Count(c => c.Level == 4 && !c.IsTuner()) >= 2 ||
                    Enemy.LifePoints <= 4000);
                if (!lethal && (DefaultCanDealMoreDamageSeparately(materials) ||
                    !UseNerfedCardEffects && Enemy.Hand.Count > 0 && materials.Any(c => c.IsCode(Airbellum) && c.IsAttack() && !c.IsDisabled())))
                    return false;
            }
            AI.SelectMaterials(materials);
            return true;
        }

        private bool Launch()
        {
            if (Card.IsDisabled())
                return false;
            List<ClientCard> fuel = Bot.GetFaceupMonsters().Where(c => c.Level > 0 && !c.IsCode(Monk) && c.Owner != 1)
                .OrderBy(c => c == Card).ThenByDescending(c => c.Level).ToList();
            ClientCard target = fuel.FirstOrDefault(c => c.Level * 200 >= Enemy.LifePoints);
            if (target == null && !UseNerfedCardEffects && fuel.Sum(c => c.Level * 200) >= Enemy.LifePoints)
                target = fuel.FirstOrDefault();
            if (target == null && !UseNerfedCardEffects && Duel.Phase == DuelPhase.Main2)
                target = fuel.FirstOrDefault(c => c.IsCode(Sangan, Airbellum, Otter, Panther) || c.IsCode(Arcanite) && c.Attack <= 400);
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool FortressSummon()
        {
            List<ClientCard> machines = Enemy.GetFaceupMonsters().Where(c => c.HasRace(CardRace.Machine)).ToList();
            ClientCard cyber = Bot.GetFaceupMonsters().FirstOrDefault(c => c.CurrentCode == CyberDragon);
            if (machines.Count == 0 || cyber == null && !machines.Any(c => c.CurrentCode == CyberDragon))
                return false;
            if (cyber != null)
                machines.Add(cyber);
            if (machines.Count < 2)
                return false;
            AI.SelectMaterials(machines);
            return true;
        }

        private bool Removal()
        {
            if (Card.IsDisabled() || Card.IsCode(Arcanite) && ActivateDescription == Util.GetStringId(Arcanite, 0))
                return false;
            List<ClientCard> monsters = Enemy.GetMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            ClientCard target = Util.GetBestEnemyMonster(monsters);
            if (!Card.IsCode(DarkEnd))
            {
                ClientCard spell = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                    .OrderByDescending(c => c.IsFloodgate()).FirstOrDefault();
                if (target == null || spell != null && spell.IsFloodgate())
                    target = spell;
                if (Card.IsCode(Arcanite) && _waveResolved && target == spell && CanAttack)
                    return false;
            }
            if (target == null)
                return false;
            if (Card.IsCode(DarkArmed))
            {
                ClientCard cost = Bot.GetGraveyardMonsters().Where(c => c.HasAttribute(CardAttribute.Dark))
                    .OrderBy(c => c.IsCode(Monk, Gale)).ThenBy(c => c.Attack).FirstOrDefault();
                if (cost == null)
                    return false;
                AI.SelectCard(cost);
                AI.SelectNextCard(target);
            }
            else
                AI.SelectCard(target);
            return true;
        }

        private bool Weaken()
        {
            if (Card.IsDisabled() || IsSanganRestricted(Card))
                return false;
            ClientCard target = Enemy.GetFaceupMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                .OrderByDescending(c => c.GetDefensePower()).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool TakeControl()
        {
            bool brain = Card.IsCode(Brain);
            if (brain && Bot.LifePoints <= 800 || LastMonkCost())
                return false;
            List<ClientCard> targets = Enemy.GetMonsters().Where(c => brain ? IsBrainControlTarget(c) :
                !c.IsShouldNotBeTarget() && !c.IsShouldNotBeSpellTrapTarget()).OrderByDescending(c => c.Attack).ToList();
            // 用对方的三眼怪同调会让对方检索，即使它在场上被无效也一样。
            List<ClientCard> materials = targets.Where(c => c.IsFaceup() && !c.IsCode(Sangan)).ToList();
            ClientCard target = GetBomberMaterial(materials) ?? materials.FirstOrDefault(CanTune);
            if (target == null)
                target = materials.FirstOrDefault(CanTuneWithHand);
            if (target == null && Bot.GetMonsterCountWithoutExtraMonster() <= 2 && CanSummonCat &&
                Duel.MainPhase.SummonableCards.Any(c => c.IsCode(Cat) && !IsSanganRestricted(c)))
                target = materials.FirstOrDefault(c => !c.IsTuner() && c.Level >= 3 && c.Level <= 5 && !c.IsMonsterNotBeSynchroMaterial());
            if (target == null && !brain && Enemy.GetMonsterCount() == 1 && CanAttack &&
                (Bot.GetFaceupMonsters().Any(c => c.IsTuner()) || Duel.MainPhase.SummonableCards.Any(c => c.IsTuner())))
                target = targets.FirstOrDefault(c => c.IsFacedown());
            if (target == null && CanAttack)
            {
                int damage = Bot.GetFaceupMonsters().Where(c => c.IsAttack()).Sum(c => c.Attack);
                target = targets.FirstOrDefault(c => damage + (brain ? c.Attack : 0) >= Enemy.LifePoints ||
                    brain && c.Attack >= 1600 && (Enemy.GetMonsterCount() >= 2 || damage >= 1600));
            }
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool Revive()
        {
            if (CanSummonCat && Bot.HasInGraveyard(Cat))
                return DefaultMonsterReborn(new[] { Cat });
            if (SpellCount >= 2 && Bot.HasInGraveyard(Monk) && MonkReady)
                return DefaultMonsterReborn(new[] { Monk });
            List<ClientCard> available = Bot.GetGraveyardMonsters().Concat(Enemy.GetGraveyardMonsters())
                .Where(c => c.IsCanRevive()).OrderByDescending(c => c.IsCode(Gale, Sangan)).ThenByDescending(c => c.Attack).ToList();
            // 对方墓地可能有不能特殊召唤的怪兽，按优先级预选所有可配对素材，让服务器候选过滤。
            List<ClientCard> partners = available.Where(c => CanTune(c) || CanTuneWithHand(c) ||
                CanAttack && Enemy.GetMonsterCount() == 0 && Enemy.Hand.Count > 0 && c.IsCode(Airbellum)).ToList();
            int minimumAttack = !CanAttack ? 2400 : Enemy.GetMonsterCount() == 0 ? System.Math.Min(1800, Enemy.LifePoints) : 1800;
            if (partners.Count == 0 && !available.Any(c => c.Attack >= minimumAttack))
                return false;
            AI.SelectCard(partners.Concat(available.OrderByDescending(c => c.Attack)).Distinct().ToList());
            return true;
        }

        private bool Recycle()
        {
            List<ClientCard> cards = Bot.GetGraveyardMonsters().OrderByDescending(c => c.IsCode(Airbellum, Cat, Monk, Otter, Panther) && !Bot.HasInDeck(c.Id))
                .ThenByDescending(c => c.IsCode(Airbellum, Cat, Monk))
                .ThenByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.IsCode(Otter, Panther)).Take(5).ToList();
            if (cards.Count < 5)
                return false;
            AI.SelectCard(cards);
            return true;
        }

        private bool Search()
        {
            if (LastMonkCost())
                return false;
            if (SpellCount >= 2 && !Bot.HasInHand(Monk) && Bot.HasInDeck(Monk))
                AI.SelectCard(Monk);
            else if (CatReady && !Bot.HasInHand(Monk) && Bot.GetCardCountInDeck(Cat) >= 2)
                AI.SelectCard(Cat);
            else
                AI.SelectCard(Reborn, DarkArmed, HeavyStorm, Avarice);
            return true;
        }

        protected override IEnumerable<ClientCard> GetBrionacCosts()
        {
            return base.GetBrionacCosts().OrderByDescending(c => c.IsCode(Wave, Sarcophagus, Otter, Panther))
                .ThenBy(c => c.IsCode(Reborn, Monk, Cat, DarkArmed));
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 0 && chain.IsCode(Guard, MistWurm) && hint == HintMsg.ReturnToHand)
                return cards.OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.IsExtraCard())
                    .ThenByDescending(c => c.GetDefensePower()).Take(max).ToList();
            ChainInfo info = Duel.GetCurrentSolvingChainInfo();
            if (info != null && info.ActivatePlayer == 0 && min == 1 && max == 1)
            {
                if (info.IsActivateCode(Spy) && hint == HintMsg.SpSummon)
                    return cards.OrderByDescending(c => c.IsCode(Spy)).Take(1).ToList();
                if (info.IsActivateCode(Sangan) && hint == HintMsg.AddToHand)
                    return cards.OrderByDescending(c => c.IsCode(Monk) && SpellCount > 0 && Bot.HasInDeck(Cat, Magician))
                        .ThenByDescending(c => c.IsCode(Cat) && CatReady).ThenByDescending(c => c.IsCode(Gale))
                        .ThenByDescending(c => c.IsCode(Spy)).Take(1).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if ((cardId == Monk || cardId == Otter || (cardId == Spy || cardId == Guard) && (Duel.Player == 1 ||
                Duel.GetCurrentSolvingChainInfo()?.IsActivateCode(Monk) == true)) && positions.Contains(CardPosition.FaceUpDefence))
                return CardPosition.FaceUpDefence;
            if ((cardId == Airbellum || cardId == Arcanite) && Duel.Player == 0 && positions.Contains(CardPosition.FaceUpAttack))
                return CardPosition.FaceUpAttack;
            return base.OnSelectPosition(cardId, positions);
        }
    }
}
