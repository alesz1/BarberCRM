using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class Cliente : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(150)]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório")]
        [StringLength(20)]
        [Display(Name = "Telefone/WhatsApp")]
        public string Telefone { get; set; } = string.Empty;

        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }

        [StringLength(500)]
        public string? Observacoes { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public bool Ativo { get; set; } = true;
        
        public int PontosFidelidade { get; set; } = 0;

        public ICollection<Corte> Cortes { get; set; } = new List<Corte>();
        public ICollection<Fidelidade> TransacoesFidelidade { get; set; } = new List<Fidelidade>();
        public ICollection<HistoricoMensagem> HistoricoMensagens { get; set; } = new List<HistoricoMensagem>();

        // Computed
        public int DiasDesdeUltimoCorte => Cortes?.Any() == true ? (DateTime.Now - Cortes.Max(c => c.DataCorte)).Days : (DateTime.Now - DataCadastro).Days;
        public DateTime? UltimoCorte => Cortes?.Any() == true ? Cortes.Max(c => c.DataCorte) : null;
        public int TotalCortes => Cortes?.Count ?? 0;
        public decimal TotalGasto => Cortes?.Sum(c => c.ValorPago) ?? 0;

        public string NivelVip
        {
            get
            {
                if (TotalGasto >= 3000 || TotalCortes >= 40) return "Diamante";
                if (TotalGasto >= 1500 || TotalCortes >= 20) return "Ouro";
                if (TotalGasto >= 500 || TotalCortes >= 10) return "Prata";
                return "Bronze";
            }
        }
        
        public double FrequenciaMediaDias
        {
            get
            {
                if (TotalCortes < 2) return 30.0; // Default
                var primeiro = Cortes.Min(c => c.DataCorte);
                var ultimo = Cortes.Max(c => c.DataCorte);
                var span = (ultimo - primeiro).TotalDays;
                return span / (TotalCortes - 1);
            }
        }

        public string StatusRisco
        {
            get
            {
                if (TotalCortes == 0) return "Novo";
                double proporcao = DiasDesdeUltimoCorte / FrequenciaMediaDias;
                if (proporcao <= 1.2) return "Verde";
                if (proporcao <= 2.0) return "Amarelo";
                return "Vermelho";
            }
        }

        public int ScoreComercial
        {
            get
            {
                if (TotalCortes == 0) return 0;
                
                int score = 50; // Base score

                // Pontos por gasto (max 30)
                int pontosGasto = (int)(TotalGasto / 50);
                score += Math.Min(pontosGasto, 30);

                // Pontos por frequência
                if (FrequenciaMediaDias <= 15) score += 20;
                else if (FrequenciaMediaDias <= 30) score += 10;
                else if (FrequenciaMediaDias > 45) score -= 10;

                // Penalidade por ausência
                if (DiasDesdeUltimoCorte <= 30) score += 10;
                
                double proporcao = DiasDesdeUltimoCorte / FrequenciaMediaDias;
                if (proporcao > 2.0) score -= 30;
                else if (proporcao > 1.5) score -= 10;

                return Math.Clamp(score, 0, 100);
            }
        }

        public string ClassificacaoScore
        {
            get
            {
                int score = ScoreComercial;
                if (TotalCortes == 0) return "Novo Cliente";
                if (score >= 90) return "Cliente Fiel";
                if (score >= 70) return "Cliente Regular";
                if (score >= 40) return "Cliente em Risco";
                return "Cliente Perdido";
            }
        }
    }
}
