using System;
using System.Collections.Generic;

namespace BarberCRM.Models.ViewModels
{
    // Dashboard Executivo
    public class DashboardExecutivoViewModel
    {
        public int ClientesAtivos { get; set; }
        public int ClientesInativos { get; set; }
        public int ClientesVIP { get; set; }
        public decimal FaturamentoDiario { get; set; }
        public decimal FaturamentoSemanal { get; set; }
        public decimal FaturamentoMensal { get; set; }
        public decimal TicketMedio { get; set; }
        public double TaxaRetorno { get; set; } // % clientes que voltaram nos últimos 45 dias
        public int ScoreMedio { get; set; }
        
        public List<GraficoFaturamento> GraficoMensal { get; set; } = new List<GraficoFaturamento>();
    }

    public class GraficoFaturamento
    {
        public string Label { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }

    // CRM Inteligente
    public class CrmRiscoViewModel
    {
        public int ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string NomeCliente { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string NivelVip { get; set; } = string.Empty;
        public DateTime? UltimoCorte { get; set; }
        public int FrequenciaMedia { get; set; }
        public int FrequenciaMediaDias { get; set; }
        public int DiasSemCortar { get; set; }
        public string StatusRisco { get; set; } = string.Empty;
        public double ProbabilidadeRetorno { get; set; } // 0 a 100%
        public string LinkWhatsApp { get; set; } = string.Empty;
    }

    // Campanhas
    public class CampanhaCardViewModel
    {
        public int CampanhaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int PublicoAlvo { get; set; } // Qtd clientes na regra
        public string Template { get; set; } = string.Empty;
    }

    // Fidelidade
    public class RankingFidelidadeViewModel
    {
        public int Posicao { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string NomeCliente { get; set; } = string.Empty; // Added
        public string NivelVip { get; set; } = string.Empty;
        public int PontosTotais { get; set; }
        public int Pontos { get; set; } // Added
        public int CortesTotais { get; set; }
        public double PercentualProximoNivel { get; set; } // Added
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
