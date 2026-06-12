using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class Configuracao : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        
        [StringLength(100)]
        public string NomeBarbearia { get; set; } = "BarberCRM Pro";
        
        [StringLength(255)]
        public string? LogoUrl { get; set; }
        
        [StringLength(20)]
        public string? WhatsApp { get; set; }
        
        [StringLength(200)]
        public string? Endereco { get; set; }
        
        [StringLength(100)]
        public string? HorarioFuncionamento { get; set; }
    }
}
