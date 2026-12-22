using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper;
using YGOSharp.OCGWrapper.Enums;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI
{
    public abstract class DefaultExecutor : Executor
    {
        protected class _CardId
        {
            public const int JizukirutheStarDestroyingKaiju = 63941210;
            public const int ThunderKingtheLightningstrikeKaiju = 48770333;
            public const int DogorantheMadFlameKaiju = 93332803;
            public const int RadiantheMultidimensionalKaiju = 28674152;
            public const int GadarlatheMysteryDustKaiju = 36956512;
            public const int KumongoustheStickyStringKaiju = 29726552;
            public const int GamecieltheSeaTurtleKaiju = 55063751;
            public const int SuperAntiKaijuWarMachineMechaDogoran = 84769941;

            public const int SandaionTheTimelord = 33015627;
            public const int GabrionTheTimelord = 6616912;
            public const int MichionTheTimelord = 7733560;
            public const int ZaphionTheTimelord = 28929131;
            public const int HailonTheTimelord = 34137269;
            public const int RaphionTheTimelord = 60222213;
            public const int SadionTheTimelord = 65314286;
            public const int MetaionTheTimelord = 74530899;
            public const int KamionTheTimelord = 91712985;
            public const int LazionTheTimelord = 92435533;

            public const int LeftArmofTheForbiddenOne = 7902349;
            public const int RightLegofTheForbiddenOne = 8124921;
            public const int LeftLegofTheForbiddenOne = 44519536;
            public const int RightArmofTheForbiddenOne = 70903634;
            public const int ExodiaTheForbiddenOne = 33396948;

            public const int UltimateConductorTytanno = 18940556;
            public const int ElShaddollConstruct = 20366274;
            public const int AllyOfJusticeCatastor = 26593852;

            public const int DupeFrog = 46239604;
            public const int MaraudingCaptain = 2460565;

            public const int BlackRoseDragon = 73580471;
            public const int JudgmentDragon = 57774843;
            public const int TopologicTrisbaena = 72529749;
            public const int EvilswarmExcitonKnight = 46772449;
            public const int TrishulaDragonOfTheIceBarrier = 52687916;
            public const int BrionacDragonOfTheIceBarrier = 50321796;
            public const int GorzTheEmissaryOfDarkness = 44330098;
            public const int CyberDragon = 70095154;
            public const int ReinforcementOfTheArmy = 32807846;
            public const int EEmergencyCall = 213326;
            public const int MonsterReborn = 83764718;
            public const int PotOfDuality = 98645731;
            public const int TrapDustshoot = 64697231;
            public const int HarpiesFeatherDuster = 18144506;
            public const int DarkMagicAttack = 2314238;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int CosmicCyclone = 8267140;
            public const int GalaxyCyclone = 5133471;
            public const int BookOfMoon = 14087893;
            public const int BottomlessTrapHole = 29401950;
            public const int CompulsoryEvacuationDevice = 94192409;
            public const int EnemyController = 98045062;
            public const int DimensionalPrison = 70342110;
            public const int RingOfDestruction = 83555666;
            public const int RaigekiBreak = 4178474;
            public const int KarmaCut = 71587526;
            public const int SakuretsuArmor = 56120475;
            public const int Crackdown = 36975314;
            public const int DogmatikaPunishment = 82956214;
            public const int DogmatikaAlbaZoa = 51522296;
            public const int PaleozoicDinomischus = 38761908;
            public const int DracobackTheDragonSteed = 38745520;
            public const int PhoenixWingWindBlast = 63356631;
            public const int QuakingMirrorForce = 40838625;
            public const int DrowningMirrorForce = 47475363;
            public const int BlazingMirrorForce = 75249652;
            public const int StormingMirrorForce = 5650082;
            public const int MirrorForce = 44095762;
            public const int DarkMirrorForce = 20522190;
            public const int CallOfTheHaunted = 97077563;
            public const int Scapegoat = 73915051;
            public const int BreakthroughSkill = 78474168;
            public const int SolemnJudgment = 41420027;
            public const int SolemnWarning = 84749824;
            public const int SolemnStrike = 40605147;
            public const int TreebornFrog = 12538374;
            public const int TorrentialTribute = 53582587;
            public const int EvenlyMatched = 15693423;
            public const int HeavyStorm = 19613556;
            public const int HammerShot = 26412047;
            public const int DarkHole = 53129443;
            public const int Raigeki = 12580477;
            public const int SmashingGround = 97169186;
            public const int ForbiddenLance = 27243130;
            public const int PotOfDesires = 35261759;
            public const int AllureofDarkness = 1475311;
            public const int DimensionalBarrier = 83326048;
            public const int InterruptedKaijuSlumber = 99330325;

            public const int ChickenGame = 67616300;
            public const int SantaClaws = 46565218;

            public const int BorreloadDragon = 31833038;
            public const int KnightmarePhoenix = 2857636;
            public const int KnightmareCerberus = 75452921;
            public const int KnightmareUnicorn = 38342335;
            public const int KnightmareGryphon = 65330383;
            public const int CastelTheSkyblasterMusketeer = 82633039;
            public const int CrystalWingSynchroDragon = 50954680;
            public const int NumberS39UtopiaTheLightning = 56832966;
            public const int Number39Utopia = 84013237;
            public const int UltimayaTzolkin = 1686814;
            public const int MekkKnightCrusadiaAstram = 21887175;
            public const int HamonLordofStrikingThunder = 32491822;
            public const int UriaLordofSearingFlames = 6007213;
            public const int RavielLordofPhantasms = 69890967;

            public const int MoonMirrorShield = 19508728;
            public const int PhantomKnightsFogBlade = 25542642;

            public const int VampireFraeulein = 6039967;
            public const int InjectionFairyLily = 79575620;

            public const int BlueEyesChaosMAXDragon = 55410871;

            public const int AshBlossom = 14558127;
            public const int MaxxC = 23434538;
            public const int LockBird = 94145021;
            public const int GhostOgreAndSnowRabbit = 59438930;
            public const int GhostBelle = 73642296;
            public const int EffectVeiler = 97268402;
            public const int GhostMournerMoonlitChill = 52038441;
            public const int ArtifactLancea = 34267821;
            public const int DimensionShifter = 91800273;
            public const int NibiruThePrimalBeing = 27204311;
            public const int MulcharmyPurulia = 84192580;
            public const int MulcharmyFuwalos = 42141493;
            public const int MulcharmyNyalus = 87126721;

            public const int CalledByTheGrave = 24224830;
            public const int CrossoutDesignator = 65681983;
            public const int InfiniteImpermanence = 10045474;
            public const int GalaxySoldier = 46659709;
            public const int MacroCosmos = 30241314;
            public const int UpstartGoblin = 70368879;
            public const int CyberEmergency = 60600126;
            public const int TheAgentOfCreationVenus = 64734921;

            public const int EaterOfMillions = 63845230;

            public const int InvokedPurgatrio = 12307878;
            public const int ChaosAncientGearGiant = 51788412;
            public const int UltimateAncientGearGolem = 12652643;

            public const int RedDragonArchfiend = 70902743;

            public const int ImperialOrder = 61740673;
            public const int ImperialIronWall = 30459350;
            public const int RoyalDecreel = 51452091;
            public const int NaturalExterio = 99916754;
            public const int NaturiaBeast = 33198837;
            public const int Jinzo = 77585513;
            public const int SpellCanceller = 84636823;
            public const int SwordsmanLV7 = 37267041;
            public const int HorusTheBlackFlameDragonLV8 = 48229808;
            public const int AntiSpellFragrance = 58921041;
            public const int Number41BagooskatheTerriblyTiredTapir = 90590303;
            public const int SkillDrain = 82732705;

            public const int DimensionalFissure = 81674782;
            public const int BanisheroftheRadiance = 94853057;
            public const int BanisheroftheLight = 61528025;
            public const int KashtiraAriseHeart = 48626373;
            public const int MaskedHERODarkLaw = 58481572;
            public const int DifferentDimensionGround = 31849106;
            public const int RetaliatingC = 46502744;
            public const int AmorphageGoliath = 69072185;
            public const int AntihumanIntelligenceMEPSYYA = 58844135;
            public const int HeraldoftheArcLight = 79606837;
            public const int RyuGeRealmWyrmWinds = 55154344;
            public const int FAHangOnMach = 93449450;
            public const int AwakeningoftheSacredBeasts = 53701259;

            public const int VaylantzWorld_ShinraBansho = 49568943;
            public const int VaylantzWorld_KonigWissen = 75952542;
            public const int DivineArsenalAAZEUS_SkyThunder = 90448279;
            public const int LightningStorm = 14532163;
            public const int MistakenArrest = 4227096;
            public const int ThunderKingRaiOh = 71564252;
            public const int ThunderDragonColossus = 15291624;
            public const int DeckLockdown = 1149109;
            public const int DoomZDestruction = 80320877;
            public const int Mistake = 59305593;
            public const int MirrorBarrier = 95915457;

            public const int BelialMarquisOfDarkness = 33655493;
            public const int ChirubiméPrincessOfAutumnLeaves = 87294988;
            public const int PerformapalBarokuriboh = 19050066;
            public const int LabrynthArchfiend = 48745395;
            public const int HarpiesPetDragonFearsomeFireBlast = 4991081;
            public const int DynaHeroFurHire = 25123713;
            public const int Hieracosphinx = 82260502;
            public const int SpeedroidPassinglider = 26420373;
            public const int TyrOfTheNordicChampions = 2333365;
            public const int ValkyrianKnight = 99348756;
            public const int Victoria = 75162696;
            public const int MadolcheChouxvalier = 75363626;
            public const int LadyOfD = 67511500;
            public const int MermailAbysslung = 95466842;
            public const int HarpiesPetBabyDragon = 6924874;
            public const int HandHoldingGenie = 94535485;
            public const int GolemDragon = 9666558;
            public const int TwilightRoseKnight = 2986553;
            public const int PerformapalThunderhino = 70458081;
            public const int MiracleFlipper = 131182;
            public const int Decoyroid = 25034083;
            public const int AltergeistFifinellag = 12977245;
            public const int BatterymanD = 55401221;
            public const int Watthopper = 61380658;
            public const int EgyptianGodSlime = 42166000;
            public const int DinowrestlerChimeraTWrextle = 22900219;
            public const int DinowrestlerGigaSpinosavate = 58672736;
            public const int ScarredWarrior = 45298492;
            public const int SharkFortress = 50449881;
            public const int HeroicChampionClaivesolish = 97453744;
            public const int GhostrickAlucard = 75367227;
            public const int DinowrestlerKingTWrextle = 77967790;
            public const int NumberF0UtopicFutureZexal = 41522092;
            public const int RaiseMoonHopeSqueezeJackpot = 9484285;

            public const int PerformapalMissDirector = 92932860;
            public const int AncientWarriorsMasterfulSunMou = 40140448;
            public const int AncientWarriorsVirtuousLiuXuan = 40428851;
            public const int CommandKnight = 10375182;
            public const int HunterOwl = 51962254;
            public const int RokketRecharger = 5969957;
            public const int EmissaryOfTheOasis = 6103294;
            public const int Zuttomozaurus = 24454387;
            public const int Otoshidamashi = 14957440;
            public const int NaturiaMosquito = 17285476;
            public const int RescueACEHydrant = 37617348;
            public const int MeizenTheBattleNinja = 11825276;
            public const int VindikiteRGenex = 73483491;
            public const int PrincessCologne = 75574498;
            public const int Number48ShadowLich = 1426714;
            public const int PhantomToken = 1426715;
            public const int DuelLinkDragonTheDuelDragon = 60025883;
            public const int DuelDragonToken = 60025884;
            public const int SeleneQueenOfTheMasterMagicians = 45819647;
            public const int TheWingedDragonofRaSphereMode = 10000080;
            public const int SelettriceVaalmonica = 23093373;
            public const int PerformageTrapezeWitch = 33206889;
            public const int PoseidraTheStormingAtlantean = 99193444;

            public const int RockOfTheVanquisher = 28168628;
            public const int SpiralDischarge = 29477860;
            public const int GaiaTheDragonChampion = 66889139;
            public const int CrusadiaVanguard = 55312487;
            public const int GladiatorBeastDomitianus = 33652635;
            public const int PatricianOfDarkness = 19153634;
            public const int DictatorOfD = 66961194;

            public const int LoThePrayersOfTheVoicelessVoice = 25801745;
            public const int BarrierOfTheVoicelessVoice = 98477480;
            public const int ElfnotesRhapsodiaOfMadness = 24092792;

            public const int DiabellzeOfTheOriginalSin = 53765052;
            public const int PotOfExtravagance = 49238328;
        }

        protected class _Setcode
        {
            public const int Watt = 0xe;
            public const int Speedroid = 0x2016;
            public const int EarthboundImmortal = 0x1021;
            public const int Naturia = 0x2a;
            public const int Nordic = 0x42;
            public const int TimeLord = 0x4a;

            public const int Harpie = 0x64;
            public const int Madolche = 0x71;
            public const int Ghostrick = 0x8d;
            public const int OddEyes = 0x99;
            public const int Performapal = 0x9f;
            public const int Qli = 0xaa;
            public const int Performage = 0xc6;
            public const int BlueEyes = 0xdd;
            public const int Amorphage = 0xe0;
            public const int FurHire = 0x114;
            public const int Altergeist = 0x103;
            public const int Crusadia = 0x116;
            public const int Danger = 0x11e;
            public const int Endymion = 0x12a;
            public const int AncientWarriors = 0x137;
            public const int RescueACE = 0x18b;
            public const int VanquishSoul = 0x195;
            public const int Horus = 0x19d;
        }

        protected DefaultExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            AddExecutor(ExecutorType.Activate, _CardId.ChickenGame, DefaultChickenGame);
            AddExecutor(ExecutorType.Activate, _CardId.VaylantzWorld_ShinraBansho, DefaultVaylantzWorld_ShinraBansho);
            AddExecutor(ExecutorType.Activate, _CardId.VaylantzWorld_KonigWissen, DefaultVaylantzWorld_KonigWissen);
            AddExecutor(ExecutorType.Activate, _CardId.SantaClaws);
            AddExecutor(ExecutorType.SpellSet, DefaultSetForDiabellze);
        }

        Dictionary<int, int> calledbytheGraveIdCountMap = new Dictionary<int, int>();
        List<int> crossoutDesignatorIdList = new List<int>();

        // The source has no ChainInfo when the activation is accepted. Confirm its expected link and card instance later.
        private sealed class PendingChainNegation
        {
            public ClientCard SourceCard;
            public int ExpectedSourceChainIndex;
        }

        private readonly Dictionary<ChainInfo, PendingChainNegation> pendingChainNegations
            = new Dictionary<ChainInfo, PendingChainNegation>();

        int mistakenArrestAffectedCount = 0;
        /// <summary>
        /// Remaining turns of Dimension Shifter. Set to 2 on resolve and decremented at each new turn, matching "until the end of the next turn".
        /// </summary>
        int dimensionShifterCount = 0;
        /// <summary>
        /// Copies of Retaliating "C" still on the field after being Special Summoned by their own effect.
        /// The GY redirect only applies while that summon flag remains.
        /// </summary>
        List<ClientCard> retaliatingCSummonedByOwnEffect = new List<ClientCard>();
        /// <summary>
        /// List of effect IDs that have been resolved this turn.
        /// </summary>
        protected List<int> resolvedEffectIdList = new List<int>();
        /// <summary>
        /// List of effect IDs that have been resolved by enemy this turn.
        /// </summary>
        protected List<int> enemyResolvedEffectIdList = new List<int>();

        /// <summary>Columns 0-4 on Bot's field negated by Infinite Impermanence (enemy's col converted to ours: 4-col). Cleared at turn start.</summary>
        protected List<int> infiniteImpermanenceNegatedColumns = new List<int>();

        /// <summary>
        /// Defined:
        /// if monster with code as KEY, other monsters with rules as VALUE won't be targeted for attack.
        /// </summary>
        protected Dictionary<int, Func<ClientCard, bool>> DefenderProtectRule = new Dictionary<int, Func<ClientCard, bool>> {
            {_CardId.BelialMarquisOfDarkness, defender => defender.IsFaceup()},
            {_CardId.ChirubiméPrincessOfAutumnLeaves, defender => defender.HasRace(CardRace.Plant)},
            {_CardId.PerformapalBarokuriboh, defender => true},
            {_CardId.LabrynthArchfiend, defender => defender.HasRace(CardRace.Fiend) && !defender.IsCode(_CardId.LabrynthArchfiend)},
            {_CardId.HarpiesPetDragonFearsomeFireBlast, defender => defender.Level <= 6 && defender.HasSetcode(_Setcode.Harpie)},
            {_CardId.DynaHeroFurHire, defender => defender.HasSetcode(_Setcode.FurHire)},
            {_CardId.Hieracosphinx, defender => defender.IsFacedown()},
            {_CardId.SpeedroidPassinglider, defender => defender.HasSetcode(_Setcode.Speedroid)},
            {_CardId.TyrOfTheNordicChampions, defender => defender.HasSetcode(_Setcode.Nordic)},
            {_CardId.ValkyrianKnight, defender => defender.HasRace(CardRace.Warrior) && !defender.IsCode(_CardId.ValkyrianKnight)},
            {_CardId.Victoria, defender => defender.HasRace(CardRace.Fairy)},
            {_CardId.MadolcheChouxvalier, defender => defender.HasSetcode(_Setcode.Madolche) && !defender.IsCode(_CardId.MadolcheChouxvalier)},
            {_CardId.LadyOfD, defender => defender.HasRace(CardRace.Dragon)},
            {_CardId.MermailAbysslung, defender => defender.HasAttribute(CardAttribute.Water)},
            {_CardId.HarpiesPetBabyDragon, defender => defender.HasSetcode(_Setcode.Harpie) && !defender.IsCode(_CardId.HarpiesPetBabyDragon)},
            {_CardId.HandHoldingGenie, defender => true},
            {_CardId.GolemDragon, defender => defender.HasRace(CardRace.Dragon)},
            {_CardId.MaraudingCaptain, defender => defender.HasRace(CardRace.Warrior)},
            {_CardId.TwilightRoseKnight, defender => defender.HasRace(CardRace.Plant)},
            {_CardId.PerformapalThunderhino, defender => defender.HasSetcode(_Setcode.Performapal)},
            {_CardId.MiracleFlipper, defender => defender.IsFaceup()},
            {_CardId.Decoyroid, defender => defender.IsFaceup()},
            {_CardId.DupeFrog, defender => true},
            {_CardId.AltergeistFifinellag, defender => defender.HasSetcode(_Setcode.Altergeist)},
            {_CardId.BatterymanD, defender => defender.HasRace(CardRace.Thunder) && !defender.IsCode(_CardId.BatterymanD)},
            {_CardId.Watthopper, defender => defender.HasSetcode(_Setcode.Watt) && defender.IsFaceup()},

            {_CardId.EgyptianGodSlime, defender => true},
            {_CardId.DinowrestlerChimeraTWrextle, defender => true},
            {_CardId.DinowrestlerGigaSpinosavate, defender => true},
            {_CardId.ScarredWarrior, defender => defender.HasRace(CardRace.Warrior) && defender.IsFaceup()},
            {_CardId.SharkFortress, defender => true},
            {_CardId.HeroicChampionClaivesolish, defender => true},
            {_CardId.GhostrickAlucard, defender => defender.HasSetcode(_Setcode.Ghostrick) || defender.IsFacedown()},
            {_CardId.MekkKnightCrusadiaAstram, defender => true},
            {_CardId.DinowrestlerKingTWrextle, defender => true},
            {_CardId.NumberF0UtopicFutureZexal, defender => true},
            {_CardId.RaiseMoonHopeSqueezeJackpot, defender => true}
        };

        /// <summary>
        /// Defined:
        /// if monster with KEY on field, and meet VALUE(monster, all monster), it cannot be targeted for attack.
        /// </summary>
        protected Dictionary<int, Func<ClientCard, List<ClientCard>, bool>> DefenderInvisbleRule = new Dictionary<int, Func<ClientCard, List<ClientCard>, bool>> {
            {_CardId.UltimayaTzolkin, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasType(CardType.Synchro))},
            {_CardId.PerformapalMissDirector, (defender, list) => list.Any(monster => monster.HasSetcode(_Setcode.OddEyes))},
            {_CardId.AncientWarriorsMasterfulSunMou, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasSetcode(_Setcode.AncientWarriors))},
            {_CardId.AncientWarriorsVirtuousLiuXuan, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasSetcode(_Setcode.AncientWarriors))},
            {_CardId.CommandKnight, (defender, list) => list.Any(monster => !monster.Equals(defender))},
            {_CardId.HunterOwl, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasAttribute(CardAttribute.Wind))},
            {_CardId.RokketRecharger, (defender, list) => list.Any(monster => monster.IsExtraCard() && monster.HasAttribute(CardAttribute.Dark))},
            {_CardId.EmissaryOfTheOasis, (defender, list) => list.Any(monster => monster.HasType(CardType.Normal) && monster.Level <= 3)},
            {_CardId.Zuttomozaurus, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasRace(CardRace.Dinosaur))},
            {_CardId.Otoshidamashi, (defender, list) => list.Any(monster => !monster.HasType(CardType.Tuner))},
            {_CardId.NaturiaMosquito, (defender, list) => list.Any(monster => !monster.Equals(defender) && monster.HasSetcode(_Setcode.Naturia))},
            {_CardId.RescueACEHydrant, (defender, list) => list.Any(monster => !monster.IsCode(_CardId.RescueACEHydrant) && monster.HasSetcode(_Setcode.RescueACE))},

            {_CardId.MeizenTheBattleNinja, (defender, list) => list.Any(monster => monster.IsFacedown())},
            {_CardId.VindikiteRGenex, (defender, list) => true},
            {_CardId.PrincessCologne, (defender, list) => list.Any(monster => !monster.Equals(defender))},
            {_CardId.Number48ShadowLich, (defender, list) => list.Any(monster => monster.IsCode(_CardId.PhantomToken))},
            {_CardId.DuelLinkDragonTheDuelDragon, (defender, list) => list.Any(monster => monster.IsCode(_CardId.DuelDragonToken))},
            {_CardId.SeleneQueenOfTheMasterMagicians, (defender, list) => list.Any(monster => monster.HasSetcode(_Setcode.Endymion))},

            {_CardId.TheWingedDragonofRaSphereMode, (defender, list) => true},
            {_CardId.SelettriceVaalmonica, (defender, list) => list.Any(monster => !monster.IsCode(_CardId.SelettriceVaalmonica))},
            {_CardId.PerformageTrapezeWitch, (defender, list) => list.Any(monster => !monster.IsCode(_CardId.PerformageTrapezeWitch) && monster.HasSetcode(_Setcode.Performage))},
            {_CardId.PoseidraTheStormingAtlantean, (defender, list) => list.Any(monster => !monster.IsCode(_CardId.PoseidraTheStormingAtlantean))}
        };

        /// <summary>
        /// Decide which card should the attacker attack.
        /// </summary>
        /// <param name="attacker">Card that attack.</param>
        /// <param name="defenders">Cards that defend.</param>
        /// <returns>BattlePhaseAction including the target, or null (in this situation, GameAI will check the next attacker)</returns>
        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker, IList<ClientCard> defenders)
        {
            foreach (ClientCard defender in defenders)
            {
                attacker.RealPower = attacker.GetAttackPower();
                defender.RealPower = defender.GetDefensePower();
                if (!OnPreBattleBetween(attacker, defender))
                    continue;

                if (attacker.RealPower > defender.RealPower || (attacker.RealPower >= defender.RealPower && attacker.IsLastAttacker && defender.IsAttack()))
                    return AI.Attack(attacker, defender);
            }

            if (attacker.CanDirectAttack)
                return AI.Attack(attacker, null);

            return null;
        }

        /// <summary>
        /// Decide whether to declare attack between attacker and defender.
        /// Can be overrided to update the RealPower of attacker for cards like Honest.
        /// </summary>
        /// <param name="attacker">Card that attack.</param>
        /// <param name="defender">Card that defend.</param>
        /// <returns>false if the attack shouldn't be done.</returns>
        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            return DefaultPreBattleBetween(attacker, defender, false);
        }

        protected bool DefaultPreBattleBetween(ClientCard attacker, ClientCard defender, bool canBanishAfterDamage)
        {
            canBanishAfterDamage = canBanishAfterDamage && !attacker.IsDisabled() &&
                defender.IsFaceup() && !defender.IsMonsterHasPreventActivationEffectInBattle();
            bool catastorCanDestroy = attacker.IsCode(_CardId.AllyOfJusticeCatastor) && !attacker.IsDisabled() &&
                DefaultIsCatastorTarget(defender);
            if (!attacker.IsMonsterHasPreventActivationEffectInBattle())
            {
                if (defender.IsMonsterInvincible() && defender.IsDefense() && !canBanishAfterDamage)
                    return false;

                if (defender.IsMonsterDangerous())
                {
                    bool canIgnoreIt = !attacker.IsDisabled() && (
                        attacker.IsCode(_CardId.UltimateConductorTytanno) && defender.IsDefense() ||
                        attacker.IsCode(_CardId.ElShaddollConstruct) && defender.IsSpecialSummoned ||
                        catastorCanDestroy);
                    if (!canIgnoreIt)
                        return false;
                }

                if (defender.EquipCards.Any(equip => equip.IsCode(new[] {_CardId.MoonMirrorShield, _CardId.MirrorBarrier}) && !equip.IsDisabled()))
                    return false;

                if (!defender.IsDisabled())
                {
                    if (defender.IsCode(_CardId.MekkKnightCrusadiaAstram) && defender.IsAttack() && attacker.IsSpecialSummoned)
                        defender.RealPower += attacker.Attack;

                    if (defender.IsCode(_CardId.CrystalWingSynchroDragon) && defender.IsAttack() && attacker.Level >= 5)
                        defender.RealPower += attacker.Attack;

                    if (defender.IsCode(_CardId.AllyOfJusticeCatastor) && DefaultIsCatastorTarget(attacker))
                        return false;

                    if (defender.IsCode(_CardId.NumberS39UtopiaTheLightning) && defender.IsAttack() && defender.HasXyzMaterial(2, _CardId.Number39Utopia))
                        defender.RealPower = 5000;

                    if (defender.IsCode(_CardId.VampireFraeulein))
                        defender.RealPower += (Enemy.LifePoints > 3000) ? 3000 : (Enemy.LifePoints - 100);

                    if (defender.IsCode(_CardId.InjectionFairyLily) && Enemy.LifePoints > 2000)
                        defender.RealPower += 3000;
                }
            }

            if (catastorCanDestroy)
                attacker.RealPower = Math.Max(attacker.RealPower, defender.RealPower + 1);

            if (!defender.IsMonsterHasPreventActivationEffectInBattle())
            {
                if (attacker.IsCode(_CardId.NumberS39UtopiaTheLightning) && !attacker.IsDisabled() && attacker.HasXyzMaterial(2, _CardId.Number39Utopia))
                    attacker.RealPower = 5000;

                if (attacker.IsCode(_CardId.EaterOfMillions) && !attacker.IsDisabled())
                    attacker.RealPower = 9999;

                if (attacker.IsMonsterInvincible())
                    attacker.RealPower = 9999;

                if (attacker.EquipCards.Any(equip => equip.IsCode(_CardId.MoonMirrorShield) && !equip.IsDisabled()))
                    attacker.RealPower = defender.RealPower + 100;
            }

            foreach (ClientCard protecter in Enemy.GetMonsters())
            {
                if (protecter.IsFaceup() && !protecter.IsDisabled() && protecter != defender)
                {
                    Func<ClientCard, bool> defenderRule = card => false;
                    if (DefenderProtectRule.TryGetValue(protecter.Id, out defenderRule))
                    {
                        if (defenderRule(defender)) return false;
                    }
                }
            }

            if (attacker.EquipCards.Any(equip => equip.IsCode(_CardId.MoonMirrorShield) && !equip.IsDisabled()))
                attacker.RealPower = defender.RealPower + 100;

            if (!defender.IsDisabled())
            {
                Func<ClientCard, List<ClientCard>, bool> defenderRule = (card, monsterList) => false;
                if (DefenderInvisbleRule.TryGetValue(defender.Id, out defenderRule))
                {
                    if (defenderRule(defender, Enemy.GetMonsters())) return false;
                }
            }

            if (Enemy.GetMonsters().Any(monster => !monster.Equals(defender) && monster.IsCode(_CardId.HamonLordofStrikingThunder) && !monster.IsDisabled() && monster.IsDefense()))
                return false;

            if (defender.OwnTargets.Any(card => card.IsCode(_CardId.PhantomKnightsFogBlade) && !card.IsDisabled()))
                return false;

            if (defender.HasSetcode(_Setcode.EarthboundImmortal) && !defender.IsDisabled())
                return false;

            bool attackHighestMonster =
                Enemy.HasInMonstersZone(_CardId.RockOfTheVanquisher, true) && Enemy.GetMonsters().Any(card => card.HasSetcode(_Setcode.VanquishSoul)) ||
                Enemy.HasInMonstersZone(_CardId.GladiatorBeastDomitianus, true) || Enemy.HasInMonstersZone(_CardId.PatricianOfDarkness) ||
                Enemy.HasInMonstersZone(_CardId.DictatorOfD, true) && Enemy.GetMonsters().Any(card => card.HasSetcode(_Setcode.BlueEyes));
            if (attackHighestMonster)
            {
                if (defender.HasPosition(CardPosition.FaceDown))
                    return false;
                if (Enemy.GetMonsters().Any(card => card.IsFaceup() && card.Attack > defender.Attack))
                    return false;
            }

            if (Enemy.HasInSpellZone(_CardId.SpiralDischarge, true) && Enemy.HasInMonstersZone(_CardId.GaiaTheDragonChampion) && !defender.IsCode(_CardId.GaiaTheDragonChampion))
                return false;

            if (Enemy.HasInSpellZone(_CardId.CrusadiaVanguard, true) && Enemy.GetMonsters().Any(card => card.HasSetcode(_Setcode.Crusadia) && card.HasType(CardType.Link)) && !defender.HasType(CardType.Link))
                return false;

            if (defender.IsCode(_CardId.RescueACEHydrant) && !defender.IsDisabled() && Enemy.GetMonsters().Any(monster => monster.HasSetcode(_Setcode.RescueACE) && !monster.IsCode(_CardId.RescueACEHydrant)))
                return false;

            if ((defender.IsFacedown() || !defender.HasType(CardType.Ritual)) &&
                Enemy.HasInSpellZone(_CardId.BarrierOfTheVoicelessVoice, notDisabled: true, faceUp: true) &&
                Enemy.MonsterZone.Any(ritual => ritual != null && ritual.IsFaceup() && ritual.HasType(CardType.Ritual) && ritual.HasAttribute(CardAttribute.Light) &&
                    (Enemy.HasInSpellZone(_CardId.LoThePrayersOfTheVoicelessVoice, faceUp: true) ||
                     Enemy.MonsterZone.Any(lo => lo != null && lo != ritual && lo.IsFaceup() && lo.IsCode(_CardId.LoThePrayersOfTheVoicelessVoice)))))
                return false;

            if (Enemy.HasInSpellZone(_CardId.ElfnotesRhapsodiaOfMadness, true))
            {
                ClientCard centerMonster = Enemy.MonsterZone[2];
                if (centerMonster != null && defender != centerMonster)
                    return false;
            }

            // 伤害计算后才能除外，必须先承受修正后的战斗伤害。
            if (canBanishAfterDamage && defender.RealPower >= attacker.RealPower &&
                defender.RealPower - attacker.RealPower < Bot.LifePoints)
                attacker.RealPower = defender.RealPower + 1;

            return true;
        }

        public override bool OnPreActivate(ClientCard card)
        {
            ClientCard LastChainCard = Util.GetLastChainCard();
            if (LastChainCard != null && Duel.Phase == DuelPhase.Standby && LastChainCard.HasSetcode(_Setcode.TimeLord))
                return false;
            if ((card.Location == CardLocation.Hand || card.Location == CardLocation.SpellZone && card.IsFacedown()) &&
                (card.IsSpell() || card.IsTrap()) && DefaultWouldEffectBeNegated(card))
                return false;
            return true;
        }

        /// <summary>
        /// Called when the AI has to select a card position.
        /// </summary>
        /// <param name="cardId">Id of the card to position on the field.</param>
        /// <param name="positions">List of available positions.</param>
        /// <returns>Selected position, or 0 if no position is set for this card.</returns>
        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (AI.HaveSelectedPosition())
                return 0;

            YGOSharp.OCGWrapper.NamedCard cardData = YGOSharp.OCGWrapper.NamedCard.Get(cardId);
            if (cardData != null)
            {
                if (cardData.Attack == 0)
                    return CardPosition.FaceUpDefence;
            }
            return 0;
        }

        public override bool OnSelectBattleReplay()
        {
            if (Bot.BattlingMonster == null)
                return false;
            List<ClientCard> defenders = Duel.Fields[1].GetMonsters();
            if (defenders.Count == 0)
                return true;
            defenders.Sort(CardContainer.CompareDefensePower);
            defenders.Reverse();
            BattlePhaseAction result = OnSelectAttackTarget(Bot.BattlingMonster, defenders);
            if (result != null && result.Action == BattlePhaseAction.BattleAction.Attack)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Set when this card can't beat the enemies
        /// </summary>
        public override bool OnSelectMonsterSummonOrSet(ClientCard card)
        {
            return card.Level <= 4 && Bot.GetMonsters().Count(m => m.IsFaceup()) == 0 && Util.IsAllEnemyBetterThanValue(card.Attack, true);
        }

        protected virtual IEnumerable<ClientCard> GetBrionacCosts()
        {
            return Bot.Hand.OrderByDescending(c => Bot.Hand.Count(h => h.IsCode(c.Id))).ThenBy(c => c.Attack);
        }

        protected virtual IEnumerable<ClientCard> GetBrionacTargets(ClientCard brionac)
        {
            ClientCard preferred = Util.GetBestEnemyMonster(true, true);
            return Enemy.GetFaceupMonsters()
                .Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget() &&
                    (c.IsExtraCard() || c.IsMonsterInvincible() || c.GetDefensePower() >= brionac.Attack))
                .OrderByDescending(c => c == preferred).ThenByDescending(c => c.IsExtraCard()).ThenByDescending(c => c.GetDefensePower());
        }

        /// <summary>
        /// Called when the AI has to select one or more cards.
        /// </summary>
        /// <param name="cards">List of available cards.</param>
        /// <param name="min">Minimal quantity.</param>
        /// <param name="max">Maximal quantity.</param>
        /// <param name="hint">The hint message of the select.</param>
        /// <param name="cancelable">True if you can return an empty list.</param>
        /// <returns>A new list containing the selected cards.</returns>
        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 0 && chain.IsCode(_CardId.BrionacDragonOfTheIceBarrier))
            {
                if (hint == HintMsg.Discard)
                {
                    // 旧效果可反复发动，每次只弃一张。SelectSubGroup 已选的牌仍在手中，但不再是候选，因此要先截取再过滤。
                    int limit = Config.UsePreErrataEffects ? 1 : GetBrionacTargets(chain).Count();
                    List<ClientCard> costs = GetBrionacCosts().Take(limit).Where(cards.Contains).Take(max).ToList();
                    return costs.Count >= min ? costs : null;
                }
                if (hint == HintMsg.ReturnToHand)
                {
                    // 旧效果也会给出己方卡，优先用对方的其他合法目标补足实际弃牌数。
                    return GetBrionacTargets(chain).Where(cards.Contains).Concat(cards.OrderByDescending(c => c.Controller == 1))
                        .Distinct().Take(min).ToList();
                }
            }

            ChainInfo currentSolving = Duel.GetCurrentSolvingChainInfo();
            if (currentSolving != null && currentSolving.ActivatePlayer == 0 && min == 1 && max == 1 && cards.Count > 0)
            {
                // 滑槽公开手牌时只同步卡号，攻击力要从卡片数据库读取。
                if (currentSolving.IsActivateCode(_CardId.TrapDustshoot) && hint == HintMsg.ToDeck)
                    return cards.OrderByDescending(c => c.IsCode(_CardId.GorzTheEmissaryOfDarkness, _CardId.ThunderKingRaiOh))
                        .ThenByDescending(c => c.IsMonsterDangerous()).ThenByDescending(c => c.Data?.Attack ?? 0).Take(1).ToList();
                if (currentSolving.IsActivateCode(_CardId.TrishulaDragonOfTheIceBarrier) && hint == HintMsg.Remove)
                    return cards.OrderByDescending(c => c.IsMonsterDangerous()).ThenByDescending(c => c.Attack).Take(1).ToList();
            }

            if (currentSolving != null &&
                currentSolving.IsActivateCode(_CardId.DogmatikaAlbaZoa) &&
                currentSolving.ActivatePlayer == 1)
            {
                Logger.DebugWriteLine("Dogmatika Alba Zoa solved");
                List<ClientCard> extraDeck = new List<ClientCard>(Bot.ExtraDeck);
                int shuffleCount = extraDeck.Count;
                while (shuffleCount-- > 1)
                {
                    int index = Program.Rand.Next(extraDeck.Count);
                    ClientCard tempCard = extraDeck[shuffleCount];
                    extraDeck[shuffleCount] = extraDeck[index];
                    extraDeck[index] = tempCard;
                }

                return Util.CheckSelectCount(extraDeck, cards, min, max);
            }

            return null;
        }

        public override void OnPlayerHint(int player, int hintType, int description)
        {
            base.OnPlayerHint(player, hintType, description);
            if (player != 0 && player != 1)
                return;
            ClientField field = (player == 0) ? Bot : Enemy;
            if (hintType == (int)PlayerHintType.DescAdd)
                field.HintDescriptions.Add(description);
            else if (hintType == (int)PlayerHintType.DescRemove)
                field.HintDescriptions.Remove(description);
        }

        public override void OnHintZone(int player, int zone)
        {
            base.OnHintZone(player, zone);
            ChainInfo currentChainInfo = Duel.GetCurrentSolvingChainInfo();
            if (currentChainInfo != null) {
                if (currentChainInfo.IsActivateCode(_CardId.InfiniteImpermanence)) {
                    // Zone bit mapping: 0x100=col0, 0x200=col1, 0x400=col2, 0x800=col3, 0x1000=col4.
                    for (int i = 0; i <= 4; i++)
                    {
                        if ((zone & (0x100 << i)) == 0)
                            continue;
                        if (currentChainInfo.ActivatePlayer == 0)
                        {
                            infiniteImpermanenceNegatedColumns.Add(i);
                        }
                        else
                        {
                            infiniteImpermanenceNegatedColumns.Add(4 - i);
                        }
                    }
                }
            }
        }

        public override void OnChainSolved(int chainIndex)
        {
            ChainInfo currentChain = Duel.GetCurrentSolvingChainInfo();
            if (currentChain != null && !Duel.IsCurrentSolvingChainNegated())
            {
                if (currentChain.IsActivateCode(_CardId.LockBird))
                {
                    resolvedEffectIdList.Add(_CardId.LockBird);
                }
                // Different Dimension Ground only lasts until the end of the turn it resolves.
                if (currentChain.IsActivateCode(_CardId.DifferentDimensionGround))
                    resolvedEffectIdList.Add(_CardId.DifferentDimensionGround);
                // Artifact Lancea QUICK_O (str2) registers EFFECT_CANNOT_REMOVE until end of turn.
                // Do not use the GY TRIGGER_F (str1) that Special Summons it after a set copy is destroyed.
                if (currentChain.IsActivateCode(_CardId.ArtifactLancea)
                    && currentChain.ActivateDescription == Util.GetStringId(_CardId.ArtifactLancea, 1))
                    resolvedEffectIdList.Add(_CardId.ArtifactLancea);
                // Dimension Shifter replaces GY with banish for both players until the end of the next turn.
                if (currentChain.IsActivateCode(_CardId.DimensionShifter))
                    dimensionShifterCount = 2;
                if (currentChain.ActivatePlayer == 1)
                {
                    if (currentChain.IsActivateCode(_CardId.MaxxC))
                        enemyResolvedEffectIdList.Add(_CardId.MaxxC);
                    if (currentChain.IsActivateCode(_CardId.MulcharmyPurulia))
                        enemyResolvedEffectIdList.Add(_CardId.MulcharmyPurulia);
                    if (currentChain.IsActivateCode(_CardId.MulcharmyFuwalos))
                        enemyResolvedEffectIdList.Add(_CardId.MulcharmyFuwalos);
                    if (currentChain.IsActivateCode(_CardId.MulcharmyNyalus))
                        enemyResolvedEffectIdList.Add(_CardId.MulcharmyNyalus);
                    if (currentChain.IsActivateCode(_CardId.MistakenArrest))
                    {
                        if (Duel.Player == 1)
                        {
                            mistakenArrestAffectedCount = Math.Max(mistakenArrestAffectedCount, 3);
                        } else
                        {
                            mistakenArrestAffectedCount = Math.Max(mistakenArrestAffectedCount, 2);
                        }
                    }
                }
            }
            base.OnChainSolved(chainIndex);
        }

        public override void OnChainEnd()
        {
            pendingChainNegations.Clear();
            base.OnChainEnd();
        }

        /// <summary>
        /// Reset variables for new turn.
        /// </summary>
        public override void OnNewTurn()
        {
            pendingChainNegations.Clear();
            infiniteImpermanenceNegatedColumns.Clear();
            resolvedEffectIdList.Clear();
            enemyResolvedEffectIdList.Clear();
            if (Duel.Turn <= 1)
            {
                calledbytheGraveIdCountMap.Clear();
                mistakenArrestAffectedCount = 0;
                dimensionShifterCount = 0;
                retaliatingCSummonedByOwnEffect.Clear();
            }
            mistakenArrestAffectedCount = Math.Max(mistakenArrestAffectedCount - 1, 0);
            if (dimensionShifterCount > 0)
                dimensionShifterCount--;
            List<int> keyList = calledbytheGraveIdCountMap.Keys.ToList();
            foreach (int dic in keyList)
            {
                if (calledbytheGraveIdCountMap[dic] > 0)
                {
                    calledbytheGraveIdCountMap[dic] -= 1;
                }
            }
            crossoutDesignatorIdList.Clear();

            base.OnNewTurn();
        }

        public override void OnMove(ClientCard card, int previousControler, int previousLocation, int currentControler, int currentLocation)
        {
            if (card != null)
            {
                // Retaliating "C" loses its own-effect flag when it leaves the Monster Zone or is set face-down (RESETS_STANDARD).
                if ((currentLocation & (int)CardLocation.MonsterZone) == 0 || card.IsFacedown())
                    retaliatingCSummonedByOwnEffect.Remove(card);
                // 用发动快照识别卡名，避免 RelatedCard 离场后 Id 变化
                ChainInfo currentSolvingChain = Duel.GetCurrentSolvingChainInfo();
                if (currentSolvingChain != null && currentLocation == (int)CardLocation.Removed)
                {
                    int originId = card.Id;
                    if (card.Data != null)
                    {
                        if (card.Data.Alias > 0) originId = card.Data.Alias;
                        else originId = card.Id;
                    }
                    if (currentSolvingChain.IsActivateCode(_CardId.CalledByTheGrave))
                    {
                        calledbytheGraveIdCountMap[originId] = 2;
                    }
                    if (currentSolvingChain.IsActivateCode(_CardId.CrossoutDesignator))
                    {
                        crossoutDesignatorIdList.Add(originId);
                    }
                }
            }
            base.OnMove(card, previousControler, previousLocation, currentControler, currentLocation);
        }

        /// <summary>
        /// Drop Retaliating "C" tracking when it is set face-down; the script flag resets on SET.
        /// </summary>
        public override void OnPosChange(ClientCard card, int previousPosition, int currentPosition)
        {
            if (card != null && (currentPosition & (int)CardPosition.FaceDown) != 0)
                retaliatingCSummonedByOwnEffect.Remove(card);
            base.OnPosChange(card, previousPosition, currentPosition);
        }

        /// <summary>
        /// Track Retaliating "C" Special Summoned by its own effect so its GY redirect can be recognized later.
        /// </summary>
        public override void OnSpSummoned()
        {
            ChainInfo currentChain = Duel.GetCurrentSolvingChainInfo();
            // The GY redirect of Retaliating "C" is registered only when it Special Summons itself by its own effect.
            if (currentChain != null && !Duel.IsCurrentSolvingChainNegated()
                && currentChain.IsActivateCode(_CardId.RetaliatingC))
            {
                foreach (ClientCard card in Duel.LastSummonedCards)
                {
                    if (card != null && card.IsCode(_CardId.RetaliatingC)
                        && !retaliatingCSummonedByOwnEffect.Contains(card))
                    {
                        retaliatingCSummonedByOwnEffect.Add(card);
                    }
                }
            }
            base.OnSpSummoned();
        }

        /// <summary>
        /// Destroy face-down cards first, in our turn.
        /// </summary>
        protected bool DefaultMysticalSpaceTyphoon()
        {
            if (Duel.CurrentChain.Any(card => card.IsCode(_CardId.MysticalSpaceTyphoon)))
            {
                return false;
            }

            List<ClientCard> spells = Enemy.GetSpells();
            spells.RemoveAll(card => card.IsShouldNotBeTarget());

            ClientCard selected = spells.GetFloodgate();

            if (selected == null)
            {
                if (Duel.Player == 0)
                    selected = spells.FirstOrDefault(card => card.IsFacedown());
                if (Duel.Player == 1)
                    selected = spells.FirstOrDefault(card => card.HasType(CardType.Continuous) || card.HasType(CardType.Equip) || card.HasType(CardType.Field));
            }

            if (selected == null)
                return false;
            AI.SelectCard(selected);
            return true;
        }

        /// <summary>
        /// Destroy face-down cards first, in our turn.
        /// </summary>
        protected bool DefaultCosmicCyclone()
        {
            foreach (ClientCard card in Duel.CurrentChain)
                if (card.IsCode(_CardId.CosmicCyclone))
                    return false;
            return (Bot.LifePoints > 1000) && DefaultMysticalSpaceTyphoon();
        }

        /// <summary>
        /// Activate if avail.
        /// </summary>
        protected bool DefaultGalaxyCyclone()
        {
            ClientCard selected = Card.Location == CardLocation.Grave
                ? Util.GetBestEnemySpell(true, true)
                : Enemy.GetSpells().FirstOrDefault(card => card.IsFacedown() && !card.IsShouldNotBeTarget());

            if (selected == null)
                return false;

            AI.SelectCard(selected);
            return true;
        }

        /// <summary>
        /// Set the highest ATK enemy Xyz or Level 5+ Effect Monster.
        /// </summary>
        protected bool DefaultBookOfMoon()
        {
            if (!Util.IsAllEnemyBetter(true))
                return false;

            ClientCard monster = Enemy.GetMonsters()
                .Where(card => card.HasType(CardType.Effect) && !card.HasType(CardType.Link) &&
                    (card.HasType(CardType.Xyz) || card.Level > 4) && !Duel.SummoningCards.Contains(card) &&
                    !IsCardAlreadyHandledInCurrentChain(card) && !card.IsShouldNotBeSpellTrapTarget())
                .GetHighestAttackMonster(true);
            if (monster == null)
                return false;

            AI.SelectCard(monster);
            return true;
        }

        /// <summary>
        /// Return problematic monster, and if this card become target, return any enemy monster.
        /// </summary>
        protected bool DefaultCompulsoryEvacuationDevice()
        {
            var monsters = Enemy.GetMonsters().Where(card => !card.IsShouldNotBeTarget() &&
                !card.IsShouldNotBeSpellTrapTarget() && !IsCardAlreadyHandledInCurrentChain(card)).ToList();
            ClientCard target = Util.IsChainTarget(Card)
                ? Util.GetBestEnemyMonster(monsters)
                : Util.GetProblematicEnemyMonster(monsters);
            if (target == null)
                return false;

            AI.SelectCard(target);
            return true;
        }

        protected bool DefaultCrackdown(bool onlyWhenAttacked)
        {
            if (onlyWhenAttacked && !Bot.UnderAttack)
                return false;

            var monsters = Enemy.MonsterZone.GetMonsters()
                .Where(monster => !monster.IsShouldNotBeSpellTrapTarget())
                .Where(monster => !Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 && chain.IsActivateCode(_CardId.Crackdown) && chain.Targets.Contains(monster)))
                .ToList();
            ClientCard target = null;
            if (!onlyWhenAttacked)
                target = monsters.GetFloodgate(true) ?? monsters.GetDangerousMonster(true);
            if (target == null && (Bot.UnderAttack || DefaultOnBecomeTarget()))
                target = Util.GetOneEnemyBetterThanValue(monsters, Util.GetBestAttack(Bot), onlyATK: true, canBeTarget: true);
            if (target == null)
                return false;

            AI.SelectCard(target);
            return true;
        }

        /// <summary>
        /// Revive the best monster when we don't have better one in field.
        /// </summary>
        protected bool DefaultCallOfTheHaunted()
        {
            if (!Util.IsAllEnemyBetter(true))
                return false;
            ClientCard selected = Bot.GetGraveyardMonsters().Where(card => card.IsCanRevive())
                .OrderByDescending(card => card.Attack).FirstOrDefault();
            if (selected == null)
                return false;
            AI.SelectCard(selected);
            return true;
        }

        /// <summary>
        /// Default Scapegoat effect
        /// </summary>
        protected bool DefaultScapegoat()
        {
            if (DefaultWouldEffectBeNegated(Card)) return false;
            if (Duel.Player == 0) return false;
            if (Duel.Phase == DuelPhase.End) return true;
            if (DefaultOnBecomeTarget(Card)) return true;
            if (Duel.Phase > DuelPhase.Main1 && Duel.Phase < DuelPhase.Main2)
            {
                if (Enemy.HasInMonstersZone(new[]
                {
                    _CardId.UltimateConductorTytanno,
                    _CardId.InvokedPurgatrio,
                    _CardId.ChaosAncientGearGiant,
                    _CardId.UltimateAncientGearGolem,
                    _CardId.RedDragonArchfiend
                }, true)) return false;
                if (Util.GetTotalAttackingMonsterAttack(1) >= Bot.LifePoints) return true;
            }
            return false;
        }
        /// <summary>
        /// Always active in opponent's turn.
        /// </summary>
        protected bool DefaultMaxxC()
        {
            if (DefaultWouldEffectBeNegated(Card)) return false;
            return Duel.Player == 1;
        }
        /// <summary>
        /// Always disable opponent's effect except some cards like UpstartGoblin
        /// </summary>
        protected bool DefaultAshBlossomAndJoyousSpring()
        {
            if (DefaultWouldEffectBeNegated(Card) || !DefaultShouldNegateLastChain()) return false;
            int[] ignoreList = {
                _CardId.MacroCosmos,
                _CardId.UpstartGoblin,
                _CardId.CyberEmergency,
                _CardId.TheAgentOfCreationVenus
            };
            if (Util.GetLastChainCard().IsCode(ignoreList))
                return false;
            if (Util.GetLastChainCard().HasSetcode(_Setcode.Danger) && Util.GetLastChainCard().Location == CardLocation.Hand) // Danger! archtype hand effect
                return false;
            return Duel.LastChainPlayer == 1;
        }
        /// <summary>
        /// Always activate unless the activating card is disabled
        /// </summary>
        protected bool DefaultGhostOgreAndSnowRabbit()
        {
            if (DefaultWouldEffectBeNegated(Card, leavesFieldAsCost: true)) return false;
            if (Util.GetLastChainCard() != null && Util.GetLastChainCard().IsDisabled())
                return false;
            return Duel.LastChainPlayer == 1;
        }
        /// <summary>
        /// Always disable opponent's effect
        /// </summary>
        protected bool DefaultGhostBelleAndHauntedMansion()
        {
            if (DefaultWouldEffectBeNegated(Card) || !DefaultShouldNegateLastChain()) return false;
            return Duel.LastChainPlayer == 1;
        }
        /// <summary>
        /// Same as DefaultBreakthroughSkill
        /// </summary>
        protected bool DefaultEffectVeiler()
        {
            if (DefaultWouldEffectBeNegated(Card)) return false;
            ClientCard LastChainCard = Util.GetLastChainCard();
            if (LastChainCard != null && (LastChainCard.IsCode(_CardId.GalaxySoldier) && Enemy.Hand.Count >= 3
                                    || LastChainCard.IsCode(_CardId.EffectVeiler, _CardId.InfiniteImpermanence)))
                return false;
            return DefaultDisableMonster();
        }
        /// <summary>
        /// Chain common hand traps
        /// </summary>
        protected bool DefaultCalledByTheGrave()
        {
            if (DefaultWouldEffectBeNegated(Card) || !DefaultShouldNegateLastChain()) return false;
            int[] targetList =
            {
                _CardId.MaxxC,
                _CardId.LockBird,
                _CardId.GhostOgreAndSnowRabbit,
                _CardId.AshBlossom,
                _CardId.GhostBelle,
                _CardId.EffectVeiler,
                _CardId.ArtifactLancea
            };
            if (Duel.LastChainPlayer == 1 && UniqueFaceupSpell())
            {
                foreach (int id in targetList)
                {
                    if (Util.GetLastChainCard().IsCode(id))
                    {
                        if (!UniqueFaceupSpell()) return false;
                        AI.SelectCard(id);
                        DefaultAddPendingChainNegation(Card, id);
                        return true;
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// Default InfiniteImpermanence effect
        /// </summary>
        protected bool DefaultInfiniteImpermanence()
        {
            if (DefaultWouldEffectBeNegated(Card)) return false;
            // TODO: disable s & t
            ClientCard LastChainCard = Util.GetLastChainCard();
            if (LastChainCard != null && (LastChainCard.IsCode(_CardId.GalaxySoldier) && Enemy.Hand.Count >= 3
                                    || LastChainCard.IsCode(_CardId.EffectVeiler, _CardId.InfiniteImpermanence)))
                return false;
            return DefaultDisableMonster();
        }
        /// <summary>
        /// Chain the enemy monster, or disable monster like Rescue Rabbit.
        /// </summary>
        protected bool DefaultBreakthroughSkill()
        {
            if (!DefaultUniqueTrap())
                return false;
            return DefaultDisableMonster();
        }
        /// <summary>
        /// Chain the enemy monster, or disable monster like Rescue Rabbit.
        /// </summary>
        protected bool DefaultDisableMonster()
        {
            ClientCard target = DefaultGetDisableMonsterTarget();
            if (target == null)
                return false;

            AI.SelectCard(target);
            return true;
        }

        /// <summary>
        /// Return the enemy monster that should be disabled by the default logic.
        /// </summary>
        protected ClientCard DefaultGetDisableMonsterTarget(bool canBeTarget = true)
        {
            bool monsterEffect = Card != null && Card.HasType(CardType.Monster);
            Func<ClientCard, bool> eligible = card => !canBeTarget || (!card.IsShouldNotBeTarget() &&
                !(monsterEffect ? card.IsShouldNotBeMonsterTarget() : card.IsShouldNotBeSpellTrapTarget()));

            if (Duel.Player == 1)
            {
                ClientCard target = Enemy.GetMonsters().Where(eligible).GetShouldBeDisabledBeforeItUseEffectMonster(false);
                if (target != null)
                    return target;
            }

            ClientCard LastChainCard = Util.GetLastChainCard();

            if (LastChainCard != null && LastChainCard.Controller == 1 && LastChainCard.Location == CardLocation.MonsterZone &&
                !LastChainCard.IsDisabled() && eligible(LastChainCard))
            {
                return LastChainCard;
            }

            if (Bot.BattlingMonster != null && Enemy.BattlingMonster != null)
            {
                if (!Enemy.BattlingMonster.IsDisabled() && Enemy.BattlingMonster.IsCode(_CardId.EaterOfMillions) && eligible(Enemy.BattlingMonster))
                {
                    return Enemy.BattlingMonster;
                }
            }

            if (Duel.Phase == DuelPhase.BattleStart && Duel.Player == 1)
            {
                ClientCard target = Enemy.MonsterZone.GetFirstMatchingCard(card =>
                    card.IsCode(_CardId.NumberS39UtopiaTheLightning) && !card.IsDisabled() && eligible(card));
                if (target != null)
                    return target;
            }

            return null;
        }

        /// <summary>
        /// Activate only except this card is the target or we summon monsters.
        /// </summary>
        protected bool DefaultSolemnJudgment()
        {
            ChainInfo lastChain = Duel.CurrentChainInfo.LastOrDefault();
            if (lastChain != null &&
                lastChain.ActivatePlayer == 1 &&
                lastChain.RelatedCard.IsCode(_CardId.MysticalSpaceTyphoon, _CardId.GalaxyCyclone) &&
                lastChain.Targets.Any(card => card.IsFacedown() && card.Controller == 0))
            {
                return false;
            }

            return !Util.IsChainTargetOnly(Card) && !(Duel.Player == 0 && Duel.LastChainPlayer == -1) && !DefaultOnlyHorusSpSummoning() && DefaultTrap();
        }

        /// <summary>
        /// Activate only if it is safe to use Solemn Judgment conservatively, considering the opponent's hand and potential threats.
        /// </summary>
        protected bool DefaultConservativeSolemnJudgment()
        {
            if (Bot.LifePoints <= 1 || !DefaultSolemnJudgment())
                return false;
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null)
                return Enemy.Hand.Count <= 1 || !chain.IsCode(_CardId.PotOfDuality, _CardId.ReinforcementOfTheArmy, _CardId.EEmergencyCall);
            return !Duel.SummoningCards.Any(c => c.Controller == 1 && c.Attack >= 1500 &&
                !c.IsExtraCard() && c.Attack <= Util.GetBestPower(Bot) && Bot.HasInSpellZone(_CardId.BottomlessTrapHole));
        }

        /// <summary>
        /// Activate only except we summon monsters.
        /// </summary>
        protected bool DefaultSolemnWarning()
        {
            return (Bot.LifePoints > 2000) && !(Duel.Player == 0 && Duel.LastChainPlayer == -1)
                && !DefaultOnlyHorusSpSummoning()
                && !(Util.GetLastChainCard()?.IsCode(_CardId.TreebornFrog) ?? false)
                && DefaultTrap();
        }

        /// <summary>
        /// Activate only except we summon monsters.
        /// </summary>
        protected bool DefaultSolemnStrike()
        {
            return (Bot.LifePoints > 1500) && !(Duel.Player == 0 && Duel.LastChainPlayer == -1) && !DefaultOnlyHorusSpSummoning() && DefaultTrap();
        }

        /// <summary>
        /// Check whether only Horus monster is special summoning.
        /// If returning true, should not negate the special summon since it can be special summoned again.
        /// </summary>
        /// <returns></returns>
        protected bool DefaultOnlyHorusSpSummoning()
        {
            if (Duel.SummoningCards.Count != 0)
            {
                bool notOnlyHorusFlag = false;
                foreach (ClientCard card in Duel.SummoningCards)
                {
                    if (!card.HasSetcode(_Setcode.Horus) || card.LastLocation != CardLocation.Grave)
                    {
                        notOnlyHorusFlag = true;
                        break;
                    }
                }
                return !notOnlyHorusFlag;
            }
            return false;
        }

        /// <summary>
        /// Activate when all enemy monsters have better ATK.
        /// </summary>
        protected bool DefaultTorrentialTribute()
        {
            if (Util.HasChainedTrap(0) || Duel.LastChainPlayer == 0 || !Util.IsAllEnemyBetter(true))
                return false;

            return Enemy.GetMonsters()
                .Any(card => !IsCardAlreadyHandledInCurrentChain(card));
        }

        /// <summary>
        /// Activate enemy have more S&T.
        /// </summary>
        protected bool DefaultHeavyStorm()
        {
            return Bot.GetSpellCount() < Enemy.GetSpellCount();
        }

        /// <summary>
        /// Activate before other winds, if enemy have more than 2 S&T.
        /// </summary>
        protected bool DefaultHarpiesFeatherDusterFirst()
        {
            return Enemy.GetSpellCount() >= 2;
        }

        protected bool DefaultGiantTrunade()
        {
            return Duel.Turn > 1 && Enemy.GetSpellCount() >= 2 &&
                (Bot.GetMonsterCount() > 0 || Bot.Hand.Any(c => c.IsMonster() && c.Level <= 4 || c.IsCode(_CardId.MonsterReborn, _CardId.CyberDragon)));
        }

        /// <summary>
        /// Activate when one enemy monsters have better ATK.
        /// </summary>
        protected bool DefaultHammerShot()
        {
            return Util.IsOneEnemyBetter(true);
        }

        /// <summary>
        /// Clear the field for card advantage, or to overcome a stronger monster when we do not outnumber the opponent.
        /// </summary>
        protected bool DefaultDarkHole()
        {
            int own = Bot.GetMonsterCount();
            int enemy = Enemy.GetMonsterCount();
            return enemy - own >= 2 || (enemy >= own && Util.IsOneEnemyBetter());
        }

        /// <summary>
        /// Activate when one enemy monsters have better ATK or DEF.
        /// </summary>
        protected bool DefaultRaigeki()
        {
            return Util.IsOneEnemyBetter();
        }

        /// <summary>
        /// Activate when one enemy monsters have better ATK or DEF.
        /// </summary>
        protected bool DefaultSmashingGround()
        {
            return Util.IsOneEnemyBetter();
        }

        /// <summary>
        /// Activate when we have more than 15 cards in deck.
        /// </summary>
        protected bool DefaultPotOfDesires()
        {
            return Bot.Deck.Count > 15;
        }

        protected bool DefaultCanWinBattleWithForbiddenLance(int ownPower, ClientCard enemy)
        {
            return enemy.IsAttack() && enemy.Attack >= ownPower && enemy.Attack - 800 < ownPower &&
                !enemy.IsMonsterHasPreventActivationEffectInBattle() && !enemy.IsShouldNotBeTarget() &&
                !enemy.IsShouldNotBeSpellTrapTarget();
        }

        protected bool DefaultForbiddenLance()
        {
            ClientCard chain = Duel.GetCurrentChainCard();
            if (chain != null && chain.Controller == 1 && (chain.IsSpell() || chain.IsTrap()))
            {
                IEnumerable<ClientCard> threatened = Bot.GetFaceupMonsters();
                if (chain.IsCode(_CardId.BottomlessTrapHole))
                    threatened = threatened.Where(c => Duel.LastSummonedCards.Contains(c) && c.Attack >= 1500);
                else if (chain.IsCode(_CardId.MirrorForce))
                    threatened = threatened.Where(c => c.IsAttack());
                else if (!chain.IsCode(_CardId.DarkHole, _CardId.TorrentialTribute))
                    threatened = threatened.Where(c => Duel.ChainTargetOnly.Contains(c));
                // TODO: 区分仅限制对方取对象和双方均不能取对象的抗性，避免排除己方圣枪可以保护的怪兽。
                ClientCard target = threatened.Where(c => !c.IsShouldNotBeTarget())
                    .OrderByDescending(c => c.Attack).FirstOrDefault();
                if (target != null)
                {
                    AI.SelectCard(target);
                    return true;
                }
            }
            ClientCard own = Bot.BattlingMonster;
            ClientCard enemy = Enemy.BattlingMonster;
            if (own == null || enemy == null || Duel.LastChainPlayer == 0 ||
                own.Location != CardLocation.MonsterZone || enemy.Location != CardLocation.MonsterZone ||
                own.Controller != 0 || enemy.Controller != 1 ||
                !DefaultCanWinBattleWithForbiddenLance(own.GetDefensePower(), enemy))
                return false;
            AI.SelectCard(enemy);
            return true;
        }

        protected bool DefaultMonsterReborn()
        {
            return DefaultMonsterReborn(null);
        }

        protected bool DefaultMonsterReborn(IList<int> preferred)
        {
            int minimumAttack = Util.IsTurn1OrMain2() ? 2400 : 1800;
            if (Duel.Phase == DuelPhase.Main1 && Duel.MainPhase.CanBattlePhase && Enemy.GetMonsterCount() == 0)
                minimumAttack = Math.Min(minimumAttack, Enemy.LifePoints);

            List<ClientCard> own = Bot.GetGraveyardMonsters().Where(c => c.IsCanRevive()).ToList();
            // 展开用的优先目标只从己方墓地选，不受通用攻击力门槛限制。
            IList<ClientCard> targets = preferred == null ? new List<ClientCard>() :
                Util.SelectPreferredCards(preferred, own, 0, own.Count);
            foreach (ClientCard target in own.Concat(Enemy.GetGraveyardMonsters().Where(c => c.IsCanRevive()))
                .Where(c => c.Attack >= minimumAttack).OrderByDescending(c => c.Attack))
            {
                if (!targets.Contains(target))
                    targets.Add(target);
            }
            if (targets.Count == 0)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        protected List<ClientCard> DefaultGetPreferredSynchroMaterials(int nonTunerCount = 1,
            Func<ClientCard, bool> tunerFilter = null, Func<ClientCard, bool> nonTunerFilter = null)
        {
            return Util.GetSynchroMaterials(Bot.GetFaceupMonsters(), Card.Level, 1, nonTunerCount,
                    tunerFilter: tunerFilter, nonTunerFilter: nonTunerFilter)
                .OrderBy(group => group.Sum(c => c.IsAttack() ? c.Attack : 0))
                .ThenBy(group => group.Count).FirstOrDefault();
        }

        protected bool DefaultCanDealMoreDamageSeparately(List<ClientCard> materials)
        {
            if (Util.IsTurn1OrMain2())
                return false;
            int power = Util.GetBestPower(Enemy);
            return materials.Where(c => c.IsAttack()).Sum(c => c.Attack) > Card.Attack &&
                !materials.Any(c => c.IsAttack() && c.Attack <= power);
        }

        protected bool DefaultBrionacSummon()
        {
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials();
            if (materials == null || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            if (Util.GetBestPower(Enemy) >= Card.Attack && (!GetBrionacCosts().Any() || !GetBrionacTargets(Card).Any()))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        private static bool DefaultIsCatastorTarget(ClientCard opponent)
        {
            // IsNonAttribute(DARK) 对同时具有暗属性和其他属性的怪兽也成立。灾亡虫的破坏不取对象。
            if (!opponent.IsFaceup() || !opponent.HasAttribute(~CardAttribute.Dark) ||
                opponent.IsMonsterHasPreventActivationEffectInBattle())
                return false;
            // 通常召唤的机壳效果怪兽不受原本等级低于自身等级的怪兽发动的效果影响。灾亡虫的原本等级为 5。
            if (!opponent.IsDisabled() && opponent.HasSetcode(_Setcode.Qli) && opponent.HasType(CardType.Effect) &&
                !opponent.IsSpecialSummoned && opponent.Level > 5)
                return false;
            return true;
        }

        protected bool DefaultHasCatastorTarget(int minimumPower)
        {
            return Enemy.GetMonsters().Any(c => c.GetDefensePower() >= minimumPower && DefaultIsCatastorTarget(c));
        }

        protected bool DefaultCatastorSummon()
        {
            List<ClientCard> materials = DefaultGetPreferredSynchroMaterials();
            if (materials == null || materials.Any(c => c.Attack >= Card.Attack) || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            if (Util.GetBestPower(Enemy) >= Card.Attack && !DefaultHasCatastorTarget(Card.Attack))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        /// <summary>
        /// Set traps only and avoid block the activation of other cards.
        /// </summary>
        protected bool DefaultSpellSet()
        {
            if (Card.IsCode(_CardId.ForbiddenLance) && Duel.MainPhase.CanBattlePhase && Bot.HasAttackingMonster())
                return false;
            return (Card.IsTrap() || Card.HasType(CardType.QuickPlay) || DefaultSpellMustSetFirst()) && Bot.GetSpellCountWithoutField() < 4;
        }

        /// <summary>
        /// Sets a limited count of spell on the field, considering the current spell count and specific card codes.
        /// </summary>
        protected bool DefaultLimitedSpellSet()
        {
            return DefaultSpellSet() && (Bot.GetSpellCount() < 3 || Card.IsCode(_CardId.SolemnJudgment, _CardId.TrapDustshoot));
        }

        /// <summary>
        /// Summon with no tribute, or with tributes ATK lower.
        /// </summary>
        protected bool DefaultMonsterSummon()
        {
            if (Card.Level <= 4)
                return true;

            if (!UniqueFaceupMonster())
                return false;
            int tributecount = (int)Math.Ceiling((Card.Level - 4.0d) / 2.0d);
            for (int j = 0; j < 7; ++j)
            {
                ClientCard tributeCard = Bot.MonsterZone[j];
                if (tributeCard == null) continue;
                if (tributeCard.GetDefensePower() < Card.Attack)
                    tributecount--;
            }
            return tributecount <= 0;
        }

        /// <summary>
        /// Activate when we have no field.
        /// </summary>
        protected bool DefaultField()
        {
            return Bot.SpellZone[5] == null;
        }

        /// <summary>
        /// Turn if all enemy is better.
        /// </summary>
        protected bool DefaultMonsterRepos()
        {
            if (Card.IsMonsterInvincible())
                return Card.IsDefense();

            if (Card.Attack == 0)
            {
                if (Card.IsFaceup() && Card.IsAttack())
                    return true;
                if (Card.IsFaceup() && Card.IsDefense())
                    return false;
            }

            if (Enemy.HasInMonstersZone(_CardId.BlueEyesChaosMAXDragon, true) &&
                Card.IsAttack() && (4000 - Card.Defense) * 2 > (4000 - Card.Attack))
                return false;
            if (Enemy.HasInMonstersZone(_CardId.BlueEyesChaosMAXDragon, true) &&
                Card.IsDefense() && Card.IsFaceup() &&
                (4000 - Card.Defense) * 2 > (4000 - Card.Attack))
                return true;

            bool enemyBetter = Util.IsAllEnemyBetter();
            if (Card.IsAttack() && enemyBetter)
                return true;
            if (Card.IsDefense() && !enemyBetter &&
                (Card.Attack > Card.Defense || (Duel.Phase == DuelPhase.Main1 && Card.Attack >= Util.GetBestPower(Enemy))))
                return true;

            return false;
        }

        /// <summary>
        /// If spell must set first to activate
        /// </summary>
        protected bool DefaultSpellMustSetFirst()
        {
            return Bot.HasInSpellZone(_CardId.AntiSpellFragrance, true, true) || Enemy.HasInSpellZone(_CardId.AntiSpellFragrance, true);
        }

        protected bool DefaultOnBecomeTarget()
        {
            return DefaultOnBecomeTarget(Card);
        }

        /// <summary>
        /// 判断当前连锁中尚未处理的效果是否取我方卡为对象或可能将其移除。
        /// </summary>
        protected bool DefaultOnBecomeTarget(ClientCard card)
        {
            if (card == null || Duel.CurrentChainInfo.Count == 0)
                return false;

            bool onField = card.IsOnField();
            bool inMonsterZone = card.Location == CardLocation.MonsterZone;
            bool spellOrTrap = card.Location == CardLocation.SpellZone || card.IsSpell() || card.IsTrap();
            // 连锁逆序处理，当前环节之后的高编号环节已经结算。
            int pending = Duel.CurrentChainInfo.Count;
            if (Duel.SolvingChainIndex > 0)
                pending = Math.Min(pending, Duel.SolvingChainIndex);
            for (int i = 0; i < pending; ++i)
            {
                if (Duel.NegatedChainIndexList.Contains(i + 1))
                    continue;

                ChainInfo chain = Duel.CurrentChainInfo[i];
                if (chain.ActivatePlayer == 1 && chain.Targets.Contains(card))
                    return true;
                if (!onField)
                    continue;

                if (inMonsterZone && chain.IsActivateCode(_CardId.DarkHole, _CardId.TorrentialTribute))
                    return true;
                if (inMonsterZone && chain.IsActivateCode(_CardId.InterruptedKaijuSlumber) && chain.ActivateLocation != CardLocation.Grave)
                    return true;
                if (chain.IsActivateCode(_CardId.BlackRoseDragon) && chain.ActivateDescription == Util.GetStringId(_CardId.BlackRoseDragon, 0))
                    return true;
                if (chain.RelatedCard != card)
                {
                    if (chain.IsActivateCode(_CardId.EvilswarmExcitonKnight))
                        return true;
                    if (chain.IsActivateCode(_CardId.JudgmentDragon) && chain.ActivateDescription == Util.GetStringId(_CardId.JudgmentDragon, 1))
                        return true;
                    if (chain.IsActivateCode(_CardId.DivineArsenalAAZEUS_SkyThunder) && chain.ActivateDescription == Util.GetStringId(_CardId.DivineArsenalAAZEUS_SkyThunder, 1))
                        return true;
                }
                if (chain.IsActivateCode(_CardId.TopologicTrisbaena))
                {
                    if (spellOrTrap)
                        return true;
                    if (inMonsterZone && Duel.LastSummonedCards.Contains(card) && card.IsSpecialSummoned)
                    {
                        // 非取对象效果，协议不报告被除外的怪兽，只能根据最近的特召和连接箭头判断。
                        int zones = chain.RelatedCard.GetLinkedZones();
                        if (chain.RelatedCard.Controller != card.Controller)
                            zones >>= 16;
                        if ((zones & (1 << card.Sequence)) != 0)
                            return true;
                    }
                }

                if (chain.ActivatePlayer != 1 || card.Controller != 0)
                    continue;
                if (chain.IsActivateCode(_CardId.EvenlyMatched))
                    return true;
                // 幽鬼兔不取对象，破坏的是紧邻的上一连锁环节的发动卡。
                if (chain.IsActivateCode(_CardId.GhostOgreAndSnowRabbit) && i > 0 && Duel.CurrentChainInfo[i - 1].RelatedCard == card)
                    return true;
                if (spellOrTrap && (chain.IsActivateCode(_CardId.HarpiesFeatherDuster) || chain.IsActivateCode(_CardId.DarkMagicAttack)))
                    return true;
                if (chain.IsActivateCode(_CardId.LightningStorm))
                {
                    if (inMonsterZone && card.IsAttack() && chain.HasAnnounce(Util.GetStringId(_CardId.LightningStorm, 0)))
                        return true;
                    if (spellOrTrap && chain.HasAnnounce(Util.GetStringId(_CardId.LightningStorm, 1)))
                        return true;
                }
                if (!inMonsterZone)
                    continue;
                if (chain.IsActivateCode(_CardId.Raigeki) || (chain.IsActivateCode(_CardId.MirrorForce) && card.IsAttack()))
                    return true;
                if (chain.IsActivateCode(_CardId.BottomlessTrapHole) && card.IsFaceup() &&
                    card.Attack >= 1500 && Duel.LastSummonedCards.Contains(card))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Chain enemy activation or summon.
        /// </summary>
        protected bool DefaultTrap()
        {
            if (DefaultWouldEffectBeNegated(Card)) return false;
            return (Duel.LastChainPlayer == -1 && Duel.LastSummonPlayer != 0) || Duel.LastChainPlayer == 1;
        }

        /// <summary>
        /// Activate when avail and no other our trap card in this chain or face-up.
        /// </summary>
        protected bool DefaultUniqueTrap()
        {
            if (Util.HasChainedTrap(0))
                return false;

            return UniqueFaceupSpell();
        }

        /// <summary>
        /// Activate Bottomless Trap Hole only if a summoned monster still needs handling.
        /// </summary>
        protected bool DefaultBottomlessTrapHole()
        {
            if (!DefaultUniqueTrap())
                return false;

            return Duel.LastSummonedCards.Any(card =>
                card.Controller == 1 &&
                card.Attack >= 1500 &&
                !IsCardAlreadyHandledInCurrentChain(card));
        }

        /// <summary>
        /// Check whether one of our earlier chain links will already neutralize this card.
        /// </summary>
        protected bool IsCardAlreadyHandledInCurrentChain(ClientCard card)
        {
            if (card == null)
                return false;

            bool targetedByOwnInterruption =
                Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 &&
                    chain.Targets.Contains(card) &&
                    chain.IsCode(
                        _CardId.BookOfMoon,
                        _CardId.CompulsoryEvacuationDevice,
                        _CardId.EnemyController,
                        _CardId.DimensionalPrison,
                        _CardId.RingOfDestruction,
                        _CardId.RaigekiBreak,
                        _CardId.KarmaCut,
                        _CardId.SakuretsuArmor,
                        _CardId.Crackdown,
                        _CardId.DogmatikaPunishment,
                        _CardId.PaleozoicDinomischus,
                        _CardId.DracobackTheDragonSteed,
                        _CardId.PhoenixWingWindBlast));
            if (targetedByOwnInterruption)
                return true;

            bool ownAttackPositionBoardInterruption =
                card.Controller == 1 &&
                card.Location == CardLocation.MonsterZone &&
                card.IsAttack() &&
                Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 &&
                    chain.IsCode(
                        _CardId.DrowningMirrorForce,
                        _CardId.BlazingMirrorForce,
                        _CardId.StormingMirrorForce,
                        _CardId.MirrorForce));
            if (ownAttackPositionBoardInterruption)
                return true;

            bool ownPositionSpecificMirrorForce =
                card.Controller == 1 &&
                card.Location == CardLocation.MonsterZone &&
                Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 &&
                    (chain.IsCode(_CardId.QuakingMirrorForce) &&
                        card.IsAttack() &&
                        !card.HasType(CardType.Link) ||
                    chain.IsCode(_CardId.DarkMirrorForce) &&
                        card.IsDefense()));
            if (ownPositionSpecificMirrorForce)
                return true;

            bool ownTorrentialTribute =
                card.Controller == 1 &&
                card.Location == CardLocation.MonsterZone &&
                Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 &&
                    chain.IsCode(_CardId.TorrentialTribute));
            if (ownTorrentialTribute)
                return true;

            bool ownBottomlessTrapHole =
                card.Controller == 1 &&
                Duel.LastSummonedCards.Contains(card) &&
                card.Attack >= 1500 &&
                Duel.CurrentChainInfo.Any(chain =>
                    chain.ActivatePlayer == 0 &&
                    chain.IsCode(_CardId.BottomlessTrapHole));
            if (ownBottomlessTrapHole)
                return true;

            return false;
        }

        /// <summary>
        /// Check no other our spell or trap card with same name face-up.
        /// </summary>
        protected bool UniqueFaceupSpell()
        {
            return !Bot.GetSpells().Any(card => card.CurrentCode == Card.CurrentCode && card.IsFaceup());
        }

        /// <summary>
        /// Check no other our monster card with same name face-up.
        /// </summary>
        protected bool UniqueFaceupMonster()
        {
            return !Bot.GetMonsters().Any(card => card.CurrentCode == Card.CurrentCode && card.IsFaceup());
        }

        /// <summary>
        /// Dumb way to avoid the bot chain in mess.
        /// </summary>
        protected bool DefaultDontChainMyself()
        {
            if (Type != ExecutorType.Activate)
                return true;
            if (Executors.Any(exec => exec.Type == Type && Card.IsOriginalCode(exec.CardId)))
                return false;
            return Duel.LastChainPlayer != 0;
        }

        /// <summary>
        /// Draw when we have lower LP, or destroy it. Can be overrided.
        /// </summary>
        protected bool DefaultChickenGame()
        {
            if (Executors.Count(exec => exec.Type == Type && Card.IsOriginalCode(exec.CardId)) > 1)
                return false;
            if (Card.IsFacedown())
                return true;
            if (Bot.LifePoints <= 1000)
                return false;
            if (Bot.LifePoints <= Enemy.LifePoints && ActivateDescription == Util.GetStringId(_CardId.ChickenGame, 0))
                return true;
            if (Bot.LifePoints > Enemy.LifePoints && ActivateDescription == Util.GetStringId(_CardId.ChickenGame, 1))
                return true;
            return false;
        }

        /// <summary>
        /// Draw when we have Dark monster in hand,and banish random one. Can be overrided.
        /// </summary>
        protected bool DefaultAllureofDarkness()
        {
            ClientCard target = Bot.Hand.FirstOrDefault(card => card.HasAttribute(CardAttribute.Dark));
            return target != null;
        }

        /// <summary>
        /// Clever enough.
        /// </summary>
        protected bool DefaultDimensionalBarrier()
        {
            const int RITUAL = 0;
            const int FUSION = 1;
            const int SYNCHRO = 2;
            const int XYZ = 3;
            const int PENDULUM = 4;
            if (Duel.Player != 0)
            {
                List<ClientCard> monsters = Enemy.GetMonsters();
                HashSet<int> levels = new HashSet<int>();
                bool sameLevel = false;
                bool tuner = false;
                bool nontuner = false;
                foreach (ClientCard monster in monsters)
                {
                    if (!monster.HasType(CardType.Xyz | CardType.Link))
                    {
                        if (monster.HasType(CardType.Tuner)) tuner = true;
                        else nontuner = true;
                        if (!monster.HasType(CardType.Token) && monster.Level > 0 && !levels.Add(monster.Level))
                            sameLevel = true;
                    }

                    if (monster.IsOneForXyz())
                    {
                        AI.SelectOption(XYZ);
                        return true;
                    }
                }
                if (tuner && nontuner)
                {
                    AI.SelectOption(SYNCHRO);
                    return true;
                }
                if (sameLevel)
                {
                    AI.SelectOption(XYZ);
                    return true;
                }
                ClientCard l = Enemy.SpellZone[6];
                ClientCard r = Enemy.SpellZone[7];
                if (l != null && r != null && l.LScale != r.RScale)
                {
                    AI.SelectOption(PENDULUM);
                    return true;
                }
            }
            ClientCard lastchaincard = Util.GetLastChainCard();
            if (Duel.LastChainPlayer == 1 && lastchaincard != null && !lastchaincard.IsDisabled()
                && (lastchaincard.HasType(CardType.Spell | CardType.Trap) || lastchaincard.Location == CardLocation.MonsterZone))
            {
                if (lastchaincard.HasType(CardType.Ritual))
                {
                    AI.SelectOption(RITUAL);
                    return true;
                }
                if (lastchaincard.HasType(CardType.Fusion))
                {
                    AI.SelectOption(FUSION);
                    return true;
                }
                if (lastchaincard.HasType(CardType.Synchro))
                {
                    AI.SelectOption(SYNCHRO);
                    return true;
                }
                if (lastchaincard.HasType(CardType.Xyz))
                {
                    AI.SelectOption(XYZ);
                    return true;
                }
                if (lastchaincard.IsFusionSpell())
                {
                    AI.SelectOption(FUSION);
                    return true;
                }
            }
            if (Util.IsChainTarget(Card))
            {
                AI.SelectOption(XYZ);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Clever enough
        /// </summary>
        protected bool DefaultInterruptedKaijuSlumber()
        {
            if (Card.Location == CardLocation.Grave)
            {
                AI.SelectCard(
                    _CardId.GamecieltheSeaTurtleKaiju,
                    _CardId.KumongoustheStickyStringKaiju,
                    _CardId.GadarlatheMysteryDustKaiju,
                    _CardId.RadiantheMultidimensionalKaiju,
                    _CardId.DogorantheMadFlameKaiju,
                    _CardId.ThunderKingtheLightningstrikeKaiju,
                    _CardId.JizukirutheStarDestroyingKaiju
                    );
                return true;
            }

            if (DefaultDarkHole())
            {
                AI.SelectCard(
                    _CardId.JizukirutheStarDestroyingKaiju,
                    _CardId.ThunderKingtheLightningstrikeKaiju,
                    _CardId.DogorantheMadFlameKaiju,
                    _CardId.RadiantheMultidimensionalKaiju,
                    _CardId.GadarlatheMysteryDustKaiju,
                    _CardId.KumongoustheStickyStringKaiju,
                    _CardId.GamecieltheSeaTurtleKaiju
                    );
                AI.SelectNextCard(
                    _CardId.SuperAntiKaijuWarMachineMechaDogoran,
                    _CardId.GamecieltheSeaTurtleKaiju,
                    _CardId.KumongoustheStickyStringKaiju,
                    _CardId.GadarlatheMysteryDustKaiju,
                    _CardId.RadiantheMultidimensionalKaiju,
                    _CardId.DogorantheMadFlameKaiju,
                    _CardId.ThunderKingtheLightningstrikeKaiju
                    );
                return true;
            }

            return false;
        }

        /// <summary>
        /// Clever enough.
        /// </summary>
        protected bool DefaultKaijuSpsummon()
        {
            IList<int> kaijus = new[] {
                _CardId.JizukirutheStarDestroyingKaiju,
                _CardId.GadarlatheMysteryDustKaiju,
                _CardId.GamecieltheSeaTurtleKaiju,
                _CardId.RadiantheMultidimensionalKaiju,
                _CardId.KumongoustheStickyStringKaiju,
                _CardId.ThunderKingtheLightningstrikeKaiju,
                _CardId.DogorantheMadFlameKaiju,
                _CardId.SuperAntiKaijuWarMachineMechaDogoran
            };
            foreach (ClientCard monster in Enemy.GetMonsters())
            {
                if (monster.IsCode(kaijus))
                    return Card.GetDefensePower() > monster.GetDefensePower();
            }
            ClientCard card = Enemy.MonsterZone.GetFloodgate();
            if (card != null)
            {
                AI.SelectCard(card);
                return true;
            }
            card = Enemy.MonsterZone.GetDangerousMonster();
            if (card != null)
            {
                AI.SelectCard(card);
                return true;
            }
            card = Util.GetOneEnemyBetterThanValue(Card.GetDefensePower());
            if (card != null)
            {
                AI.SelectCard(card);
                return true;
            }
            return false;
        }

        protected bool DefaultBrionacEffect()
        {
            return !Card.IsDisabled() && GetBrionacCosts().Any() && GetBrionacTargets(Card).Any();
        }

        /// <summary>
        /// Summon when we don't have monster attack higher than enemy's.
        /// </summary>
        protected bool DefaultNumberS39UtopiaTheLightningSummon()
        {
            int bestBotAttack = Util.GetBestAttack(Bot);
            return Util.IsOneEnemyBetterThanValue(bestBotAttack, false);
        }

        /// <summary>
        /// Activate if the card is attack pos, and its attack is below 5000, when the enemy monster is attack pos or not useless faceup defense pos
        /// </summary>
        protected bool DefaultNumberS39UtopiaTheLightningEffect()
        {
            return Card.IsAttack() && Card.Attack < 5000 && (Enemy.BattlingMonster.IsAttack() || Enemy.BattlingMonster.IsFacedown() || Enemy.BattlingMonster.GetDefensePower() >= Card.Attack);
        }

        /// <summary>
        /// Summon when it can and should use effect.
        /// </summary>
        protected bool DefaultEvilswarmExcitonKnightSummon()
        {
            int selfCount = Bot.GetMonsterCount() + Bot.GetSpellCount() + Bot.GetHandCount();
            int oppoCount = Enemy.GetMonsterCount() + Enemy.GetSpellCount() + Enemy.GetHandCount();
            return (selfCount - 1 < oppoCount) && DefaultEvilswarmExcitonKnightEffect();
        }

        /// <summary>
        /// Activate when we have less cards than enemy's, or the atk sum of we is lower than enemy's.
        /// </summary>
        protected bool DefaultEvilswarmExcitonKnightEffect()
        {
            int selfCount = Bot.GetMonsterCount() + Bot.GetSpellCount();
            int oppoCount = Enemy.GetMonsterCount() + Enemy.GetSpellCount();

            if (selfCount < oppoCount)
                return true;

            int selfAttack = Bot.GetMonsters().Sum(monster => (int?)monster.GetDefensePower()) ?? 0;
            int oppoAttack = Enemy.GetMonsters().Sum(monster => (int?)monster.GetDefensePower()) ?? 0;

            return selfAttack < oppoAttack;
        }

        /// <summary>
        /// Summon in main2, or when the attack of we is lower than enemy's, but not when enemy have monster higher than 2500.
        /// </summary>
        protected bool DefaultStardustDragonSummon()
        {
            int selfBestAttack = Util.GetBestAttack(Bot);
            int oppoBestAttack = Util.GetBestPower(Enemy);
            return (selfBestAttack <= oppoBestAttack && oppoBestAttack <= 2500) || Util.IsTurn1OrMain2();
        }

        /// <summary>
        /// Negate enemy's destroy effect, and revive from grave.
        /// </summary>
        protected bool DefaultStardustDragonEffect()
        {
            return (Card.Location == CardLocation.Grave) || Duel.LastChainPlayer == 1;
        }

        protected List<ClientCard> DefaultKnightmareTargets(int cardId)
        {
            if (cardId == _CardId.KnightmarePhoenix)
                return Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                    .OrderByDescending(c => c.IsFaceup() && c.IsFloodgate())
                    .ThenByDescending(c => c.IsFaceup() && c.HasType(CardType.Continuous | CardType.Field)).ToList();
            if (cardId == _CardId.KnightmareCerberus)
                return Enemy.GetMonstersInMainZone().Where(c => c.IsSpecialSummoned && !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                    .OrderByDescending(c => c.IsFloodgate()).ThenByDescending(c => c.Attack).ToList();
            if (cardId == _CardId.KnightmareUnicorn)
                return Enemy.GetMonsters().Concat(Enemy.GetSpells())
                    .Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget()).ToList();
            return new List<ClientCard>();
        }

        protected ClientCard DefaultKnightmareUnicornTarget(bool problematicOnly = false, Func<ClientCard, bool> filter = null)
        {
            List<ClientCard> targets = DefaultKnightmareTargets(_CardId.KnightmareUnicorn);
            if (filter != null)
                targets.RemoveAll(c => !filter(c));
            List<ClientCard> monsters = targets.Where(c => c.Location == CardLocation.MonsterZone).ToList();
            List<ClientCard> spells = targets.Where(c => c.Location == CardLocation.SpellZone).ToList();
            ClientCard target = Util.GetProblematicEnemyCard(monsters, spells);
            if (target != null || problematicOnly)
                return target;
            return Util.GetBestEnemyMonster(monsters) ?? spells.FirstOrDefault(c => c.IsFaceup()) ?? spells.FirstOrDefault();
        }

        protected bool DefaultCanUseKnightmare(ClientCard target)
        {
            return target != null && !target.IsShouldNotBeMonsterTarget() && Bot.Hand.Count > 0 &&
                !DefaultCheckWhetherCardIsNegated(Card) && !Bot.HasInSpellZone(_CardId.SkillDrain, true, true) &&
                !Enemy.HasInSpellZone(_CardId.SkillDrain, true, true);
        }

        // 先确认发动，再调用牌组的弃牌策略，避免拒绝发动时留下预选或改变牌组状态。
        protected bool DefaultKnightmareEffect(ClientCard target, Action selectDiscard)
        {
            if (!DefaultCanUseKnightmare(target))
                return false;
            selectDiscard();
            AI.SelectNextCard(target);
            return true;
        }

        protected IEnumerable<List<ClientCard>> DefaultKnightmareMaterials(int rating, Func<ClientCard, bool> materialFilter)
        {
            return Util.GetLinkMaterials(Bot.GetFaceupMonsters(), rating, 2, materialFilter: materialFilter)
                .Where(g => g.Select(c => c.CurrentCode).Distinct().Count() == g.Count);
        }

        protected bool DefaultKnightmareUnicornWithIP(ClientCard target, Func<ClientCard, bool> materialFilter)
        {
            if (!Bot.HasInExtra(_CardId.KnightmareUnicorn) || !DefaultCanUseKnightmare(target) ||
                DefaultCheckWhetherCardIdIsNegated(_CardId.KnightmareUnicorn))
                return false;
            var materials = DefaultKnightmareMaterials(3, c => c == Card || materialFilter(c))
                .Where(g => g.Contains(Card)).OrderBy(g => g.Count).ThenBy(g => g.Sum(c => c.Attack)).FirstOrDefault();
            if (materials == null)
                return false;
            AI.SelectCard(_CardId.KnightmareUnicorn);
            AI.SelectMaterials(materials);
            return true;
        }

        protected bool DefaultKnightmare(Func<ClientCard, bool> materialFilter, params int[] discardPriority)
        {
            ClientCard cost = Bot.Hand.FirstOrDefault(c => Bot.Hand.Count(h => h.Id == c.Id) > 1)
                ?? discardPriority.Select(id => Bot.Hand.FirstOrDefault(c => c.IsCode(id))).FirstOrDefault(c => c != null);
            ClientCard target;
            if (Card.IsCode(_CardId.KnightmareGryphon))
                target = Bot.GetGraveyardTraps().FirstOrDefault(c => !Bot.HasInSpellZone(c.Id));
            else if (Card.IsCode(_CardId.KnightmareUnicorn))
                target = DefaultKnightmareUnicornTarget(problematicOnly: Type == ExecutorType.SpSummon);
            else
                target = DefaultKnightmareTargets(Card.Id).FirstOrDefault();
            return DefaultKnightmare(materialFilter, cost, target);
        }

        protected bool DefaultKnightmare(Func<ClientCard, bool> materialFilter, ClientCard cost, ClientCard target)
        {
            if (cost == null)
                return false;
            if (Type == ExecutorType.Activate)
                return DefaultKnightmareEffect(target, () => AI.SelectCard(cost));
            if (!DefaultCanUseKnightmare(target))
                return false;

            var materials = DefaultKnightmareMaterials(Card.Data.Level, materialFilter)
                .OrderBy(g => g.Sum(c => c.Attack)).ThenBy(g => g.Count).FirstOrDefault();
            if (materials == null || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        // 仅用于主轴展开后的战斗兜底。牌组决定用装弹解场还是用刺刀抢伤害，并通过 materialFilter 保留关键怪兽。
        // 两者都要求至少三只效果怪兽做 Link-4，优先消耗攻击力合计最低的组合，场上已有足够的直接攻击伤害时保留原场面。
        protected bool DefaultBorrelFallbackSummon(Func<ClientCard, bool> materialFilter)
        {
            if (!Duel.MainPhase.CanBattlePhase || (Enemy.GetMonsterCount() == 0 && Util.GetTotalAttackingMonsterAttack(0) >= Enemy.LifePoints))
                return false;

            var materials = Util.GetLinkMaterials(Bot.GetFaceupMonsters(), 4, 3, 4,
                    c => c.HasType(CardType.Effect) && materialFilter(c))
                .OrderBy(g => g.Sum(c => c.Attack)).ThenBy(g => g.Count).FirstOrDefault();
            if (materials == null || DefaultCanDealMoreDamageSeparately(materials))
                return false;
            AI.SelectMaterials(materials);
            return true;
        }

        protected bool DefaultCanTakeWithBorreload(ClientCard attacker, ClientCard defender)
        {
            if (!attacker.IsCode(_CardId.BorreloadDragon) || DefaultCheckWhetherCardIsNegated(attacker) || !defender.IsFaceup() ||
                defender.IsMonsterHasPreventActivationEffectInBattle())
                return false;
            int zones = attacker.GetLinkedZones() & Zones.MainMonsterZones;
            return Enumerable.Range(0, 5).Any(i => (zones & (1 << i)) != 0 && Bot.MonsterZone[i] == null);
        }

        protected bool DefaultBorreloadDragonEffect()
        {
            if (DefaultCheckWhetherCardIsNegated(Card))
                return false;
            if (ActivateDescription == Util.GetStringId(_CardId.BorreloadDragon, 1) ||
                (ActivateDescription == -1 && Duel.Player == 0 && Bot.BattlingMonster == Card && Enemy.BattlingMonster != null))
                return Enemy.BattlingMonster == null || !Enemy.BattlingMonster.IsAttack() ||
                    Card.Attack - Enemy.BattlingMonster.Attack < Enemy.LifePoints;
            if (ActivateDescription != Util.GetStringId(_CardId.BorreloadDragon, 0) || Duel.LastChainPlayer == 0)
                return false;
            ClientCard target = Enemy.GetFaceupMonsters().Where(c => !c.IsShouldNotBeTarget() && !c.IsShouldNotBeMonsterTarget())
                .OrderByDescending(c => c == Enemy.BattlingMonster).ThenByDescending(c => c.GetDefensePower()).FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        protected static bool DefaultFaceUpAndCanBeMonsterTarget(ClientCard card)
        {
            return card.IsFaceup() && !card.IsShouldNotBeTarget() && !card.IsShouldNotBeMonsterTarget();
        }

        protected ClientCard DefaultGetCastelTarget()
        {
            return Util.GetProblematicEnemyCard(Enemy.GetMonsters().Where(DefaultFaceUpAndCanBeMonsterTarget).ToList(),
                Enemy.GetSpells().Where(DefaultFaceUpAndCanBeMonsterTarget));
        }

        protected bool DefaultCastelTheSkyblasterMusketeerSummon()
        {
            return DefaultGetCastelTarget() != null;
        }

        /// <summary>
        /// Bounce the problematic enemy card. Ignore the 1st effect.
        /// </summary>
        protected bool DefaultCastelTheSkyblasterMusketeerEffect()
        {
            if (ActivateDescription == Util.GetStringId(_CardId.CastelTheSkyblasterMusketeer, 0))
                return false;
            ClientCard target = DefaultGetCastelTarget()
                ?? Util.GetBestEnemyMonster(Enemy.GetMonsters().Where(DefaultFaceUpAndCanBeMonsterTarget))
                ?? Enemy.GetSpells().FirstOrDefault(DefaultFaceUpAndCanBeMonsterTarget);
            if (target != null)
            {
                AI.SelectCard(0);
                AI.SelectNextCard(target);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Summon when it should use effect, or when the attack of we is lower than enemy's, but not when enemy have monster higher than 3000.
        /// </summary>
        protected bool DefaultScarlightRedDragonArchfiendSummon()
        {
            int selfBestAttack = Util.GetBestAttack(Bot);
            int oppoBestAttack = Util.GetBestPower(Enemy);
            return (selfBestAttack <= oppoBestAttack && oppoBestAttack <= 3000) || DefaultScarlightRedDragonArchfiendEffect();
        }

        protected bool DefaultTimelordSummon()
        {
            return Bot.GetMonsterCount() == 0;
        }

        /// <summary>
        /// Activate when we have less monsters than enemy, or when enemy have more than 3 monsters.
        /// </summary>
        protected bool DefaultScarlightRedDragonArchfiendEffect()
        {
            int selfCount = Bot.GetMonsters().Count(monster => !monster.Equals(Card) && monster.IsSpecialSummoned && monster.HasType(CardType.Effect) && monster.Attack <= Card.Attack);
            int oppoCount = Enemy.GetMonsters().Count(monster => monster.IsSpecialSummoned && monster.HasType(CardType.Effect) && monster.Attack <= Card.Attack);
            return selfCount <= oppoCount && oppoCount > 0 || oppoCount >= 3;
        }

        /// <summary>
        /// Clever enough.
        /// </summary>
        protected bool DefaultHonestEffect()
        {
            if (Card.Location == CardLocation.Hand)
            {
                if (DefaultWouldEffectBeNegated(Card)) return false;
                return Bot.BattlingMonster.IsAttack() &&
                    ((Bot.BattlingMonster.Attack < Enemy.BattlingMonster.Attack) || Bot.BattlingMonster.Attack >= Enemy.LifePoints
                    || ((Bot.BattlingMonster.Attack < Enemy.BattlingMonster.Defense) && (Bot.BattlingMonster.Attack + Enemy.BattlingMonster.Attack > Enemy.BattlingMonster.Defense)));
            }

            return Util.IsTurn1OrMain2();
        }

        /// <summary>
        /// Always activate
        /// </summary>
        protected bool DefaultVaylantzWorld_ShinraBansho()
        {
            if (DefaultWouldEffectBeNegated(Card)) {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Select enemy's best monster
        /// </summary>
        protected bool DefaultVaylantzWorld_KonigWissen()
        {
            if (DefaultIsEffectLikelyToBeNegated(Card))
                return false;

            if (Card.Location == CardLocation.Hand || Card.IsFacedown())
                return true;

            // 额外怪兽区 5、6 分别对应己方第 1、3 列（从 0 开始），对方的列号左右镜像。
            var columns = Bot.GetMonsters().Select(card => card.Sequence == 5 ? 1 : card.Sequence == 6 ? 3 : card.Sequence).ToList();
            var targets = Enemy.GetFaceupMonsters()
                .Where(card => card.Sequence <= 4 && columns.Contains(4 - card.Sequence) && card.HasType(CardType.Effect) &&
                    !card.IsShouldNotBeTarget() && !card.IsShouldNotBeSpellTrapTarget())
                .OrderBy(card => card.IsFloodgate() ? 0 : card.IsMonsterDangerous() ? 1 : 2)
                .ThenByDescending(card => card.Attack).ToList();
            if (targets.Count == 0)
                return false;

            AI.SelectCard(targets);
            return true;
        }

        /// <summary>
        /// Check whether the given Bot card will be banished if it is sent to the GY.
        /// Omitting the card or passing null uses unknown type/location.
        /// </summary>
        /// <param name="card">Bot card that would be sent to the GY. Null uses unknown type/location.</param>
        /// <returns>True if the card would be banished instead of going to the GY.</returns>
        protected bool DefaultCheckWhetherBotWillBeBanished(ClientCard card = null)
        {
            if (card == null)
                return DefaultCheckWhetherBotWillBeBanished((CardType)0, (CardLocation)0);
            return DefaultCheckWhetherBotWillBeBanished((CardType)card.Type, card.Location);
        }

        /// <summary>
        /// Check whether a Bot card of the given type and location will be banished if it is sent to the GY.
        /// Type 0 skips type-filtered redirects. Location 0 is not Overlay, but also not Hand, Deck, or Monster Zone.
        /// </summary>
        /// <param name="type">Type flags of the card that would be sent to the GY. 0 means unknown.</param>
        /// <param name="location">Current location of the card that would be sent to the GY. 0 means unknown.</param>
        /// <returns>True if the card would be banished instead of going to the GY.</returns>
        protected bool DefaultCheckWhetherBotWillBeBanished(CardType type, CardLocation location = 0)
        {
            // EFFECT_CANNOT_REMOVE stops GY redirects: Artifact Lancea until end of the turn it resolves,
            // Imperial Iron Wall while face-up and not disabled in either Spell/Trap Zone.
            if (resolvedEffectIdList.Contains(_CardId.ArtifactLancea)
                || Bot.HasInSpellZone(_CardId.ImperialIronWall, true, true)
                || Enemy.HasInSpellZone(_CardId.ImperialIronWall, true, true))
                return false;

            if (dimensionShifterCount > 0)
                return true;

            List<ClientField> fields = new List<ClientField> { Bot, Enemy };

            // Face-up and not disabled: Banisher of the Light/Radiance and Kashtira Arise-Heart (no material required) only in the Monster Zone; Macro Cosmos only in the Spell/Trap Zone.
            List<int> monsterRedirectIds = new List<int>
            {
                _CardId.BanisheroftheRadiance,
                _CardId.BanisheroftheLight,
                _CardId.KashtiraAriseHeart
            };
            foreach (ClientField field in fields)
            {
                if (field.HasInMonstersZone(monsterRedirectIds, true, false, true)
                    || field.HasInSpellZone(_CardId.MacroCosmos, true, true))
                    return true;
            }

            // Retaliating "C" only redirects while Special Summoned by its own effect and still face-up in the Monster Zone.
            if (retaliatingCSummonedByOwnEffect.Any(card =>
                card != null && card.IsCode(_CardId.RetaliatingC)
                && card.Location == CardLocation.MonsterZone && card.IsFaceup() && !card.IsDisabled()))
            {
                return true;
            }

            // Masked HERO Dark Law and F.A. Hang On Mach only banish cards owned by the opponent of their controller.
            if (Enemy.HasInMonstersZone(_CardId.MaskedHERODarkLaw, true, false, true))
                return true;
            foreach (ClientCard monster in Enemy.GetMonsters())
            {
                if (monster != null && monster.IsCode(_CardId.FAHangOnMach)
                    && monster.IsFaceup() && !monster.IsDisabled() && monster.Level >= 7)
                {
                    return true;
                }
            }

            // Amorphage Goliath in a Pendulum Zone redirects non-Amorphage cards while that player controls an Amorphage monster.
            // The dump's setcode is not visible from (type, location), so treat the field condition as "will be banished".
            foreach (ClientField field in fields)
            {
                if (field.HasInPendulumZone(_CardId.AmorphageGoliath, true)
                    && field.GetMonsters().Any(monster => monster.IsFaceup() && monster.HasSetcode(_Setcode.Amorphage)))
                {
                    return true;
                }
            }

            if (DefaultIsDimensionalFissureTarget(type, location))
            {
                // Different Dimension Ground is recorded on resolve and cleared with resolvedEffectIdList at turn start.
                if (resolvedEffectIdList.Contains(_CardId.DifferentDimensionGround))
                    return true;
                foreach (ClientField field in fields)
                {
                    if (field.HasInSpellZone(_CardId.DimensionalFissure, true, true))
                        return true;
                }
                // Script counts face-up Uria/Hamon/Raviel on the controller's field (Monster Zone and Spell/Trap Zone).
                List<int> sacredBeastIds = new List<int>
                {
                    _CardId.UriaLordofSearingFlames,
                    _CardId.HamonLordofStrikingThunder,
                    _CardId.RavielLordofPhantasms
                };
                if (Enemy.HasInSpellZone(_CardId.AwakeningoftheSacredBeasts, true, true)
                    && sacredBeastIds.All(id => Enemy.HasInMonstersZone(id, faceUp: true) || Enemy.HasInSpellZone(id, faceUp: true)))
                {
                    return true;
                }
            }

            // Antihuman Intelligence ME-PSY-YA in a Pendulum Zone redirects non-monster original types.
            // Skip when type is unknown so a generic monster check does not treat it as a non-monster dump.
            if (type != 0 && ((int)type & (int)CardType.Monster) == 0)
            {
                foreach (ClientField field in fields)
                {
                    if (field.HasInPendulumZone(_CardId.AntihumanIntelligenceMEPSYYA, true))
                        return true;
                }
            }

            // Herald of the Arc Light has no IGNORE_RANGE, so it only redirects monsters from the Hand or Deck.
            if (((int)type & (int)CardType.Monster) != 0
                && ((int)location & ((int)CardLocation.Hand | (int)CardLocation.Deck)) != 0)
            {
                foreach (ClientField field in fields)
                {
                    if (field.HasInMonstersZone(_CardId.HeraldoftheArcLight, true, false, true))
                        return true;
                }
            }

            // Ryu-Ge Realm - Wyrm Winds redirects monsters leaving the Monster Zone on the opponent of its controller's turn.
            if (((int)type & (int)CardType.Monster) != 0
                && ((int)location & (int)CardLocation.MonsterZone) != 0)
            {
                if (Duel.Player == 1 && Bot.HasInSpellZone(_CardId.RyuGeRealmWyrmWinds, true, true))
                    return true;
                if (Duel.Player == 0 && Enemy.HasInSpellZone(_CardId.RyuGeRealmWyrmWinds, true, true))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Match aux.DimensionalFissureTarget: original monster type, not Overlay, and not a Spell/Trap type.
        /// Unknown type does not match. Unknown location is treated as not Overlay.
        /// </summary>
        /// <param name="type">Type flags of the dumped card.</param>
        /// <param name="location">Current location of the dumped card.</param>
        /// <returns>True if Dimensional Fissure-style redirects would apply to this dump.</returns>
        bool DefaultIsDimensionalFissureTarget(CardType type, CardLocation location)
        {
            if (type == 0)
                return false;
            if (((int)type & (int)CardType.Monster) == 0)
                return false;
            if (((int)type & ((int)CardType.Spell | (int)CardType.Trap)) != 0)
                return false;
            if (((int)location & (int)CardLocation.Overlay) != 0)
                return false;
            return true;
        }

        /// <summary>
        /// Decides whether an opponent's chain link still needs a negation response.
        /// With no argument, checks the latest link only while the chain is being built;
        /// resolution-time decisions must pass the actual solving ChainInfo.
        /// </summary>
        protected bool DefaultShouldNegateLastChain(ChainInfo chainInfo = null)
        {
            if (chainInfo == null)
            {
                if (Duel.SolvingChainIndex != 0) return false;
                chainInfo = Duel.CurrentChainInfo.LastOrDefault();
            }
            if (chainInfo == null || chainInfo.ActivatePlayer != 1 || chainInfo.RelatedCard == null) return false;

            int chainIndex = Duel.CurrentChainInfo.IndexOf(chainInfo);
            if (chainIndex < 0 || Duel.NegatedChainIndexList.Contains(chainIndex + 1)) return false;
            if (Duel.SolvingChainIndex > 0 && chainIndex >= Duel.SolvingChainIndex) return false;

            int originId = chainInfo.ActivateAlias > 0 ? chainInfo.ActivateAlias : chainInfo.ActivateId;
            if (DefaultIsCardNameNegated(originId)) return false;

            ClientCard relatedCard = chainInfo.RelatedCard;
            NamedCard cardData = NamedCard.Get(chainInfo.ActivateId);
            CardType cardType = (CardType)chainInfo.ActivateType;
            if (cardType == 0 && cardData != null) cardType = (CardType)cardData.Type;
            if ((cardType & CardType.Monster) != 0 && cardData != null
                && cardData.HasSetcode(_Setcode.TimeLord) && Duel.Phase == DuelPhase.Standby) return false;

            bool remainsFaceupOnField = relatedCard.IsOnField() && relatedCard.IsFaceup();
            if (remainsFaceupOnField && relatedCard.IsDisabled()) return false;
            if (DefaultWouldEffectBeNegatedByFieldState(
                cardType, chainInfo.ActivateLocation, chainInfo.ActivateController,
                chainInfo.ActivateSequence, remainsFaceupOnField, relatedCard)) return false;

            PendingChainNegation pending;
            if (pendingChainNegations.TryGetValue(chainInfo, out pending)
                && pending.ExpectedSourceChainIndex < Duel.CurrentChainInfo.Count
                && (Duel.SolvingChainIndex == 0 || pending.ExpectedSourceChainIndex < Duel.SolvingChainIndex - 1)
                && !Duel.NegatedChainIndexList.Contains(pending.ExpectedSourceChainIndex + 1))
            {
                ChainInfo sourceChain = Duel.CurrentChainInfo[pending.ExpectedSourceChainIndex];
                if (sourceChain.ActivatePlayer == 0 && sourceChain.RelatedCard == pending.SourceCard
                    && !DefaultWouldEffectBeNegated(pending.SourceCard))
                {
                    if (sourceChain.IsActivateCode(_CardId.CalledByTheGrave)
                        && !sourceChain.Targets.Any(card => card != null && card.Location == CardLocation.Grave
                            && card.GetOriginCode() == originId)) return true;
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Record a committed card-name negation only for matching opponent links already in this chain.
        /// Call immediately before accepting the activation. Later same-name links resolve first and are not covered.
        /// The plan affects response strategy only, never effect or summon negation predictions.
        /// </summary>
        protected void DefaultAddPendingChainNegation(ClientCard source, int cardId)
        {
            if (source == null || cardId <= 0 || Duel.SolvingChainIndex != 0) return;
            NamedCard cardData = NamedCard.Get(cardId);
            int originId = cardData != null && cardData.Alias != 0 ? cardData.Alias : cardId;
            foreach (ChainInfo chainInfo in Duel.CurrentChainInfo)
            {
                int chainOriginId = chainInfo.ActivateAlias > 0 ? chainInfo.ActivateAlias : chainInfo.ActivateId;
                if (chainInfo.ActivatePlayer == 1 && chainOriginId == originId)
                {
                    pendingChainNegations[chainInfo] = new PendingChainNegation
                    {
                        SourceCard = source,
                        ExpectedSourceChainIndex = Duel.CurrentChainInfo.Count
                    };
                }
            }
        }

        /// <summary>
        /// Checks whether an effect activated by this card will definitely be negated.
        /// Set leavesFieldAsCost when the activation cost removes this monster from the field.
        /// </summary>
        protected bool DefaultWouldEffectBeNegated(ClientCard card, bool leavesFieldAsCost = false)
        {
            if (card == null) return true;
            if (DefaultIsCardNameNegated(card.GetOriginCode())) return true;

            // IsDisabled does not identify the source, so leaving as cost ignores it to allow escaping Skill Drain.
            // Known limitation: Veiler/Impermanence still negate effects activated under them despite that cost,
            // including when their negation overlaps Skill Drain; distinguishing these sources is intentionally omitted.
            bool remainsFaceupOnField = !leavesFieldAsCost && card.IsOnField() && card.IsFaceup();
            if (remainsFaceupOnField && card.IsDisabled()) return true;

            return DefaultWouldEffectBeNegatedByFieldState(
                DefaultGetCardType(card), card.Location, card.Controller, card.Sequence, remainsFaceupOnField, card);
        }

        /// <summary>
        /// Checks only resolved card-name negation, normalizing alternate card IDs through the database alias.
        /// Pending targets are not negated yet and must not suppress responses to later chain links.
        /// </summary>
        protected bool DefaultIsCardNameNegated(int cardId)
        {
            NamedCard cardData = NamedCard.Get(cardId);
            int originId = cardData != null && cardData.Alias != 0 ? cardData.Alias : cardId;
            return originId > 0 && (crossoutDesignatorIdList.Contains(originId)
                || (calledbytheGraveIdCountMap.ContainsKey(originId) && calledbytheGraveIdCountMap[originId] > 0));
        }

        /// <summary>
        /// Checks whether the bot's effect will probably be negated, including easy responses from the opponent.
        /// </summary>
        protected bool DefaultIsEffectLikelyToBeNegated(ClientCard card, bool leavesFieldAsCost = false)
        {
            if (card == null || DefaultWouldEffectBeNegated(card, leavesFieldAsCost)) return true;

            CardType cardType = DefaultGetCardType(card);
            bool isCardActivation = (cardType & (CardType.Spell | CardType.Trap)) != 0
                && (card.Location == CardLocation.Hand || card.IsOnField() && card.IsFacedown());
            if (!isCardActivation) return false;

            return DefaultIsSpellOrTrapActivationLikelyToBeNegated(
                cardType, card.Location == CardLocation.Hand);
        }

        /// <summary>
        /// Predicts the bot's effect from an explicit off-field activation location, for example after searching or sending a card to the GY.
        /// On-field activations require a ClientCard so that its current state and column are available.
        /// </summary>
        protected bool DefaultIsEffectLikelyToBeNegated(int cardId, CardLocation activateLocation)
        {
            if (activateLocation != CardLocation.Hand && activateLocation != CardLocation.Grave
                && activateLocation != CardLocation.Removed && activateLocation != CardLocation.Deck
                && activateLocation != CardLocation.Extra)
                throw new ArgumentOutOfRangeException(nameof(activateLocation), "Use a ClientCard for on-field activations.");

            if (DefaultIsCardNameNegated(cardId)) return true;
            NamedCard cardData = NamedCard.Get(cardId);
            CardType cardType = cardData != null ? (CardType)cardData.Type : 0;
            if (DefaultWouldEffectBeNegatedByFieldState(
                cardType, activateLocation, 0, -1, false)) return true;

            return activateLocation == CardLocation.Hand
                && DefaultIsSpellOrTrapActivationLikelyToBeNegated(cardType, true);
        }

        /// <summary>
        /// Predicts a new field entry using the printed card type; its previous location and disabled state do not carry over.
        /// Use an effect check for an activation by a card already on the field.
        /// </summary>
        protected bool DefaultWouldCardBeNegatedOnField(ClientCard card)
        {
            return card == null || DefaultWouldCardBeNegatedOnField(card.Id);
        }

        protected bool DefaultWouldCardBeNegatedOnField(int cardId)
        {
            if (DefaultIsCardNameNegated(cardId)) return true;
            NamedCard cardData = NamedCard.Get(cardId);
            CardType cardType = cardData != null ? (CardType)cardData.Type : 0;
            CardLocation location = (cardType & CardType.Monster) != 0
                ? CardLocation.MonsterZone
                : CardLocation.SpellZone;
            return DefaultWouldEffectBeNegatedByFieldState(cardType, location, 0, -1, true);
        }

        private static CardType DefaultGetCardType(ClientCard card)
        {
            CardType cardType = (CardType)card.Type;
            if (cardType == 0 && card.Data != null)
            {
                cardType = (CardType)card.Data.Type;
            }
            return cardType;
        }

        private bool DefaultWouldEffectBeNegatedByFieldState(
            CardType cardType, CardLocation activateLocation, int controller, int sequence, bool remainsFaceupOnField,
            ClientCard effectCard = null)
        {
            if ((cardType & CardType.Monster) != 0
                && activateLocation == CardLocation.MonsterZone)
            {
                // Assume Bagooska forces non-Link monsters into Defense Position instead of tracking activation position.
                // This deliberately overestimates negation if it starts applying later in the chain or a monster
                // is unaffected by its position change.
                if ((cardType & CardType.Link) == 0 && DefaultCheckWhetherNumber41IsActive()) return true;

                // Unlike the Royal Decree family, Skill Drain stops applying once the monster is no longer face-up on the field.
                // Existing cards use their synchronized disabled state to respect immunity; future entries have no effectCard.
                // A newly activated copy only applies after its chain link resolves; other active copies still apply.
                if (remainsFaceupOnField && (effectCard == null || effectCard.IsDisabled())
                    && Bot.SpellZone.Concat(Enemy.SpellZone).Any(card =>
                    card != null && card.IsCode(_CardId.SkillDrain) && card.IsFaceup() && !card.IsDisabled()
                    && !Duel.CurrentChainInfo.Where((chain, index) => Duel.SolvingChainIndex == 0
                        || index < Duel.SolvingChainIndex || Duel.NegatedChainIndexList.Contains(index + 1))
                        .Any(chain => chain.RelatedCard == card))) return true;
            }

            bool isSpellOrTrapActivation = activateLocation == CardLocation.Hand
                || activateLocation == CardLocation.SpellZone
                || activateLocation == CardLocation.FieldZone
                || activateLocation == CardLocation.PendulumZone;
            if ((cardType & (CardType.Spell | CardType.Trap)) != 0 && isSpellOrTrapActivation)
            {
                bool isSpell = (cardType & CardType.Spell) != 0;
                bool isTrap = (cardType & CardType.Trap) != 0;

                if (isSpell && (Bot.HasInMonstersZone(_CardId.SpellCanceller, true, false, true)
                    || Enemy.HasInMonstersZone(_CardId.SpellCanceller, true, false, true)
                    || Bot.HasInMonstersZone(_CardId.SwordsmanLV7, true, false, true)
                    || Enemy.HasInMonstersZone(_CardId.SwordsmanLV7, true, false, true))) return true;
                if (isSpell && (Bot.HasInSpellZone(_CardId.ImperialOrder, true, true)
                    || Enemy.HasInSpellZone(_CardId.ImperialOrder, true, true))
                    && !Util.ChainContainsCard(_CardId.ImperialOrder)) return true;

                if (isTrap && (Bot.HasInMonstersZone(_CardId.Jinzo, true, false, true)
                    || Enemy.HasInMonstersZone(_CardId.Jinzo, true, false, true))) return true;
                if (isTrap && (Bot.HasInSpellZone(_CardId.RoyalDecreel, true, true)
                    || Enemy.HasInSpellZone(_CardId.RoyalDecreel, true, true))
                    && !Util.ChainContainsCard(_CardId.RoyalDecreel)) return true;

                bool isInSpellTrapZone = activateLocation == CardLocation.SpellZone;
                if (isInSpellTrapZone && sequence >= 0 && sequence < 5)
                {
                    int botSequence = controller == 1 ? 4 - sequence : sequence;
                    if (infiniteImpermanenceNegatedColumns.Contains(botSequence)) return true;
                }
            }

            return false;
        }

        private bool DefaultIsSpellOrTrapActivationLikelyToBeNegated(CardType cardType, bool activatesFromHand)
        {
            bool isSpell = (cardType & CardType.Spell) != 0;
            bool isTrap = (cardType & CardType.Trap) != 0;
            if (!isSpell && !isTrap) return false;

            // Assume that the opponent won't activate Naturia Beast or Exterio if their deck is insufficient.
            // TODO: Macro Cosmos check for Naturia.
            // TODO: Check can counter negate Naturia.
            const int NATURIA_DECK_HOLD = 2;
            foreach (ClientCard monster in Enemy.GetFaceupMonsters())
            {
                if (DefaultWouldEffectBeNegated(monster)) continue;

                if ((cardType & CardType.Counter) == 0
                    && Enemy.Deck.Count > NATURIA_DECK_HOLD && Enemy.Graveyard.Count > 0
                    && monster.IsCode(_CardId.NaturalExterio)) return true;

                if (isSpell)
                {
                    if (Enemy.Deck.Count > 2 * NATURIA_DECK_HOLD
                        && monster.IsCode(_CardId.NaturiaBeast)) return true;
                    if (monster.IsCode(_CardId.HorusTheBlackFlameDragonLV8)) return true;
                }
            }

            if (!activatesFromHand || isSpell && (cardType & CardType.Field) != 0) return false;

            for (int i = 0; i < 5; i++)
            {
                if (Bot.SpellZone[i] == null && !infiniteImpermanenceNegatedColumns.Contains(i)) return false;
            }

            return true;
        }

        protected int GetCalledbytheGraveIdCount(int cardId)
        {
            NamedCard cardData = NamedCard.Get(cardId);
            int originId = cardData != null && cardData.Alias != 0 ? cardData.Alias : cardId;
            if (!calledbytheGraveIdCountMap.ContainsKey(originId)) return 0;
            return calledbytheGraveIdCountMap[originId];
        }

        protected bool DefaultCheckWhetherNumber41IsActive()
        {
            return Bot.MonsterZone.Concat(Enemy.MonsterZone).Any(card =>
                card != null && card.IsFaceup() && card.IsCode(_CardId.Number41BagooskatheTerriblyTiredTapir)
                && card.IsDefense() && !card.IsDisabled());
        }

        protected virtual bool DefaultSetForDiabellze()
        {
            if (Card == null) return false;
            if (Card.Id == _CardId.PotOfExtravagance) return false;
            if (Enemy.HasInMonstersZone(_CardId.DiabellzeOfTheOriginalSin, true, faceUp: true) && Card.HasType(CardType.Spell) && !Card.HasType(CardType.QuickPlay))
            {
                if (Bot.SpellZone.Any(c => c != null && Duel.MainPhase.ActivableCards.Contains(c) && c.HasType(CardType.Spell) && !Card.HasType(CardType.QuickPlay) && c.IsFacedown()))
                {
                    return false;
                }
                foreach (CardExecutor exec in Executors)
                {
                    if (exec.Type == ExecutorType.Activate && Card.IsOriginalCode(exec.CardId))
                    {
                        if (exec.Func == null || exec.Func())
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Check whether bot can search cards from deck.
        /// </summary>
        /// <returns></returns>
        protected bool DefaultCheckWhetherBotCanSearch()
        {
            if (resolvedEffectIdList.Contains(_CardId.LockBird))
                return false;
            if (mistakenArrestAffectedCount > 0)
                return false;
            if (Bot.HasInMonstersZone(_CardId.ThunderKingRaiOh, notDisabled: true, faceUp: true)
                || Enemy.HasInMonstersZone(_CardId.ThunderKingRaiOh, notDisabled: true, faceUp: true))
                return false;
            if (Enemy.HasInMonstersZone(_CardId.ThunderDragonColossus, notDisabled: true, faceUp: true))
                return false;
            if (Bot.HasInSpellZone(_CardId.DeckLockdown, notDisabled: true, faceUp: true)
                || Enemy.HasInSpellZone(_CardId.DeckLockdown, notDisabled: true, faceUp: true)
                || Bot.HasInSpellZone(_CardId.Mistake, notDisabled: true, faceUp: true)
                || Enemy.HasInSpellZone(_CardId.Mistake, notDisabled: true, faceUp: true))
                return false;
            if (Enemy.HasInSpellZone(_CardId.DoomZDestruction, notDisabled: true, faceUp: true))
                return false;
            return true;
        }

        /// <summary>
        /// Check whether bot can draw cards.
        /// </summary>
        /// <returns></returns>
        protected bool DefaultCheckWhetherBotCanDraw()
        {
            if (resolvedEffectIdList.Contains(_CardId.LockBird))
                return false;
            return true;
        }

        /// <summary>
        /// Check whether enemy can draw cards.
        /// </summary>
        /// <returns></returns>
        protected bool DefaultCheckWhetherEnemyCanDraw()
        {
            if (resolvedEffectIdList.Contains(_CardId.LockBird))
                return false;
            return true;
        }

        // TODO: Delete me
        protected bool DefaultCheckWhetherCardIsNegated(ClientCard card, bool leavesFieldAsCost = false)
        {
            return DefaultIsEffectLikelyToBeNegated(card, leavesFieldAsCost);
        }

        // TODO: Delete me
        protected bool DefaultCheckWhetherCardIdIsNegated(int cardId)
        {
            return DefaultIsCardNameNegated(cardId);
        }

        // TODO: Delete me
        protected bool DefaultCheckWhetherSpellActivateWillBeNegated(ClientCard card)
        {
            return DefaultWouldEffectBeNegated(card);
        }

        // TODO: Delete me
        protected bool DefaultSpellWillBeNegated(ClientCard card = null)
        {
            return DefaultWouldEffectBeNegated(card ?? Card);
        }

        // TODO: Delete me
        protected bool DefaultTrapWillBeNegated(ClientCard card = null)
        {
            return DefaultWouldEffectBeNegated(card ?? Card);
        }

    }
}
