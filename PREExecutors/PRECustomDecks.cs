using System;
using System.Collections.Generic;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper.Enums;

// IAs dos decks com cartas PRE proprias (Elf e W.).
namespace WindBot.Game.AI.Decks
{
    // =========================================================================
    //  Elf - Mystical
    // =========================================================================

    public static class ElfIds
    {
        public const int Lumina = 990100027;
        public const int Umbra = 990100028;
        public const int Twinblade = 990100029;
        public const int Celtic = 990100030;
        public const int Zephyr = 990100031;
        public const int Elder = 990100032;
        public const int Reversal = 990100033;
        public const int Empress = 990100034;
        public const int Gleaming = 990100035;
        public const int SilverWard = 990100036;
        public const int Blessing = 990100037;
        public const int Grace = 990100038;
        public const int Retreat = 990100039;
        public const int Beacon = 990100040;
        public const int Elzaim = 990100041;
        public const int Tide = 990100042;
        public const int Serenade = 990100020;
        public const int Grimoire = 990100026;
        public const int MysticalElf = 15025844;
        public const int Aelwyn = 990100053;
        public const int Mythical = 990100054;
        public const int CelticGuardian = 91152256;
        public const int ElfSet = 0x7e1f;
        public static readonly int[] Originals = { 15025844, 21417692, 69140098, 59983499, 93221206, 15613529, 91152256 };
    }

    [Deck("PRE_ElfMystical", "AI_PRE_ElfMystical")]
    public class PREElfMysticalExecutor : PREBase
    {
        protected override string DeckTag { get { return "Elf - Mystical"; } }

        public PREElfMysticalExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            Add(ExecutorType.Summon, ElfIds.Lumina, SummonLumina);
            Add(ExecutorType.SpSummon, ElfIds.Aelwyn, AelwynContact);
            Add(ExecutorType.Activate, ElfIds.Beacon, Beacon);
            Add(ExecutorType.Activate, ElfIds.SilverWard, SilverWard);
            Add(ExecutorType.Activate, ElfIds.Tide, Tide);
            Add(ExecutorType.Activate, ElfIds.Lumina, LuminaPrayer);
            Add(ExecutorType.Activate, ElfIds.Umbra, UmbraBoost);
            Add(ExecutorType.Activate, ElfIds.Empress, Empress);
            Add(ExecutorType.Activate, ElfIds.Gleaming, () => false);
            Add(ExecutorType.Activate, ElfIds.Retreat, Retreat);
            Add(ExecutorType.Activate, ElfIds.Grace, Grace);
            Add(ExecutorType.Activate, ElfIds.Zephyr, Zephyr);
            Add(ExecutorType.Activate, ElfIds.Celtic, Celtic);
            Add(ExecutorType.Activate, Common.Polymerization, () => SpellOk() && Duel.Player == 0 && Duel.Phase == DuelPhase.Main1);
            RegisterCommon();
            RegisterGeneric();
        }

        protected bool IsElf(ClientCard c)
        {
            return c != null && (c.HasSetcode(ElfIds.ElfSet) || c.IsCode(ElfIds.Originals));
        }

        protected IList<ClientCard> MyFaceupElves()
        {
            return Bot.GetMonsters().Where(c => c.IsFaceup() && IsElf(c)).ToList();
        }

        // ---------------------------------------------------------------------
        //  Ataque forcado (Elven Beacon, Silver Ward, Maiden of the Millennium Moon Tide)
        // ---------------------------------------------------------------------

        /// <summary>Monstros do oponente que podem atacar (virados para cima, em Posicao de Ataque).</summary>
        protected IList<ClientCard> EnemyAttackers()
        {
            return Enemy.GetMonsters().Where(c => c.IsFaceup() && c.IsAttack() && c.Attack > 0).ToList();
        }

        /// <summary>
        /// Quantos atacantes do oponente perdem ao bater neste alvo. -1 se algum deles o destroi
        /// ou causa dano alto: nesse caso o ataque forcado e uma armadilha para mim.
        /// atk/def/defense: como o alvo vai estar (permite simular um monstro que ainda vai entrar).
        /// </summary>
        protected int ForcedGain(int code, int atk, int def, bool defense)
        {
            IList<ClientCard> attackers = EnemyAttackers();
            if (attackers.Count == 0) return 0;
            bool gleaming = code == ElfIds.Gleaming;
            bool noBattleDestroy = gleaming || code == ElfIds.Tide;
            int gain = 0, damage = 0;
            foreach (ClientCard a in attackers)
            {
                if (defense)
                {
                    if (a.Attack > def && !noBattleDestroy) return -1;
                    if (a.Attack < def || gleaming) gain++;
                }
                else
                {
                    if (a.Attack > atk)
                    {
                        if (!noBattleDestroy) return -1;
                        damage += a.Attack - atk;
                        if (gleaming) gain++;
                    }
                    else if (a.Attack < atk && !noBattleDestroy) gain++;
                }
            }
            if (damage * 4 >= Bot.LifePoints) return -1;
            return gain;
        }

