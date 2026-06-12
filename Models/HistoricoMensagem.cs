using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class HistoricoMensagem : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        public int ClienteId { get; set; }
        public int? CampanhaId { get; set; }
        public DateTime DataEnvio { get; set; } = DateTime.Now;
        
        [StringLength(1000)]
        public string ConteudoMensagem { get; set; } = string.Empty;
        
        public Cliente? Cliente { get; set; }
        public Campanha? Campanha { get; set; }
    }
}
