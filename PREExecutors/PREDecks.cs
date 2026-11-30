using System;
using System.Collections.Generic;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    // =========================================================================
    //  IA generica com a Lei da Energia (substituta do "Feelin' Lucky").
    //  Use como "motor" com qualquer deck seu.
    // =========================================================================
    [Deck("PREGeneric", "AI_PREGeneric")]
    public class PREGenericExecutor : PREBase
    {
        protected override string DeckTag { get { return "Generica"; } }

        public PREGenericExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // =========================================================================
    //  Yugi
    // =========================================================================
    public static class YugiIds
    {
        public const int DarkMagician = 46986414;
        public const int DarkMagicianGirl = 38033121;
        public const int MagiciansRod = 7084129;
        public const int ApprenticeIllusionMagician = 30603688;
        public const int SilentSwordsman = 15180041;
        public const int SilentSwordsmanLV3 = 1995985;
        public const int SilentSwordsmanLV5 = 74388798;
        public const int SilentSwordsmanLV7 = 37267041;
        public const int SilentSwordsmanZero = 39321065;
        public const int BigShieldGardna = 65240384;
        public const int BusterBlader = 78193831;
        public const int DarkMagicAttack = 2314238;
        public const int ThousandKnives = 63391643;
        public const int DarkMagicalCircle = 47222536;
        public const int IllusionMagic = 73616671;
        public const int SilentSwordSlash = 18563744;
        public const int EyeOfTimaeus = 1784686;
        public const int MagicianNavigation = 7922915;
        public const int EternalSoul = 48680970;
        public const int SagesStone = 13604200;
        public const int MagicalHats = 81210420;
        public const int DarkPaladin = 98502113;
        public const int DMGDragonKnight = 43892408;
        public const int DMDragonKnight = 41721210;
        public const int TheDarkMagicians = 50237654;
        public const int DarkCavalry = 73452089;
        public const int AmuletDragon = 75380687;
        // moderno
        public const int Mahad = 71703785;
        public const int Mana = 42006475;
        public const int MagiciansSouls = 97631303;
        public const int TimaeusUnitedDragon = 3078380;
        public const int SkilledDarkMagician = 73752131;
        public const int MagicianOfDarkIllusion = 35191415;
        public const int DMMagicianOfBlackMagic = 342673;
        public const int SoulServant = 23020408;
        public const int Magikuriboh = 31699677;
        public const int DarkMagicInheritance = 41735184;
        public const int SecretsOfDarkMagic = 59514116;
        public const int BondBetweenTeacherAndStudent = 60709218;
        public const int DarkMagicTwinBurst = 70168345;
        public const int DarkMagicVeil = 82404868;
        public const int MagiciansCombination = 86509711;
        public const int DarkMagicExpanded = 111280;
        public const int MagiciansSalvation = 95477924;
        public const int MasterOfChaos = 85059922;
        public const int RedEyesDarkDragoon = 37818794;
        public const int DMKnightOfDragonMagic = 5829717;
    }

    public abstract class PREYugiBase : PREBase
    {
        protected PREYugiBase(GameAI ai, Duel duel) : base(ai, duel) { }

        protected bool ControlsDM()
        {
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(YugiIds.DarkMagician, YugiIds.DMDragonKnight, YugiIds.MagicianOfDarkIllusion, YugiIds.DMMagicianOfBlackMagic));
        }

        protected override bool HasFloater()
        {
            return Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(YugiIds.SilentSwordsman, YugiIds.Mahad, YugiIds.Mana, YugiIds.TheDarkMagicians, YugiIds.AmuletDragon));
        }

        protected override bool HasReactiveMonsterEffect()
        {
            if (base.HasReactiveMonsterEffect()) return true;
            if (Bot.HasInHand(YugiIds.Magikuriboh) || Bot.HasInHand(YugiIds.Mana)) return true;
            return Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(YugiIds.DarkPaladin, YugiIds.DarkCavalry, YugiIds.DMGDragonKnight, YugiIds.SilentSwordsman, YugiIds.RedEyesDarkDragoon));
        }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(YugiIds.DarkMagician, YugiIds.DarkMagicianGirl)) v += 600; // motor do deck
            return v;
        }

        protected override IList<int> SummonPriority()
        {
            return new[] {
                YugiIds.DarkPaladin, YugiIds.RedEyesDarkDragoon, YugiIds.DMDragonKnight, YugiIds.AmuletDragon, YugiIds.MasterOfChaos,
                YugiIds.TheDarkMagicians, YugiIds.DMKnightOfDragonMagic, YugiIds.DarkCavalry, YugiIds.DMGDragonKnight,
                YugiIds.DarkMagician, YugiIds.DarkMagicianGirl, YugiIds.SilentSwordsmanLV7, YugiIds.SilentSwordsmanLV5,
                YugiIds.MagiciansRod, YugiIds.ApprenticeIllusionMagician, YugiIds.SkilledDarkMagician
            };
        }

        protected bool ApprenticeSpSummon()
        {
            // Invocar (1 Energia) + buscar o Dark Magician (1 Energia): sem as duas, guarda para depois
            if (Left >= 90) return true;
            if (Left >= 2) return true;
            return Left >= 1 && Bot.HasInHand(YugiIds.DarkMagician) && Bot.GetMonsterCount() >= 1 && !NormalSummonedThisTurn;
        }

        protected bool SilentSwordsmanSpSummon()
        {
            ClientCard t = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasRace(CardRace.Warrior)
                && !c.IsCode(YugiIds.SilentSwordsman, YugiIds.SilentSwordsmanLV5, YugiIds.SilentSwordsmanLV7) && c.Attack <= 1500)
                .OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (t == null || Left < 2) return false;
            AI.SelectCard(t);
            return CanSpend(false);
        }

        /// <summary>Ilusao Magica: tributa um Mago fraco para buscar 2 Dark Magician.</summary>
        protected bool IllusionMagic()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            if (Bot.Hand.Count(c => c.IsCode(YugiIds.DarkMagician)) >= 2) return false;
            ClientCard fodder = Bot.GetMonsters().Where(c => c.IsFaceup() && c.HasRace(CardRace.SpellCaster)
                && !c.IsCode(YugiIds.DarkMagician, YugiIds.DarkMagicianGirl) && c.Attack <= 2000).OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (fodder == null) return false;
            AI.SelectCard(fodder);
            return true;
        }

        protected bool EyeOfTimaeus()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            ClientCard dm = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(YugiIds.DarkMagician, YugiIds.DarkMagicianGirl));
            if (dm == null) return false;
            AI.SelectCard(dm);
            return true;
        }

        protected bool SagesStone()
        {
            return SpellOk() && Duel.Player == 0 && Bot.GetMonsterCount() < 5;
        }

        protected bool DarkMagicAttack()
        {
            return SpellOk() && Duel.Player == 0 && Enemy.GetSpellCount() >= 1;
        }

        protected bool ThousandKnives()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            ClientCard t = BestEnemyMonster();
            if (t == null) return false;
            AI.SelectCard(t);
            return true;
        }

        protected bool SilentSwordSlash()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (Duel.Player != 0 || !MyMainPhase()) return false;
                AI.SelectCard(YugiIds.SilentSwordsmanLV3, YugiIds.SilentSwordsman, YugiIds.SilentSwordsmanZero, YugiIds.SilentSwordsmanLV5);
                return true;
            }
            ClientCard mine = null;
            if (OpponentChaining())
                mine = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.HasSetcode(0xe7) && Util.IsChainTarget(c));
            if (mine == null && Bot.UnderAttack && Bot.BattlingMonster != null && Bot.BattlingMonster.HasSetcode(0xe7) && AttackerIsThreat())
                mine = Bot.BattlingMonster;
            if (mine == null) return false;
            AI.SelectCard(mine);
            return true;
        }
    }

    [Deck("PRE_YugiClassico", "AI_PRE_YugiClassico")]
    public class PREYugiClassicoExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Classico"; } }

        public PREYugiClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.SpSummon, YugiIds.ApprenticeIllusionMagician, ApprenticeSpSummon);
            Add(ExecutorType.SpSummon, YugiIds.SilentSwordsman, SilentSwordsmanSpSummon);
            Add(ExecutorType.Activate, YugiIds.IllusionMagic, IllusionMagic);
            Add(ExecutorType.Activate, YugiIds.EyeOfTimaeus, EyeOfTimaeus);
            Add(ExecutorType.Activate, YugiIds.SagesStone, SagesStone);
            Add(ExecutorType.Activate, YugiIds.DarkMagicAttack, DarkMagicAttack);
            Add(ExecutorType.Activate, YugiIds.ThousandKnives, ThousandKnives);
            Add(ExecutorType.Activate, YugiIds.SilentSwordSlash, SilentSwordSlash);
            Add(ExecutorType.MonsterSet, YugiIds.BigShieldGardna, MarkNS);
            RegisterCommon();
            RegisterGeneric();
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                YugiIds.DarkMagician, YugiIds.DarkMagicalCircle, YugiIds.EternalSoul, YugiIds.MagicianNavigation,
                YugiIds.ThousandKnives, YugiIds.DarkMagicAttack, YugiIds.IllusionMagic, YugiIds.SilentSwordsmanLV3, YugiIds.SilentSwordsman
            };
        }
    }

    [Deck("PRE_YugiModerno", "AI_PRE_YugiModerno")]
    public class PREYugiModernoExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Moderno"; } }

        public PREYugiModernoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.SpSummon, YugiIds.ApprenticeIllusionMagician, ApprenticeSpSummon);
            Add(ExecutorType.SpSummon, YugiIds.SilentSwordsman, SilentSwordsmanSpSummon);
            Add(ExecutorType.Activate, YugiIds.IllusionMagic, IllusionMagic);
            Add(ExecutorType.Activate, YugiIds.EyeOfTimaeus, EyeOfTimaeus);
            Add(ExecutorType.Activate, YugiIds.DarkMagicAttack, DarkMagicAttack);
            Add(ExecutorType.Activate, YugiIds.ThousandKnives, ThousandKnives);
            Add(ExecutorType.Activate, YugiIds.DarkMagicVeil, DarkMagicVeil);
            Add(ExecutorType.Activate, YugiIds.DarkMagicTwinBurst, TwinBurst);
            Add(ExecutorType.Activate, YugiIds.DarkMagicInheritance, () => SpellOk() && Bot.Graveyard.Count(c => c.IsSpell()) >= 2);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool DarkMagicVeil()
        {
            if (!SpellOk() || Duel.Player != 0 || Bot.LifePoints <= 2500) return false;
            ClientCard pick = Bot.Hand.Concat(Bot.Graveyard).Where(c => c.IsMonster() && c.HasRace(CardRace.SpellCaster) && c.HasAttribute(CardAttribute.Dark) && c.IsCanRevive())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (pick == null || pick.Attack < 2000) return false;
            AI.SelectCard(pick);
            return true;
        }

        private bool TwinBurst()
        {
            if (!SpellOk() || Duel.Player != 0 || !InBattlePhase() && Duel.Phase != DuelPhase.Main1) return false;
            ClientCard dm = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(YugiIds.DarkMagician));
            if (dm == null) return false;
            if (!Util.IsOneEnemyBetterThanValue(dm.Attack, false) && Enemy.GetMonsterCount() > 0) return false;
            AI.SelectCard(dm);
            return true;
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                YugiIds.DarkMagician, YugiIds.DarkMagicalCircle, YugiIds.MagiciansSalvation, YugiIds.EternalSoul, YugiIds.BondBetweenTeacherAndStudent,
                YugiIds.MagicianNavigation, YugiIds.ThousandKnives, YugiIds.DarkMagicAttack, YugiIds.SoulServant, YugiIds.DarkMagicTwinBurst
            };
        }
    }

    // =========================================================================
    //  Joey
    // =========================================================================
    public static class JoeyIds
    {
        public const int RedEyesBlackDragon = 74677422;
        public const int TimeWizard = 71625222;
        public const int BabyDragon = 88819587;
        public const int BlackDragonsChick = 36262024;
        public const int Jinzo = 77585513;
        public const int GracefulDice = 74137509;
        public const int SkullDice = 126218;
        public const int ShieldAndSword = 52097679;
        public const int InfernoFireBlast = 52684508;
        public const int RedEyesFusion = 6172122;
        public const int CopyCat = 26376390;
        public const int Metalmorph = 68540058;
        public const int RedEyesWyvern = 67300516;
        public const int RedEyesBlackMetalDragon = 64335804;
        public const int GearfriedIronKnight = 423705;
        public const int RedEyesDarkDragoon = 37818794;
        public const int RedEyesSlashDragon = 21140872;
        public const int BlackSkullDragon = 11901678;
        public const int MeteorBlackDragon = 90660762;
        public const int ThousandDragon = 41462083;
        public const int DarkBlade = 86805855;
        public const int AlligatorsSwordDragon = 3366982;
        public const int FlameSwordsman = 45231177;
        public const int UltimateFlameSwordsman = 324483;
        public const int RedEyesBlackDragonSword = 19747827;
        // moderno
        public const int RedEyesAlternative = 18491580;
        public const int RedEyesDarknessMetal = 88264978;
        public const int RedEyesBabyDragon = 58257569;
        public const int RedEyesRetro = 53485634;
        public const int RedEyesSoul = 6556909;
        public const int GearfriedRedEyes = 85651167;
        public const int RedEyesFullmetal = 80870883;
        public const int BlackMetalDragon = 93969023;
        public const int MeteorDragonImpact = 17871506;
        public const int BlackStoneOfLegend = 66574418;
        public const int RedEyesInsight = 92353449;
        public const int CardsOfTheRedStone = 32566831;
        public const int RedEyesSpirit = 44397496;
        public const int ReturnOfTheRedEyes = 39387565;
        public const int RedEyesBurn = 71782404;
        public const int RedEyesFangWithChain = 57135971;
        public const int ArchfiendBlackSkullDragon = 45349196;
        public const int MeteorBlackComet = 30086349;
    }

    public abstract class PREJoeyBase : PREBase
    {
        protected PREJoeyBase(GameAI ai, Duel duel) : base(ai, duel) { }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(JoeyIds.RedEyesBlackDragon)) v += 500;
            return v;
        }

        protected override IList<int> SummonPriority()
        {
            return new[] {
                JoeyIds.RedEyesDarkDragoon, JoeyIds.MeteorBlackComet, JoeyIds.ArchfiendBlackSkullDragon, JoeyIds.RedEyesSlashDragon,
                JoeyIds.BlackSkullDragon, JoeyIds.MeteorBlackDragon, JoeyIds.UltimateFlameSwordsman, JoeyIds.ThousandDragon,
                JoeyIds.RedEyesBlackDragonSword, JoeyIds.DarkBlade, JoeyIds.AlligatorsSwordDragon, JoeyIds.FlameSwordsman,
                JoeyIds.RedEyesDarknessMetal, JoeyIds.RedEyesBlackMetalDragon, JoeyIds.RedEyesBlackDragon, JoeyIds.RedEyesAlternative,
                JoeyIds.Jinzo, JoeyIds.GearfriedRedEyes
            };
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                JoeyIds.RedEyesBlackDragon, JoeyIds.RedEyesFusion, JoeyIds.ReturnOfTheRedEyes, JoeyIds.RedEyesSpirit,
                JoeyIds.BlackStoneOfLegend, JoeyIds.RedEyesFangWithChain, JoeyIds.RedEyesBurn, JoeyIds.BlackDragonsChick
            };
        }

        /// <summary>Time Wizard: so arrisca a moeda quando o lado do oponente vale mais que o meu.</summary>
        protected bool TimeWizard()
        {
            if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
            int mine = Bot.GetMonsters().Sum(c => MonsterValue(c));
            int theirs = Enemy.GetMonsters().Sum(c => MonsterValue(c));
            if (theirs <= mine || Enemy.GetMonsterCount() == 0) return false;
            return CanSpend(theirs >= mine + 2000);
        }

        protected bool GracefulDice()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            return InBattlePhase() && Bot.GetMonsters().Any(c => c.IsAttack()) && Bot.BattlingMonster != null;
        }

        protected bool SkullDice()
        {
            if (Enemy.GetMonsterCount() == 0) return false;
            if (Duel.Player == 1) return AttackerIsThreat();
            return InBattlePhase() && Bot.BattlingMonster != null && Enemy.BattlingMonster != null;
        }

        protected bool InfernoFireBlast()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            ClientCard rebd = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(JoeyIds.RedEyesBlackDragon));
            if (rebd == null) return false;
            // dano direto so se for letal ou se o dragao ja atacou (Main 2)
            if (Enemy.LifePoints <= 2400 || (Duel.Phase == DuelPhase.Main2 && rebd.Attacked))
            {
                AI.SelectCard(rebd);
                return true;
            }
            return false;
        }

        protected bool BlackDragonsChick()
        {
            return Bot.HasInHand(JoeyIds.RedEyesBlackDragon) && CanSpend(false);
        }
    }

    [Deck("PRE_JoeyClassico", "AI_PRE_JoeyClassico")]
    public class PREJoeyClassicoExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Classico"; } }

        public PREJoeyClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            Add(ExecutorType.Activate, JoeyIds.InfernoFireBlast, InfernoFireBlast);
            Add(ExecutorType.Activate, JoeyIds.ShieldAndSword, () => false);
            Add(ExecutorType.Activate, JoeyIds.BlackDragonsChick, BlackDragonsChick);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    [Deck("PRE_JoeyModerno", "AI_PRE_JoeyModerno")]
    public class PREJoeyModernoExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Moderno"; } }

        public PREJoeyModernoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            Add(ExecutorType.Activate, JoeyIds.InfernoFireBlast, InfernoFireBlast);
            Add(ExecutorType.Activate, JoeyIds.BlackDragonsChick, BlackDragonsChick);
            Add(ExecutorType.Activate, JoeyIds.BlackStoneOfLegend, BlackStone);
            Add(ExecutorType.Activate, JoeyIds.RedEyesBurn, () => Bot.LifePoints > Enemy.LifePoints || Enemy.LifePoints <= 2400);
            Add(ExecutorType.Activate, JoeyIds.CardsOfTheRedStone, () => SpellOk() && Bot.Hand.Count(c => c.IsCode(JoeyIds.RedEyesBlackDragon)) >= 1);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool BlackStone()
        {
            if (Card.Location == CardLocation.Grave)
                return MyMainPhase() && !Bot.HasInHand(JoeyIds.BlackStoneOfLegend);
            // tributa para trazer um Red-Eyes do deck: vale a Energia
            if (!MyMainPhase() || Bot.GetMonsterCount() >= 5) return false;
            AI.SelectCard(JoeyIds.RedEyesBlackDragon, JoeyIds.RedEyesBlackMetalDragon);
            return CanSpend(true);
        }
    }

    // =========================================================================
    //  Kaiba
    // =========================================================================
    public static class KaibaIds
    {
        public const int BlueEyesWhiteDragon = 89631139;
        public const int LordOfD = 17985575;
        public const int Kaibaman = 34627841;
        public const int WhiteStoneOfAncients = 71039903;
        public const int MaidenWithEyesOfBlue = 88241506;
        public const int Obelisk = 10000000;
        public const int FluteOfSummoningDragon = 43973174;
        public const int CostDown = 23265313;
        public const int SilversCry = 87025064;
        public const int BurstStream = 17655904;
        public const int ReturnOfTheDragonLords = 6853254;
        public const int BlueEyesAlternative = 38517737;
        public const int BlueEyesUltimate = 23995346;
        public const int XYZDragonCannon = 91998119;
        public const int TwinBurst = 2129638;
        public const int DragonMasterKnight = 62873545;
        public const int NeoBlueEyesUltimate = 56532353;
        public const int BlueEyesTyrant = 11443677;
        public const int BlueEyesSpirit = 59822133;
        public const int AzureEyes = 40908371;
        // moderno
        public const int SageWithEyesOfBlue = 8240199;
        public const int WhiteStoneOfLegend = 79814787;
        public const int MaidenOfWhite = 17947697;
        public const int BlueEyesJet = 30576089;
        public const int BlueEyesAbyss = 64202399;
        public const int DictatorOfD = 66961194;
        public const int MasterWithEyesOfBlue = 45644898;
        public const int ChaosMAX = 55410871;
        public const int CardsOfConsonance = 39701395;
        public const int BingoMachine = 93437091;
        public const int ChaosForm = 21082832;
        public const int Majesty = 43219114;
        public const int Roar = 17725109;
        public const int TrueLight = 62089826;
        public const int Wishes = 80326401;
        public const int Vision = 35659410;
        public const int UltimateFusion = 71143015;
        public const int AlternativeUltimate = 43228023;
        public const int UltimateSpirit = 89604813;
        public const int DragonMasterMagia = 12381100;
    }

    public abstract class PREKaibaBase : PREBase
    {
        protected PREKaibaBase(GameAI ai, Duel duel) : base(ai, duel) { }

        protected bool ControlsBEWD()
        {
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(KaibaIds.BlueEyesWhiteDragon));
        }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(KaibaIds.BlueEyesWhiteDragon)) v += 500;
            if (c.IsCode(KaibaIds.LordOfD) && Bot.HasInHandOrInSpellZone(KaibaIds.FluteOfSummoningDragon)) v += 1500;
            return v;
        }

        protected override bool HasReactiveMonsterEffect()
        {
            if (base.HasReactiveMonsterEffect()) return true;
            return Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(KaibaIds.MaidenWithEyesOfBlue, KaibaIds.MaidenOfWhite, KaibaIds.BlueEyesJet, KaibaIds.BlueEyesSpirit, KaibaIds.DragonMasterMagia));
        }

        protected override IList<int> SummonPriority()
        {
            return new[] {
                KaibaIds.DragonMasterMagia, KaibaIds.NeoBlueEyesUltimate, KaibaIds.DragonMasterKnight, KaibaIds.BlueEyesUltimate,
                KaibaIds.AlternativeUltimate, KaibaIds.BlueEyesTyrant, KaibaIds.TwinBurst, KaibaIds.UltimateSpirit, KaibaIds.BlueEyesSpirit,
                KaibaIds.AzureEyes, KaibaIds.XYZDragonCannon, KaibaIds.ChaosMAX, KaibaIds.BlueEyesJet, KaibaIds.BlueEyesWhiteDragon,
                KaibaIds.BlueEyesAlternative, KaibaIds.BlueEyesAbyss, KaibaIds.SageWithEyesOfBlue, KaibaIds.LordOfD
            };
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                KaibaIds.BlueEyesWhiteDragon, KaibaIds.WhiteStoneOfLegend, KaibaIds.WhiteStoneOfAncients, KaibaIds.MaidenWithEyesOfBlue,
                KaibaIds.Roar, KaibaIds.TrueLight, KaibaIds.Majesty, Common.Polymerization, KaibaIds.ChaosForm, KaibaIds.BurstStream
            };
        }

        protected bool Flute()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            return Bot.Hand.Any(c => c.IsMonster() && c.HasRace(CardRace.Dragon)) && Bot.GetMonsterCount() < 5;
        }

        protected bool BurstStream()
        {
            if (!SpellOk() || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
            int theirs = Enemy.GetMonsters().Sum(c => MonsterValue(c));
            return Enemy.GetMonsterCount() >= 2 || theirs >= 2500 || Util.IsOneEnemyBetterThanValue(3000, false);
        }

        protected bool CostDown()
        {
            if (!SpellOk() || Duel.Player != 0 || NormalSummonedThisTurn) return false;
            // vale se ha um monstro de nivel 5-6 (vira 3-4) ou 7-8 com 1 tributo
            bool hasBig = Bot.Hand.Any(c => c.IsMonster() && c.Level >= 5 && c.Level <= 8 && !c.HasType(CardType.SpSummon) && c.Id != Card.Id);
            return hasBig && Bot.Hand.Count(c => c.Id != Card.Id) >= 2;
        }

        protected bool Kaibaman()
        {
            return Bot.HasInHand(KaibaIds.BlueEyesWhiteDragon) && MyMainPhase() && CanSpend(true);
        }
    }

    [Deck("PRE_KaibaClassico", "AI_PRE_KaibaClassico")]
    public class PREKaibaClassicoExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Classico"; } }

        public PREKaibaClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, KaibaIds.FluteOfSummoningDragon, Flute);
            Add(ExecutorType.Activate, KaibaIds.BurstStream, BurstStream);
            Add(ExecutorType.Activate, KaibaIds.CostDown, CostDown);
            Add(ExecutorType.Activate, KaibaIds.Kaibaman, Kaibaman);
            Add(ExecutorType.Summon, KaibaIds.LordOfD, () => Bot.HasInHand(KaibaIds.FluteOfSummoningDragon) && MarkNS());
            RegisterCommon();
            RegisterGeneric();
        }
    }

    [Deck("PRE_KaibaModerno", "AI_PRE_KaibaModerno")]
    public class PREKaibaModernoExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Moderno"; } }

        public PREKaibaModernoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, KaibaIds.BurstStream, BurstStream);
            Add(ExecutorType.Activate, KaibaIds.Majesty, Majesty);
            Add(ExecutorType.Activate, KaibaIds.CardsOfConsonance, () => SpellOk() && Bot.Hand.Any(c => c.IsCode(KaibaIds.WhiteStoneOfLegend, KaibaIds.WhiteStoneOfAncients, KaibaIds.SageWithEyesOfBlue, KaibaIds.MaidenWithEyesOfBlue)));
            Add(ExecutorType.Summon, KaibaIds.SageWithEyesOfBlue, MarkNS);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool Majesty()
        {
            if (Card.Location == CardLocation.Grave) return MyMainPhase();
            if (Enemy.GetFieldCount() == 0) return false;
            return OpponentChaining() || AttackerIsThreat() || (Duel.Player == 1 && Duel.Phase == DuelPhase.End) || (Duel.Player == 0 && Duel.Phase == DuelPhase.Main1);
        }
    }

    // =========================================================================
    //  Mai Valentine (Harpias)
    // =========================================================================
    public static class MaiIds
    {
        public const int HarpieLady = 76812113;
        public const int HarpieLadySisters = 12206212;
        public const int CyberHarpieLady = 80316585;
        public const int HarpiesPetDragon = 52040216;
        public const int HarpiesPetBabyDragon = 6924874;
        public const int HarpieChanneler = 90238142;
        public const int HarpieHarpist = 56585883;
        public const int HarpieOracle = 66386380;
        public const int HarpiePerfumer = 39392286;
        public const int HarpieQueen = 75064463;
        public const int HarpieDancer = 68815132;
        public const int ElegantEgotist = 90219263;
        public const int HuntingGround = 75782277;
        public const int HystericSign = 19337371;
        public const int HystericParty = 77778835;
        public const int PhoenixFormation = 86308219;
        public const int TriangleEcstasySpark = 12181376;
        public const int CyberShield = 63224564;
        public const int RisingEnergy = 78211862;
        public const int FeatherStorm = 87639778;
        public const int HarpieLadyElegance = 65664792;
        public const int FeatherRest = 39275698;
        public const int CyberSlashHarpieLady = 63261835;
    }

    [Deck("PRE_Mai", "AI_PRE_Mai")]
    public class PREMaiExecutor : PREBase
    {
        protected override string DeckTag { get { return "Mai Valentine"; } }

        public PREMaiExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, MaiIds.HarpieQueen, HarpieQueen);
            Add(ExecutorType.Activate, MaiIds.PhoenixFormation, PhoenixFormation);
            Add(ExecutorType.Activate, MaiIds.TriangleEcstasySpark, TriangleEcstasy);
            Add(ExecutorType.Activate, MaiIds.RisingEnergy, RisingEnergy);
            Add(ExecutorType.Activate, MaiIds.FeatherRest, () => SpellOk() && MyMainPhase());
            Add(ExecutorType.Activate, MaiIds.HuntingGround, HuntingGround);
            RegisterCommon();
            RegisterGeneric();
        }

        private int HarpieCount()
        {
            return Bot.GetMonsters().Count(c => c.IsFaceup() && (c.IsCode(MaiIds.HarpieLady) || c.IsCode(MaiIds.HarpieLadySisters) || c.IsCode(MaiIds.CyberHarpieLady)));
        }

        private bool HarpieQueen()
        {
            // descarta para buscar o Campo de Caca, so se ainda nao o tem
            if (Card.Location != CardLocation.Hand) return false;
            if (Bot.HasInHandOrInSpellZone(MaiIds.HuntingGround)) return false;
            return MyMainPhase() && CanSpend(false);
        }

        private bool PhoenixFormation()
        {
            return SpellOk() && Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 && Enemy.GetMonsterCount() >= 1;
        }

        private bool TriangleEcstasy()
        {
            return SpellOk() && Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 && Bot.HasInMonstersZone(MaiIds.HarpieLadySisters, false, false, true);
        }

        private bool RisingEnergy()
        {
            if (Util.HasChainedTrap(0)) return false;
            ClientCard mine = Bot.BattlingMonster;
            ClientCard theirs = Enemy.BattlingMonster;
            if (mine == null || theirs == null) return false;
            if (mine.Attack + 1500 <= theirs.GetDefensePower() || mine.Attack > theirs.GetDefensePower()) return false;
            AI.SelectCard(mine);
            return true;
        }

        private bool HuntingGround()
        {
            if (IsCardActivation()) return SpellOk() && (Bot.SpellZone[5] == null || Bot.SpellZone[5].IsFacedown());
            // efeito obrigatorio ao Invocar Harpia: destroi a melhor Magia/Armadilha do oponente
            ClientCard t = Enemy.GetSpells().OrderBy(c => c.IsFaceup() ? 1 : 0).FirstOrDefault();
            if (t != null) AI.SelectCard(t);
            return true;
        }

        protected override IList<int> SummonPriority()
        {
            return new[] {
                MaiIds.CyberSlashHarpieLady, MaiIds.HarpiesPetDragon, MaiIds.HarpieLadySisters, MaiIds.HarpiePerfumer, MaiIds.HarpieChanneler,
                MaiIds.HarpieOracle, MaiIds.HarpieHarpist, MaiIds.HarpieQueen, MaiIds.CyberHarpieLady, MaiIds.HarpieLady, MaiIds.HarpiesPetBabyDragon
            };
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                MaiIds.ElegantEgotist, MaiIds.HuntingGround, MaiIds.HystericSign, MaiIds.TriangleEcstasySpark, MaiIds.PhoenixFormation,
                MaiIds.HarpieLadySisters, MaiIds.HarpiePerfumer, MaiIds.HarpieChanneler, MaiIds.HarpiesPetDragon
            };
        }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(MaiIds.HarpieLadySisters, MaiIds.HarpiesPetDragon, MaiIds.CyberSlashHarpieLady)) v += 600;
            return v;
        }
    }
}
