using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WindBot;
using WindBot.Game;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI.Decks
{
    // =========================================================================
    //  PREBase: base comum das IAs PRE.
    //  - Lei da Energia (Duel.Energy, vindo do indicador da zona de Skill)
    //  - perguntas de gatilho do EDOPro 41 (descricao 221<<48)
    //  - diario em WindBot\PRE_<deck>_log.txt
    //  - IA generica guiada pelo TEXTO das cartas, para tudo que o deck nao trata
    //  Cada deck herda daqui, registra as regras do seu motor e chama RegisterGeneric() no fim.
    // =========================================================================
    public abstract class PREBase : DefaultExecutor
    {
        public static class Common
        {
            public const int MirrorForce = 44095762;
            public const int DimensionalPrison = 70342110;
            public const int SakuretsuArmor = 56120475;
            public const int BottomlessTrapHole = 29401950;
            public const int TrapHole = 4206964;
            public const int Waboku = 12607053;
            public const int MagicCylinder = 62279055;
            public const int NegateAttack = 14315573;
            public const int SolemnStrike = 40605147;
            public const int SolemnJudgment = 41420027;
            public const int SolemnWarning = 84749824;
            public const int TorrentialTribute = 53582587;
            public const int FiendishChain = 50078509;
            public const int BreakthroughSkill = 78474168;
            public const int CallOfTheHaunted = 97077563;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int BookOfMoon = 14087893;
            public const int Raigeki = 12580477;
            public const int DarkHole = 53129443;
            public const int HarpiesFeatherDuster = 18144506;
            public const int HeavyStorm = 19613556;
            public const int PotOfGreed = 55144522;
            public const int GracefulCharity = 79571449;
            public const int MonsterReborn = 83764718;
            public const int SwordsOfRevealingLight = 72302403;
            public const int Scapegoat = 73915051;
            public const int AshBlossom = 14558127;
            public const int AshBlossomAlt = 14558128;
            public const int TradeIn = 38120068;
            public const int GiantTrunade = 42703248;
            public const int EnemyController = 98045062;
            public const int Shrink = 55713623;
            public const int Megamorph = 22046459;
            public const int RingOfDestruction = 83555666;
            public const int CrushCardVirus = 57728570;
            public const int Polymerization = 24094653;
            public const int Kuriboh = 40640057;
            public const int SpellbindingCircle = 18807108;
            public const int ShadowSpell = 29267084;
            public const int KunaiWithChain = 37390589;
            public const int MagicalArmShield = 96008713;
            public const int MirrorWall = 22359980;
            public const int SoulExchange = 68005187;
            public const int CardDestruction = 72892473;
            public const int InterdimensionalMatterTransporter = 36261276;
        }

        protected PREBase(GameAI ai, Duel duel) : base(ai, duel) { }

        /// <summary>As 5 pecas de Exodia: nunca Invocar, nunca descartar.</summary>
        public static readonly int[] ExodiaPieces = { 33396948, 70903634, 7902349, 8124921, 44519536 };

        protected bool IsExodia(ClientCard c)
        {
            return c != null && c.IsCode(ExodiaPieces);
        }

        /// <summary>Nome curto do deck, usado no chat e no diario.</summary>
        protected abstract string DeckTag { get; }

        // =====================================================================
        //  Energia
        // =====================================================================

        protected int Left
        {
            get { return Duel.EnergyRule && Duel.Energy[0] >= 0 ? Duel.Energy[0] : 99; }
        }

        protected int OppLeft
        {
            get { return Duel.EnergyRule && Duel.Energy[1] >= 0 ? Duel.Energy[1] : 99; }
        }

        protected bool IsFaceupOnField(ClientCard c)
        {
            return c != null && c.IsFaceup() && !c.IsDisabled();
        }

        /// <summary>Ha monstro meu que pode responder no turno do oponente gastando Energia?</summary>
        protected virtual bool HasReactiveMonsterEffect()
        {
            if (Bot.HasInHand(Common.AshBlossom) || Bot.HasInHand(Common.AshBlossomAlt) || Bot.HasInHand(Common.Kuriboh)) return true;
            return false;
        }

        /// <summary>Monstro meu que, se destruido, traz outro (vale guardar Energia).</summary>
        protected virtual bool HasFloater()
        {
            return false;
        }

        protected int Reserve()
        {
            if (Left >= 90) return 0;
            if (Duel.Player == 0) return HasReactiveMonsterEffect() ? 1 : 0;
            return HasFloater() ? 1 : 0;
        }

        protected bool CanSpend(bool important)
        {
            if (Left <= 0) return false;
            if (important) return true;
            return Left - Reserve() >= 1;
        }

        // =====================================================================
        //  Descricoes de efeito
        // =====================================================================

        protected bool IsDesc(int cardId, int index)
        {
            return ActivateDescription == Util.GetStringId(cardId, index);
        }

        protected bool IsGenericDesc()
        {
            long d = ActivateDescription;
            if (d <= 0) return true;
            if ((d >> 48) == 221) return true;
            long code = d >> 20;
            return Card == null || (code != Card.Id && code != Card.Alias);
        }

        protected bool LeftField()
        {
            return Card.Location == CardLocation.Grave || Card.Location == CardLocation.Removed;
        }

        protected bool IsCardActivation()
        {
            return Card.Location == CardLocation.Hand || (Card.Location == CardLocation.SpellZone && Card.IsFacedown());
        }

        /// <summary>Efeito de monstro (gasta Energia) x Magia/Armadilha (gratis).</summary>
        protected bool IsMonsterEffect()
        {
            if (Card == null || Card.Data == null) return false;
            if (!Card.IsMonster()) return false;
            // Armadilha-monstro no campo conta como monstro; na zona de M/A e Armadilha
            if (Card.HasType(CardType.Trap) && Card.Location != CardLocation.MonsterZone) return false;
            return true;
        }

        protected string Text(ClientCard c)
        {
            if (c == null || c.Data == null || c.Data.Description == null) return "";
            return c.Data.Description.ToLowerInvariant();
        }

        // =====================================================================
        //  Diario
        // =====================================================================

        private string logPath = null;

        private string lastLogLine;
        private int repeatCount;

        protected void Log(string msg)
        {
            string key = Duel.Turn + "|" + Duel.Phase + "|" + msg;
            if (key == lastLogLine)
            {
                // a mesma checagem repetida na mesma fase so polui o log; mas muitas repeticoes indicam um loop
                repeatCount++;
                if (repeatCount % 50 != 0) return;
                msg = "(repetido " + repeatCount + "x, possivel loop) " + msg;
            }
            else repeatCount = 0;
            lastLogLine = key;
            try
            {
                if (logPath == null)
                {
                    logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PRE_" + DeckTag.Replace(' ', '_') + "_log.txt");
                    File.WriteAllText(logPath, "");
                }
                File.AppendAllText(logPath, "[T" + Duel.Turn + " " + Duel.Phase + " E=" + (Duel.EnergyRule ? Duel.Energy[0].ToString() : "-") + "] " + msg + Environment.NewLine);
            }
            catch { }
        }

        protected string Name(ClientCard c)
        {
            return c == null ? "-" : (c.Name ?? ("#" + c.Id));
        }

        protected string CardList(IEnumerable<ClientCard> cards)
        {
            return string.Join(", ", cards.Select(c => Name(c)).ToArray());
        }

        /// <summary>Envolve uma decisao para registrar no diario.</summary>
        protected Func<bool> W(string label, Func<bool> f)
        {
            return () =>
            {
                bool r = f();
                if (r || label == "Activate")
                    Log(label + (r ? " SIM: " : " nao: ") + Name(Card) + " (desc " + ActivateDescription
                        + ", local " + (Card == null ? "?" : Card.Location.ToString()) + ", energia " + Left + ", reserva " + Reserve() + ")");
                return r;
            };
        }

        protected void Add(ExecutorType type, int cardId, Func<bool> f)
        {
            AddExecutor(type, cardId, W(type.ToString(), f));
        }

        protected void Add(ExecutorType type, Func<bool> f)
        {
            AddExecutor(type, W(type.ToString(), f));
        }

        // =====================================================================
        //  Estado do turno
        // =====================================================================

        protected bool NormalSummonedThisTurn = false;
        protected bool EnemyBattleShieldThisTurn = false;
        private bool energyAnnounced = false;

        public override void OnNewTurn()
        {
            NormalSummonedThisTurn = false;
            EnemyBattleShieldThisTurn = false;
            base.OnNewTurn();
            Log("==== novo turno (jogador " + Duel.Player + ") | mao: " + CardList(Bot.Hand)
                + " | campo: " + CardList(Bot.GetMonsters()) + " | M/A: " + CardList(Bot.GetSpells()));
        }

        public override void OnNewPhase()
        {
            base.OnNewPhase();
            if (energyAnnounced || Duel.Phase != DuelPhase.Main1 || Duel.Player != 0) return;
            if (Duel.EnergyRule)
            {
                energyAnnounced = true;
                AI._dialogs.SendText("[PRE v2] IA " + DeckTag + " ativa. Lei da Energia detectada. Minha Energia: " + Duel.Energy[0]);
            }
            else if (Duel.Turn >= 3)
            {
                energyAnnounced = true;
                AI._dialogs.SendText("[PRE v2] IA " + DeckTag + " ativa. Lei da Energia nao detectada: jogando sem limite.");
            }
        }

        private int defenseTurn = -1;
        private ClientCard defenseAttacker;

        /// <summary>Ja usei uma armadilha de batalha contra este ataque (na corrente ou numa corrente anterior)?</summary>
        protected bool BattleDefenseUsed()
        {
            if (Util.HasChainedTrap(0)) return true;
            return defenseTurn == Duel.Turn && Enemy.BattlingMonster != null && Enemy.BattlingMonster == defenseAttacker;
        }

        public override void OnChaining(int player, ClientCard card)
        {
            if (player == 0 && card != null && card.IsTrap() && Duel.Player == 1 && Bot.UnderAttack && Enemy.BattlingMonster != null)
            {
                defenseTurn = Duel.Turn;
                defenseAttacker = Enemy.BattlingMonster;
            }
            if (player == 1 && card != null && card.IsCode(Common.Waboku))
                EnemyBattleShieldThisTurn = true;
            base.OnChaining(player, card);
        }

        public override BattlePhaseAction OnBattle(IList<ClientCard> attackers, IList<ClientCard> defenders)
        {
            // Monstros que so atacam tributando outro (Panther Warrior e afins): o pedido de tributo
            // no meio da declaracao de ataque trava o WindBot. Eles ficam fora da lista de atacantes.
            for (int i = attackers.Count - 1; i >= 0; i--)
            {
                string t = Text(attackers[i]);
                if (t.Contains("cannot declare an attack unless you tribute") || t.Contains("cannot attack unless you tribute"))
                    attackers.RemoveAt(i);
            }
            return base.OnBattle(attackers, defenders);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            if (EnemyBattleShieldThisTurn && attacker.Attack <= defender.GetDefensePower())
                return false;
            if (defender.IsAttack() && attacker.Attack == defender.Attack && MonsterValue(attacker) > MonsterValue(defender))
                return false;
            // Monstro que "nao pode ser escolhido como alvo de ataque" (Lady of W. e afins): o jogo nao deixa
            // atacar nele, e o bot acabava batendo no outro monstro que sobrava na lista.
            if (Text(defender).Contains("cannot be targeted for attacks") && Enemy.GetMonsters().Count(m => m != defender) > 0)
            {
                Log("Ataque evitado: " + Name(defender) + " nao pode ser alvo de ataque agora");
                return false;
            }
            // O ATK que o bot enxerga pode estar sem os bonus continuos do oponente (Banner of W. e afins).
            // Com magia/armadilha de bonus virada para cima do outro lado, so ataca com folga.
            int margin = attacker.Attack - defender.GetDefensePower();
            if (margin < 500 && EnemyHasAtkBuffer())
            {
                Log("Ataque evitado: " + Name(attacker) + " (" + attacker.Attack + ") contra " + Name(defender) + " ("
                    + defender.Attack + "/" + defender.Defense + "), o oponente tem bonus de ATK em campo");
                return false;
            }
            Log("Ataque avaliado: " + Name(attacker) + " (" + attacker.Attack + ") contra " + Name(defender) + " ("
                + defender.Attack + "/" + defender.Defense + (defender.IsAttack() ? " ataque" : " defesa") + ")");
            return base.OnPreBattleBetween(attacker, defender);
        }

        /// <summary>
        /// Alvo de ataque escolhido pelo jogo depois da declaracao. Se o alvo planejado nao esta na lista
        /// (efeito que proibe ser alvo de ataque), escolhe o que causa menos perda em vez do primeiro da lista.
        /// </summary>
        protected IList<ClientCard> ChooseAttackTarget(IList<ClientCard> cards)
        {
            ClientCard attacker = Card;
            if (attacker == null || cards.Count == 0) return null;
            int atk = attacker.Attack;
            ClientCard best = null;
            int bestScore = int.MinValue;
            foreach (ClientCard d in cards)
            {
                int score;
                if (d.IsFacedown()) score = -300; // desconhecido
                else if (d.IsAttack())
                    score = atk > d.Attack ? 1000 + MonsterValue(d) : (atk == d.Attack ? -500 : -2000 - (d.Attack - atk));
                else
                    score = atk > d.Defense ? 800 + MonsterValue(d) / 2 : -(d.Defense - atk); // em defesa: so dano, sem perder o monstro
                if (score > bestScore) { bestScore = score; best = d; }
            }
            if (best == null) return null;
            Log("Alvo do ataque de " + Name(attacker) + ": " + Name(best));
            return new List<ClientCard> { best };
        }

        /// <summary>O oponente tem Magia/Armadilha virada para cima que da ATK aos monstros dele.</summary>
        protected bool EnemyHasAtkBuffer()
        {
            foreach (ClientCard s in Enemy.GetSpells())
            {
                if (s == null || !s.IsFaceup() || s.IsDisabled()) continue;
                string t = Text(s);
                if (t.Contains("atk") && (t.Contains("gain") || t.Contains("+")) && !t.Contains("lose"))
                    return true;
            }
            return false;
        }

        public const int MessengerOfPeace = 44656491;

        public override bool OnSelectYesNo(long desc)
        {
            if (desc == Util.GetStringId(MessengerOfPeace, 0)) return KeepMessengerOfPeace();
            return base.OnSelectYesNo(desc);
        }

        /// <summary>
        /// Messenger of Peace (pagar 100 ou destruir): so mantem enquanto a trava ajuda mais a mim do que ao oponente.
        /// </summary>
        protected bool KeepMessengerOfPeace()
        {
            List<ClientCard> enemyBig = Enemy.GetMonsters().Where(c => c.IsFaceup() && c.Attack >= 1500).ToList();
            List<ClientCard> myBig = Bot.GetMonsters().Where(c => c.IsFaceup() && c.Attack >= 1500).ToList();
            bool keep;
            if (enemyBig.Count == 0)
                keep = myBig.Count == 0; // seguro barato enquanto nenhum lado tem atacante grande
            else if (myBig.Count == 0)
                keep = true;
            else
            {
                int myBest = myBig.Max(c => c.Attack), enemyBest = enemyBig.Max(c => c.Attack);
                // eu ganho a troca de ataques: a trava so me atrapalha
                keep = !(myBest > enemyBest && myBig.Count >= enemyBig.Count);
            }
            // o oponente passa por baixo da trava (atacantes < 1500 sem bloqueio meu): ela nao me protege
            if (keep && myBig.Count > 0 && Enemy.GetMonsters().Any(c => c.IsFaceup() && c.Attack > 0 && c.Attack < 1500)
                && Bot.LifePoints < Enemy.LifePoints)
                keep = false;
            Log((keep ? "Messenger of Peace: paga 100" : "Messenger of Peace: deixa destruir")
                + " (meus>=1500: " + myBig.Count + ", dele>=1500: " + enemyBig.Count + ")");
            return keep;
        }

        public override bool OnSelectHand()
        {
            return true; // prefere comecar
        }

        // =====================================================================
        //  Valores (o deck pode sobrescrever)
        // =====================================================================

        /// <summary>Quanto vale manter um card na mao (menor = descarta primeiro).</summary>
        protected virtual int KeepValue(ClientCard c)
        {
            if (c == null) return 0;
            if (IsExodia(c)) return 999;
            if (c.IsMonster()) return 30 + c.Attack / 100;
            if (c.IsCode(Common.PotOfGreed, Common.Raigeki, Common.MonsterReborn, Common.HarpiesFeatherDuster, Common.MirrorForce)) return 90;
            if (c.IsTrap()) return 50;
            return 45;
        }

        /// <summary>Quanto vale um monstro em campo (menor = tributo/material primeiro).</summary>
        protected virtual int MonsterValue(ClientCard c)
        {
            if (c == null) return 0;
            return Math.Max(c.Attack, c.Defense / 2) + (c.HasType(CardType.Effect) ? 200 : 0);
        }

        /// <summary>Preferencias de busca/Invocacao do deck (ids, na ordem).</summary>
        protected virtual IList<int> SearchPriority()
        {
            return new List<int>();
        }

        protected virtual IList<int> SummonPriority()
        {
            return new List<int>();
        }

        // =====================================================================
        //  Utilidades de jogo
        // =====================================================================

        protected bool AttackerIsThreat()
        {
            ClientCard attacker = Enemy.BattlingMonster;
            if (attacker == null || !Bot.UnderAttack) return false;
            ClientCard defender = Bot.BattlingMonster;
            if (defender == null)
                return attacker.Attack >= 1000 || attacker.Attack >= Bot.LifePoints;
            if (defender.IsAttack())
                return attacker.Attack > defender.Attack || (attacker.Attack == defender.Attack && defender.Attack >= 2000);
            return attacker.Attack > defender.Defense && MonsterValue(defender) >= 1500;
        }

        protected bool InBattlePhase()
        {
            return Duel.Phase == DuelPhase.BattleStart || Duel.Phase == DuelPhase.BattleStep
                || Duel.Phase == DuelPhase.Damage || Duel.Phase == DuelPhase.DamageCal || Duel.Phase == DuelPhase.Battle;
        }

        protected bool MyMainPhase()
        {
            return Duel.Player == 0 && (Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2);
        }

        protected bool HasExecutorFor(ExecutorType type, int id)
        {
            return Executors.Any(e => e.Type == type && e.CardId == id);
        }

        protected int SeenCount(int id)
        {
            return Bot.Hand.Count(c => c.IsCode(id)) + Bot.Graveyard.Count(c => c.IsCode(id))
                + Bot.Banished.Count(c => c.IsCode(id)) + Bot.GetMonsters().Count(c => c.IsCode(id))
                + Bot.GetSpells().Count(c => c.IsCode(id));
        }

        protected ClientCard LastChain()
        {
            return Util.GetLastChainCard();
        }

        protected bool OpponentChaining()
        {
            return Duel.LastChainPlayer == 1;
        }

        protected bool OpponentSummoning()
        {
            return Duel.LastChainPlayer == -1 && Duel.LastSummonPlayer == 1;
        }

        protected ClientCard BestEnemyMonster(bool canBeTarget = true)
        {
            return Enemy.GetMonsters().Where(c => !canBeTarget || !c.IsShouldNotBeTarget())
                .OrderByDescending(c => c.IsFacedown() ? 1500 : c.Attack).FirstOrDefault();
        }

        // =====================================================================
        //  Cartas comuns (armadilhas e magias classicas)
        // =====================================================================

        protected void RegisterCommon()
        {
            Add(ExecutorType.Activate, Common.SolemnStrike, SolemnStrike);
            Add(ExecutorType.Activate, Common.SolemnJudgment, SolemnJudgment);
            Add(ExecutorType.Activate, Common.SolemnWarning, SolemnWarning);
            Add(ExecutorType.Activate, Common.AshBlossom, AshBlossom);
            Add(ExecutorType.Activate, Common.AshBlossomAlt, AshBlossom);
            Add(ExecutorType.Activate, Common.Kuriboh, Kuriboh);
            Add(ExecutorType.Activate, Common.BottomlessTrapHole, SummonTrap);
            Add(ExecutorType.Activate, Common.TrapHole, SummonTrap);
            Add(ExecutorType.Activate, Common.TorrentialTribute, DefaultTorrentialTribute);
            Add(ExecutorType.Activate, Common.DimensionalPrison, DimensionalPrison);
            Add(ExecutorType.Activate, Common.MirrorForce, MirrorForce);
            Add(ExecutorType.Activate, Common.SakuretsuArmor, AttackTrap);
            Add(ExecutorType.Activate, Common.MagicCylinder, MagicCylinder);
            Add(ExecutorType.Activate, Common.NegateAttack, AttackTrap);
            Add(ExecutorType.Activate, Common.MirrorWall, MirrorWall);
            Add(ExecutorType.Activate, Common.Waboku, Waboku);
            Add(ExecutorType.Activate, Common.Scapegoat, Scapegoat);
            Add(ExecutorType.Activate, Common.FiendishChain, FiendishChain);
            Add(ExecutorType.Activate, Common.SpellbindingCircle, FiendishChain);
            Add(ExecutorType.Activate, Common.ShadowSpell, FiendishChain);
            Add(ExecutorType.Activate, Common.BreakthroughSkill, BreakthroughSkill);
            Add(ExecutorType.Activate, Common.CallOfTheHaunted, CallOfTheHaunted);
            Add(ExecutorType.Activate, Common.RingOfDestruction, RingOfDestruction);
            Add(ExecutorType.Activate, Common.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            Add(ExecutorType.Activate, Common.BookOfMoon, DefaultBookOfMoon);
            Add(ExecutorType.Activate, Common.PotOfGreed, () => SpellOk());
            Add(ExecutorType.Activate, Common.GracefulCharity, () => SpellOk() && Bot.Deck.Count > 4);
            Add(ExecutorType.Activate, Common.TradeIn, TradeIn);
            Add(ExecutorType.Activate, Common.CardDestruction, () => SpellOk() && Bot.GetHandCount() <= 3);
            Add(ExecutorType.Activate, Common.HarpiesFeatherDuster, () => SpellOk() && Duel.Player == 0 && Enemy.GetSpellCount() >= 1);
            Add(ExecutorType.Activate, Common.HeavyStorm, DefaultHeavyStorm);
            Add(ExecutorType.Activate, Common.GiantTrunade, () => SpellOk() && Duel.Player == 0 && Enemy.GetSpellCount() > Bot.GetSpellCount());
            Add(ExecutorType.Activate, Common.Raigeki, Raigeki);
            Add(ExecutorType.Activate, Common.DarkHole, DarkHole);
            Add(ExecutorType.Activate, Common.MonsterReborn, MonsterReborn);
            Add(ExecutorType.Activate, Common.SwordsOfRevealingLight, SwordsOfRevealingLight);
            Add(ExecutorType.Activate, Common.EnemyController, EnemyController);
            Add(ExecutorType.Activate, Common.Shrink, Shrink);
            Add(ExecutorType.Activate, Common.Megamorph, Megamorph);
            Add(ExecutorType.Activate, Common.CrushCardVirus, CrushCardVirus);
            Add(ExecutorType.Activate, Common.KunaiWithChain, KunaiWithChain);
            Add(ExecutorType.Activate, Common.MagicalArmShield, AttackTrap);
            Add(ExecutorType.Activate, Common.SoulExchange, () => false);
            Add(ExecutorType.Activate, Common.InterdimensionalMatterTransporter, IMT);
        }

        /// <summary>Chamar no FIM do construtor do deck: generico para tudo que nao tem regra propria.</summary>
        protected void RegisterGeneric()
        {
            Add(ExecutorType.Activate, GenericActivate);
            Add(ExecutorType.SpSummon, GenericSpSummon);
            Add(ExecutorType.Summon, GenericSummon);
            Add(ExecutorType.MonsterSet, GenericMonsterSet);
            Add(ExecutorType.Repos, DefaultMonsterRepos);
            Add(ExecutorType.SpellSet, GenericSpellSet);
        }

        protected bool EnemySpellLock()
        {
            return Enemy.GetMonsters().Any(c => c.IsFaceup() && !c.IsDisabled() &&
                (Text(c).Contains("negate the effects of all spell cards") || Text(c).Contains("spell cards cannot be activated")));
        }

        /// <summary>O monstro do oponente ignora as minhas Magias?</summary>
        protected bool SpellImmune(ClientCard c)
        {
            if (c == null || !c.IsFaceup() || c.IsDisabled()) return false;
            string t = Text(c);
            return t.Contains("unaffected by your opponent's spell effects") || t.Contains("unaffected by spell effects")
                || t.Contains("unaffected by spell and trap effects") || t.Contains("unaffected by other cards' effects");
        }

        protected bool SpellOk()
        {
            if (DefaultSpellWillBeNegated()) return false;
            // Silent Swordsman LV7 e afins: as Magias no campo ficam sem efeito
            return !EnemySpellLock();
        }

        // ---------- respostas ----------

        protected bool SolemnStrike()
        {
            if (Bot.LifePoints <= 1500 || Util.HasChainedTrap(0)) return false;
            ClientCard last = LastChain();
            if (OpponentChaining() && last != null && last.IsMonster()) return true;
            if (OpponentSummoning()) return Duel.SummoningCards.Any(c => c.Attack >= 1800 || c.IsExtraCard() || c.IsMonsterDangerous());
            return false;
        }

        protected bool SolemnJudgment()
        {
            if (Util.HasChainedTrap(0)) return false;
            ClientCard last = LastChain();
            if (OpponentChaining() && last != null && (last.IsSpell() || last.IsTrap()))
                return Bot.LifePoints > 3000 || Util.ChainContainsCard(new[] { Common.Raigeki, Common.DarkHole, Common.HarpiesFeatherDuster, Common.HeavyStorm, Common.MonsterReborn });
            if (OpponentSummoning())
                return Duel.SummoningCards.Any(c => c.Attack >= 2000 || c.IsExtraCard()) && Bot.LifePoints > 2000;
            return false;
        }

        protected bool SolemnWarning()
        {
            if (Bot.LifePoints <= 2000 || Util.HasChainedTrap(0)) return false;
            ClientCard last = LastChain();
            if (OpponentChaining() && last != null && last.IsMonster() && Util.IsChainTarget(Bot.GetMonsters().FirstOrDefault())) return true;
            if (OpponentSummoning()) return Duel.SummoningCards.Any(c => c.Attack >= 1900 || c.IsExtraCard());
            return false;
        }

        protected bool AshBlossom()
        {
            if (!DefaultAshBlossomAndJoyousSpring()) return false;
            return CanSpend(false) || (Left >= 1 && !HasFloater() && Duel.Player == 1);
        }

        protected bool Kuriboh()
        {
            // descarta para zerar dano de batalha grande
            if (!Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            if (Bot.BattlingMonster != null) return false;
            int dmg = Enemy.BattlingMonster.Attack;
            if (dmg < 1500 && dmg < Bot.LifePoints) return false;
            return CanSpend(dmg >= Bot.LifePoints);
        }

        protected bool SummonTrap()
        {
            if (!DefaultUniqueTrap() || Duel.LastChainPlayer != -1) return false;
            return Duel.LastSummonedCards.Any(c => c.Controller == 1 && c.IsFaceup() && (c.Attack >= 1500 || c.IsExtraCard()));
        }

        protected bool DimensionalPrison()
        {
            if (BattleDefenseUsed() || !AttackerIsThreat()) return false;
            if (Bot.HasInSpellZone(Common.MirrorForce) && Enemy.GetMonsters().Count(c => c.IsAttack()) >= 2) return false;
            AI.SelectCard(Enemy.BattlingMonster);
            return true;
        }

        protected bool MirrorForce()
        {
            if (BattleDefenseUsed() || !Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            return Enemy.GetMonsters().Count(c => c.IsAttack()) >= 2 || AttackerIsThreat();
        }

        protected bool AttackTrap()
        {
            if (BattleDefenseUsed()) return false;
            if (!AttackerIsThreat()) return false;
            if (Enemy.BattlingMonster != null) AI.SelectCard(Enemy.BattlingMonster);
            return true;
        }

        protected bool MagicCylinder()
        {
            if (BattleDefenseUsed() || !Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            return Enemy.BattlingMonster.Attack >= 1500 || Enemy.BattlingMonster.Attack >= Enemy.LifePoints;
        }

        protected bool MirrorWall()
        {
            if (BattleDefenseUsed() || !Bot.UnderAttack) return false;
            return Enemy.GetMonsters().Count(c => c.IsAttack()) >= 2 || AttackerIsThreat();
        }

        protected bool Waboku()
        {
            if (BattleDefenseUsed() || !Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            int total = Util.GetTotalAttackingMonsterAttack(1);
            if (Bot.BattlingMonster == null && (Enemy.BattlingMonster.Attack >= Bot.LifePoints || total >= Bot.LifePoints)) return true;
            ClientCard d = Bot.BattlingMonster;
            if (Bot.BattlingMonster == null) return Enemy.BattlingMonster.Attack >= 2000 || total >= 2500;
            if (d == null) return false;
            // salva o monstro que morreria nesta batalha, se ele vale a carta (ou se e o unico que me resta)
            int myStat = d.IsAttack() ? d.Attack : d.Defense;
            bool dies = Enemy.BattlingMonster.Attack > myStat || (d.IsAttack() && Enemy.BattlingMonster.Attack == myStat);
            if (!dies) return false;
            return MonsterValue(d) >= 1500 || Bot.GetMonsterCount() == 1 || AttackerIsThreat() && MonsterValue(d) >= 1200;
        }

        protected bool Scapegoat()
        {
            if (Duel.Player == 0) return false;
            if (Duel.Phase == DuelPhase.End) return true;
            return Bot.UnderAttack && Bot.GetMonsterCount() == 0 && (Enemy.BattlingMonster != null && Enemy.BattlingMonster.Attack >= 1000);
        }

        protected bool FiendishChain()
        {
            if (Card.Location == CardLocation.SpellZone && Card.IsFaceup()) return false;
            if (DefaultDisableMonster()) return true;
            if (AttackerIsThreat() && !Util.HasChainedTrap(0))
            {
                AI.SelectCard(Enemy.BattlingMonster);
                return true;
            }
            return false;
        }

        protected bool BreakthroughSkill()
        {
            if (Card.Location == CardLocation.Grave)
            {
                if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
                ClientCard target = Util.GetOneEnemyBetterThanMyBest(false, true);
                if (target == null || target.IsDisabled() || !target.HasType(CardType.Effect)) return false;
                AI.SelectCard(target);
                return true;
            }
            if (DefaultBreakthroughSkill()) return true;
            if (AttackerIsThreat() && Enemy.BattlingMonster.HasType(CardType.Effect) && !Enemy.BattlingMonster.IsDisabled() && !Util.HasChainedTrap(0))
            {
                AI.SelectCard(Enemy.BattlingMonster);
                return true;
            }
            return false;
        }

        protected bool CallOfTheHaunted()
        {
            if (!Card.IsFacedown()) return false;
            ClientCard pick = BestRevivable(true);
            if (pick == null) return false;
            // no turno do oponente: na End Phase ou como defesa num ataque
            if (Duel.Player == 1 && !(Duel.Phase == DuelPhase.End || (Bot.UnderAttack && Bot.GetMonsterCount() == 0))) return false;
            AI.SelectCard(pick);
            return true;
        }

        protected bool RingOfDestruction()
        {
            ClientCard t = Enemy.GetMonsters().Where(c => c.IsFaceup() && !c.IsShouldNotBeTarget())
                .OrderByDescending(c => c.Attack).FirstOrDefault();
            if (t == null) return false;
            if (t.Attack >= Bot.LifePoints) return false;
            if (t.Attack >= Enemy.LifePoints && t.Attack < Bot.LifePoints) { AI.SelectCard(t); return true; }
            if (!(AttackerIsThreat() || (Duel.Player == 1 && t.Attack >= 2000))) return false;
            AI.SelectCard(t);
            return true;
        }

        protected bool TradeIn()
        {
            if (!SpellOk()) return false;
            return Bot.Hand.Any(c => c.IsMonster() && c.Level == 8 && c.Id != Card.Id && (Bot.Hand.Count(x => x.IsCode(c.Id)) > 1 || !c.HasType(CardType.Effect)));
        }

        protected bool Raigeki()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            int n = Enemy.GetMonsterCount();
            return n >= 2 || (n == 1 && (Util.IsOneEnemyBetter() || Util.GetBestAttack(Enemy) >= 1500));
        }

        protected bool DarkHole()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            int mine = Bot.GetMonsters().Sum(c => MonsterValue(c));
            int theirs = Enemy.GetMonsters().Sum(c => MonsterValue(c));
            return theirs > mine + 1000 && Util.IsOneEnemyBetter();
        }

        protected ClientCard BestRevivable(bool includeEnemy)
        {
            ClientCard mine = Bot.Graveyard.GetMatchingCards(c => c.IsMonster() && c.IsCanRevive()).OrderByDescending(c => MonsterValue(c)).FirstOrDefault();
            if (!includeEnemy) return mine;
            ClientCard theirs = Enemy.Graveyard.GetMatchingCards(c => c.IsMonster() && c.IsCanRevive()).OrderByDescending(c => MonsterValue(c)).FirstOrDefault();
            if (theirs != null && (mine == null || MonsterValue(theirs) > MonsterValue(mine) + 300)) return theirs;
            return mine;
        }

        protected bool MonsterReborn()
        {
            if (!SpellOk()) return false;
            ClientCard pick = BestRevivable(true);
            if (pick == null) return false;
            bool weak = Bot.GetMonsterCount() <= 1;
            if (pick.Attack < (weak ? 1000 : 1800)) return false;
            AI.SelectCard(pick);
            return true;
        }

        protected bool SwordsOfRevealingLight()
        {
            if (!SpellOk()) return false;
            // so vale se pelo menos um monstro do oponente for afetado pelas Espadas
            if (Enemy.GetMonsterCount() > 0 && Enemy.GetMonsters().All(c => SpellImmune(c))) return false;
            if (Duel.Player == 0) return Util.IsAllEnemyBetter() && Enemy.GetMonsterCount() > 0 || Enemy.GetMonsters().Any(c => c.IsFacedown());
            return true;
        }

        protected bool EnemyController()
        {
            if (!SpellOk()) return false;
            if (Duel.Player == 1)
            {
                // muda o atacante para defesa
                if (AttackerIsThreat()) { AI.SelectOption(0); AI.SelectCard(Enemy.BattlingMonster); return true; }
                return false;
            }
            if (Duel.Phase != DuelPhase.Main1) return false;
            // toma o melhor monstro do oponente usando um monstro fraco meu
            ClientCard target = BestEnemyMonster();
            ClientCard fodder = Bot.GetMonsters().Where(c => c.IsFaceup()).OrderBy(c => MonsterValue(c)).FirstOrDefault();
            if (target == null || target.IsFacedown()) return false;
            if (fodder != null && MonsterValue(fodder) < MonsterValue(target) && Bot.GetMonsterCount() < 5)
            {
                AI.SelectOption(1);
                AI.SelectCard(fodder);
                AI.SelectNextCard(target);
                return true;
            }
            if (Util.IsOneEnemyBetter(true) && target.IsAttack()) { AI.SelectOption(0); AI.SelectCard(target); return true; }
            return false;
        }

        protected bool Shrink()
        {
            if (!SpellOk()) return false;
            ClientCard t = null;
            if (Bot.UnderAttack && AttackerIsThreat()) t = Enemy.BattlingMonster;
            else if (Duel.Player == 0 && InBattlePhase() && Enemy.BattlingMonster != null && Bot.BattlingMonster != null
                && Bot.BattlingMonster.Attack <= Enemy.BattlingMonster.GetDefensePower()
                && Bot.BattlingMonster.Attack > Enemy.BattlingMonster.GetDefensePower() - Enemy.BattlingMonster.Data.Attack / 2)
                t = Enemy.BattlingMonster;
            if (t == null) return false;
            AI.SelectCard(t);
            return true;
        }

        protected bool Megamorph()
        {
            if (!SpellOk() || Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
            ClientCard mine = Bot.GetMonsters().Where(c => c.IsFaceup()).OrderByDescending(c => c.Attack).FirstOrDefault();
            if (mine == null) return false;
            if (Bot.LifePoints < Enemy.LifePoints)
            {
                AI.SelectCard(mine);
                return true;
            }
            return false;
        }

        protected bool CrushCardVirus()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            return Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasAttribute(CardAttribute.Dark) && c.Attack <= 1000) && Enemy.GetMonsters().Any(c => c.Attack >= 1500);
        }

        protected bool KunaiWithChain()
        {
            if (Util.HasChainedTrap(0)) return false;
            if (AttackerIsThreat()) { AI.SelectOption(0); AI.SelectCard(Enemy.BattlingMonster); return true; }
            return false;
        }

        protected bool IMT()
        {
            // bane temporariamente um monstro meu que vai morrer
            if (!Util.HasChainedTrap(0) && Duel.LastChainPlayer == 1)
            {
                ClientCard mine = Bot.GetMonsters().FirstOrDefault(c => Util.IsChainTarget(c));
                if (mine != null) { AI.SelectCard(mine); return true; }
            }
            return false;
        }

        // =====================================================================
        //  IA generica (guiada pelo texto da carta)
        // =====================================================================

        protected bool GenericActivate()
        {
            if (HasExecutorFor(ExecutorType.Activate, Card.Id)) return false;
            return GenericActivateDecide(Card);
        }

        protected bool GenericActivateDecide(ClientCard card)
        {
            string t = Text(card);
            bool monster = IsMonsterEffect();
            bool myTurn = Duel.Player == 0;

            // nunca responde a si mesmo, exceto gatilhos genericos (perguntas "ativar?")
            if (Duel.LastChainPlayer == 0 && !IsGenericDesc()) return false;

            // gatilho opcional ("ativar?"): monstro aceita se puder pagar; Magia/Armadilha e gratis
            if (IsGenericDesc() && monster)
                return CanSpend(LeftField());
            if (IsGenericDesc() && !IsCardActivation() && (card.Location == CardLocation.SpellZone || card.Location == CardLocation.FieldZone || card.Location == CardLocation.Grave))
            {
                if (t.Contains("banish") || t.Contains("destroy")) SelectEnemyTarget();
                return true;
            }

            // voltar uma carta minha do GY para o topo do Deck (ex.: Malevolent Nuzzler) troca a proxima compra por ela
            if (card.Location == CardLocation.Grave && t.Contains("top of your deck") && t.Contains("this card")) return false;

            // efeitos que levam a mao inteira: so com a mao vazia
            if ((t.Contains("entire hand") || t.Contains("your whole hand")) && Bot.Hand.Count(h => h != card) > 0) return false;

            // custos de vida
            if (t.Contains("pay ") && Bot.LifePoints <= 2000) return false;

            bool negates = t.Contains("negate the activation") || t.Contains("negate the summon") || t.Contains("negate its activation");
            bool onAttack = t.Contains("declares an attack") || t.Contains("attack declaration") || t.Contains("would attack");
            bool onSummon = t.Contains("summons a monster") || t.Contains("is normal or special summoned") || t.Contains("when your opponent normal") || t.Contains("when your opponent special");
            bool destroys = t.Contains("destroy");
            bool targetsOpp = t.Contains("your opponent controls") || t.Contains("on the field") || t.Contains("opponent's");
            bool draws = t.Contains("draw");
            bool searches = t.Contains("from your deck to your hand") || (t.Contains("add") && t.Contains("from your deck"));
            bool summons = t.Contains("special summon");
            bool equip = card.HasType(CardType.Equip) || t.Contains("equip only to");
            bool burn = t.Contains("inflict") && t.Contains("damage to your opponent");
            bool gamble = t.Contains("roll a six-sided die") || t.Contains("toss a coin") || t.Contains("coin toss") || t.Contains("roll a die");

            if (card.IsSpell() && EnemySpellLock()) return false;
            bool spend = !monster || CanSpend(OpponentChaining());
            if (!spend) return false;

            if (negates)
                return OpponentChaining() || OpponentSummoning();
            if (onAttack)
                return AttackerIsThreat() && !BattleDefenseUsed();
            if (onSummon && card.IsTrap())
                return OpponentSummoning() && Duel.SummoningCards.Concat(Duel.LastSummonedCards).Any(c => c.Controller == 1 && c.Attack >= 1000);

            // armadilhas/rapidas sem gatilho claro: usa no fim do turno do oponente ou quando ele age
            if (card.IsTrap() || card.HasType(CardType.QuickPlay))
            {
                if (destroys && targetsOpp)
                {
                    if (!HasEnemyTargetFor(t)) return false;
                    if (!(OpponentChaining() || OpponentSummoning() || AttackerIsThreat() || (!myTurn && Duel.Phase == DuelPhase.End) || (myTurn && Duel.Phase == DuelPhase.Main1)))
                        return false;
                    SelectEnemyTarget();
                    return true;
                }
                if (summons)
                    return (!myTurn && Duel.Phase == DuelPhase.End) || (myTurn && Duel.Phase == DuelPhase.Main1) || (Bot.UnderAttack && Bot.GetMonsterCount() == 0);
                if (draws || searches)
                    return (!myTurn && Duel.Phase == DuelPhase.End) || (myTurn && Duel.Phase == DuelPhase.Main1);
                if (card.HasType(CardType.QuickPlay) && myTurn)
                    return Duel.Phase == DuelPhase.Main1 || (InBattlePhase() && Bot.BattlingMonster != null);
                return OpponentChaining() || AttackerIsThreat() || (!myTurn && Duel.Phase == DuelPhase.End);
            }

            // daqui para baixo: magias normais/continuas/de campo e efeitos de monstro, no meu turno
            if (!myTurn) return monster && (OpponentChaining() || AttackerIsThreat());
            if (!(Duel.Phase == DuelPhase.Main1 || Duel.Phase == DuelPhase.Main2 || (gamble && InBattlePhase()))) return false;

            if (card.HasType(CardType.Field) && Bot.SpellZone[5] != null && Bot.SpellZone[5].IsFaceup() && Bot.SpellZone[5] != card) return false;
            if ((card.HasType(CardType.Continuous) || card.HasType(CardType.Field)) && card.IsSpell() && IsCardActivation()
                && !t.Contains("when this card is activated")
                && Bot.GetSpells().Any(s => s.IsFaceup() && s.IsCode(card.Id) && s != card)) return false;

            if (equip)
                return HasOwnEquipTarget(card, t);
            if (destroys && targetsOpp && !t.Contains("all monsters"))
            {
                if (!HasEnemyTargetFor(t)) return false;
                SelectEnemyTarget();
                return true;
            }
            if (burn || gamble || draws || searches || summons) return true;
            // padrao: usa magias no Main Phase 1; efeitos de monstro so se sobra Energia
            return !monster || CanSpend(false);
        }

        private static readonly Dictionary<string, CardRace> RaceWords = new Dictionary<string, CardRace>
        {
            { "spellcaster", CardRace.SpellCaster }, { "fairy", CardRace.Fairy }, { "dragon", CardRace.Dragon },
            { "beast-warrior", CardRace.BestWarrior }, { "warrior", CardRace.Warrior }, { "fiend", CardRace.Fiend },
            { "zombie", CardRace.Zombie }, { "machine", CardRace.Machine }, { "winged beast", CardRace.WindBeast },
            { "beast", CardRace.Beast }, { "insect", CardRace.Insect }, { "plant", CardRace.Plant },
            { "aqua", CardRace.Aqua }, { "pyro", CardRace.Pyro }, { "rock", CardRace.Rock }, { "thunder", CardRace.Thunder },
            { "reptile", CardRace.Reptile }, { "dinosaur", CardRace.Dinosaur }, { "fish", CardRace.Fish }
        };
        private static readonly Dictionary<string, CardAttribute> AttrWords = new Dictionary<string, CardAttribute>
        {
            { "light", CardAttribute.Light }, { "dark", CardAttribute.Dark }, { "earth", CardAttribute.Earth },
            { "water", CardAttribute.Water }, { "fire", CardAttribute.Fire }, { "wind", CardAttribute.Wind }
        };

        /// <summary>Ha um monstro meu, virado para cima, que pode receber este Equipamento?</summary>
        protected bool HasOwnEquipTarget(ClientCard card, string t)
        {
            System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(t,
                @"(?:equip only to an? |^an? )([a-z\- ]+?)(?:-type)? monster");
            string restr = m.Success ? m.Groups[1].Value.Trim() : "";
            return Bot.GetMonsters().Any(c =>
            {
                if (!c.IsFaceup()) return false;
                foreach (string w in restr.Split(' '))
                {
                    string word = w.Replace("-type", "");
                    if (AttrWords.ContainsKey(word) && !c.HasAttribute(AttrWords[word])) return false;
                }
                foreach (KeyValuePair<string, CardRace> r in RaceWords)
                    if (restr.Contains(r.Key)) return c.HasRace(r.Value);
                return true;
            });
        }

        /// <summary>O oponente tem um alvo do tipo que o texto pede (monstro, monstro virado para cima, Magia/Armadilha)?</summary>
        protected bool HasEnemyTargetFor(string t)
        {
            bool wantsSpell = t.Contains("spell/trap") || t.Contains("spell or trap") || t.Contains("spell card") || t.Contains("trap card");
            bool wantsMonster = t.Contains("monster") && !t.Contains("card on the field") && !t.Contains("cards on the field") && !t.Contains("card your opponent controls");
            bool faceUp = t.Contains("face-up monster") || t.Contains("face-up level");
            int maxLv = MaxLevelInText(t);
            bool bySpell = Card != null && Card.IsSpell();
            bool monsterOk = Enemy.GetMonsters().Any(c => (!faceUp || c.IsFaceup()) && (maxLv <= 0 || (c.IsFaceup() && c.Level <= maxLv))
                && !(bySpell && SpellImmune(c)));
            bool spellOk = Enemy.GetSpells().Any();
            if (wantsMonster && !wantsSpell) return monsterOk;
            if (wantsSpell && !wantsMonster) return spellOk;
            return monsterOk || spellOk;
        }

        /// <summary>"Level N or lower" no texto (ex.: Allure Queen): o maior Nivel que o efeito aceita; 0 = sem limite.</summary>
        protected static int MaxLevelInText(string t)
        {
            System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(t, @"level (\d+) or lower monster");
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }

        protected void SelectEnemyTarget()
        {
            ClientCard best = BestEnemyMonster();
            ClientCard spell = Enemy.GetSpells().Where(c => !c.IsShouldNotBeTarget()).OrderBy(c => c.IsFaceup() ? 1 : 0).FirstOrDefault();
            string t = Card != null ? Text(Card) : "";
            bool onlySpell = (t.Contains("spell/trap") || t.Contains("spell or trap")) && !t.Contains("monster");
            int maxLv = MaxLevelInText(t);
            if (t.Contains("face-up monster") || t.Contains("face-up level") || maxLv > 0)
                best = Enemy.GetMonsters().Where(c => c.IsFaceup() && !c.IsShouldNotBeTarget() && (maxLv <= 0 || c.Level <= maxLv)
                        && !(Card != null && Card.IsSpell() && SpellImmune(c)))
                    .OrderByDescending(c => MonsterValue(c)).FirstOrDefault();
            if (best != null && !onlySpell) AI.SelectCard(best);
            else if (spell != null) AI.SelectCard(spell);
        }

        protected bool GenericSpSummon()
        {
            if (HasExecutorFor(ExecutorType.SpSummon, Card.Id)) return false;
            // Invocacao pela regra da carta (inclui Synchro/contato): gasta Energia
            string txt = Text(Card);
            if (txt.Contains("tributing") || txt.Contains("by tributing"))
            {
                int myValue = MonsterValue(Card);
                // o tributo sai entre os meus monstros de menor valor; se ate o menor vale mais, nao compensa
                ClientCard cheapest = Bot.GetMonsters().Where(c => c.IsFaceup()).OrderBy(c => MonsterValue(c)).FirstOrDefault();
                if (cheapest == null || MonsterValue(cheapest) >= myValue) return false;
            }
            bool upgrade = Card.Attack >= 1800 || Card.IsExtraCard() || Util.IsOneEnemyBetterThanValue(Util.GetBestPower(Bot), true);
            if (!upgrade && Card.Attack < 1000) return false;
            return CanSpend(Card.Attack >= 2400);
        }

        /// <summary>Nota de um monstro para a Invocacao-Normal (maior = primeiro).</summary>
        protected virtual int SummonScore(ClientCard c)
        {
            IList<int> pref = SummonPriority();
            int idx = -1;
            for (int i = 0; i < pref.Count; i++) if (c.IsCode(pref[i])) { idx = i; break; }
            int score = c.Attack;
            if (idx >= 0) score += 10000 - idx * 100;
            return score;
        }

        protected bool IsWall(ClientCard c)
        {
            return c.Attack < 1000 && c.Defense >= 1500;
        }

        protected bool GenericSummon()
        {
            if (HasExecutorFor(ExecutorType.Summon, Card.Id) || IsExodia(Card)) return false;
            if (Main != null && Main.SummonableCards.Any(c => c != Card && !HasExecutorFor(ExecutorType.Summon, c.Id)
                && !IsExodia(c) && SummonScore(c) > SummonScore(Card) && SummonableNow(c)))
                return false;
            return SummonableNow(Card) && MarkNS();
        }

        protected bool SummonableNow(ClientCard c)
        {
            if (c.Level <= 4)
            {
                if (IsWall(c)) return false; // muralha: baixa virada
                string ht = Text(c);
                // mao-armadilha (Herald of Orange Light, Ash...): vale mais guardada do que em campo
                if (c.Attack < 1000 && ht.Contains("from your hand") && (ht.Contains("send this card") || ht.Contains("discard this card"))) return false;
                if (c.Attack < 1000 && !c.HasType(CardType.Effect)) return false;
                if (Enemy.GetMonsterCount() > 0 && Util.IsAllEnemyBetterThanValue(c.Attack, true) && c.Defense > c.Attack) return false;
                return true;
            }
            int tributes = c.Level >= 7 ? 2 : 1;
            string ct = Text(c);
            if (ct.Contains("3 tributes") || ct.Contains("3 monsters") && ct.Contains("normal summon")) tributes = 3;
            List<ClientCard> fodder = Bot.GetMonsters().Where(m => MonsterValue(m) <= MonsterValue(c) - 500).ToList();
            return fodder.Count >= tributes;
        }

        protected bool MarkNS()
        {
            NormalSummonedThisTurn = true;
            return true;
        }

        protected bool GenericMonsterSet()
        {
            if (HasExecutorFor(ExecutorType.MonsterSet, Card.Id) || IsExodia(Card)) return false;
            if (Card.Level > 4) return false;
            if (Card.Attack < 500 && Card.Defense < 1000 && !Card.HasType(CardType.Flip))
            {
                // monstro de efeito fraco: so vale baixar se o campo esta vazio e ele nao e uma mao-armadilha
                string mt = Text(Card);
                bool handTrap = mt.Contains("from your hand") && (mt.Contains("send this card") || mt.Contains("discard this card"));
                if (!Card.HasType(CardType.Effect) || handTrap || Bot.GetMonsterCount() > 0) return false;
            }
            return MarkNS();
        }

        protected virtual bool GenericSpellSet()
        {
            if (HasExecutorFor(ExecutorType.SpellSet, Card.Id)) return false;
            if (Bot.GetSpellCountWithoutField() >= 4) return false;
            return Card.IsTrap() || Card.HasType(CardType.QuickPlay);
        }

        // =====================================================================
        //  Escolhas
        // =====================================================================

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, long hint, bool cancelable)
        {
            Log("Escolha (hint " + hint + ", " + min + "-" + max + "): " + CardList(cards));
            if (hint == HintMsg.AttackTarget)
            {
                IList<ClientCard> t = ChooseAttackTarget(cards);
                if (t != null) return t;
            }
            if (AI.HaveSelectedCards()) return null;

            if (hint == HintMsg.Discard && cards.All(c => c.Location == CardLocation.Hand))
                return cards.OrderBy(c => KeepValue(c)).Take(Math.Max(min, 1)).ToList();

            if (hint == HintMsg.Release || hint == HintMsg.Tribute || hint == HintMsg.FusionMaterial || hint == HintMsg.SynchroMaterial)
            {
                IList<ClientCard> mine = cards.Where(c => c.Controller == 0).OrderBy(c => MonsterValue(c)).ToList();
                IList<ClientCard> theirs = cards.Where(c => c.Controller == 1).ToList();
                List<ClientCard> res = theirs.Concat(mine).Take(Math.Max(min, 1)).ToList();
                if (res.Count >= min) return res;
            }

            if (hint == HintMsg.Destroy || hint == HintMsg.Remove || hint == HintMsg.ReturnToHand || hint == HintMsg.ToDeck
                || hint == HintMsg.Control || hint == HintMsg.Negate || hint == HintMsg.PosChange)
            {
                List<ClientCard> enemy = cards.Where(c => c.Controller == 1)
                    .OrderByDescending(c => c.IsMonster() ? MonsterValue(c) : (c.IsFacedown() ? 1600 : 1200)).ToList();
                if (enemy.Count >= min && enemy.Count > 0) return enemy.Take(Math.Max(min, 1)).ToList();
            }

            if (hint == HintMsg.SpSummon || hint == HintMsg.AddToHand)
            {
                IList<int> pref = hint == HintMsg.SpSummon ? SummonPriority() : SearchPriority();
                List<ClientCard> sel = new List<ClientCard>();
                foreach (int id in pref)
                {
                    ClientCard p = cards.FirstOrDefault(c => c.IsCode(id) && !sel.Contains(c));
                    if (p != null && sel.Count < Math.Max(max, 1)) sel.Add(p);
                }
                foreach (ClientCard c in cards.Where(c => c.Controller == 0).OrderByDescending(c => c.IsMonster() ? c.Attack : 1500))
                    if (sel.Count < Math.Max(min, 1) && !sel.Contains(c)) sel.Add(c);
                if (sel.Count >= min && sel.Count > 0) return sel;
            }

            if (hint == HintMsg.Equip || hint == HintMsg.Faceup)
            {
                ClientCard mine = cards.Where(c => c.Controller == 0).OrderByDescending(c => c.Attack).FirstOrDefault();
                if (mine != null && min <= 1) return new List<ClientCard> { mine };
            }

            if (hint == HintMsg.ToGrave && cards.All(c => c.Controller == 0))
            {
                // do deck: manda monstros com efeito no cemiterio; da mao/campo: o de menor valor
                if (cards.All(c => c.Location == CardLocation.Deck))
                    return cards.OrderByDescending(c => c.IsMonster() ? 1 : 0).ThenByDescending(c => c.Attack).Take(Math.Max(min, 1)).ToList();
                return cards.OrderBy(c => c.IsMonster() ? MonsterValue(c) : KeepValue(c)).Take(Math.Max(min, 1)).ToList();
            }

            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            YGOSharp.OCGWrapper.NamedCard d = YGOSharp.OCGWrapper.NamedCard.Get(cardId);
            if (d != null)
            {
                if (d.Attack <= 1000 && d.Defense >= d.Attack) return CardPosition.FaceUpDefence;
                if (Duel.Player == 1)
                {
                    if (Enemy.GetMonsters().Any(e => e.IsFaceup() && e.Attack >= d.Attack)) return CardPosition.FaceUpDefence;
                    return d.Defense > d.Attack ? CardPosition.FaceUpDefence : CardPosition.FaceUpAttack;
                }
                if (Util.IsAllEnemyBetterThanValue(d.Attack, true) && Enemy.GetMonsterCount() > 0 && d.Defense >= d.Attack)
                    return CardPosition.FaceUpDefence;
            }
            return base.OnSelectPosition(cardId, positions);
        }
    }

    /// <summary>Base dos decks com IA gerada: motor generico + prioridades por deck.</summary>
    public abstract class PREAutoBase : PREBase
    {
        protected PREAutoBase(GameAI ai, Duel duel) : base(ai, duel) { }

        protected void RegisterAll()
        {
            RegisterCommon();
            RegisterGeneric();
        }
    }
}
