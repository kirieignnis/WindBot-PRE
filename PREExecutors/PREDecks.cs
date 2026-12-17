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

    public static class YugiClassicIds
    {
        public const int CatapultTurtle = 95727991;
        public const int Sangan = 26202165;
        public const int MonsterRecovery = 93108433;
        public const int MysticBox = 25774450;
        public const int DoubleSpell = 24096228;
        public const int DiffusionWaveMotion = 87880531;
        public const int FinalAttackOrders = 52503575;
        public const int Slifer = 10000020;
        public const int KingsKnight = 64788463;
        public const int QueensKnight = 25652259;
        public const int JacksKnight = 90876561;
        public const int Valkyrion = 75347539;
        public const int Gandora = 64681432;
        public const int GoldSarcophagus = 75500286;
        public const int TiesOfTheBrethren = 40450317;
        public const int WitchOfTheBlackForest = 78010363;
        public const int DarkMagicCurtain = 99789342;
        public const int MagicalDimension = 28553439;
        public const int SilentMagicianLV4 = 73665146;
        public const int SilentMagicianLV8 = 72443568;
        public const int RedGadget = 86445415;
        public const int GreenGadget = 41172955;
        public const int YellowGadget = 13839120;
        public const int BlackLusterSoldier = 5405694;
        public const int MagicianOfBlackChaos = 30208479;
        public const int GaiaTheFierceKnight = 6368038;
        public const int GaiaDragonChampion = 66889139;
        public const int CardOfSanctity = 42664989;
        public const int UltimateOffering = 80604091;
    }

    // Yugi Classico: o Deck Inicial do Yugi (Starter Deck: Yugi), o deck do torneio do Pegasus.
    [Deck("PRE_YugiClassico", "AI_PRE_YugiClassico")]
    public class PREYugiClassicoExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Classico"; } }

        public PREYugiClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, YugiClassicIds.UltimateOffering, () => false);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Yugi Inicial: o deck do vovo, com Exodia e o Blue-Eyes.
    [Deck("PRE_YugiInicial", "AI_PRE_YugiInicial")]
    public class PREYugiInicialExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Inicial"; } }

        public PREYugiInicialExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, YugiClassicIds.CatapultTurtle, CatapultTurtle);
            Add(ExecutorType.Activate, YugiClassicIds.MonsterRecovery, () => false);
            Add(ExecutorType.Activate, YugiClassicIds.MysticBox, MysticBox);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool CatapultTurtle()
        {
            // so quando o dano fecha o duelo
            if (!MyMainPhase()) return false;
            ClientCard ammo = Bot.GetMonsters().Where(c => c.IsFaceup() && c != Card).OrderByDescending(c => c.Attack).FirstOrDefault();
            if (ammo == null || ammo.Attack / 2 < Enemy.LifePoints) return false;
            AI.SelectCard(ammo);
            return CanSpend(true);
        }

        private bool MysticBox()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            ClientCard theirs = BestEnemyMonster();
            ClientCard mine = Bot.GetMonsters().Where(c => c.IsFaceup()).OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (theirs == null || mine == null || MonsterValue(mine) + 800 > MonsterValue(theirs)) return false;
            AI.SelectCard(theirs);
            AI.SelectNextCard(mine);
            return true;
        }

        protected override IList<int> SearchPriority()
        {
            // Sangan e afins: primeiro as pecas de Exodia que faltam
            List<int> l = ExodiaPieces.Where(id => !Bot.HasInHand(id)).ToList();
            l.Add(YugiIds.DarkMagician);
            return l;
        }
    }

    [Deck("PRE_YugiBattleCity", "AI_PRE_YugiBattleCity")]
    public class PREYugiBattleCityExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Battle City"; } }

        public PREYugiBattleCityExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, YugiClassicIds.DoubleSpell, () => false);
            Add(ExecutorType.Activate, YugiClassicIds.DiffusionWaveMotion, DiffusionWaveMotion);
            Add(ExecutorType.Activate, YugiClassicIds.FinalAttackOrders, FinalAttackOrders);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool DiffusionWaveMotion()
        {
            if (!SpellOk() || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 || Bot.LifePoints <= 2000) return false;
            bool caster = Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsAttack() && c.HasRace(CardRace.SpellCaster) && c.Level >= 7 && !c.Attacked);
            return caster && Enemy.GetMonsterCount() >= 2;
        }

        private bool FinalAttackOrders()
        {
            // obriga monstros em defesa a ficar em ataque: bom quando o oponente se esconde
            return Enemy.GetMonsters().Count(c => c.IsDefense()) >= 1 && Duel.Player == 0 && Duel.Phase == DuelPhase.Main1;
        }

        protected override IList<int> SummonPriority()
        {
            List<int> l = new List<int> { YugiClassicIds.Slifer, YugiIds.DarkPaladin, YugiClassicIds.Valkyrion };
            l.AddRange(base.SummonPriority());
            return l;
        }
    }

    // Yugi Cerimonial: o deck do Duelo Cerimonial contra o Atem (Silent Swordsman/Magician, Guerreiros Ima, Gadgets).
    [Deck("PRE_YugiCerimonial", "AI_PRE_YugiCerimonial")]
    public class PREYugiCerimonialExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Cerimonial"; } }

        public PREYugiCerimonialExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, YugiClassicIds.Gandora, Gandora);
            Add(ExecutorType.Activate, YugiClassicIds.TiesOfTheBrethren, () => SpellOk() && MyMainPhase() && Bot.LifePoints > 4000 && Bot.GetMonsterCount() <= 2);
            Add(ExecutorType.Activate, YugiIds.SilentSwordSlash, SilentSwordSlash);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool Gandora()
        {
            // paga metade dos PV e destroi tudo: so quando o oponente tem muito mais em campo
            if (!MyMainPhase() || Bot.LifePoints < 2000) return false;
            int mine = Bot.GetMonsters().Where(c => c != Card).Sum(c => MonsterValue(c)) + Bot.GetSpellCount() * 500;
            int theirs = Enemy.GetMonsters().Sum(c => MonsterValue(c)) + Enemy.GetSpellCount() * 500;
            return Enemy.GetFieldCount() >= 3 && theirs >= mine + 2500 && CanSpend(true);
        }

        protected override bool HasFloater()
        {
            return base.HasFloater() || Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(YugiClassicIds.WitchOfTheBlackForest));
        }

        protected override IList<int> SearchPriority()
        {
            return new[] {
                YugiIds.SilentSwordsmanLV3, YugiClassicIds.SilentMagicianLV4, YugiClassicIds.RedGadget, YugiClassicIds.YellowGadget,
                YugiClassicIds.GreenGadget, YugiClassicIds.Valkyrion, YugiClassicIds.Gandora
            };
        }

        protected override IList<int> SummonPriority()
        {
            return new[] {
                YugiClassicIds.Valkyrion, YugiIds.SilentSwordsmanLV7, YugiClassicIds.SilentMagicianLV8, YugiClassicIds.Gandora,
                YugiIds.BusterBlader, YugiIds.SilentSwordsmanLV5, YugiIds.SilentSwordsmanLV3, YugiClassicIds.SilentMagicianLV4
            };
        }
    }

    [Deck("PRE_YugiAtualizado", "AI_PRE_YugiAtualizado")]
    public class PREYugiAtualizadoExecutor : PREYugiBase
    {
        protected override string DeckTag { get { return "Yugi Atualizado"; } }

        public PREYugiAtualizadoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, YugiClassicIds.DarkMagicCurtain, DarkMagicCurtain);
            Add(ExecutorType.Activate, YugiIds.ThousandKnives, ThousandKnives);
            RegisterCommon();
            RegisterGeneric();
        }

        private bool DarkMagicCurtain()
        {
            // metade dos PV por um Dark Magician do deck, antes da Invocacao-Normal do turno
            if (!SpellOk() || !MyMainPhase() || NormalSummonedThisTurn || Bot.LifePoints < 3000) return false;
            if (Bot.HasInHand(YugiIds.DarkMagician) || ControlsDM() || SeenCount(YugiIds.DarkMagician) >= 1) return false;
            return Bot.GetMonsterCount() < 5;
        }

        protected override IList<int> SummonPriority()
        {
            List<int> l = new List<int> { YugiIds.DarkPaladin, YugiClassicIds.Valkyrion, YugiClassicIds.BlackLusterSoldier, YugiIds.DarkMagician };
            l.AddRange(base.SummonPriority());
            return l;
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

        protected bool BlackStone()
        {
            if (Card.Location == CardLocation.Grave)
                return MyMainPhase() && !Bot.HasInHand(JoeyIds.BlackStoneOfLegend);
            if (!MyMainPhase() || Bot.GetMonsterCount() >= 5) return false;
            AI.SelectCard(JoeyIds.RedEyesBlackDragon, JoeyIds.RedEyesBlackMetalDragon);
            return CanSpend(true);
        }

        /// <summary>A Black Stone so funciona no campo (tributa a si mesma para trazer um Red-Eyes do Deck).
        /// Sem esta regra o bot nunca a invocava, porque ela tem 0 de ATK.</summary>
        protected bool BlackStoneSummon()
        {
            if (!MyMainPhase() || Bot.GetMonsterCount() >= 4) return false;
            return MarkNS();
        }

        protected bool BlackDragonsChick()
        {
            return Bot.HasInHand(JoeyIds.RedEyesBlackDragon) && CanSpend(false);
        }
    }

    public static class JoeyExtraIds
    {
        public const int UltimateOffering = 80604091;
        public const int EternalRest = 95051344;
        public const int Gamble = 37313786;
        public const int TimeMachine = 80987696;
    }

    // Joey Classico: o Deck Inicial do Joey (Starter Deck: Joey).
    [Deck("PRE_JoeyClassico", "AI_PRE_JoeyClassico")]
    public class PREJoeyClassicoExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Classico"; } }

        public PREJoeyClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.ShieldAndSword, () => false);
            Add(ExecutorType.Activate, JoeyExtraIds.UltimateOffering, () => false);
            Add(ExecutorType.Activate, JoeyExtraIds.EternalRest, () => false);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Joey Inicial: o deck do torneio do Pegasus (as duas listas da temporada 1 juntas).
    [Deck("PRE_JoeyInicial", "AI_PRE_JoeyInicial")]
    public class PREJoeyInicialExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Inicial"; } }

        public PREJoeyInicialExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.ShieldAndSword, () => false);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    [Deck("PRE_JoeyBattleCity", "AI_PRE_JoeyBattleCity")]
    public class PREJoeyBattleCityExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Battle City"; } }

        public PREJoeyBattleCityExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            Add(ExecutorType.Activate, JoeyIds.ShieldAndSword, () => false);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Joey Moderno: Jinzo, Gearfried e Red-Eyes com as cartas de sorte.
    [Deck("PRE_JoeyModerno", "AI_PRE_JoeyModerno")]
    public class PREJoeyModernoExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Moderno"; } }

        public PREJoeyModernoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Joey Atualizado: o deck da Battle City com reforcos modernos.
    [Deck("PRE_JoeyAtualizado", "AI_PRE_JoeyAtualizado")]
    public class PREJoeyAtualizadoExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Atualizado"; } }

        public PREJoeyAtualizadoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            Add(ExecutorType.Activate, JoeyIds.InfernoFireBlast, InfernoFireBlast);
            Add(ExecutorType.Activate, JoeyIds.ShieldAndSword, () => false);
            Add(ExecutorType.Activate, JoeyIds.BlackStoneOfLegend, BlackStone);
            Add(ExecutorType.Summon, JoeyIds.BlackStoneOfLegend, BlackStoneSummon);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Joey Red-Eyes: o deck focado no motor moderno dos Red-Eyes.
    [Deck("PRE_JoeyRedEyes", "AI_PRE_JoeyRedEyes")]
    public class PREJoeyRedEyesExecutor : PREJoeyBase
    {
        protected override string DeckTag { get { return "Joey Red-Eyes"; } }

        public PREJoeyRedEyesExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, JoeyIds.TimeWizard, TimeWizard);
            Add(ExecutorType.Activate, JoeyIds.GracefulDice, GracefulDice);
            Add(ExecutorType.Activate, JoeyIds.SkullDice, SkullDice);
            Add(ExecutorType.Activate, JoeyIds.InfernoFireBlast, InfernoFireBlast);
            Add(ExecutorType.Activate, JoeyIds.BlackDragonsChick, BlackDragonsChick);
            Add(ExecutorType.Activate, JoeyIds.BlackStoneOfLegend, BlackStone);
            Add(ExecutorType.Summon, JoeyIds.BlackStoneOfLegend, BlackStoneSummon);
            Add(ExecutorType.Activate, JoeyIds.RedEyesBurn, () => Bot.LifePoints > Enemy.LifePoints || Enemy.LifePoints <= 2400);
            Add(ExecutorType.Activate, JoeyIds.CardsOfTheRedStone, () => SpellOk() && Bot.Hand.Count(c => c.IsCode(JoeyIds.RedEyesBlackDragon)) >= 1);
            RegisterCommon();
            RegisterGeneric();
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

    public static class KaibaExtraIds
    {
        public const int SilentDoom = 42534368;
        public const int VirusCannon = 54591086;
        public const int SpellAbsorption = 51481927;
        public const int DimensionFusion = 23557835;
        public const int KingOfD = 8978197;
    }

    // Kaiba Inicial: o deck do torneio do Pegasus.
    [Deck("PRE_KaibaInicial", "AI_PRE_KaibaInicial")]
    public class PREKaibaInicialExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Inicial"; } }

        public PREKaibaInicialExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            RegisterCommon();
            RegisterGeneric();
        }
    }

    [Deck("PRE_KaibaClassico", "AI_PRE_KaibaClassico")]
    public class PREKaibaClassicoExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Classico"; } }

        public PREKaibaClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, KaibaIds.FluteOfSummoningDragon, Flute);
            Add(ExecutorType.Activate, KaibaIds.CostDown, CostDown);
            Add(ExecutorType.Summon, KaibaIds.LordOfD, () => Bot.HasInHand(KaibaIds.FluteOfSummoningDragon) && MarkNS());
            Add(ExecutorType.Activate, KaibaExtraIds.VirusCannon, () => Enemy.GetSpellCount() >= 2 && (OpponentChaining() || (Duel.Player == 1 && Duel.Phase == DuelPhase.End)));
            RegisterCommon();
            RegisterGeneric();
        }

        protected override IList<int> SummonPriority()
        {
            List<int> l = new List<int> { 10000000 };
            l.AddRange(base.SummonPriority());
            return l;
        }
    }

    // Kaiba Atualizado: a Battle City (Dragao do Trovao, XYZ, Kaiser) com cartas novas.
    [Deck("PRE_KaibaAtualizado", "AI_PRE_KaibaAtualizado")]
    public class PREKaibaAtualizadoExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Atualizado"; } }

        public PREKaibaAtualizadoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, KaibaIds.FluteOfSummoningDragon, Flute);
            Add(ExecutorType.Summon, KaibaExtraIds.KingOfD, () => Bot.HasInHand(KaibaIds.FluteOfSummoningDragon) && MarkNS());
            Add(ExecutorType.Activate, KaibaExtraIds.DimensionFusion, () => SpellOk() && MyMainPhase() && Bot.LifePoints > 4000 && Bot.Banished.Count(c => c.IsMonster()) >= 2);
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
            Add(ExecutorType.Summon, KaibaIds.SageWithEyesOfBlue, MarkNS);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // Kaiba Moderno Completo: a lista de 60 cartas (ygoprodeck 512910).
    [Deck("PRE_KaibaModernoCompleto", "AI_PRE_KaibaModernoCompleto")]
    public class PREKaibaModernoCompletoExecutor : PREKaibaBase
    {
        protected override string DeckTag { get { return "Kaiba Moderno Completo"; } }

        public PREKaibaModernoCompletoExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, KaibaIds.BurstStream, BurstStream);
            RegisterCommon();
            RegisterGeneric();
        }
    }

    // =========================================================================
    //  Tea Gardner
    // =========================================================================

    public static class TeaIds
    {
        public const int WitchcrafterPittore = 95245544;
        public const int WitchcrafterGenni = 64756282;
        public const int WitchcrafterSchmietta = 21744288;
        public const int FireSorcerer = 27132350;
        public const int DarkMagicalCurtain = 41350417;
        public const int JudgmentOfThePharaoh = 55948544;
        public const int DarkBurningAttack = 49702428;
        public const int DarkBurningMagic = 75190122;
        public const int CosmoQueenPrayers = 85314178;
        public const int CosmoQueen = 38999506;
        public const int DarkMagician = 46986414;
        public const int DarkMagicianGirl = 38033121;
        public const int DarkMagicianOfDestruction = 59400890;
        public const int Seiyaryu = 6740720;
        public const int WhiteHornedDragon = 73891874;
        public const int StJoan = 21175632;
        public const int MysticalSand = 32751480;
        public const int DarkWitch = 35565537;
        public const int MagiciansValkyria = 80304126;
        public const int MahaVailoHeavens = 45796834;
        public const int YuJoFriendship = 81332143;
        public const int Unity = 14731897;
        public const int MagicianOfFaith = 31560081;
        public const int FoolishBurialGoods = 35726888;
        public const int Parfait = 100200299;
        public const int BerryMG = 20747792;
        public const int LemonMG = 34318086;
        public const int AppleMG = 56132807;
        public const int ChocolateMG = 7198399;
        public const int KiwiMG = 82627406;
        public const int SkyMG = 3859859;
        public const int ApprenticeDMG = 2501624;
        public const int DragonKnightDMG = 43892408;
        public const int TheDarkMagicians = 50237654;
        public const int TimaeusUnited = 85899505;
        public const int Honest = 37742478;
        public const int ShiningAngel = 95956346;
        public const int PowerAngelValkyria = 89055154;
    }

    public abstract class PRETeaBase : PREBase
    {
        protected PRETeaBase(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Activate, TeaIds.WitchcrafterPittore, Witchcrafter);
            Add(ExecutorType.Activate, TeaIds.WitchcrafterGenni, Witchcrafter);
            Add(ExecutorType.Activate, TeaIds.WitchcrafterSchmietta, Witchcrafter);
            Add(ExecutorType.Activate, TeaIds.DarkMagicalCurtain, DarkMagicalCurtain);
            Add(ExecutorType.Activate, TeaIds.JudgmentOfThePharaoh, JudgmentOfThePharaoh);
            Add(ExecutorType.Activate, TeaIds.FoolishBurialGoods, FoolishBurialGoods);
            Add(ExecutorType.Activate, TeaIds.Parfait, Parfait);
            Add(ExecutorType.Activate, TeaIds.Honest, Honest);
            // Fire Sorcerer: o FLIP bane 2 cartas aleatorias da minha mao; so com a mao quase vazia
            Add(ExecutorType.MonsterSet, TeaIds.FireSorcerer, () => Bot.Hand.Count <= 2 && MarkNS());
            Add(ExecutorType.Repos, TeaIds.FireSorcerer, () => Card.IsFaceup() ? DefaultMonsterRepos() : Bot.Hand.Count <= 1);
            Add(ExecutorType.Summon, TeaIds.FireSorcerer, () => false);
        }

        private bool HasWitchcrafterInHand(ClientCard except)
        {
            return Bot.Hand.Any(c => c != except && c.Name != null && c.Name.Contains("Witchcrafter"));
        }

        private bool Witchcrafter()
        {
            if (Card.Location == CardLocation.Grave)
            {
                // Pittore: compra 1 e depois precisa mandar um Witchcrafter da mao, senao bane a mao inteira
                if (Card.IsCode(TeaIds.WitchcrafterPittore))
                    return HasWitchcrafterInHand(null) || Bot.Hand.Count == 0;
                return false; // Schmietta/Genni no cemiterio dependem de Magias Witchcrafter que o deck nao usa
            }
            // no campo: Tributa este card e descarta 1 Magia para trazer outro Witchcrafter do deck
            if (!MyMainPhase() || Left < 2) return false;
            ClientCard junk = Bot.Hand.Where(c => c.IsSpell()).OrderBy(c => KeepValue(c)).FirstOrDefault();
            if (junk == null || KeepValue(junk) > 45) return false;
            AI.SelectCard(junk);
            AI.SelectNextCard(TeaIds.WitchcrafterSchmietta, TeaIds.WitchcrafterGenni, TeaIds.WitchcrafterPittore);
            return CanSpend(false);
        }

        private bool ControlsCode(int id)
        {
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(id));
        }

        private bool DarkMagicalCurtain()
        {
            // os dois jogadores Invocam 1 Mago das Trevas: so quando eu ganho mais do que o oponente
            if (!SpellOk() || !MyMainPhase() || Bot.GetMonsterCount() >= 5) return false;
            if (ControlsCode(TeaIds.DarkMagician) && ControlsCode(TeaIds.DarkMagicianGirl)) return false;
            return Enemy.GetMonsterCount() <= Bot.GetMonsterCount() + 1;
        }

        private bool Honest()
        {
            if (Card.Location == CardLocation.MonsterZone)
            {
                // voltar para a mao so para salvar a Honest de um ataque que ela perderia
                if (Duel.Player != 1 || Duel.Phase != DuelPhase.Main1) return false;
                return Enemy.GetMonsters().Any(c => c.IsFaceup() && c.Attack > Card.Attack) && CanSpend(false);
            }
            // da mao, na batalha: so quando meu monstro de LUZ perderia a batalha
            ClientCard mine = Bot.BattlingMonster, theirs = Enemy.BattlingMonster;
            if (mine == null || theirs == null || !mine.HasAttribute(CardAttribute.Light)) return false;
            return mine.Attack <= theirs.Attack && CanSpend(true);
        }

        private bool Parfait()
        {
            if (Card.Location == CardLocation.Hand) return MyMainPhase() && !Bot.GetSpells().Any(c => c.IsFaceup() && c.IsCode(TeaIds.Parfait));
            // no campo: no meu turno busca uma Magician Girl; no do oponente, responde a Invocacao dele
            if (Duel.Player == 0) return MyMainPhase();
            AI.SelectCard(TeaIds.DarkMagicianGirl, TeaIds.ApprenticeDMG, TeaIds.SkyMG, TeaIds.KiwiMG, TeaIds.ChocolateMG, TeaIds.AppleMG, TeaIds.LemonMG, TeaIds.BerryMG);
            return Bot.GetMonsterCount() < 5;
        }

        private bool FoolishBurialGoods()
        {
            // prepara o Judgment of the Pharaoh: Yu-Jo Friendship (trava Invocacoes e efeitos de monstro) e a melhor
            bool yujo = Bot.Graveyard.Any(c => c.IsCode(TeaIds.YuJoFriendship));
            bool unity = Bot.Graveyard.Any(c => c.IsCode(TeaIds.Unity));
            if (yujo && unity) return false;
            AI.SelectCard(yujo ? TeaIds.Unity : TeaIds.YuJoFriendship);
            return true;
        }

        private bool JudgmentOfThePharaoh()
        {
            if (Bot.LifePoints <= 2000) return false;
            bool yujo = Bot.Graveyard.Any(c => c.IsCode(TeaIds.YuJoFriendship));
            bool unity = Bot.Graveyard.Any(c => c.IsCode(TeaIds.Unity));
            if (!yujo && !unity) return false;
            // no turno do oponente, trava as Invocacoes/efeitos (Yu-Jo) ou as Magias/Armadilhas (Unity)
            if (Duel.Player == 1) return Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Standby;
            return MyMainPhase() && unity && Enemy.GetSpellCount() >= 2;
        }

        protected override int KeepValue(ClientCard c)
        {
            if (c == null) return 0;
            if (c.IsCode(TeaIds.JudgmentOfThePharaoh)
                && !Bot.Graveyard.Any(g => g.IsCode(TeaIds.YuJoFriendship) || g.IsCode(TeaIds.Unity))) return 15;
            if (c.IsCode(TeaIds.DarkBurningMagic) && !ControlsCode(TeaIds.DarkMagician)) return 25;
            if (c.IsCode(TeaIds.DarkBurningAttack) && !ControlsCode(TeaIds.DarkMagicianGirl)) return 35;
            if (c.IsCode(TeaIds.FireSorcerer)) return 20;
            return base.KeepValue(c);
        }

        protected override IList<int> SummonPriority()
        {
            // Fusoes: Dragon Knight quando ha Dragao; senao The Dark Magicians; Timaeus por ultimo
            List<int> l = new List<int> { TeaIds.DragonKnightDMG, TeaIds.TheDarkMagicians, TeaIds.TimaeusUnited,
                TeaIds.DarkMagicianOfDestruction, TeaIds.StJoan, TeaIds.MysticalSand };
            // Invocacao-Normal: Berry primeiro (busca outra Magician Girl), depois a DMG
            l.AddRange(new[] { TeaIds.BerryMG, TeaIds.DarkMagicianGirl, TeaIds.ApprenticeDMG, TeaIds.SkyMG, TeaIds.KiwiMG,
                TeaIds.CosmoQueenPrayers, TeaIds.Seiyaryu, TeaIds.ChocolateMG, TeaIds.Honest,
                TeaIds.PowerAngelValkyria, TeaIds.ShiningAngel, TeaIds.AppleMG, TeaIds.LemonMG, TeaIds.MahaVailoHeavens });
            return l;
        }

        protected override IList<int> SearchPriority()
        {
            // sem Dark Magician Girl na mao ou no campo, ela vem primeiro; depois quem a protege ou rende carta
            bool haveDMG = Bot.Hand.Any(c => c.IsCode(TeaIds.DarkMagicianGirl) || c.IsCode(TeaIds.ApprenticeDMG))
                || Bot.GetMonsters().Any(c => c.IsCode(TeaIds.DarkMagicianGirl) || c.IsCode(TeaIds.ApprenticeDMG));
            List<int> l = new List<int>();
            if (!haveDMG) l.Add(TeaIds.DarkMagicianGirl);
            l.AddRange(new[] { TeaIds.LemonMG, TeaIds.KiwiMG, TeaIds.ChocolateMG, TeaIds.AppleMG, TeaIds.SkyMG, TeaIds.BerryMG,
                TeaIds.DarkMagicianGirl, TeaIds.MagicianOfFaith });
            return l;
        }
    }

    [Deck("PRE_TeaClassico", "AI_PRE_TeaClassico")]
    public class PRETeaClassicoExecutor : PRETeaBase
    {
        protected override string DeckTag { get { return "Tea Classico"; } }
        public PRETeaClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterCommon(); RegisterGeneric(); }
    }

    [Deck("PRE_TeaAtualizado", "AI_PRE_TeaAtualizado")]
    public class PRETeaAtualizadoExecutor : PRETeaBase
    {
        protected override string DeckTag { get { return "Tea Atualizado"; } }
        public PRETeaAtualizadoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterCommon(); RegisterGeneric(); }
    }

    [Deck("PRE_TeaModerno", "AI_PRE_TeaModerno")]
    public class PRETeaModernoExecutor : PRETeaBase
    {
        protected override string DeckTag { get { return "Tea Moderno"; } }
        public PRETeaModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterCommon(); RegisterGeneric(); }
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
