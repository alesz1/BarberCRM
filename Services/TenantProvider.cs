using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BarberCRM.Services
{
    public class TenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetTenantId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
            {
                return 0;
            }

            if (user.IsInRole("SuperAdmin"))
            {
                return -1; // Bypass code for SuperAdmin
            }

            var empresaIdClaim = user.FindFirst("EmpresaId");
            if (empresaIdClaim != null && int.TryParse(empresaIdClaim.Value, out int empresaId))
            {
                return empresaId;
            }

            return 0;
        }
    }
}
