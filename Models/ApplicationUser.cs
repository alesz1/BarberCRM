using Microsoft.AspNetCore.Identity;

namespace BarberCRM.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int? EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
    }
}
