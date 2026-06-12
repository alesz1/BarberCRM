namespace BarberCRM.Models.ViewModels
{
    public class RelatorioViewModel
    {
        public List<FaturamentoMensalViewModel> FaturamentoPorMes { get; set; } = new();
        public List<CortesMensalViewModel> CortesPorMes { get; set; } = new();
        public List<ClienteRankingViewModel> ClientesMaisFieis { get; set; } = new();
        public List<ClienteRankingViewModel> ClientesMaisGastaram { get; set; } = new();
        public List<ClienteRankingViewModel> ClientesInativos { get; set; } = new();
    }

    public class FaturamentoMensalViewModel
    {
        public string Mes { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }

    public class CortesMensalViewModel
    {
        public string Mes { get; set; } = string.Empty;
        public int Quantidade { get; set; }
    }
}