        protected int ForcedGain(ClientCard t)
        {
            return ForcedGain(t.Id, t.Attack, t.Defense, t.IsDefense());
        }

        /// <summary>Meu melhor monstro para receber os ataques forcados (null se nenhum compensa).</summary>
        protected ClientCard BestForcedTarget(bool elfOnly, int minGain)
        {
            ClientCard best = null;
            int bestGain = minGain - 1;
            foreach (ClientCard c in Bot.GetMonsters().Where(m => m.IsFaceup() && (!elfOnly || IsElf(m))))
            {
                int g = ForcedGain(c);
                if (g > bestGain) { bestGain = g; best = c; }
            }
            if (best != null)
                Log("Ataque forcado: alvo " + Name(best) + ", atacantes que perdem: " + bestGain + " de " + EnemyAttackers().Count);
            return best;
        }

        protected bool EnemyBattleWindow()
        {
            return Duel.Player == 1 && (Duel.Phase == DuelPhase.BattleStart || Duel.Phase == DuelPhase.BattleStep) && !Bot.UnderAttack;
        }

        protected bool Beacon()
        {
            if (Bot.GetSpells().Any(s => s.IsFaceup() && s.IsCode(ElfIds.Beacon))) return false;
            // a Beacon fica em campo e custa 2000 por turno: so com 2 ou mais atacantes que perdem
            bool window = EnemyBattleWindow() || (Duel.Player == 0 && Duel.Phase == DuelPhase.Main2);
            if (!window) return false;
            ClientCard t = BestForcedTarget(true, 2);
            if (t == null) return false;
            AI.SelectCard(t);
            return true;
        }

        protected bool SilverWard()
        {
            if (IsDesc(ElfIds.SilverWard, 0) || Card.Location == CardLocation.Hand)
            {
                // da mao: nega o efeito de um monstro do oponente
                return OpponentChaining() && CanSpend(true);
            }
            if (!EnemyBattleWindow() || !CanSpend(false)) return false;
            // revive a Elf (ou Monstro Normal) que melhor segura os ataques forcados
            IEnumerable<ClientCard> pool = Bot.Graveyard.Concat(Enemy.Graveyard)
                .Where(c => c.IsMonster() && (IsElf(c) || (c.HasType(CardType.Normal) && !c.HasType(CardType.Token))));
            ClientCard best = null;
            int bestGain = 0;
            foreach (ClientCard c in pool)
            {
                bool def = c.Attack <= 1000 && c.Defense >= c.Attack;
                int g = ForcedGain(c.Id, c.Attack, c.Defense, def);
                if (g > bestGain) { bestGain = g; best = c; }
            }
            if (best == null) return false;
            Log("Silver Ward: revive " + Name(best) + " (atacantes que perdem: " + bestGain + ")");
            AI.SelectCard(best);
            return true;
        }

        protected bool Tide()
        {
            if (IsDesc(ElfIds.Tide, 0))
                return MyMainPhase() && Bot.GetSpellCountWithoutField() < 4 && CanSpend(false);
            if (IsDesc(ElfIds.Tide, 1))
                return CanSpend(false);
            if (IsDesc(ElfIds.Tide, 2))
            {
                if (!EnemyBattleWindow() || !CanSpend(false)) return false;
                ClientCard t = BestForcedTarget(false, 1);
                if (t == null) return false;
                AI.SelectCard(t);
                return true;
            }
            return GenericActivateDecide(Card);
        }

        public override bool OnSelectYesNo(long desc)
        {
            if (desc == Util.GetStringId(ElfIds.Beacon, 1))
            {
                // pagar 2000 para manter a Beacon: so com vida sobrando e o alvo ainda segurando 2 ou mais atacantes
                ClientCard t = Bot.GetMonsters().FirstOrDefault(c => c.EquipCards.Any(e => e.IsCode(ElfIds.Beacon)));
                bool keep = Bot.LifePoints >= 6000 && t != null && ForcedGain(t) >= 2;
                Log("Elven Beacon: " + (keep ? "paga 2000" : "deixa destruir"));
                return keep;
            }
            return base.OnSelectYesNo(desc);
        }

        // ---------------------------------------------------------------------
        //  Demais cartas
        // ---------------------------------------------------------------------

