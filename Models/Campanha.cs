using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class Campanha : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = string.Empty; // "15d", "30d", "VIP", "Aniversariante"
        
        [Required]
        [StringLength(1000)]
        public string TemplateMensagem { get; set; } = string.Empty;
        
        public bool Ativa { get; set; } = true;
        
        public ICollection<HistoricoMensagem> HistoricoMensagens { get; set; } = new List<HistoricoMensagem>();
    }
}
