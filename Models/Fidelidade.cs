using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class Fidelidade : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        public int ClienteId { get; set; }
        public int PontosGanhos { get; set; }
        public int PontosResgatados { get; set; }
        public DateTime DataTransacao { get; set; } = DateTime.Now;
        
        [StringLength(200)]
        public string Motivo { get; set; } = string.Empty;
        
        public Cliente? Cliente { get; set; }
    }
}
