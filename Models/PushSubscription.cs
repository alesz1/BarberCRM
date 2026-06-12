using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class PushSubscription : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Endpoint { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string P256dh { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Auth { get; set; } = string.Empty;

        public Empresa Empresa { get; set; } = null!;
    }
}
