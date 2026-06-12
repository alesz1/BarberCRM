using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BarberCRM.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly AppDbContext _context;

        public SuperAdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var empresasCount = await _context.Empresas.CountAsync();
            var sumMrr = await _context.Empresas.SumAsync(e => e.MRR);
            var totalClientes = await _context.Clientes.CountAsync();

            ViewBag.EmpresasCount = empresasCount;
            ViewBag.SumMRR = sumMrr;
            ViewBag.TotalClientes = totalClientes;

            return View();
        }
    }
}
