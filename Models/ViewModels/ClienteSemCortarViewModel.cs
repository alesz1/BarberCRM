namespace BarberCRM.Models.ViewModels
{
    public class ClienteSemCortarViewModel
    {
        public int ClienteId { get; set; }
        public int Id { get; set; } // Alias for ClienteId if needed
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public DateTime? UltimoCorte { get; set; }
        public int DiasDesdeUltimoCorte { get; set; }
        public int DiasSemCortar { get; set; }
        public int TotalCortes { get; set; }
        public decimal TotalGasto { get; set; }
        public string MensagemWhatsApp { get; set; } = string.Empty;
        public string LinkWhatsApp { get; set; } = string.Empty;
    }

    public class ClientesSemCortarListViewModel
    {
        public int FiltroAtual { get; set; }
        public int FiltroDias { get; set; } // Alias
        public List<ClienteSemCortarViewModel> Clientes { get; set; } = new();
        public int TotalClientes { get; set; } // Alias
        public int TotalClientes15Dias { get; set; }
        public int TotalClientes30Dias { get; set; }
        public int TotalClientes45Dias { get; set; }
        public int TotalClientes60Dias { get; set; }
    }
}