        /// <summary>Invocacao por contato da Aelwyn: "Celtic Guardian" + "Mystical Elf" do campo vao para o Cemiterio.</summary>
        protected bool AelwynContact()
        {
            if (!MyMainPhase() || Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Aelwyn))) return false;
            IList<ClientCard> mine = Bot.GetMonsters().Where(c => c.IsFaceup()).ToList();
            // prefere a Mythical como Celtic Guardian: ela passa a negacao extra para a Aelwyn
            ClientCard celtic = mine.Where(c => c.IsCode(ElfIds.CelticGuardian, ElfIds.Mythical, ElfIds.Celtic))
                .OrderByDescending(c => c.IsCode(ElfIds.Mythical)).ThenBy(c => MonsterValue(c)).FirstOrDefault();
            ClientCard mystical = mine.Where(c => c.IsCode(ElfIds.MysticalElf, ElfIds.Lumina)).OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (celtic == null || mystical == null || !CanSpend(false)) return false;
            AI.SelectCard(celtic);
            AI.SelectNextCard(mystical);
            Log("Aelwyn: Invocacao por contato com " + Name(celtic) + " + " + Name(mystical));
            return true;
        }

        protected bool SummonLumina()
        {
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Lumina))) return false;
            if (MyFaceupElves().Count == 0) return false;
            return MarkNS();
        }

        protected bool LuminaPrayer()
        {
            if (!CanSpend(false)) return false;
            if (MyMainPhase() && Duel.Phase == DuelPhase.Main1)
            {
                // reduz o custo de ataque da Umbra ou liga a Empress Judge (vida maior que a do oponente)
                if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Umbra))) return true;
                if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Empress)) && Bot.LifePoints <= Enemy.LifePoints)
                    return Bot.LifePoints + 300 * MyFaceupElves().Count > Enemy.LifePoints;
                return false;
            }
            return Duel.Player == 1 && Duel.Phase == DuelPhase.End;
        }

        private int umbraBoostTurn = -1;

        protected bool UmbraBoost()
        {
            if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1 || Bot.LifePoints <= 3000) return false;
            // com a Zephyr pronta para fundir a Umbra na Empress Judge, pagar 1000 seria vida jogada fora
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Zephyr))
                || (!NormalSummonedThisTurn && Bot.HasInHand(ElfIds.Zephyr)))
                return false;
            int atk = Card.Attack;
            bool unlocks = Enemy.GetMonsters().Any(c => c.IsFaceup() &&
                (c.IsAttack() ? c.Attack >= atk && c.Attack < atk + 1000 : c.Defense >= atk && c.Defense < atk + 1000));
            if (!unlocks || !CanSpend(false)) return false;
            umbraBoostTurn = Duel.Turn;
            return true;
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (attacker.IsCode(ElfIds.Umbra) && Bot.LifePoints <= 1500) return false;
            return base.OnPreBattleBetween(attacker, defender);
        }

        protected bool Empress()
        {
            ClientCard t = BestEnemyMonster();
            if (t == null || !CanSpend(true)) return false;
            AI.SelectCard(t);
            return true;
        }

        protected bool Retreat()
        {
            if (Duel.Player == 0) return false;
            ClientCard mine = null;
            if (OpponentChaining())
                mine = MyFaceupElves().Where(c => Util.IsChainTarget(c)).OrderByDescending(c => MonsterValue(c)).FirstOrDefault();
            if (mine == null && Bot.UnderAttack && IsElf(Bot.BattlingMonster) && AttackerIsThreat() && !BattleDefenseUsed()
                && !Bot.BattlingMonster.IsCode(ElfIds.Gleaming))
                mine = Bot.BattlingMonster;
            if (mine == null) return false;
            AI.SelectCard(mine);
            return true;
        }

        protected bool Grace()
        {
            if (!SpellOk() || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
            int onField = Bot.GetMonsterCount() + Enemy.GetMonsterCount();
            return onField >= 2 && MyFaceupElves().Any(c => c.IsAttack() && c.Attack > 0);
        }

        protected bool Zephyr()
        {
            if (Card.Location != CardLocation.MonsterZone) return CanSpend(true); // GY: busca uma Elf
            if (!MyMainPhase()) return false;
            // Umbra que ja pagou o bonus neste turno nao vira material (o bonus se perderia)
            bool umbra = umbraBoostTurn != Duel.Turn && Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Umbra));
            int mystical = Bot.GetMonsters().Count(c => c.IsFaceup() && c.IsCode(ElfIds.Lumina, ElfIds.MysticalElf));
            // a Lumina e o motor do deck: so vira material se houver outra
            return (umbra || mystical >= 2) && CanSpend(false);
        }

        protected bool Celtic()
        {
            ClientCard t = MyFaceupElves().Where(c => c != Card && c.HasAttribute(CardAttribute.Light))
                .OrderByDescending(c => MonsterValue(c)).FirstOrDefault()
                ?? MyFaceupElves().Where(c => c != Card).OrderByDescending(c => MonsterValue(c)).FirstOrDefault();
            if (t == null || !MyMainPhase() || !CanSpend(false)) return false;
            AI.SelectCard(t);
            return true;
        }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(ElfIds.Lumina)) v += 900;
            if (c.IsCode(ElfIds.Gleaming)) v += 1200;
            if (c.IsCode(ElfIds.Empress)) v += 600;
            return v;
        }

        protected override IList<int> SummonPriority()
        {
            bool umbra = Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(ElfIds.Umbra));
            List<int> l = umbra ? new List<int> { ElfIds.Aelwyn, ElfIds.Empress, ElfIds.Gleaming } : new List<int> { ElfIds.Aelwyn, ElfIds.Gleaming, ElfIds.Empress };
            l.AddRange(new[] { ElfIds.Elder, ElfIds.Umbra, ElfIds.Lumina, ElfIds.Twinblade, ElfIds.Celtic, ElfIds.Zephyr,
                ElfIds.SilverWard, ElfIds.Tide, ElfIds.Serenade, ElfIds.Elzaim, ElfIds.Reversal });
            return l;
        }

        protected override IList<int> SearchPriority()
        {
            List<int> l = new List<int>();
            if (EnemyAttackers().Count >= 2) l.Add(ElfIds.Beacon);
            l.AddRange(new[] { ElfIds.Grace, ElfIds.Retreat, ElfIds.Blessing, ElfIds.Beacon,
                ElfIds.Umbra, ElfIds.Lumina, ElfIds.SilverWard, ElfIds.Celtic, ElfIds.Twinblade, ElfIds.Zephyr,
                ElfIds.Elder, ElfIds.Elzaim, ElfIds.Tide, ElfIds.Serenade });
            return l;
        }
    }

    // =========================================================================
    //  W. - Lady of W.
    // =========================================================================

    public static class WIds
    {
        public const int Lady = 990100044;
        public const int Chant = 990100045;
        public const int Ball = 990100046;
        public const int Lair = 990100047;
        public const int Herald = 990100048;
        public const int Knight = 990100049;
        public const int Shifting = 990100050;
        public const int Banner = 990100051;
        public const int Queen = 990100052;
        public const int Unmasked = 24218047;
        public const int Regenesis = 59323650;
        public const int Tyrant = 94568601;
        public const int WhiteHorned = 73891874;
        public const int Alexandrite = 43096270;
        public const int Blizzard = 61802346;
        public const int Kitchen = 16960120;
        public const int Chamber = 32600024;
        public const int Laundry = 13171876;
        public const int Nurse = 40398073;
        public const int Parlor = 88453933;
        public const int Nudyarl = 49575521;
        public const int Ernus = 76782778;
        public const int Lorpar = 15848542;
        public const int Tinkhec = 42055234;
        public const int House = 41232647;
    }

    [Deck("PRE_LadyOfW", "AI_PRE_LadyOfW")]
    public class PRELadyOfWExecutor : PREBase
    {
        protected override string DeckTag { get { return "W. - Lady of W."; } }

        public PRELadyOfWExecutor(GameAI ai, Duel duel) : base(ai, duel)
        {
            // ordem do turno: Lair -> Lady/Herald -> Knight -> Chant -> Fusao da Queen -> efeitos da Queen
            Add(ExecutorType.Activate, WIds.Lair, Lair);
            Add(ExecutorType.Summon, WIds.Lady, SummonLady);
            Add(ExecutorType.Summon, WIds.Herald, SummonHerald);
            Add(ExecutorType.SpSummon, WIds.Knight, () => LadyOrQueenOnField() && CanSpend(false));
            Add(ExecutorType.Activate, WIds.Chant, Chant);
            Add(ExecutorType.Activate, Common.Polymerization, Polymerization);
            Add(ExecutorType.SpSummon, WIds.Queen, QueenContact);
            Add(ExecutorType.Activate, WIds.Queen, Queen);
            Add(ExecutorType.Activate, WIds.Herald, Herald);
            Add(ExecutorType.Activate, WIds.Ball, Ball);
            RegisterCommon();
            RegisterGeneric();
        }

        protected bool LairUp()
        {
            return Bot.GetSpells().Any(s => s.IsFaceup() && s.IsCode(WIds.Lair)) || (Bot.GetFieldSpellCard() != null && Bot.GetFieldSpellCard().IsFaceup() && Bot.GetFieldSpellCard().IsCode(WIds.Lair));
        }

        /// <summary>Wyrm agora, ou Dragao que a Lair of W. transforma em Wyrm.</summary>
        protected bool IsWyrmish(ClientCard c)
        {
            if (c == null || !c.IsMonster()) return false;
            if (c.HasRace(CardRace.Wyrm)) return true;
            return LairUp() && c.HasRace(CardRace.Dragon);
        }

        protected bool LadyOnField()
        {
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(WIds.Lady));
        }

        protected bool LadyOrQueenOnField()
        {
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(WIds.Lady, WIds.Queen));
        }

        protected bool LadyReachable()
        {
            return LadyOnField() || Bot.HasInHand(WIds.Lady);
        }

        protected bool BigWyrm(ClientCard c)
        {
            return IsWyrmish(c) && c.Level >= 7;
        }

        protected bool Lair()
        {
            if ((Card.Location == CardLocation.SpellZone || Card.Location == CardLocation.FieldZone) && Card.IsFaceup())
            {
                if (IsDesc(WIds.Lair, 2))
                {
                    // com a Queen: revive o Wyrm/Dragao mais forte que o custo permite
                    int fodder = Bot.Hand.Count(c => !c.IsCode(WIds.Chant, WIds.Lady));
                    ClientCard best = Bot.Graveyard.Where(c => c.IsMonster() && (c.HasRace(CardRace.Wyrm) || c.HasRace(CardRace.Dragon)))
                        .Where(c => (c.Level >= 9 ? 3 : c.Level >= 7 ? 2 : 1) <= fodder)
                        .OrderByDescending(c => c.Attack).FirstOrDefault();
                    if (best == null || best.Attack < 2000) return false;
                    AI.SelectCard(best);
                    return MyMainPhase();
                }
                // trocas de Battle Phase e End Phase: o gatilho de fase chega com descricao generica
                return LairSwapWorth();
            }
            if (LairUp()) return false;
            return MyMainPhase();
        }

        /// <summary>
        /// Vale fazer a troca da Lair? Na Battle Phase: tem Wyrm pequeno em campo e um maior para trazer.
        /// Na End Phase: tem Wyrm grande em campo e um pequeno na mao ou no Cemiterio para voltar.
        /// </summary>
        protected bool LairSwapWorth()
        {
            IEnumerable<ClientCard> pool = Bot.Hand.Concat(Bot.Graveyard).Where(c => IsWyrmish(c));
            if (Duel.Phase == DuelPhase.End)
                return Bot.GetMonsters().Any(c => c.IsFaceup() && IsWyrmish(c) && c.Level >= 5 && c.Level <= 8 && !c.HasType(CardType.Fusion))
                    && pool.Any(c => c.Level <= 4);
            ClientCard small = Bot.GetMonsters().Where(c => c.IsFaceup() && IsWyrmish(c) && c.Level <= 4 && !c.IsCode(WIds.Lady))
                .OrderBy(c => c.Attack).FirstOrDefault();
            if (small == null) return false;
            return pool.Any(c => c.Level <= 8 && c.Attack > small.Attack + 500);
        }

        protected bool SummonLady()
        {
            if (LadyOnField()) return false;
            // a Lady libera a Chant e o Knight; sem eles, o Herald vem antes para buscar
            if (Bot.HasInHand(WIds.Chant) || Bot.HasInHand(WIds.Knight) || !Bot.HasInHand(WIds.Herald))
                return MarkNS();
            return false;
        }

        protected bool SummonHerald()
        {
            if (LadyOnField() || !Bot.HasInHand(WIds.Lady) || (!LairUp() && !Bot.HasInHand(WIds.Lair)))
                return MarkNS();
            return false;
        }

        protected bool Chant()
        {
            if (Card.Location == CardLocation.Grave)
                return MyMainPhase() && !Bot.Hand.Any(c => BigWyrm(c));
            if (!SpellOk() || !MyMainPhase() || !LadyOrQueenOnField()) return false;
            if (Bot.GetMonsterCount() > 3) return false;
            // com a Queen, a Chant puxa do Deck e do banimento: nao precisa de Wyrm na mao
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(WIds.Queen))) return true;
            return Bot.Hand.Any(c => IsWyrmish(c));
        }

        protected bool Herald()
        {
            // a busca ao ser Invocado chega com uma descricao generica de gatilho, entao tudo que nao for
            // um dos dois tributos e a busca
            if (!IsDesc(WIds.Herald, 1) && !IsDesc(WIds.Herald, 2)) return CanSpend(true);
            if (!MyMainPhase() || !CanSpend(false)) return false;
            if (IsDesc(WIds.Herald, 1))
                return Bot.ExtraDeck.Any(c => c.IsCode(WIds.Queen)) && !Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(WIds.Queen));
            if (IsDesc(WIds.Herald, 2))
            {
                // prefere a Queen; a Lady so se ela nao estiver em campo
                ClientCard q = Bot.Graveyard.FirstOrDefault(c => c.IsCode(WIds.Queen));
                ClientCard l = Bot.Graveyard.FirstOrDefault(c => c.IsCode(WIds.Lady));
                ClientCard pick = q ?? (LadyOnField() ? null : l);
                if (pick == null) return false;
                AI.SelectCard(pick);
                return true;
            }
            return false;
        }

        protected bool Ball()
        {
            if (IsDesc(WIds.Ball, 1))
            {
                // tributo por ATK/DEF: so para salvar uma batalha do oponente
                if (Duel.Player != 1 || !Bot.UnderAttack || !AttackerIsThreat() || Bot.GetMonsterCount() < 2) return false;
                ClientCard fodder = Bot.GetMonsters().Where(c => c != Bot.BattlingMonster && c.IsFaceup() && c.Level > 0)
                    .OrderByDescending(c => c.Level * 100 - MonsterValue(c) / 4).FirstOrDefault();
                if (fodder == null) return false;
                AI.SelectCard(fodder);
                return true;
            }
            if (IsDesc(WIds.Ball, 2))
            {
                // nega efeito de monstro do oponente que mira um Wyrm: tributa o Wyrm de menor valor, nunca a Lady ou a Queen
                ClientCard fodder = Bot.GetMonsters().Where(c => c.IsFaceup() && !c.IsCode(WIds.Lady, WIds.Queen))
                    .OrderBy(c => MonsterValue(c)).FirstOrDefault();
                if (fodder == null) return false;
                AI.SelectCard(fodder);
                return true;
            }
            return GenericActivateDecide(Card);
        }

        protected bool Polymerization()
        {
            if (!SpellOk() || !MyMainPhase()) return false;
            bool queen = Bot.ExtraDeck.Any(c => c.IsCode(WIds.Queen)) && LadyReachable()
                && Bot.Hand.Concat(Bot.GetMonsters()).Any(c => BigWyrm(c));
            bool house = Bot.ExtraDeck.Any(c => c.IsCode(WIds.House))
                && Bot.Hand.Concat(Bot.GetMonsters()).Count(c => c.IsMonster() && c.HasRace(CardRace.Dragon)) >= 2;
            return queen || house;
        }

        // ---------------------------------------------------------------------
        //  Queen of W.
        // ---------------------------------------------------------------------

        private bool fireTargetIsSpell;

        protected CardAttribute WantedForm()
        {
            int setCards = Enemy.GetSpells().Count(c => c.IsFacedown()) + Enemy.GetMonsters().Count(c => c.IsFacedown());
            if (setCards >= 2) return CardAttribute.Fire;
            if (Bot.GetHandCount() <= 1) return CardAttribute.Light;
            if (Bot.Hand.Count(c => IsWyrmish(c) && c.Level >= 5) >= 1) return CardAttribute.Earth;
            if (Enemy.Graveyard.Count(c => c.IsSpell() || c.IsTrap()) >= 3 && Enemy.GetSpellCount() == 0) return CardAttribute.Dark;
            return CardAttribute.Wind;
        }

        protected ClientCard ChooseUnion()
        {
            CardAttribute want = WantedForm();
            IEnumerable<ClientCard> pool = Bot.Graveyard.Where(c => IsWyrmish(c))
                .Concat(Bot.GetMonsters().Where(c => c.IsFaceup() && IsWyrmish(c) && !c.IsCode(WIds.Queen, WIds.Lady)));
            ClientCard best = null;
            int bestScore = int.MinValue;
            foreach (ClientCard c in pool)
            {
                int s = 0;
                if (c.HasAttribute(want) || (want == CardAttribute.Earth && c.HasAttribute(CardAttribute.Water))) s += 1000;
                if (c.HasAttribute(CardAttribute.Wind)) s += 200; // negar e a forma mais util em geral
                if (c.Level >= 7) s += 500;
                if (c.Location == CardLocation.Grave) s += 300;
                else s -= MonsterValue(c) / 10;
                if (s > bestScore) { bestScore = s; best = c; }
            }
            return best;
        }

        protected bool Queen()
        {
            if (IsDesc(WIds.Queen, 11) || LeftField())
                return CanSpend(true); // a coroa cai: a Lady volta
            if (IsDesc(WIds.Queen, 0))
            {
                if (!MyMainPhase() || !CanSpend(false)) return false;
                ClientCard u = ChooseUnion();
                if (u == null) return false;
                Log("Queen of W.: equipa " + Name(u) + " (forma desejada: " + WantedForm() + ")");
                AI.SelectCard(u);
                return true;
            }
            if (IsDesc(WIds.Queen, 1))
                return OpponentChaining() && CanSpend(true);
            if (IsDesc(WIds.Queen, 2))
            {
                if (!MyMainPhase() || !CanSpend(false)) return false;
                ClientCard t = Enemy.GetSpells().FirstOrDefault(c => c.IsFacedown())
                    ?? Enemy.GetMonsters().FirstOrDefault(c => c.IsFacedown());
                if (t == null) return false;
                fireTargetIsSpell = t.Location == CardLocation.SpellZone;
                AI.SelectCard(t);
                return true;
            }
            if (IsDesc(WIds.Queen, 3))
                return MyMainPhase() && CanSpend(false);
            if (IsDesc(WIds.Queen, 4))
                return MyMainPhase() && CanSpend(false);
            if (IsDesc(WIds.Queen, 5))
                return QueenSummonUnion();
            return GenericActivateDecide(Card);
        }

        /// <summary>Invocacao por contato: Lady volta ao Deck, um Wyrm de Nivel 7+ vai para o Cemiterio.</summary>
        protected bool QueenContact()
        {
            if (!MyMainPhase() || !LadyOnField()) return false;
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(WIds.Queen))) return false;
            ClientCard big = Bot.GetMonsters().Where(c => c.IsFaceup() && BigWyrm(c) && !c.HasType(CardType.Fusion))
                .OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (big == null || !CanSpend(false)) return false;
            AI.SelectCard(Bot.GetMonsters().First(c => c.IsFaceup() && c.IsCode(WIds.Lady)));
            AI.SelectNextCard(big);
            Log("Queen of W.: Invocacao por contato com " + Name(big));
            return true;
        }

        protected bool QueenSummonUnion()
        {
            if (!MyMainPhase() || !CanSpend(false)) return false;
            ClientCard u = Card.EquipCards.FirstOrDefault(c => c.IsMonster());
            if (u == null) return false;
            int need = u.Level >= 7 ? 2 : (u.Level >= 5 ? 1 : 0);
            List<ClientCard> fodder = Bot.GetMonsters()
                .Where(c => c != Card && !c.IsCode(WIds.Lady) && MonsterValue(c) <= u.Attack - 500).ToList();
            return fodder.Count >= need;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, long hint, bool cancelable)
        {
            if (Card != null && Card.IsCode(WIds.Lair))
            {
                if (hint == HintMsg.ToGrave)
                {
                    // custo do efeito de reviver: paga com o que menos faz falta, nunca com a Lady ou a Queen
                    List<ClientCard> pay = cards.OrderBy(c => LairCostValue(c)).Take(min).ToList();
                    Log("Lair of W.: paga com " + string.Join(", ", pay.Select(c => Name(c))));
                    return pay;
                }
                if (hint == HintMsg.ReturnToHand)
                {
                    // troca da Lair: Fusao voltaria para o Extra Deck e a Lady e o motor do deck
                    IList<ClientCard> ok = cards.Where(c => !c.HasType(CardType.Fusion) && !c.IsCode(WIds.Lady)).ToList();
                    if (ok.Count == 0) ok = cards.Where(c => !c.HasType(CardType.Fusion)).ToList();
                    if (ok.Count == 0) ok = cards;
                    ClientCard back = Duel.Phase == DuelPhase.End
                        ? ok.OrderByDescending(c => c.Level).ThenByDescending(c => c.Attack).First() // guarda o grande na mao
                        : ok.OrderBy(c => c.Attack).First(); // Battle Phase: troca o mais fraco
                    Log("Lair of W.: devolve " + Name(back));
                    return new List<ClientCard> { back };
                }
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        /// <summary>Quanto custa perder a carta como custo da Lair (menor = paga primeiro).</summary>
        protected int LairCostValue(ClientCard c)
        {
            if (c.IsCode(WIds.Queen, WIds.Lady, WIds.Lair)) return 100000;
            if (c.Location == CardLocation.Hand)
                return c.IsMonster() ? c.Attack / 4 + (IsWyrmish(c) ? 300 : 0) : 400;
            if (c.IsMonster()) return 2000 + MonsterValue(c);
            return c.IsFacedown() ? 1500 : 1000; // Magia/Armadilha em campo
        }

        public override int OnSelectOption(IList<long> options)
        {
            // FOGO: carta baixada na zona de Magia/Armadilha costuma ser Armadilha; monstro baixado costuma ser de Efeito
            long want = Util.GetStringId(WIds.Queen, fireTargetIsSpell ? 8 : 10);
            int idx = options.IndexOf(want);
            if (idx >= 0) return idx;
            return base.OnSelectOption(options);
        }

        protected override int MonsterValue(ClientCard c)
        {
            int v = base.MonsterValue(c);
            if (c.IsCode(WIds.Lady)) v += 1500; // sem a Lady nao ha Chant, Knight nem Queen
            if (c.IsCode(WIds.Queen)) v += 1000;
            return v;
        }

        protected override IList<int> SummonPriority()
        {
            // a Lady conta como "Dragonmaid": Nurse e Hospitality podem trazê-la de volta, e ela vem primeiro se faltar em campo
            if (!LadyOnField()) return new[] { WIds.Lady, WIds.Queen, WIds.House, WIds.Regenesis, WIds.Tyrant, WIds.Tinkhec, WIds.Lorpar, WIds.Nudyarl, WIds.Ernus,
                WIds.Knight, WIds.Shifting, WIds.Alexandrite, WIds.Blizzard, WIds.WhiteHorned, WIds.Unmasked,
                WIds.Kitchen, WIds.Chamber, WIds.Herald, WIds.Laundry, WIds.Nurse, WIds.Parlor };
            return new[] { WIds.Queen, WIds.House, WIds.Regenesis, WIds.Tyrant, WIds.Tinkhec, WIds.Lorpar, WIds.Nudyarl, WIds.Ernus,
                WIds.Knight, WIds.Shifting, WIds.Alexandrite, WIds.Blizzard, WIds.WhiteHorned, WIds.Unmasked,
                WIds.Kitchen, WIds.Chamber, WIds.Herald, WIds.Laundry, WIds.Nurse, WIds.Parlor, WIds.Lady };
        }

        protected override IList<int> SearchPriority()
        {
            List<int> l = new List<int>();
            if (!LadyReachable()) l.Add(WIds.Lady);
            if (!LairUp() && !Bot.HasInHand(WIds.Lair)) l.Add(WIds.Lair);
            if (!Bot.HasInHand(WIds.Chant)) l.Add(WIds.Chant);
            if (LadyReachable() && !Bot.Hand.Any(c => BigWyrm(c)))
                l.AddRange(new[] { WIds.Regenesis, WIds.Tinkhec, WIds.Lorpar, WIds.Nudyarl, WIds.Ernus, WIds.Tyrant });
            l.AddRange(new[] { WIds.Knight, WIds.Ball, WIds.Banner, WIds.Shifting, WIds.Unmasked, WIds.Kitchen,
                WIds.Chamber, WIds.Herald, WIds.Lady, WIds.Lair, WIds.Chant,
                WIds.Regenesis, WIds.Tinkhec, WIds.Lorpar, WIds.Alexandrite, WIds.Blizzard });
            return l;
        }
    }

    // =========================================================================
    //  Variantes que reaproveitam a IA de um deck irmao
    // =========================================================================

    [Deck("PRE_YugiDarkMagicianModerno", "AI_PRE_YugiDarkMagicianModerno")]
    public class PREYugiDarkMagicianModernoExecutor : PREYugiModernoExecutor
    {
        protected override string DeckTag { get { return "Yugi 7 - Dark Magician Moderno"; } }
        public PREYugiDarkMagicianModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { }
    }

    [Deck("PRE_KaibaBlueEyesClassico", "AI_PRE_KaibaBlueEyesClassico")]
    public class PREKaibaBlueEyesClassicoExecutor : PREKaibaClassicoExecutor
    {
        protected override string DeckTag { get { return "Kaiba 3 - Blue-Eyes Classico"; } }
        public PREKaibaBlueEyesClassicoExecutor(GameAI ai, Duel duel) : base(ai, duel) { }
    }

    [Deck("PRE_KaibaBlueEyesModerno", "AI_PRE_KaibaBlueEyesModerno")]
    public class PREKaibaBlueEyesModernoExecutor : PREKaibaModernoExecutor
    {
        protected override string DeckTag { get { return "Kaiba 6 - Blue-Eyes Moderno"; } }
        public PREKaibaBlueEyesModernoExecutor(GameAI ai, Duel duel) : base(ai, duel) { }
    }

    [Deck("PRE_TeaRevisado", "AI_PRE_TeaRevisado")]
    public class PRETeaRevisadoExecutor : PRETeaBase
    {
        protected override string DeckTag { get { return "Tea 2 - Revisado"; } }
        public PRETeaRevisadoExecutor(GameAI ai, Duel duel) : base(ai, duel) { RegisterCommon(); RegisterGeneric(); }
    }
}
