using System;

namespace BarberCRM.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Plano { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal MRR { get; set; }
    }
}
