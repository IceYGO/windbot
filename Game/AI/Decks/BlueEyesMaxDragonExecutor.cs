using YGOSharp.OCGWrapper.Enums;
using System.Collections.Generic;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI.Decks
{
    [Deck("BlueEyesMaxDragon", "AI_BlueEyesMaxDragon")]
    public class BlueEyesMaxDragonExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int BlueEyesWhiteDragon = 89631139;
            public const int BlueEyesAlternativeWhiteDragon = 38517737;
            public const int DeviritualTalismandra = 80701178;
            public const int ManguOfTheTenTousandHands = 95492061;
            public const int DevirrtualCandoll = 53303460;
            public const int AshBlossom = 14558127;
            public const int MaxxC = 23434538;
            public const int BlueEyesChaosMaxDragon = 55410871;

            public const int CreatureSwap= 31036355;
            public const int TheMelodyOfAwakeningDragon = 48800175;
            public const int UpstartGoblin = 70368879;
            public const int ChaosForm = 21082832;
            public const int AdvancedRitualArt = 46052429;
            public const int CalledByTheGrave = 24224830;
            public const int Scapegoat = 73915051;
            public const int InfiniteImpermanence = 10045474;
            public const int RecklessGreed = 37576645;

            public const int BorreloadDragon = 31833038;
            public const int BirrelswordDragon = 85289965;
            public const int SaryujaSkullDread = 74997493;
            public const int FirewallDragon = 5043010;
            public const int KnightmarePhoenix = 2857636;
            public const int KnightmareCerberus = 75452921;
            public const int KnightmareUnicorn = 38342335;
            public const int AkashicMagician = 28776350;
            public const int SecurityDragon = 99111753;
            public const int KnightmareGryphon = 65330383;
            public const int MissusRadiant = 3987233;            
            public const int LinkSpider = 98978921;
            public const int Linkuriboh = 41999284;

            public const int LockBird = 94145021;
            public const int Ghost = 59438930;


        }

        public BlueEyesMaxDragonExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            //counter
            AddExecutor(ExecutorType.Activate, CardId.AshBlossom, DefaultAshBlossomAndJoyousSpring);
            AddExecutor(ExecutorType.Activate, CardId.MaxxC, MaxxCeff);
            AddExecutor(ExecutorType.Activate, CardId.InfiniteImpermanence, DefaultInfiniteImpermanence);
            AddExecutor(ExecutorType.Activate, CardId.CalledByTheGrave, CalledByTheGraveeff);
            //first
            AddExecutor(ExecutorType.Activate, CardId.UpstartGoblin);           
            AddExecutor(ExecutorType.SpSummon, CardId.BlueEyesAlternativeWhiteDragon, BlueEyesAlternativeWhiteDragonsp);
            AddExecutor(ExecutorType.Activate, CardId.BlueEyesAlternativeWhiteDragon, BlueEyesAlternativeWhiteDragoneff);
            AddExecutor(ExecutorType.Activate, CardId.CreatureSwap, CreatureSwapeff);
            AddExecutor(ExecutorType.Activate, CardId.TheMelodyOfAwakeningDragon, TheMelodyOfAwakeningDragoneff);
            //summon
            AddExecutor(ExecutorType.Summon, CardId.ManguOfTheTenTousandHands);
            AddExecutor(ExecutorType.Activate, CardId.ManguOfTheTenTousandHands, TenTousandHandseff);
            AddExecutor(ExecutorType.Activate, CardId.DeviritualTalismandra, DeviritualCheck);
            AddExecutor(ExecutorType.Activate, CardId.DevirrtualCandoll, DeviritualCheck);
            //ritual summon
            AddExecutor(ExecutorType.Activate, CardId.AdvancedRitualArt);
            AddExecutor(ExecutorType.Activate, CardId.ChaosForm, ChaosFormeff);
            //sp summon
            AddExecutor(ExecutorType.SpSummon, CardId.SaryujaSkullDread, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.SaryujaSkullDread, SaryujaEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.KnightmarePhoenix, KnightmareEffAndSS);
            AddExecutor(ExecutorType.SpSummon, CardId.KnightmareCerberus, KnightmareEffAndSS);
            AddExecutor(ExecutorType.SpSummon, CardId.KnightmareUnicorn, KnightmareEffAndSS);
            AddExecutor(ExecutorType.SpSummon, CardId.AkashicMagician, LinkSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.SecurityDragon, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.KnightmarePhoenix, KnightmareEffAndSS);
            AddExecutor(ExecutorType.Activate, CardId.KnightmareCerberus, KnightmareEffAndSS);
            AddExecutor(ExecutorType.Activate, CardId.KnightmareUnicorn, KnightmareEffAndSS);
            AddExecutor(ExecutorType.Activate, CardId.SecurityDragon, BounceMonster);
            AddExecutor(ExecutorType.Activate, CardId.AkashicMagician, AkashicMagicianEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.MissusRadiant, MissusRadiantsp);
            AddExecutor(ExecutorType.Activate, CardId.MissusRadiant, MissusRadianteff);
            AddExecutor(ExecutorType.Activate, CardId.Linkuriboh, Linkuriboheff);
            AddExecutor(ExecutorType.SpSummon, CardId.Linkuriboh, Linkuribohsp);
            AddExecutor(ExecutorType.SpSummon, CardId.LinkSpider);
            AddExecutor(ExecutorType.SpSummon, CardId.BorreloadDragon, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.BorreloadDragon, DefaultBorreloadDragonEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.FirewallDragon, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.FirewallDragon, BounceMonster);
            AddExecutor(ExecutorType.SpSummon, CardId.KnightmareGryphon, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.KnightmareGryphon, KnightmareGryphonEffect);
            AddExecutor(ExecutorType.SpSummon, CardId.BirrelswordDragon, LinkSummon);
            AddExecutor(ExecutorType.Activate, CardId.BirrelswordDragon, BirrelswordDragoneff);
            //set
            AddExecutor(ExecutorType.Activate, CardId.TheMelodyOfAwakeningDragon, TheMelodyOfAwakeningDragoneffsecond);
            AddExecutor(ExecutorType.SpellSet, SpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
            //
            AddExecutor(ExecutorType.Activate, CardId.RecklessGreed, RecklessGreedeff);
            
            AddExecutor(ExecutorType.Activate, CardId.Scapegoat, Scapegoateff);
        }
        int Talismandra_count = 0;
        int Candoll_count = 0;
        bool Talismandra_used = false;
        bool Candoll_used = false;
        int RitualArt_count = 0;
        int ChaosForm_count = 0;
        int MaxDragon_count = 0;
        int TheMelody_count = 0;
        public override void OnNewTurn()
        {
            Talismandra_used = false;
            Candoll_used = false;
            base.OnNewTurn();
        }
        private void Count_check()
        {
            TheMelody_count = 0;
            Talismandra_count = 0;
            Candoll_count = 0;
            RitualArt_count = 0;
            ChaosForm_count = 0;
            MaxDragon_count = 0;
            foreach (ClientCard check in Bot.Hand)
            {
                if (check.IsCode(CardId.AdvancedRitualArt))
                    RitualArt_count++;
                if (check.IsCode(CardId.ChaosForm))
                    ChaosForm_count++;
                if (check.IsCode(CardId.DevirrtualCandoll))
                    Candoll_count++;
                if (check.IsCode(CardId.DeviritualTalismandra))
                    Talismandra_count++;
                if (check.IsCode(CardId.BlueEyesChaosMaxDragon))
                    MaxDragon_count++;
                if (check.IsCode(CardId.TheMelodyOfAwakeningDragon))
                    TheMelody_count++;
            }
        }        

        private bool MaxxCeff()
        {
            if (DefaultCheckWhetherCardIsNegated(Card)) return false;
            return Duel.Player == 1;
        }

        private bool CalledByTheGraveeff()
        {
            if(Duel.LastChainPlayer==1)
            {
                ClientCard lastCard = Util.GetLastChainCard();
                if (lastCard.IsCode(CardId.MaxxC))
                {
                    AI.SelectCard(CardId.MaxxC);
                    if(Util.ChainContainsCard(CardId.TheMelodyOfAwakeningDragon))
                        AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                    return UniqueFaceupSpell();
                }
                if (lastCard.IsCode(CardId.LockBird))
                {
                    AI.SelectCard(CardId.LockBird);
                    if (Util.ChainContainsCard(CardId.TheMelodyOfAwakeningDragon))
                        AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                    return UniqueFaceupSpell();
                }
                if (lastCard.IsCode(CardId.Ghost))
                {
                    AI.SelectCard(CardId.Ghost);
                    if (Util.ChainContainsCard(CardId.TheMelodyOfAwakeningDragon))
                        AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                    return UniqueFaceupSpell();
                }
                if (lastCard.IsCode(CardId.AshBlossom))
                {
                    AI.SelectCard(CardId.AshBlossom);
                    if (Util.ChainContainsCard(CardId.TheMelodyOfAwakeningDragon))
                        AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                    return UniqueFaceupSpell();
                }
            }
            return false;
        }
        private bool BlueEyesAlternativeWhiteDragonsp()
        {
            return Duel.Turn > 1;
        }

        private bool BlueEyesAlternativeWhiteDragoneff()
        {
            ClientCard target = Util.GetProblematicEnemyMonster(3000, true);
            if (target == null || target.IsShouldNotBeMonsterTarget())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool CreatureSwapeff()
        {
            if(Bot.HasInMonstersZone(CardId.BlueEyesChaosMaxDragon,true) && Duel.Phase==DuelPhase.Main1 &&
                (Bot.HasInMonstersZone(CardId.DeviritualTalismandra) || Bot.HasInMonstersZone(CardId.DevirrtualCandoll)))
            {
                AI.SelectCard(CardId.DevirrtualCandoll, CardId.DeviritualTalismandra);
                return true;
            }
            return false;
        }
        private bool TheMelodyOfAwakeningDragoneff()
        {
            Count_check();
            if(TheMelody_count>=2 && Bot.HasInDeck(CardId.BlueEyesChaosMaxDragon))
            {
                AI.SelectCard(CardId.TheMelodyOfAwakeningDragon);
                AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                return true;
            }
            if(Bot.HasInHand(CardId.BlueEyesWhiteDragon) && Bot.HasInDeck(CardId.BlueEyesChaosMaxDragon))
            {
                AI.SelectCard(CardId.BlueEyesWhiteDragon);
                AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                return true;
            }
            return false;
        }
        private bool TheMelodyOfAwakeningDragoneffsecond()
        {
            Count_check();
            if (RitualArtCanUse() && Bot.HasInDeck(CardId.BlueEyesChaosMaxDragon) &&
                !Bot.HasInHand(CardId.BlueEyesChaosMaxDragon) && Bot.Hand.Count>=3)
            {
                if(RitualArt_count>=2)
                {
                    foreach (ClientCard m in Bot.Hand)
                    {
                        if (m.IsCode(CardId.AdvancedRitualArt))
                        AI.SelectCard(m);
                    }
                }
                foreach(ClientCard m in Bot.Hand)
                {
                    if (!m.IsCode(CardId.AdvancedRitualArt))
                    AI.SelectCard(m);
                }
                AI.SelectNextCard(CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesAlternativeWhiteDragon);
                return true;
            }            
            return false;
        }
        private bool TenTousandHandseff()
        {
            Count_check();
            if(Talismandra_count>=2 && Bot.HasInDeck(CardId.BlueEyesChaosMaxDragon))
            {
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                return true;
            }
            if(Candoll_count>=2 || MaxDragon_count >= 2)
            {
                if(RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
                {
                    AI.SelectCard(CardId.AdvancedRitualArt);
                    return true;
                }
                if(ChaosFormCanUse() && Bot.HasInDeck(CardId.ChaosForm))
                {
                    AI.SelectCard(CardId.ChaosForm);
                    return true;
                }
            }            
            if(RitualArt_count+ChaosForm_count>=2)
            {
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                return true;
            }
            if(Candoll_count+Talismandra_count>1)
            {
                if (MaxDragon_count >= 1)
                {
                    if (RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
                    {
                        AI.SelectCard(CardId.AdvancedRitualArt);
                        return true;
                    }
                    if (ChaosFormCanUse() && Bot.HasInDeck(CardId.ChaosForm))
                    {
                        AI.SelectCard(CardId.ChaosForm);
                        return true;
                    }
                }
                if(Bot.HasInHand(CardId.AdvancedRitualArt) || Bot.HasInHand(CardId.ChaosForm))
                {
                    AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                    return true;
                }
            }
            if (ChaosForm_count >= 1)
            {
                if (RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
                {
                    AI.SelectCard(CardId.AdvancedRitualArt);
                    return true;
                }
                if (ChaosFormCanUse() && Bot.HasInDeck(CardId.ChaosForm))
                {
                    AI.SelectCard(CardId.ChaosForm);
                    return true;
                }
            }
            if (Talismandra_count>=1)
            {
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                return true;
            }
            if(MaxDragon_count>=1)
            {
                if (RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
                {
                    AI.SelectCard(CardId.AdvancedRitualArt);
                    return true;
                }
                if (ChaosFormCanUse() && Bot.HasInDeck(CardId.ChaosForm))
                {
                    AI.SelectCard(CardId.ChaosForm);
                    return true;
                }
            }            
            if (RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
            {
                AI.SelectCard(CardId.AdvancedRitualArt);                
            }
            if (ChaosFormCanUse() && Bot.HasInDeck(CardId.ChaosForm))
            {
                AI.SelectCard(CardId.ChaosForm);                
            }
            return true;
        }

        private bool RitualArtCanUse()
        {
            return Bot.HasInDeck(CardId.BlueEyesWhiteDragon);
        }

        private bool ChaosFormCanUse()
        {
            ClientCard check = null;
            foreach (ClientCard m in Bot.GetGraveyardMonsters())
            {
                if (m.IsCode(CardId.BlueEyesAlternativeWhiteDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesWhiteDragon))
                    check = m;
            }
            
            foreach (ClientCard m in Bot.Hand)
            {
                if (m.IsCode(CardId.BlueEyesWhiteDragon))
                    check = m;
            }
            if (check != null)
            {
                
                return true;
            }
            return false;
        }

        private bool DeviritualCheck()
        {
            bool candoll = Card.IsCode(CardId.DevirrtualCandoll);
            if (Card.Location == CardLocation.MonsterZone)
            {
                if (!candoll)
                    AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                else if (RitualArtCanUse() && Bot.HasInDeck(CardId.AdvancedRitualArt))
                    AI.SelectCard(CardId.AdvancedRitualArt);
                else
                    AI.SelectCard(CardId.ChaosForm, CardId.AdvancedRitualArt);
                return true;
            }
            if (Card.Location != CardLocation.Hand)
                return false;

            Count_check();
            if (candoll)
            {
                if (Candoll_used || MaxDragon_count >= 2 && Talismandra_count >= 1)
                    return false;
                Candoll_used = true;
                AI.SelectCard(CardId.AdvancedRitualArt, CardId.ChaosForm);
                AI.SelectNextCard(CardId.DeviritualTalismandra);
            }
            else
            {
                if (Talismandra_used || RitualArt_count + ChaosForm_count >= 2 && Candoll_count >= 1)
                    return false;
                Talismandra_used = true;
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                AI.SelectNextCard(CardId.DevirrtualCandoll);
            }
            return true;
        }

        private bool ChaosFormeff()
        {
            ClientCard check = null;
            foreach(ClientCard m in Bot.Graveyard)
            {
                if (m.IsCode(CardId.BlueEyesAlternativeWhiteDragon, CardId.BlueEyesChaosMaxDragon, CardId.BlueEyesWhiteDragon))
                    check = m;
                
            }
            
            if(check != null)
            {
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                AI.SelectNextCard(check);
                return true;
            }
            foreach(ClientCard m in Bot.Hand)
            {
                if (m.IsCode(CardId.BlueEyesWhiteDragon))
                    check = m;
            }           
            if (check != null)
            {
                AI.SelectCard(CardId.BlueEyesChaosMaxDragon);
                AI.SelectNextCard(check);
                return true;
            }
            return false;
        }
        private bool MissusRadiantsp()
        {
            IList<ClientCard> material_list = new List<ClientCard>();
            foreach (ClientCard monster in Bot.GetMonsters())
            {
                if (monster.HasAttribute(CardAttribute.Earth) && monster.Level == 1)
                    material_list.Add(monster);
                if (material_list.Count == 2) break;
            }
            if (material_list.Count < 2) return false;
            if (Bot.HasInMonstersZone(CardId.MissusRadiant)) return false;
            AI.SelectMaterials(material_list);
            if (Bot.MonsterZone[0] == null && Bot.MonsterZone[2] == null && Bot.MonsterZone[5] == null)
                AI.SelectPlace(Zones.z5);
            else
                AI.SelectPlace(Zones.z6);
            return true;
        }

        private bool MissusRadianteff()
        {
            AI.SelectCard(CardId.MaxxC, CardId.MissusRadiant);
            return true;
        }

        private bool Linkuribohsp()
        {
            foreach (ClientCard c in Bot.GetMonsters())
            {
                if (!c.IsCode(CardId.Linkuriboh) && c.Level == 1)
                {
                    AI.SelectMaterials(c);
                    return true;
                }
            }
            return false;
        }

        private bool Linkuriboheff()
        {
            if (DefaultCheckWhetherCardIsNegated(Card)) return false;
            if (Duel.LastChainPlayer == 0 && Util.GetLastChainCard().IsCode(CardId.Linkuriboh)) return false;
            return true;
        }
        private bool KnightmareEffAndSS()
        {
            ClientCard target = Card.IsCode(CardId.KnightmareUnicorn)
                ? DefaultKnightmareUnicornTarget(problematicOnly: Type == ExecutorType.SpSummon)
                : DefaultKnightmareTargets(Card.Id).FirstOrDefault();
            return DefaultKnightmare(c => c.Attack < 2500 && !c.IsCode(CardId.BlueEyesChaosMaxDragon), KnightmareCost(), target);
        }

        private ClientCard KnightmareGryphonTarget()
        {
            return Bot.Graveyard.FirstOrDefault(c => c.IsCode(CardId.InfiniteImpermanence, CardId.CalledByTheGrave, CardId.Scapegoat));
        }

        private ClientCard KnightmareCost()
        {
            return Bot.Hand.Where(c => c.IsCode(CardId.BlueEyesWhiteDragon, CardId.RecklessGreed, CardId.CreatureSwap) ||
                Bot.Hand.Count(h => h.Id == c.Id) > 1).OrderByDescending(c => c.Id == CardId.BlueEyesWhiteDragon).FirstOrDefault();
        }

        private bool KnightmareGryphonEffect()
        {
            ClientCard target = KnightmareGryphonTarget();
            ClientCard cost = KnightmareCost();
            if (target == null || cost == null || Card.IsDisabled() || target.IsShouldNotBeMonsterTarget())
                return false;
            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool LinkSummon()
        {
            bool gryphon = Card.IsCode(CardId.KnightmareGryphon);
            bool borrel = Card.IsCode(CardId.BorreloadDragon, CardId.BirrelswordDragon);
            bool akashic = Card.IsCode(CardId.AkashicMagician);
            bool saryuja = Card.IsCode(CardId.SaryujaSkullDread);
            if (gryphon)
            {
                ClientCard target = KnightmareGryphonTarget();
                if (target == null || target.IsShouldNotBeMonsterTarget() || KnightmareCost() == null)
                    return false;
            }
            if (gryphon && (!Util.IsTurn1OrMain2() || Bot.HasInMonstersZone(CardId.BlueEyesChaosMaxDragon)))
                return false;
            if (Card.IsCode(CardId.BorreloadDragon) && Util.GetProblematicEnemyMonster(3000) == null)
                return false;
            if (saryuja && Bot.Deck.Count <= 4)
                return false;

            // 保留仪式主力。替罪羊衍生物可以直接做梦幻崩影，但不能作为枪管龙的效果怪兽素材。
            var pool = Bot.GetFaceupMonsters().Where(c => c.Attack < 2500 && !c.IsCode(CardId.BlueEyesChaosMaxDragon) &&
                (!borrel || c.HasType(CardType.Effect)) &&
                (!akashic || !c.HasType(CardType.Token))).ToList();
            var groups = Util.GetLinkMaterials(pool, Card.Data.Level, borrel ? 3 : saryuja ? 4 : 2)
                .Where(g => (!(gryphon || saryuja) || g.Select(c => c.CurrentCode).Distinct().Count() == g.Count) &&
                    (!akashic || g[0].Race == g[1].Race))
                .OrderBy(g => g.Sum(c => c.Attack));
            foreach (var group in groups)
            {
                if (Util.GetBotAvailZonesFromExtraDeck(group) == 0)
                    continue;
                int place = 0;
                if (akashic)
                {
                    // 上箭头弹回对方怪兽，下箭头避免弹回自己的怪兽。
                    if (Enemy.MonsterZone[3] != null && Enemy.MonsterZone[6] == null && (Bot.MonsterZone[1] == null || group.Contains(Bot.MonsterZone[1])))
                        place |= Zones.z5;
                    if (Enemy.MonsterZone[1] != null && Enemy.MonsterZone[5] == null && (Bot.MonsterZone[3] == null || group.Contains(Bot.MonsterZone[3])))
                        place |= Zones.z6;
                    if (place == 0 || Bot.GetMonstersInExtraZone().Any(c => !group.Contains(c)))
                        continue;
                }
                if (Card.IsCode(CardId.SecurityDragon, CardId.FirewallDragon))
                {
                    if (Util.GetBestEnemyMonster(false, true) == null)
                        return false;
                    foreach (ClientCard link in Bot.GetMonstersInExtraZone())
                    {
                        int zone = link.Sequence == 5 ? 1 : 3;
                        if (!group.Contains(link) && link.HasLinkMarker(CardLinkMarker.Bottom) &&
                            (Bot.MonsterZone[zone] == null || group.Contains(Bot.MonsterZone[zone])))
                            place |= 1 << zone;
                    }
                    if (place == 0)
                        continue;
                }
                AI.SelectMaterials(group);
                if (place != 0)
                    AI.SelectPlace(place);
                return true;
            }
            return false;
        }

        private bool AkashicMagicianEffect()
        {
            int id = new[] { CardId.BlueEyesChaosMaxDragon, CardId.AdvancedRitualArt, CardId.ChaosForm, CardId.BlueEyesWhiteDragon }
                .OrderByDescending(i => Bot.GetCardCountInDeck(i)).First();
            if (!Bot.HasInDeck(id))
                return false;
            AI.SelectAnnounceID(id);
            return true;
        }

        private bool BounceMonster()
        {
            ClientCard target = Util.GetBestEnemyMonster(false, true);
            if (target == null || target.IsShouldNotBeMonsterTarget() || Card.IsDisabled())
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool SaryujaEffect()
        {
            if (ActivateDescription == Util.GetStringId(CardId.SaryujaSkullDread, 1))
            {
                ClientCard target = Bot.Hand.FirstOrDefault(c => c.Id == CardId.BlueEyesWhiteDragon);
                if (target == null)
                    return false;
                AI.SelectCard(target);
            }
            return true;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo solving = Duel.GetCurrentSolvingChainInfo();
            if (solving != null && solving.ActivatePlayer == 0 && solving.IsActivateCode(CardId.SaryujaSkullDread) &&
                hint == HintMsg.ToDeck && min == 3 && max == 3 && cards.Count >= 3)
            {
                var duplicates = cards.GroupBy(c => c.Id).SelectMany(g => g.Skip(1)).ToList();
                return cards.OrderByDescending(c => c.Id == CardId.BlueEyesWhiteDragon || duplicates.Contains(c))
                    .ThenBy(c => c.IsCode(CardId.BlueEyesChaosMaxDragon, CardId.AdvancedRitualArt, CardId.ChaosForm)).Take(3).ToList();
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        private bool BirrelswordDragoneff()
        {
            if (ActivateDescription == Util.GetStringId(CardId.BirrelswordDragon, 0))
            {                
                if (Util.IsChainTarget(Card) && Util.GetBestEnemyMonster(true, true) != null)
                {
                    AI.SelectCard(Util.GetBestEnemyMonster(true, true));
                    return true;
                }
                if (Duel.Player == 1 && Bot.BattlingMonster == Card)
                {
                    AI.SelectCard(Enemy.BattlingMonster);
                    return true;
                }
                if (Duel.Player == 1 && Bot.BattlingMonster != null &&
                    (Enemy.BattlingMonster.Attack - Bot.BattlingMonster.Attack) >= Bot.LifePoints)
                {
                    AI.SelectCard(Enemy.BattlingMonster);
                    return true;
                }
                if (Duel.Player == 0 && Duel.Phase == DuelPhase.BattleStart)
                {
                    foreach (ClientCard check in Enemy.GetMonsters())
                    {
                        if (check.IsAttack())
                        {
                            AI.SelectCard(check);
                            return true;
                        }
                    }
                }
                return false;
            }
            return true;
        }
        private bool SpellSet()
        {
            if (Card.IsCode(CardId.InfiniteImpermanence))
                return !Bot.IsFieldEmpty();
            if (Card.IsCode(CardId.RecklessGreed))
                return true;
            if (Card.IsCode(CardId.Scapegoat))
                return true;
            return false;
        }

        private bool RecklessGreedeff()
        {           
            int count = 0;
            foreach (ClientCard card in Bot.GetSpells())
            {
                if (card.IsCode(CardId.RecklessGreed))
                    count++;
            }            
            if (DefaultOnBecomeTarget()) return true;            
            if(Duel.Player==0 && Duel.Phase>=DuelPhase.Main1)
            {
                if (Bot.LifePoints <= 4000 || count>=2)
                    return true;
            }
            return false;
        }

        private bool Scapegoateff()
        {            
            if (Duel.Player == 0) return false;
            if (Duel.Phase == DuelPhase.End) return true;
            if (Duel.LastChainPlayer == 1 && DefaultOnBecomeTarget()) return true;
            if (Duel.Phase > DuelPhase.Main1 && Duel.Phase < DuelPhase.Main2)
            {
                int total_atk = 0;
                List<ClientCard> enemy_monster = Enemy.GetMonsters();
                foreach (ClientCard m in enemy_monster)
                {
                    if (m.IsAttack() && !m.Attacked) total_atk += m.Attack;
                }
                if (total_atk >= Bot.LifePoints) return true;
            }
            return false;
        }
        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (DefaultCanTakeWithBorreload(attacker, defender))
            {
                attacker.RealPower = defender.RealPower + 1;
                return true;
            }
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {           
            for (int i = 0; i < attackers.Count; ++i)
            {                
                ClientCard attacker = attackers[i];
                if (attacker.IsCode(CardId.BlueEyesChaosMaxDragon))
                {
                    Logger.DebugWriteLine(attacker.Name);
                    return attacker;
                }               
            }
            return base.OnSelectAttacker(attackers, defenders);
        }
        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            if(attacker.IsCode(CardId.BlueEyesChaosMaxDragon) && !attacker.IsDisabled() &&
                Enemy.HasInMonstersZone(new[] {CardId.DeviritualTalismandra,CardId.DevirrtualCandoll }))
            {              
                for (int i = 0; i < defenders.Count; i++)
                {
                    ClientCard defender = defenders[i];                    
                    attacker.RealPower = attacker.GetAttackPower();
                    defender.RealPower = defender.GetDefensePower();
                    if (!OnPreBattleBetween(attacker, defender))
                        continue;                    
                    if (defender.IsCode(CardId.DevirrtualCandoll, CardId.DeviritualTalismandra))
                    {
                        return AI.Attack(attacker, defender);                                          
                    }                   
                }                
            }
            return base.OnSelectAttackTarget(attacker, defenders);
        }
        public override bool OnSelectHand()
        {
            return false;
        }

    }
}
