namespace BarberCRM.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalClientes { get; set; }
        public int ClientesAtivos { get; set; }
        public int ClientesSemCortar30Dias { get; set; }
        public int CortesNoMes { get; set; }
        public decimal FaturamentoMes { get; set; }
        public decimal TicketMedio { get; set; }
        public List<ClienteRankingViewModel> Top5MaisCortaram { get; set; } = new();
        public List<ClienteRankingViewModel> Top5MaisGastaram { get; set; } = new();
    }

    public class ClienteRankingViewModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public int TotalCortes { get; set; }
        public decimal TotalGasto { get; set; }
        public DateTime? UltimoCorte { get; set; }
        public int DiasSemCortar { get; set; }
    }
}
