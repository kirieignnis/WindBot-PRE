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
    // PRE: IA para o deck "Silence (revisado)" (Silent Swordsman / Silent Magician / Shining Sarcophagus).
    // Conhece a "Lei da Energia" (init.lua): so efeitos de monstro nao-obrigatorios e Invocacoes-Especiais
    // pela regra da carta gastam Energia. Magias e Armadilhas sao gratis.
    // A Energia exata chega pelo indicador da zona de Skill (Duel.Energy). Sem a regra, Energia = ilimitada.
    [Deck("SilencePRE", "AI_SilencePRE")]
    public class SilenceExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int SilentSwordsman = 15180041;
            public const int SwordsmanZero = 39321065;
            public const int SwordsmanLV3 = 1995985;
            public const int SwordsmanLV5 = 74388798;
            public const int SwordsmanLV7 = 37267041;
            public const int SilentMagician = 41175645;
            public const int MagicianZero = 65726770;
            public const int MagicianLV4 = 73665146;
            public const int MagicianLV8 = 72443568;
            public const int SilentFighter = 100459010;
            public const int SilentPaladin = 19502505;
            public const int AshBlossom = 14558127;
            public const int AshBlossomAlt = 14558128;

            public const int ShiningSarcophagus = 79791878;
            public const int FutureSilence = 78679226;
            public const int TiesThatBind = 32270212;
            public const int LevelUp = 25290459;
            public const int SilentSwordSlash = 18563744;
            public const int PotOfGreed = 55144522;
            public const int GracefulCharity = 79571449;
            public const int MonsterReborn = 83764718;
            public const int Raigeki = 12580477;
            public const int HarpiesFeatherDuster = 18144506;

            public const int SolemnStrike = 40605147;
            public const int FiendishChain = 50078509;
            public const int BreakthroughSkill = 78474168;
            public const int Stronghold = 27157727;
            public const int MirrorForce = 44095762;
            public const int DimensionalPrison = 70342110;
            public const int BottomlessTrapHole = 29401950;
            public const int Waboku = 12607053;
            public const int SakuretsuArmor = 56120475;
        }

        // Magias perigosas do oponente: sempre vale gastar Energia para negar.
        private static readonly int[] DangerousSpells =
        {
            12580477, // Raigeki
            53129443, // Dark Hole
            18144506, // Harpie's Feather Duster
            19613556, // Heavy Storm
            14532163, // Lightning Storm
            54693926, // Dark Ruler No More
            83764718, // Monster Reborn
            4031928,  // Change of Heart
            45986603, // Snatch Steal
            87880531, // Brain Control
            24094653, // Polymerization
            48130397, // Super Polymerization
            5318639,  // Mystical Space Typhoon
            8267140,  // Cosmic Cyclone
            99330325, // Interrupted Kaiju Slumber
            55144522, // Pot of Greed
            79571449, // Graceful Charity
            32807846, // Reinforcement of the Army
            73628505, // Terraforming
            81439173, // Foolish Burial
        };

        private bool NormalSummonedThisTurn = false;
        // Oponente ativou Waboku (ou similar) neste turno: atacar nao destroi nada
        private bool EnemyBattleShieldThisTurn = false;
        private static readonly int[] BattleShieldCards =
        {
            12607053, // Waboku
        };

        public SilenceExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // ---------- Respostas (prioridade maxima: avaliadas antes de qualquer outra coisa) ----------
            AddExecutor(ExecutorType.Activate, CardId.SilentSwordSlash, W("Activate", SwordSlashProtect));
            AddExecutor(ExecutorType.Activate, CardId.SwordsmanZero, W("Activate", SwordsmanZeroEffect));
            AddExecutor(ExecutorType.Activate, CardId.MagicianZero, W("Activate", MagicianZeroEffect));
            AddExecutor(ExecutorType.Activate, CardId.SilentPaladin, W("Activate", PaladinEffect));
            AddExecutor(ExecutorType.Activate, CardId.SilentMagician, W("Activate", SilentMagicianEffect));
            AddExecutor(ExecutorType.Activate, CardId.SilentSwordsman, W("Activate", SilentSwordsmanEffect));
            AddExecutor(ExecutorType.Activate, CardId.SolemnStrike, W("Activate", SolemnStrike));
            AddExecutor(ExecutorType.Activate, CardId.AshBlossom, W("Activate", AshBlossom));
            AddExecutor(ExecutorType.Activate, CardId.AshBlossomAlt, W("Activate", AshBlossom));
            AddExecutor(ExecutorType.Activate, CardId.BottomlessTrapHole, W("Activate", BottomlessTrapHole));
            AddExecutor(ExecutorType.Activate, CardId.Stronghold, W("Activate", StrongholdEffect));
            AddExecutor(ExecutorType.Activate, CardId.DimensionalPrison, W("Activate", DimensionalPrison));
            AddExecutor(ExecutorType.Activate, CardId.MirrorForce, W("Activate", MirrorForce));
            AddExecutor(ExecutorType.Activate, CardId.SakuretsuArmor, W("Activate", SakuretsuArmor));
            AddExecutor(ExecutorType.Activate, CardId.FiendishChain, W("Activate", FiendishChain));
            AddExecutor(ExecutorType.Activate, CardId.BreakthroughSkill, W("Activate", BreakthroughSkill));
            AddExecutor(ExecutorType.Activate, CardId.Waboku, W("Activate", Waboku));
            AddExecutor(ExecutorType.Activate, CardId.ShiningSarcophagus, W("Activate", SarcophagusEffect));
            AddExecutor(ExecutorType.Activate, CardId.SilentFighter, W("Activate", FighterDraw));

            // ---------- Evolucoes LV na Standby (efeito de monstro = gasta Energia) ----------
            AddExecutor(ExecutorType.Activate, CardId.SwordsmanLV5, W("Activate", SwordsmanLV5Effect));
            AddExecutor(ExecutorType.Activate, CardId.MagicianLV4, W("Activate", MagicianLV4Effect));
            AddExecutor(ExecutorType.Activate, CardId.SwordsmanLV3, W("Activate", SwordsmanLV3Effect));

            // ---------- Magias gratis de vantagem ----------
            AddExecutor(ExecutorType.Activate, CardId.PotOfGreed, W("Activate", PotOfGreed));
            AddExecutor(ExecutorType.Activate, CardId.GracefulCharity, W("Activate", GracefulCharity));
            AddExecutor(ExecutorType.Activate, CardId.HarpiesFeatherDuster, W("Activate", HarpiesFeatherDuster));
            AddExecutor(ExecutorType.Activate, CardId.Raigeki, W("Activate", Raigeki));
            AddExecutor(ExecutorType.Activate, CardId.ShiningSarcophagus, W("Activate", SarcophagusActivate));
            AddExecutor(ExecutorType.Activate, CardId.FutureSilence, W("Activate", FutureSilence));

            // ---------- Motor do Sarcofago (gratis) ----------
            AddExecutor(ExecutorType.Activate, CardId.TiesThatBind, W("Activate", TiesThatBind));
            AddExecutor(ExecutorType.Activate, CardId.LevelUp, W("Activate", LevelUp));

            // ---------- Invocacao-Normal ----------
            AddExecutor(ExecutorType.Summon, CardId.MagicianLV4, W("Summon", SummonLV4ForLevelUp));
            AddExecutor(ExecutorType.Summon, CardId.SwordsmanLV3, W("Summon", SummonLV3ForLevelUp));
            AddExecutor(ExecutorType.Summon, CardId.SwordsmanZero, W("Summon", SummonZero));
            AddExecutor(ExecutorType.Summon, CardId.MagicianZero, W("Summon", SummonZero));

            // ---------- Invocacoes-Especiais pela regra da carta (gastam Energia) ----------
            AddExecutor(ExecutorType.SpSummon, CardId.SilentFighter, W("SpSummon", SpSummonFighter));
            AddExecutor(ExecutorType.SpSummon, CardId.SilentSwordsman, W("SpSummon", SpSummonSilentSwordsman));
            AddExecutor(ExecutorType.SpSummon, CardId.SilentMagician, W("SpSummon", SpSummonSilentMagician));

            AddExecutor(ExecutorType.Activate, CardId.MonsterReborn, W("Activate", MonsterReborn));
            AddExecutor(ExecutorType.Activate, CardId.SilentSwordSlash, W("Activate", SwordSlashGraveSearch));

            // Invocacoes-Normais de reserva
            AddExecutor(ExecutorType.Summon, CardId.SwordsmanLV3, W("Summon", SummonAnyLV));
            AddExecutor(ExecutorType.Summon, CardId.MagicianLV4, W("Summon", SummonAnyLV));
            AddExecutor(ExecutorType.Summon, CardId.SilentPaladin, W("Summon", SummonPaladin));
            AddExecutor(ExecutorType.MonsterSet, CardId.SilentPaladin, W("MonsterSet", SetPaladin));


            // Stronghold como atacante no proprio turno
            AddExecutor(ExecutorType.Activate, CardId.Stronghold, W("Activate", StrongholdMainPhase));

            AddExecutor(ExecutorType.Repos, W("Repos", DefaultMonsterRepos));
            AddExecutor(ExecutorType.SpellSet, W("SpellSet", SpellSet));
        }

        // =====================================================================
        //  Diario (WindBot\PRE_Silence_log.txt) para analisar partidas
        // =====================================================================

        private static string LogPath = null;

        private Func<bool> W(string label, Func<bool> f)
        {
            return () =>
            {
                bool r = f();
                if (r || label == "Activate")
                    Log(label + (r ? " SIM: " : " nao: ") + (Card == null ? "?" : (Card.Name ?? ("#" + Card.Id)))
                        + " (desc " + ActivateDescription + ", local " + (Card == null ? "?" : Card.Location.ToString())
                        + ", energia " + Left + ", reserva " + Reserve() + ")");
                return r;
            };
        }

        private void Log(string msg)
        {
            try
            {
                if (LogPath == null)
                {
                    LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PRE_Silence_log.txt");
                    File.WriteAllText(LogPath, "");
                }
                File.AppendAllText(LogPath, "[T" + Duel.Turn + " " + Duel.Phase + " E=" + (Duel.EnergyRule ? Duel.Energy[0].ToString() : "-") + "] " + msg + Environment.NewLine);
            }
            catch { }
        }

        private string CardList(IEnumerable<ClientCard> cards)
        {
            return string.Join(", ", cards.Select(c => c == null ? "-" : (c.Name ?? ("#" + c.Id))).ToArray());
        }

        // =====================================================================
        //  Energia
        // =====================================================================

        private int Left
        {
            get { return Duel.EnergyRule && Duel.Energy[0] >= 0 ? Duel.Energy[0] : 99; }
        }

        private int OppLeft
        {
            get { return Duel.EnergyRule && Duel.Energy[1] >= 0 ? Duel.Energy[1] : 99; }
        }

        private bool IsFaceupOnField(ClientCard c)
        {
            return c != null && c.IsFaceup() && !c.IsDisabled();
        }

        private bool HasFloater()
        {
            return Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(CardId.SilentSwordsman, CardId.SilentMagician));
        }

        private bool SarcFaceup()
        {
            return Bot.HasInSpellZone(CardId.ShiningSarcophagus, true, true);
        }

        // Ha algo que pode responder no turno do oponente gastando Energia?
        private bool HasReactiveMonsterEffect()
        {
            foreach (ClientCard c in Bot.GetMonsters())
            {
                if (!IsFaceupOnField(c)) continue;
                if (c.IsCode(CardId.SilentSwordsman, CardId.SilentMagician, CardId.SilentPaladin)) return true;
                if (c.IsCode(CardId.MagicianZero, CardId.SwordsmanZero) && SarcFaceup()) return true;
                if (c.IsCode(CardId.Stronghold) && SarcFaceup()) return true;
            }
            if (Bot.HasInHand(CardId.AshBlossom) || Bot.HasInHand(CardId.AshBlossomAlt)) return true;
            return false;
        }

        // Quanto guardar. No meu turno: 1 para responder no turno do oponente.
        // No turno do oponente: 1 para o "float" do Silent Swordsman/Magician.
        private int Reserve()
        {
            if (Left >= 90) return 0;
            if (Duel.Player == 0)
                return HasReactiveMonsterEffect() ? 1 : 0;
            return HasFloater() ? 1 : 0;
        }

        // Pode gastar 1 Energia? important = ignora a reserva.
        private bool CanSpend(bool important)
        {
            if (Left <= 0) return false;
            if (important) return true;
            return Left - Reserve() >= 1;
        }

        // =====================================================================
        //  Utilidades
        // =====================================================================

        private bool IsDesc(int cardId, int index)
        {
            return ActivateDescription == Util.GetStringId(cardId, index);
        }

        // Gatilhos opcionais unicos chegam com descricao generica (221 -> -1 ou 0).
        // No EDOPro 41 a pergunta "ativar?" de um gatilho chega como (221 << 48) | flags,
        // sem o codigo do card. Generico = a descricao nao aponta para este card.
        private bool IsGenericDesc()
        {
            long d = ActivateDescription;
            if (d <= 0) return true;
            if ((d >> 48) == 221) return true;
            long code = d >> 20;
            return Card == null || (code != Card.Id && code != Card.Alias);
        }

        // O card saiu do campo (gatilho "se for destruido")
        private bool LeftField()
        {
            return Card.Location == CardLocation.Grave || Card.Location == CardLocation.Removed;
        }

        private bool IsCardActivation()
        {
            return Card.Location == CardLocation.Hand || (Card.Location == CardLocation.SpellZone && Card.IsFacedown());
        }

        // Swordsman LV7 nega todos os efeitos de Magia no campo (inclusive os nossos).
        private bool SpellsNegatedByLV7()
        {
            return Bot.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(CardId.SwordsmanLV7))
                || Enemy.GetMonsters().Any(c => IsFaceupOnField(c) && c.IsCode(CardId.SwordsmanLV7));
        }

        private bool SpellOk()
        {
            return !SpellsNegatedByLV7() && !DefaultSpellWillBeNegated();
        }

        private int CountAvailable(int id)
        {
            return Bot.Hand.Count(c => c.IsCode(id)) + Bot.Deck.Count(c => c.IsCode(id));
        }

        private bool InDeckOrUnknown(int id)
        {
            // O bot nao ve o proprio deck; se o card nao saiu (mao/campo/cemiterio/banido), assume que esta no deck.
            int max = 1;
            if (id == CardId.SwordsmanZero || id == CardId.SwordsmanLV3 || id == CardId.MagicianZero) max = 2;
            int seen = Bot.Hand.Count(c => c.IsCode(id)) + Bot.Graveyard.Count(c => c.IsCode(id))
                + Bot.Banished.Count(c => c.IsCode(id)) + Bot.GetMonsters().Count(c => c.IsCode(id));
            return seen < max;
        }

        private bool LVTargetAvailable(int id)
        {
            return Bot.HasInHand(id) || InDeckOrUnknown(id);
        }

        private int BestBotPower()
        {
            ClientCard best = Util.GetBestBotMonster();
            return best == null ? 0 : best.Attack;
        }

        private ClientCard LastChain()
        {
            return Util.GetLastChainCard();
        }

        private bool OpponentActivatedSpell()
        {
            ClientCard last = LastChain();
            return Duel.LastChainPlayer == 1 && last != null && last.IsSpell();
        }

        private bool AttackerIsThreat()
        {
            ClientCard attacker = Enemy.BattlingMonster;
            if (attacker == null || !Bot.UnderAttack) return false;
            ClientCard defender = Bot.BattlingMonster;
            if (defender == null)
                return attacker.Attack >= 1000 || attacker.Attack >= Bot.LifePoints;
            if (defender.IsAttack())
                return attacker.Attack > defender.Attack || (attacker.Attack == defender.Attack && defender.Attack >= 2000);
            return attacker.Attack > defender.Defense && defender.Attack >= 1500;
        }

        // =====================================================================
        //  Respostas
        // =====================================================================

        private bool WorthNegatingSpell(bool cheapNegator)
        {
            if (!OpponentActivatedSpell()) return false;
            if (SpellsNegatedByLV7()) return false;
            ClientCard spell = LastChain();
            bool dangerous = spell.IsCode(DangerousSpells)
                || Bot.GetMonsters().Any(c => Util.IsChainTarget(c))
                || Bot.GetSpells().Any(c => Util.IsChainTarget(c));
            if (dangerous) return CanSpend(true);
            // magias comuns: so se sobra Energia (ou se o negador ainda ganha algo com isso)
            return cheapNegator ? CanSpend(false) : Left - Reserve() >= 2 || (Left >= 90);
        }

        // Silent Swordsman Zero: nega quando o oponente mira o Sarcofago ou um monstro que o menciona.
        private bool SwordsmanZeroEffect()
        {
            if (!IsDesc(CardId.SwordsmanZero, 1)) return false;
            return Duel.LastChainPlayer == 1 && CanSpend(true);
        }

        // Silent Magician Zero: nega Magias enquanto houver Sarcofago, e ainda sobe de Nivel (barato).
        private bool MagicianZeroEffect()
        {
            if (!IsDesc(CardId.MagicianZero, 1)) return false;
            return WorthNegatingSpell(true);
        }

        private bool PaladinEffect()
        {
            bool generic = IsGenericDesc();
            if (IsDesc(CardId.SilentPaladin, 0) || (generic && Card.Location == CardLocation.MonsterZone)) // busca ao ser Invocado-Normal
            {
                if (!CanSpend(false) && !(Left >= 1 && Duel.Player == 0 && !Bot.HasInHand(CardId.AshBlossom) && !Bot.HasInHand(CardId.AshBlossomAlt))) return false;
                if (Bot.HasInHand(CardId.LevelUp) && InDeckOrUnknown(CardId.MagicianLV4) && LVTargetAvailable(CardId.MagicianLV8))
                    AI.SelectCard(CardId.MagicianLV4, CardId.SwordsmanLV3);
                else
                    AI.SelectCard(CardId.SwordsmanLV3, CardId.MagicianLV4);
                return true;
            }
            if (IsDesc(CardId.SilentPaladin, 1)) // nega Magia que mira 1 monstro meu
                return OpponentActivatedSpell() && CanSpend(true);
            if (IsDesc(CardId.SilentPaladin, 2) || (generic && LeftField())) // destruido: volta um LV do cemiterio
            {
                if (!CanSpend(false)) return false;
                AI.SelectCard(CardId.SwordsmanLV3, CardId.MagicianLV4, CardId.SwordsmanLV5, CardId.SwordsmanLV7, CardId.MagicianLV8);
                return true;
            }
            return false;
        }

        private bool SilentMagicianEffect()
        {
            if (IsDesc(CardId.SilentMagician, 0))
                return WorthNegatingSpell(false);
            if (IsDesc(CardId.SilentMagician, 1) || (IsGenericDesc() && LeftField())) // float
                return CanSpend(true);
            return false;
        }

        private bool SilentSwordsmanEffect()
        {
            if (IsDesc(CardId.SilentSwordsman, 1))
                return WorthNegatingSpell(false);
            if (IsDesc(CardId.SilentSwordsman, 2) || (IsGenericDesc() && LeftField())) // float -> LV7
                return CanSpend(true);
            return false; // desc 0 = ganho de ATK obrigatorio
        }

        private bool AshBlossom()
        {
            if (!DefaultAshBlossomAndJoyousSpring()) return false;
            // Sob a Lei da Energia, Ash so se nao for preciso guardar para o float/negacao.
            return CanSpend(false) || (Left >= 1 && !HasFloater() && Duel.Player == 1);
        }

        private bool SolemnStrike()
        {
            if (Bot.LifePoints <= 1500) return false;
            ClientCard last = LastChain();
            if (Duel.LastChainPlayer == 1 && last != null && last.IsMonster())
                return !Util.HasChainedTrap(0);
            if (Duel.LastChainPlayer == -1 && Duel.LastSummonPlayer == 1)
                return Duel.SummoningCards.Any(c => c.Attack >= 1800 || c.IsExtraCard() || c.IsMonsterDangerous());
            return false;
        }

        private bool BottomlessTrapHole()
        {
            if (!DefaultUniqueTrap()) return false;
            if (Duel.LastChainPlayer != -1) return false;
            return Duel.LastSummonedCards.Any(c => c.Controller == 1 && c.IsFaceup() && (c.Attack >= 1500 || c.IsExtraCard()));
        }

        private bool DimensionalPrison()
        {
            if (Util.HasChainedTrap(0)) return false;
            if (!AttackerIsThreat()) return false;
            // com 2+ atacantes em posicao de ataque, prefere Mirror Force
            if (Bot.HasInSpellZone(CardId.MirrorForce) && Enemy.GetMonsters().Count(c => c.IsAttack()) >= 2) return false;
            AI.SelectCard(Enemy.BattlingMonster);
            return true;
        }

        private bool MirrorForce()
        {
            if (Util.HasChainedTrap(0)) return false;
            if (!Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            return Enemy.GetMonsters().Count(c => c.IsAttack()) >= 2 || AttackerIsThreat();
        }

        private bool SakuretsuArmor()
        {
            if (Util.HasChainedTrap(0)) return false;
            return AttackerIsThreat();
        }

        private bool Waboku()
        {
            if (Util.HasChainedTrap(0)) return false;
            if (!Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
            int total = Util.GetTotalAttackingMonsterAttack(1);
            if (Bot.BattlingMonster == null && (Enemy.BattlingMonster.Attack >= Bot.LifePoints || total >= Bot.LifePoints))
                return true;
            ClientCard d = Bot.BattlingMonster;
            return d != null && AttackerIsThreat() && (d.Attack >= 2000 || d.IsCode(CardId.SilentSwordsman, CardId.SilentMagician, CardId.SilentFighter));
        }

        private bool FiendishChain()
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

        private bool BreakthroughSkill()
        {
            if (Card.Location == CardLocation.Grave)
            {
                // do cemiterio: no meu turno, desliga o monstro que me impede de atacar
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

        private bool StrongholdEffect()
        {
            if (Card.Location == CardLocation.MonsterZone)
            {
                // destruir o atacante (efeito de monstro: gasta Energia)
                if (!Bot.UnderAttack || Enemy.BattlingMonster == null) return false;
                return AttackerIsThreat() ? CanSpend(true) : CanSpend(false);
            }
            // ativacao como Armadilha (gratis): muralha quando atacado
            if (Duel.Player != 1 || Util.HasChainedTrap(0)) return false;
            return Bot.UnderAttack && (Bot.GetMonsterCount() == 0 || AttackerIsThreat()) && Bot.GetMonsterCount() < 5;
        }

        private bool StrongholdMainPhase()
        {
            if (Card.Location != CardLocation.SpellZone || !Card.IsFacedown()) return false;
            if (Duel.Player != 0 || Duel.Phase != DuelPhase.Main1) return false;
            // ATK = 1000 x (Sarcofago + monstros que o mencionam, incluindo ela mesma)
            int mentions = Bot.GetMonsters().Count(c => c.IsFaceup() && c.IsCode(CardId.SwordsmanZero, CardId.MagicianZero));
            return SarcFaceup() && mentions >= 1 && Bot.GetMonsterCount() < 5;
        }

        private bool SwordSlashProtect()
        {
            if (Card.Location == CardLocation.Grave) return false;
            ClientCard mine = null;
            // 1) protege um Swordsman que virou alvo / sera afetado
            if (Duel.LastChainPlayer == 1)
                mine = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.HasSetcode(0xe7) && Util.IsChainTarget(c));
            // 2) Swordsman atacado por algo mais forte
            if (mine == null && Bot.UnderAttack && Bot.BattlingMonster != null && Bot.BattlingMonster.HasSetcode(0xe7) && AttackerIsThreat()
                && Enemy.BattlingMonster.Attack < Bot.BattlingMonster.GetDefensePower() + 1500)
                mine = Bot.BattlingMonster;
            if (mine == null) return false;
            AI.SelectCard(mine);
            return true;
        }

        private bool SwordSlashGraveSearch()
        {
            if (Card.Location != CardLocation.Grave) return false;
            if (Duel.Player != 0) return false;
            List<int> order = new List<int>();
            if (Bot.HasInHand(CardId.LevelUp) && !NormalSummonedThisTurn) order.Add(CardId.SwordsmanLV3);
            if (Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasRace(CardRace.Warrior))) order.Add(CardId.SilentSwordsman);
            if (!NormalSummonedThisTurn) order.Add(CardId.SwordsmanZero);
            order.AddRange(new[] { CardId.SwordsmanLV3, CardId.SilentSwordsman, CardId.SwordsmanZero, CardId.SwordsmanLV5 });
            AI.SelectCard(order);
            return true;
        }

        // Sarcofago: busca (gratis, Magia) e mandar de volta ao cemiterio (gratis, Magia).
        private bool SarcophagusEffect()
        {
            if (IsCardActivation()) return false; // ativacao tratada em SarcophagusActivate
            if (!SpellOk()) return false;
            if (IsDesc(CardId.ShiningSarcophagus, 0))
            {
                AI.SelectCard(SarcSearchOrder());
                return true;
            }
            if (IsDesc(CardId.ShiningSarcophagus, 1))
            {
                ClientCard discard = Bot.Hand.Where(c => c.IsSpell()).OrderBy(c => KeepValue(c)).FirstOrDefault();
                if (discard == null || KeepValue(discard) >= 60) return false;
                AI.SelectCard(discard);
                ClientCard target = Duel.LastSummonedCards.Where(c => c.Controller == 1).OrderByDescending(c => c.Attack).FirstOrDefault();
                if (target != null) AI.SelectNextCard(target);
                return true;
            }
            return false;
        }

        private bool SarcophagusActivate()
        {
            if (!IsCardActivation()) return false;
            if (!SpellOk()) return false;
            return !SarcFaceup();
        }

        private List<int> SarcSearchOrder()
        {
            List<int> order = new List<int>();
            bool zeroOnField = Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(CardId.SwordsmanZero, CardId.MagicianZero));
            bool zeroInHand = Bot.HasInHand(CardId.SwordsmanZero) || Bot.HasInHand(CardId.MagicianZero);
            if (!NormalSummonedThisTurn && !zeroInHand && !zeroOnField)
            {
                order.Add(CardId.SwordsmanZero);
                order.Add(CardId.MagicianZero);
            }
            if ((zeroOnField || zeroInHand) && !Bot.HasInHand(CardId.TiesThatBind))
                order.Add(CardId.TiesThatBind);
            if (!Bot.HasInHandOrInSpellZone(CardId.Stronghold))
                order.Add(CardId.Stronghold);
            order.Add(CardId.SwordsmanZero);
            order.Add(CardId.MagicianZero);
            order.Add(CardId.TiesThatBind);
            order.Add(CardId.FutureSilence);
            order.Add(CardId.Stronghold);
            return order;
        }

        private bool FighterDraw()
        {
            // "pode comprar" quando o oponente compra: so com Energia de sobra
            return Left >= 90 || Left - Reserve() >= 2;
        }

        // =====================================================================
        //  Evolucoes LV
        // =====================================================================

        private bool SwordsmanLV3Effect()
        {
            if (Bot.HasInHand(CardId.LevelUp) && SpellOk() && !EnemyCanNegateSpell()) return false; // Level Up! faz de graca
            if (!LVTargetAvailable(CardId.SwordsmanLV5)) return false;
            AI.SelectCard(CardId.SwordsmanLV5);
            return CanSpend(Left >= 2 || !HasReactiveMonsterEffect());
        }

        private bool SwordsmanLV5Effect()
        {
            if (Bot.HasInHand(CardId.LevelUp) && SpellOk() && !EnemyCanNegateSpell()) return false;
            if (!LVTargetAvailable(CardId.SwordsmanLV7)) return false;
            AI.SelectCard(CardId.SwordsmanLV7);
            return CanSpend(true);
        }

        private bool MagicianLV4Effect()
        {
            if (Bot.HasInHand(CardId.LevelUp) && SpellOk() && !EnemyCanNegateSpell()) return false;
            if (!LVTargetAvailable(CardId.MagicianLV8)) return false;
            AI.SelectCard(CardId.MagicianLV8);
            return CanSpend(true);
        }

        // Oponente tem um monstro que nega Magias? (Silent Swordsman/Magician, Paladin, Magician Zero com Sarcofago)
        private bool EnemyCanNegateSpell()
        {
            if (OppLeft <= 0) return false;
            bool enemySarc = Enemy.HasInSpellZone(CardId.ShiningSarcophagus, true, true);
            return Enemy.GetMonsters().Any(c => IsFaceupOnField(c) &&
                (c.IsCode(CardId.SilentSwordsman, CardId.SilentMagician, CardId.SilentPaladin)
                 || (c.IsCode(CardId.MagicianZero) && enemySarc)));
        }

        private bool LevelUp()
        {
            if (!SpellOk()) return false;
            // Level Up! custa 2 cards: nao arrisca contra quem pode negar a Magia
            if (EnemyCanNegateSpell()) return false;
            ClientCard lv4 = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(CardId.MagicianLV4));
            if (lv4 != null && LVTargetAvailable(CardId.MagicianLV8))
            {
                AI.SelectCard(lv4);
                AI.SelectNextCard(CardId.MagicianLV8);
                return true;
            }
            ClientCard lv5 = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(CardId.SwordsmanLV5));
            if (lv5 != null && LVTargetAvailable(CardId.SwordsmanLV7))
            {
                AI.SelectCard(lv5);
                AI.SelectNextCard(CardId.SwordsmanLV7);
                return true;
            }
            ClientCard lv3 = Bot.GetMonsters().FirstOrDefault(c => c.IsFaceup() && c.IsCode(CardId.SwordsmanLV3));
            if (lv3 != null && LVTargetAvailable(CardId.SwordsmanLV5))
            {
                AI.SelectCard(lv3);
                AI.SelectNextCard(CardId.SwordsmanLV5);
                return true;
            }
            return false;
        }

        // =====================================================================
        //  Magias
        // =====================================================================

        private bool PotOfGreed()
        {
            return SpellOk() && Bot.Deck.Count > 2;
        }

        private bool GracefulCharity()
        {
            if (!SpellOk()) return false;
            // descarta as 2 menos valiosas depois de comprar
            return Bot.Deck.Count > 4;
        }

        private bool HarpiesFeatherDuster()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            return Enemy.GetSpellCount() >= 1;
        }

        private bool Raigeki()
        {
            if (!SpellOk() || Duel.Player != 0) return false;
            int n = Enemy.GetMonsterCount();
            if (n == 0) return false;
            return n >= 2 || Util.IsOneEnemyBetter() || Util.GetBestAttack(Enemy) >= 1500;
        }

        private bool MonsterReborn()
        {
            if (!SpellOk()) return false;
            ClientCard mine = Bot.Graveyard.GetMatchingCards(c => c.IsMonster() && c.IsCanRevive()).OrderByDescending(c => c.Attack).FirstOrDefault();
            ClientCard theirs = Enemy.Graveyard.GetMatchingCards(c => c.IsMonster() && c.IsCanRevive()).OrderByDescending(c => c.Attack).FirstOrDefault();
            ClientCard pick = mine;
            if (theirs != null && (pick == null || theirs.Attack > pick.Attack + 300)) pick = theirs;
            if (pick == null) return false;
            bool weakBoard = Bot.GetMonsterCount() <= 1;
            if (pick.Attack < (weakBoard ? 1000 : 1800)) return false;
            AI.SelectCard(pick);
            return true;
        }

        private bool FutureSilence()
        {
            if (!SpellOk()) return false;
            bool inBattle = Duel.Phase == DuelPhase.BattleStart || Duel.Phase == DuelPhase.BattleStep || Duel.Phase == DuelPhase.Battle;
            bool mention = Bot.GetMonsters().Any(c => c.IsFaceup() && c.IsCode(CardId.SwordsmanZero, CardId.MagicianZero));
            AI.SelectCard(CardId.MagicianZero, CardId.SwordsmanZero);
            if (Duel.Player == 0 && inBattle && SarcFaceup() && mention)
                return Bot.GetHandCount() <= 3; // compra ate ter 6
            // no Main Phase: so quando falta monstro para Invocar
            if (Duel.Player == 0 && Duel.Phase == DuelPhase.Main1 && !NormalSummonedThisTurn
                && !Bot.Hand.Any(c => c.IsMonster() && c.Level <= 4 && !c.IsCode(CardId.SilentSwordsman, CardId.SilentMagician, CardId.AshBlossom, CardId.AshBlossomAlt)))
                return true;
            return false;
        }

        private bool TiesThatBind()
        {
            if (!SpellOk()) return false;
            if (Bot.GetMonsterCount() >= 5) return false;
            AI.SelectCard(CardId.SwordsmanZero, CardId.MagicianZero);
            return true;
        }

        // =====================================================================
        //  Invocacoes
        // =====================================================================

        private bool MarkSummon()
        {
            NormalSummonedThisTurn = true;
            return true;
        }

        private bool SummonLV4ForLevelUp()
        {
            return Bot.HasInHand(CardId.LevelUp) && SpellOk() && !EnemyCanNegateSpell() && LVTargetAvailable(CardId.MagicianLV8) && MarkSummon();
        }

        private bool SummonLV3ForLevelUp()
        {
            return Bot.HasInHand(CardId.LevelUp) && SpellOk() && !EnemyCanNegateSpell() && LVTargetAvailable(CardId.SwordsmanLV5) && MarkSummon();
        }

        private bool SummonZero()
        {
            return MarkSummon();
        }

        private bool SummonAnyLV()
        {
            return MarkSummon();
        }

        private bool SummonPaladin()
        {
            bool canSearch = Left >= 1 && (InDeckOrUnknown(CardId.SwordsmanLV3) || InDeckOrUnknown(CardId.MagicianLV4));
            // a busca vale o risco quando a vida aguenta um ataque
            if (canSearch && Bot.LifePoints > 3500) return MarkSummon();
            if (Util.IsAllEnemyBetterThanValue(500, true) && Enemy.GetMonsterCount() > 0) return false;
            return MarkSummon();
        }

        private bool SetPaladin()
        {
            return MarkSummon();
        }

        private ClientCard PickTribute(Func<ClientCard, bool> filter)
        {
            return Bot.GetMonsters()
                .Where(c => c.IsFaceup() && filter(c) && !c.IsCode(CardId.SilentFighter, CardId.SwordsmanLV7, CardId.MagicianLV8))
                .OrderBy(c => TributeValue(c)).FirstOrDefault();
        }

        private int TributeValue(ClientCard c)
        {
            int v = c.Attack;
            if (c.IsCode(CardId.SwordsmanLV3) && !Bot.HasInHand(CardId.LevelUp)) v -= 500;
            if (c.IsCode(CardId.MagicianLV4)) v -= 200;
            if (c.IsCode(CardId.SwordsmanLV5)) v += 800; // pode virar LV7
            if (c.IsCode(CardId.SilentSwordsman, CardId.SilentMagician)) v += 1000;
            return v;
        }

        private bool SpSummonFighter()
        {
            ClientCard t = PickTribute(c => c.Level <= 7 && (c.HasRace(CardRace.SpellCaster) || c.HasRace(CardRace.Warrior)));
            if (t == null || t.Attack >= 3000) return false;
            bool needed = Util.IsOneEnemyBetterThanValue(BestBotPower(), true) || BestBotPower() < 2500;
            if (!CanSpend(needed)) return false;
            AI.SelectCard(t);
            return true;
        }

        private bool SpSummonSilentSwordsman()
        {
            ClientCard t = PickTribute(c => c.HasRace(CardRace.Warrior));
            if (t == null || t.Attack > 1500) return false;
            if (Bot.HasInHand(CardId.SilentFighter)) return false; // tributo e melhor gasto no Fighter
            // sem Energia para negar/trazer o proximo depois, ele vira so um 1000 ATK
            if (Left < 2) return false;
            if (!CanSpend(false)) return false;
            AI.SelectCard(t);
            return true;
        }

        private bool SpSummonSilentMagician()
        {
            ClientCard t = PickTribute(c => c.HasRace(CardRace.SpellCaster));
            if (t == null) return false;
            if (Bot.HasInHand(CardId.SilentFighter)) return false;
            int atkAfter = 500 * (Bot.GetHandCount() - 1);
            if (atkAfter <= t.Attack && t.IsCode(CardId.MagicianZero)) return false;
            if (Left < 2 && atkAfter < 2000) return false;
            if (!CanSpend(false)) return false;
            AI.SelectCard(t);
            return true;
        }

        private bool SpellSet()
        {
            bool r = SpellSetDecide();
            Log("SpellSet? " + (Card.Name ?? ("#" + Card.Id)) + " -> " + r + " | mao: " + CardList(Bot.Hand));
            return r;
        }

        private bool SpellSetDecide()
        {
            if (Card.IsCode(CardId.ShiningSarcophagus, CardId.TiesThatBind, CardId.LevelUp, CardId.PotOfGreed,
                CardId.GracefulCharity, CardId.Raigeki, CardId.HarpiesFeatherDuster, CardId.MonsterReborn))
                return false;
            if (Card.IsCode(CardId.FutureSilence)) return false; // melhor da mao na Battle Phase
            if (Card.IsCode(CardId.SilentSwordSlash))
                return Bot.GetMonsters().Any(c => c.IsFaceup() && c.HasSetcode(0xe7)) && Bot.GetSpellCountWithoutField() < 4;
            return Card.IsTrap() && Bot.GetSpellCountWithoutField() < 5;
        }

        // =====================================================================
        //  Escolhas
        // =====================================================================

        // Valor de manter um card na mao (menor = descarta primeiro)
        private int KeepValue(ClientCard c)
        {
            if (c.IsCode(CardId.SilentSwordSlash)) return 5; // no cemiterio ainda busca
            if (c.IsCode(CardId.ShiningSarcophagus) && (SarcFaceup() || Bot.Hand.Count(x => x.IsCode(CardId.ShiningSarcophagus)) > 1)) return 10;
            if (c.IsCode(CardId.Waboku)) return 20;
            if (c.IsCode(CardId.FutureSilence)) return 25;
            if (c.IsCode(CardId.LevelUp) && !Bot.HasInHandOrHasInMonstersZone(CardId.SwordsmanLV3) && !Bot.HasInHandOrHasInMonstersZone(CardId.MagicianLV4)
                && !Bot.HasInHandOrHasInMonstersZone(CardId.SwordsmanLV5)) return 30;
            if (c.IsCode(CardId.SwordsmanLV7, CardId.MagicianLV8)) return 35;
            if (c.IsCode(CardId.SakuretsuArmor)) return 40;
            if (c.IsCode(CardId.TiesThatBind)) return 45;
            if (c.IsCode(CardId.SilentPaladin)) return 50;
            if (c.IsCode(CardId.BottomlessTrapHole, CardId.DimensionalPrison)) return 55;
            if (c.IsCode(CardId.FiendishChain, CardId.BreakthroughSkill, CardId.Stronghold)) return 60;
            if (c.IsCode(CardId.SwordsmanLV3, CardId.MagicianLV4, CardId.SwordsmanLV5)) return 65;
            if (c.IsCode(CardId.AshBlossom, CardId.AshBlossomAlt)) return 70;
            if (c.IsCode(CardId.SwordsmanZero, CardId.MagicianZero, CardId.SilentSwordsman, CardId.SilentMagician)) return 75;
            if (c.IsCode(CardId.MirrorForce, CardId.SolemnStrike)) return 80;
            if (c.IsCode(CardId.SilentFighter, CardId.Raigeki, CardId.HarpiesFeatherDuster, CardId.MonsterReborn, CardId.PotOfGreed)) return 90;
            return 50;
        }

        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards, int min, int max, long hint, bool cancelable)
        {
            Log("Escolha (hint " + hint + ", " + min + "-" + max + "): " + CardList(cards));
            if (hint == HintMsg.Discard && cards.All(c => c.Location == CardLocation.Hand))
            {
                // Graceful Charity e afins
                return cards.OrderBy(c => KeepValue(c)).Take(min).ToList();
            }
            if (hint == HintMsg.Release)
            {
                return cards.OrderBy(c => c.Controller == 0 ? TributeValue(c) : -10000).Take(Math.Max(min, 1)).ToList();
            }
            if (hint == HintMsg.SpSummon && cards.All(c => c.Controller == 0))
            {
                // floats e Level Up!: o mais forte primeiro
                int[] prefer = {
                    CardId.SwordsmanLV7, CardId.MagicianLV8, CardId.SilentFighter, CardId.SwordsmanLV5,
                    CardId.MagicianZero, CardId.SwordsmanZero, CardId.SilentMagician, CardId.SilentSwordsman,
                    CardId.MagicianLV4, CardId.SwordsmanLV3
                };
                List<ClientCard> sel = new List<ClientCard>();
                foreach (int id in prefer)
                {
                    ClientCard pick = cards.FirstOrDefault(c => c.IsCode(id) && !sel.Contains(c));
                    if (pick != null && sel.Count < Math.Max(max, 1)) sel.Add(pick);
                }
                if (sel.Count >= min && sel.Count > 0) return sel;
            }
            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        public override void OnChaining(int player, ClientCard card)
        {
            if (player == 1 && card != null && card.IsCode(BattleShieldCards))
                EnemyBattleShieldThisTurn = true;
            base.OnChaining(player, card);
        }

        public override bool OnPreBattleBetween(ClientCard attacker, ClientCard defender)
        {
            // Depois de um Waboku, so ataca onde nao ha risco de perder o proprio monstro
            if (EnemyBattleShieldThisTurn && attacker.Attack <= defender.GetDefensePower())
                return false;
            // Nao troca monstro por monstro de ATK igual, a menos que seja o ultimo ataque e o nosso valha menos
            if (defender.IsAttack() && attacker.Attack == defender.Attack && TributeValue(attacker) > TributeValue(defender))
                return false;
            return base.OnPreBattleBetween(attacker, defender);
        }

        public override void OnNewTurn()
        {
            EnemyBattleShieldThisTurn = false;
            NormalSummonedThisTurn = false;
            base.OnNewTurn();
            Log("==== novo turno (jogador " + Duel.Player + ") | mao: " + CardList(Bot.Hand)
                + " | campo: " + CardList(Bot.GetMonsters()) + " | M/A: " + CardList(Bot.GetSpells()));
        }

        public override void OnChainEnd()
        {
            base.OnChainEnd();
        }

        public override bool OnPreActivate(ClientCard card)
        {
            return base.OnPreActivate(card);
        }

        private bool EnergyAnnounced = false;

        public override void OnNewPhase()
        {
            base.OnNewPhase();
            if (EnergyAnnounced || Duel.Phase != DuelPhase.Main1 || Duel.Player != 0) return;
            if (Duel.EnergyRule)
            {
                EnergyAnnounced = true;
                AI._dialogs.SendText("[PRE-WB7] IA Silence ativa. Lei da Energia detectada. Minha Energia: " + Duel.Energy[0]
                    + (Duel.Energy[1] >= 0 ? " | sua: " + Duel.Energy[1] : ""));
            }
            else if (Duel.Turn >= 3)
            {
                EnergyAnnounced = true;
                AI._dialogs.SendText("[PRE-WB7] IA Silence ativa. Lei da Energia nao detectada: jogando sem limite.");
            }
        }

        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if (cardId == CardId.Stronghold && Duel.Player == 1)
                return CardPosition.FaceUpDefence;
            if (cardId == CardId.SilentPaladin && Util.IsOneEnemyBetterThanValue(500, true))
                return CardPosition.FaceUpDefence;
            return base.OnSelectPosition(cardId, positions);
        }

        public override bool OnSelectHand()
        {
            // Silence gosta de ir primeiro: monta o campo e guarda Energia para responder.
            return true;
        }
    }
}
