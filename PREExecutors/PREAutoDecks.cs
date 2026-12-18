using System.Collections.Generic;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;

// Gerado automaticamente a partir dos decks (prioridades de Invocacao/Busca por deck).
namespace WindBot.Game.AI.Decks
{
    [Deck("PRE_MarikIshtarSliferERevivalJam", "AI_PRE_MarikIshtarSliferERevivalJam")]
    public class PREMarikIshtarSliferERevivalJamExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Marik Ishtar Classico"; } }
        private static readonly int[] Summ = { 76052811, 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 31709826, 97077563, 102380, 76052811, 38445524, 21593977, 99050989, 28649820, 47060154, 52090844, 90980792, 33508719, 56043446, 23205979, 21770260, 21558682, 57953380 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREMarikIshtarSliferERevivalJamExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_MarikIshtarSliferModerno", "AI_PRE_MarikIshtarSliferModerno")]
    public class PREMarikIshtarSliferModernoExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Marik Ishtar Moderno"; } }
        private static readonly int[] Summ = { 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 31709826, 74875003, 43422537, 97077563, 102380, 38445524, 21593977, 99050989, 28649820, 52090844, 33508719, 56043446, 23205979, 59094601, 42469671, 269012, 21770260 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREMarikIshtarSliferModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_YamiMarikRa", "AI_PRE_YamiMarikRa")]
    public class PREYamiMarikRaExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Yami Marik Classico"; } }
        private static readonly int[] Summ = { 10000090, 76052811, 10000010, 10000080, 83011277, 26202165, 95178994 };
        private static readonly int[] Search = { 83011277, 26202165, 95178994, 43422537, 97077563, 10000090, 102380, 76052811, 13944422, 38445524, 99050989, 21593977, 47060154, 31709826, 52090844, 90980792, 33508719, 56043446, 23205979, 83764718 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREYamiMarikRaExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_YamiMarikRaModerno", "AI_PRE_YamiMarikRaModerno")]
    public class PREYamiMarikRaModernoExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Yami Marik Moderno"; } }
        private static readonly int[] Summ = { 10000090, 76052811, 15771991, 10000010, 10000080, 83011277, 26202165, 95178994 };
        private static readonly int[] Search = { 83011277, 26202165, 95178994, 74875003, 78665705, 43422537, 10000090, 102380, 76052811, 38445524, 21593977, 31709826, 90980792, 33508719, 56043446, 23205979, 15771991, 11587414, 77432167, 41044418 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREYamiMarikRaModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_YamiBakuraDestinyBoard", "AI_PRE_YamiBakuraDestinyBoard")]
    public class PREYamiBakuraDestinyBoardExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Yami Bakura Classico"; } }
        private static readonly int[] Summ = { 70781052, 31829185, 66989694, 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 31829185, 97077563, 70781052, 66989694, 78700060, 88240808, 40133511, 5434080, 77936940, 32541773, 33508719, 54652250, 23205979, 94212438, 31893528, 67287533, 94772232 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREYamiBakuraDestinyBoardExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_YamiBakuraDestinyBoardModerno", "AI_PRE_YamiBakuraDestinyBoardModerno")]
    public class PREYamiBakuraDestinyBoardModernoExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Yami Bakura Moderno"; } }
        private static readonly int[] Summ = { 70781052, 31829185, 66989694, 51644030, 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 31829185, 51644030, 14386013, 40771118, 97077563, 70781052, 66989694, 78700060, 5434080, 77936940, 32541773, 33508719, 54652250, 23205979, 94212438, 31893528, 67287533 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREYamiBakuraDestinyBoardModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_RyouBakuraDiabound", "AI_PRE_RyouBakuraDiabound")]
    public class PRERyouBakuraDiaboundExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Ryou Bakura - Diabound"; } }
        private static readonly int[] Summ = { 70781052, 31829185, 66989694, 51644030, 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 51644030, 31829185, 97077563, 70781052, 66989694, 88240808, 40133511, 5434080, 77936940, 17601919, 33508719, 54652250, 23205979, 40640057, 4031928, 85562745, 83764718 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRERyouBakuraDiaboundExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaBlackLusterSoldier", "AI_PRE_TemaBlackLusterSoldier")]
    public class PRETemaBlackLusterSoldierExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Black Luster Soldier"; } }
        private static readonly int[] Summ = { 15989522, 2519690, 72989439, 77498348, 5405694, 54484652, 70551291, 92510265, 33318980, 47963370, 7841921, 29904964, 16589042, 6368038, 6628343, 32013448, 79234734 };
        private static readonly int[] Search = { 6628343, 32013448, 79234734, 54484652, 21082832, 40089744, 13048472, 72989439, 77498348, 5405694, 70551291, 92510265, 33318980, 47963370, 7841921, 29904964, 16589042, 6368038, 50354944, 38695361 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaBlackLusterSoldierExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaBlueEyesShiningDragon", "AI_PRE_TemaBlueEyesShiningDragon")]
    public class PRETemaBlueEyesShiningDragonExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Blue-Eyes Shining Dragon"; } }
        private static readonly int[] Summ = { 62873545, 56532353, 23995346, 43228023, 89604813, 11443677, 2129638, 40908371, 59822133, 89631139, 53347303, 38517737, 8240199, 79814787, 71039903 };
        private static readonly int[] Search = { 8240199, 79814787, 71039903, 89631139, 24094653, 38120068, 53347303, 38517737, 17947697, 93437091, 17985575, 66961194, 45644898, 34627841, 88241506, 71143015, 17725109, 62089826, 43973174, 6853254 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaBlueEyesShiningDragonExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaCavaleirosQueenKingJack", "AI_PRE_TemaCavaleirosQueenKingJack")]
    public class PRETemaCavaleirosQueenKingJackExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Cavaleiros"; } }
        private static readonly int[] Summ = { 6150044, 33318980, 11020863, 6368038, 16589042, 29284413, 90876561, 93880808, 64788463 };
        private static readonly int[] Search = { 64788463, 90876561, 25652259, 29284413, 29062925, 92067220, 24094653, 32807846, 43422537, 33318980, 11020863, 6368038, 16589042, 71413901, 56673112, 91152256, 2460565, 28340377, 58415502, 55557574 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaCavaleirosQueenKingJackExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaDarkMagicianOfChaos", "AI_PRE_TemaDarkMagicianOfChaos")]
    public class PRETemaDarkMagicianOfChaosExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Dark Magician of Chaos"; } }
        private static readonly int[] Summ = { 85059922, 41721210, 75380687, 5829717, 50237654, 40737112, 30208479, 79613121, 46986414, 71703785, 47963370, 29436665, 72630549, 35191415, 38033121, 30603688, 22923081, 7084129 };
        private static readonly int[] Search = { 7084129, 46986414, 47222536, 40737112, 38033121, 69542930, 21082832, 7922915, 30208479, 79613121, 71703785, 47963370, 29436665, 72630549, 35191415, 30603688, 73752131, 22923081, 15256925, 73616671 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaDarkMagicianOfChaosExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaDarkPaladinEBusterBlader", "AI_PRE_TemaDarkPaladinEBusterBlader")]
    public class PRETemaDarkPaladinEBusterBladerExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Dark Paladin e Buster Blader"; } }
        private static readonly int[] Summ = { 41721210, 98502113, 50237654, 86240887, 73452089, 11790356, 78193831, 3428069, 46986414, 30603688, 38033121, 7084129, 49823708 };
        private static readonly int[] Search = { 7084129, 49823708, 78193831, 46986414, 41940225, 3428069, 6390406, 24094653, 47222536, 7922915, 30603688, 38033121, 73752131, 46363422, 38601126, 2602411, 76218313, 78348934, 2314238, 63391643 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaDarkPaladinEBusterBladerExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaExodia", "AI_PRE_TemaExodia")]
    public class PRETemaExodiaExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Exodia"; } }
        private static readonly int[] Summ = { 58604027, 5008836, 78010363, 26202165 };
        private static readonly int[] Search = { 78010363, 26202165, 70791313, 70368879, 85852291, 98645731, 72302403, 12607053, 36361633, 12600382, 33396948, 70903634, 7902349, 8124921, 44519536, 37984331, 22589918, 33244944, 64043465, 37613663 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaExodiaExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaNobleKnights", "AI_PRE_TemaNobleKnights")]
    public class PRETemaNobleKnightsExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Noble Knights"; } }
        private static readonly int[] Summ = { 83519853, 95772051, 59057152, 3580032, 34242278 };
        private static readonly int[] Search = { 59057152, 3580032, 34242278, 19680539, 32807846, 95772051, 5361816, 73359475, 92125819, 53550467, 47120245, 88923963, 30575681, 13391185, 57690191, 42472002, 19748583, 10736540, 23562407, 14745409 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaNobleKnightsExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaObeliskTheTormentor", "AI_PRE_TemaObeliskTheTormentor")]
    public class PRETemaObeliskTheTormentorExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Obelisk"; } }
        private static readonly int[] Summ = { 10000000, 52824910, 60229110, 4929256, 70095154, 83011277, 95178994, 26202165 };
        private static readonly int[] Search = { 83011277, 95178994, 26202165, 74875003, 43422537, 70095154, 14898066, 88513608, 97077563, 10000000, 52824910, 60229110, 4929256, 5053103, 17985575, 33508719, 23205979, 79339613, 85182315, 269012 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaObeliskTheTormentorExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_TemaTyrantDragon", "AI_PRE_TemaTyrantDragon")]
    public class PRETemaTyrantDragonExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tema: Tyrant Dragon"; } }
        private static readonly int[] Summ = { 99267150, 44508094, 40529384, 73580471, 94568601, 3954901, 12298909, 23770284, 52824910, 39343610, 23303072, 39191307, 61901281, 99234526 };
        private static readonly int[] Search = { 39191307, 61901281, 99234526, 94568601, 17985575, 564541, 43973174, 38120068, 97077563, 3954901, 12298909, 23770284, 52824910, 11091375, 39343610, 20586572, 14943837, 6853254, 41620959, 39701395 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETemaTyrantDragonExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVArmedDragon", "AI_PRE_LVArmedDragon")]
    public class PRELVArmedDragonExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Armed Dragon"; } }
        private static readonly int[] Summ = { 59464593, 58153103, 84425220, 73879377, 94141712, 19153590, 65192027, 46384672, 21546416, 39191307 };
        private static readonly int[] Search = { 39191307, 980973, 46384672, 57030525, 25290459, 34611551, 61606250, 38120068, 97077563, 59464593, 58153103, 84425220, 73879377, 94141712, 19153590, 65192027, 21546416, 75220074, 68473226, 98007437 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVArmedDragonExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVClassicosMistos", "AI_PRE_LVClassicosMistos")]
    public class PRELVClassicosMistosExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Classicos Mistos"; } }
        private static readonly int[] Summ = { 72443568, 58206034, 19877898, 60482781, 34830502, 12817939, 50140163, 23756165 };
        private static readonly int[] Search = { 25290459, 85313220, 47507260, 87257460, 49441499, 72302403, 12607053, 97077563, 72443568, 58206034, 19877898, 60482781, 34830502, 74591968, 12817939, 50140163, 34088136, 23756165, 1102515, 73665146 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVClassicosMistosExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVHorusTheBlackFlameDragon", "AI_PRE_LVHorusTheBlackFlameDragon")]
    public class PRELVHorusTheBlackFlameDragonExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Horus"; } }
        private static readonly int[] Summ = { 48229808, 99307040, 84941194, 3954901, 74725513, 47330808, 12298909, 11224103, 11335209, 39191307, 61901281, 99234526 };
        private static readonly int[] Search = { 39191307, 61901281, 99234526, 75830094, 25290459, 11224103, 9264485, 97077563, 38120068, 48229808, 99307040, 84941194, 3954901, 74725513, 47330808, 12298909, 11091375, 11335209, 16528181, 6853254 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVHorusTheBlackFlameDragonExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVWingedKuriboh", "AI_PRE_LVWingedKuriboh")]
    public class PRELVWingedKuribohExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Winged Kuriboh"; } }
        private static readonly int[] Summ = { 3642509, 83121692, 25366484, 61204971, 35809262, 81197327, 89943723, 70914287, 98585345, 48486809, 33776734, 40044918, 50720316, 44632120, 71036835, 34419588, 7021574 };
        private static readonly int[] Search = { 40044918, 50720316, 44632120, 71036835, 34419588, 7021574, 57116033, 25573054, 25290459, 20065322, 24094653, 89943723, 20721928, 70914287, 58932615, 21844576, 79979666, 84327329, 98585345, 48486809 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVWingedKuribohExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVClassicosRevisados", "AI_PRE_LVClassicosRevisados")]
    public class PRELVClassicosRevisadosExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Classicos Revisados"; } }
        private static readonly int[] Summ = { 990100003, 72443568, 19877898, 990100006, 990100010, 34830502, 990100002, 990100005 };
        private static readonly int[] Search = { 25290459, 990100001, 990100004, 990100008, 990100007, 72302403, 12607053, 97077563, 72443568, 19877898, 990100006, 990100010, 34830502, 990100002, 990100005, 990100009, 34088136, 1102515, 73665146, 990100013 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVClassicosRevisadosExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_LVDarkLuciusEclipseTeste", "AI_PRE_LVDarkLuciusEclipseTeste")]
    public class PRELVDarkLuciusEclipseTesteExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "LV: Dark Lucius Eclipse"; } }
        private static readonly int[] Summ = { 990100003, 70781052, 53982768, 990100002, 97017120, 83011277, 26202165 };
        private static readonly int[] Search = { 97017120, 83011277, 26202165, 70781052, 49881766, 990100001, 25290459, 990100002, 24094653, 5318639, 55713623, 56120475, 4206964, 12607053, 53982768, 83764718, 14087893, 53129443, 72302403, 98045062 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRELVDarkLuciusEclipseTesteExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_JadenElementalHERO", "AI_PRE_JadenElementalHERO")]
    public class PREJadenElementalHEROExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Jaden - Elemental HERO"; } }
        private static readonly int[] Summ = { 3642509, 83121692, 22061412, 10526791, 1945387, 50608164, 25366484, 40854197, 33574806, 58481572, 61204971, 16304628, 35809262, 47737087, 81197327, 59793705, 89943723, 89252153, 50720316, 40044918 };
        private static readonly int[] Search = { 50720316, 40044918, 63060238, 75434695, 24094653, 79979666, 213326, 59793705, 89943723, 89312388, 20721928, 89252153, 86188410, 37195861, 59392529, 58932615, 21844576, 84327329, 57116033, 45906428 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREJadenElementalHEROExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_ZaneCyberDragon", "AI_PRE_ZaneCyberDragon")]
    public class PREZaneCyberDragonExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Zane - Cyber Dragon"; } }
        private static readonly int[] Summ = { 37542782, 1546123, 74157028, 82315403, 84058253, 18967507, 40418351, 79229522, 64599569, 70095154, 33093439, 23893227, 82562802, 45078193, 5370235, 56364287 };
        private static readonly int[] Search = { 23893227, 82562802, 45078193, 5370235, 56364287, 70095154, 37630732, 24094653, 86686671, 60600126, 59281922, 5373478, 3370104, 26439287, 29975188, 41230939, 77625948, 3019642, 1142880, 3657444 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREZaneCyberDragonExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_YuseiSynchronStardust", "AI_PRE_YuseiSynchronStardust")]
    public class PREYuseiSynchronStardustExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Yusei - Synchron Stardust"; } }
        private static readonly int[] Summ = { 24696097, 2322421, 18013090, 59771339, 74860293, 46195773, 44508094, 60800381, 64880894, 77075360, 37993923, 50091196, 20932152, 11069680 };
        private static readonly int[] Search = { 11069680, 63977008, 9365703, 56410040, 23571046, 53855409, 96363153, 98427577, 97077563, 94538053, 14943837, 95360850, 20932152, 57421866, 96182448, 67270095, 92676637, 32807846, 2295440, 83764718 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREYuseiSynchronStardustExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_JackRedDragonArchfiend", "AI_PRE_JackRedDragonArchfiend")]
    public class PREJackRedDragonArchfiendExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Jack - Red Dragon Archfiend"; } }
        private static readonly int[] Summ = { 62242678, 99585850, 16172067, 97489701, 9753964, 80666118, 39765958, 70902743, 80321197, 40529384, 76547525, 73580471, 66141736, 77336644, 25247218, 45313993, 13764881, 62991792, 98396890 };
        private static readonly int[] Search = { 13764881, 62991792, 98396890, 14886469, 97021916, 40975574, 23008320, 97077563, 77336644, 25247218, 45313993, 34761841, 5780210, 13708425, 89127526, 77360173, 72318602, 15576074, 87614611, 80280737 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREJackRedDragonArchfiendExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_CrowBlackwing", "AI_PRE_CrowBlackwing")]
    public class PRECrowBlackwingExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Crow - Blackwing"; } }
        private static readonly int[] Summ = { 73218989, 80773359, 54082269, 9012916, 33236860, 16051717, 81983656, 23338098, 69031175, 10602628, 95040215, 76913983, 17377751, 11613567, 75498415, 81470373, 9929398, 58820853, 55610595 };
        private static readonly int[] Search = { 58820853, 55610595, 2009101, 91351370, 49003716, 85215458, 53567095, 97077563, 11613567, 75498415, 81105204, 14785765, 81470373, 22835145, 72714392, 9109991, 73652465, 9929398, 59839761, 25435080 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRECrowBlackwingExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Amazoness", "AI_PRE_Amazoness")]
    public class PREAmazonessExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Amazoness"; } }
        private static readonly int[] Summ = { 23965033, 59353647, 4591250, 101403032, 68507541, 15951532, 50486289, 84539520 };
        private static readonly int[] Search = { 84539520, 57312333, 15951532, 94004268, 10928224, 712559, 86758746, 97077563, 50486289, 47480070, 55821894, 29654737, 89567993, 53162898, 91869203, 10979723, 31102447, 36100154, 79965360, 81325903 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREAmazonessExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_DarkMagicianGirls", "AI_PRE_DarkMagicianGirls")]
    public class PREDarkMagicianGirlsExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Dark Magician Girls"; } }
        private static readonly int[] Summ = { 41721210, 85899505, 50237654, 43892408, 46986414, 38033121, 2501624, 42006475, 30603688, 82627406, 7084129, 31699677, 34318086, 20747792 };
        private static readonly int[] Search = { 7084129, 31699677, 34318086, 20747792, 38033121, 46986414, 2501624, 7198399, 47222536, 7922915, 42006475, 30603688, 82627406, 56132807, 97631303, 60709218, 49702428, 75190122, 13604200, 70168345 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREDarkMagicianGirlsExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Dracotail", "AI_PRE_Dracotail")]
    public class PREDracotailExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Dracotail"; } }
        private static readonly int[] Summ = { 33760966, 79755671, 42125140, 54757758, 44482554, 70871153, 1498449, 75003700 };
        private static readonly int[] Search = { 75003700, 1498449, 7375867, 6153210, 32548318, 44482554, 70871153, 84477320, 5431722, 69932023, 80208225, 24094653, 83764718, 24224830, 5318639, 48130397, 44095762, 53582587, 14087893, 40605147 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREDracotailExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Dragonmaid", "AI_PRE_Dragonmaid")]
    public class PREDragonmaidExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Dragonmaid"; } }
        private static readonly int[] Summ = { 24799107, 41232647, 48658295, 12163590, 42055234, 15848542, 76782778, 49575521, 16960120, 32600024 };
        private static readonly int[] Search = { 16960120, 32600024, 88453933, 13171876, 78231355, 76782778, 40398073, 40110009, 14625090, 57416183, 38120068, 12163590, 42055234, 15848542, 49575521, 15754711, 77515704, 62265044, 83764718, 81439173 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREDragonmaidExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Elfnote", "AI_PRE_Elfnote")]
    public class PREElfnoteExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Elfnote"; } }
        private static readonly int[] Summ = { 5914858, 5559570, 73580471, 25862681, 42302563, 13597785, 59581480, 85976588, 56651978, 12375297 };
        private static readonly int[] Search = { 12375297, 13597785, 59581480, 85976588, 56651978, 64491754, 90880453, 50590801, 58809685, 24092792, 40605147, 97077563, 83764718, 24224830, 5318639, 14087893, 44095762, 50078509, 54693926, 14532163 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREElfnoteExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_FairyTail", "AI_PRE_FairyTail")]
    public class PREFairyTailExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Fairy Tail"; } }
        private static readonly int[] Summ = { 78021082, 4026187, 62803464, 15746348, 76615300, 86395581, 86937530, 19144622 };
        private static readonly int[] Search = { 86937530, 19144622, 55623480, 65953423, 19326613, 82119326, 56725612, 91957038, 14087893, 52022648, 42921475, 62803464, 15746348, 76615300, 86395581, 43236494, 24094653, 35480699, 83764718, 24224830 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREFairyTailExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Mikanko", "AI_PRE_Mikanko")]
    public class PREMikankoExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Mikanko"; } }
        private static readonly int[] Summ = { 81260679, 75771170, 18377261, 6327734, 11161666 };
        private static readonly int[] Search = { 18377261, 6327734, 11161666, 54862960, 81260679, 16310544, 44649322, 13048472, 75771170, 80044027, 43527730, 16433136, 79912449, 57736667, 84550369, 17255673, 42705243, 78199891, 53174748, 83764718 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREMikankoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_RitualBeast", "AI_PRE_RitualBeast")]
    public class PRERitualBeastExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Ritual Beast"; } }
        private static readonly int[] Summ = { 56655675, 86274272, 69718652, 48063985, 12678870, 65193366, 23623653 };
        private static readonly int[] Search = { 65193366, 23623653, 40907115, 87118301, 86396750, 88123329, 49885567, 14513016, 13890468, 8321183, 75457624, 11556339, 57815601, 97077563, 22501005, 83764718, 24224830, 5318639, 14087893, 40605147 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRERitualBeastExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Tearlaments", "AI_PRE_Tearlaments")]
    public class PRETearlamentsExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Tearlaments"; } }
        private static readonly int[] Summ = { 28226490, 84330567, 92731385, 54757758, 4928565 };
        private static readonly int[] Search = { 572850, 37961969, 73956664, 74078255, 6767771, 74920585, 40605147, 70368879, 97077563, 4928565, 34225426, 33878367, 60362066, 38436986, 1329620, 77103950, 81439173, 83764718, 24224830, 5318639 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PRETearlamentsExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_AllureQueen", "AI_PRE_AllureQueen")]
    public class PREAllureQueenExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Allure Queen"; } }
        // Rapture LV3, Bodyguard, Conspirator, Dancing, Chaos Allure Queen, Rapture LV5/LV7
        private static readonly int[] Summ = { 990100004, 71411377, 990100074, 990100076, 29925614, 990100005, 990100006 };
        // Allure Palace, Decree, Allure Dance, Rapture LV3, Conspirator, Dancing, Chaos, Rapture LV5/LV7
        private static readonly int[] Search = { 31322640, 990100075, 68316358, 990100004, 990100074, 990100076, 29925614, 990100005, 990100006 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREAllureQueenExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Strike", "AI_PRE_Strike")]
    public class PREStrikeExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Strike"; } }
        // Niwa Rhythm (procedure), Contender (procedure), Rookie, Heel, Jobber
        private static readonly int[] Summ = { 990100082, 990100080, 990100079, 990100081, 990100078 };
        // Arena, Rookie, Contender, Heel, Jobber, Niwa, golpes
        private static readonly int[] Search = { 990100083, 990100079, 990100080, 990100081, 990100078, 990100082, 990100086, 990100085, 990100093, 990100089, 990100088, 990100091, 990100087, 990100094, 990100092, 990100084, 990100090 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREStrikeExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            // Strike Jobber e FLIP: baixa virada, nunca Invocacao-Normal com a face para cima
            Add(ExecutorType.Summon, 990100078, () => false);
            // Strike Heel: o "ataque na parceira" so quando a Heel nao tem um ataque bom e os PV aguentam
            Add(ExecutorType.Activate, 990100081, HeelActivate);
            RegisterAll();
        }

        private bool HeelActivate()
        {
            if (ActivateDescription != Util.GetStringId(990100081, 1)) return true;
            if (Bot.LifePoints <= 2500) return false;
            int atk = Card.Attack;
            return Enemy.GetMonsterCount() > 0 && Enemy.GetMonsters().All(m => m.IsFaceup() && m.Attack >= atk || m.IsFacedown() && m.Defense >= atk);
        }
    }

    [Deck("PRE_Valkyrie", "AI_PRE_Valkyrie")]
    public class PREValkyrieExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Valkyrie"; } }
        private static readonly int[] Summ = { 97854941, 83705073, 2204038, 66809920, 30411385, 3026686, 81558967, 44163252 };
        private static readonly int[] Search = { 3026686, 81558967, 44163252, 66809920, 30411385, 65687442, 46701379, 45584727, 97077563, 97854941, 83705073, 2204038, 19190082, 83764718, 5318639, 14087893, 40605147, 44095762, 72302403, 54693926 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREValkyrieExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_Vampiros", "AI_PRE_Vampiros")]
    public class PREVampirosExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Vampiros"; } }
        private static readonly int[] Summ = { 22056710, 4918855, 6917479, 79523365, 40607210, 14212201, 53839837, 58947797, 82962242, 33438666, 6039967, 34250214, 70645913 };
        private static readonly int[] Search = { 34250214, 70645913, 14212201, 26495087, 6039967, 62188962, 5795882, 22900598, 31189536, 97077563, 22056710, 4918855, 6917479, 79523365, 40607210, 53839837, 58947797, 82962242, 33438666, 56387350 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREVampirosExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }

    [Deck("PRE_VoicelessVoice", "AI_PRE_VoicelessVoice")]
    public class PREVoicelessVoiceExecutor : PREAutoBase
    {
        protected override string DeckTag { get { return "Voiceless Voice"; } }
        private static readonly int[] Summ = { 88284599, 4810828, 10804018, 51296484, 10774240, 95492061, 57617178, 23401839 };
        private static readonly int[] Search = { 95492061, 57617178, 23401839, 10774240, 25801745, 88284599, 10804018, 51296484, 52472775, 39114494, 86310763, 13048472, 40605147, 4810828, 98477480, 61773610, 83764718, 24224830, 5318639, 14087893 };
        protected override IList<int> SummonPriority() { return Summ; }
        protected override IList<int> SearchPriority() { return Search; }
        public PREVoicelessVoiceExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterAll(); }
    }
}
