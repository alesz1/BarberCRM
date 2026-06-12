using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models.ViewModels;

namespace BarberCRM.Controllers
{
    public class FidelidadeController : Controller
    {
        private readonly AppDbContext _context;

        public FidelidadeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes
                .Include(c => c.Cortes)
                .Where(c => c.Ativo)
                .ToListAsync();

            var ranking = clientes
                .OrderByDescending(c => c.PontosFidelidade)
                .Select((c, index) => new RankingFidelidadeViewModel
                {
                    Posicao = index + 1,
                    Nome = c.Nome,
                    NomeCliente = c.Nome,
                    NivelVip = c.NivelVip,
                    PontosTotais = c.PontosFidelidade,
                    Pontos = c.PontosFidelidade,
                    CortesTotais = c.TotalCortes,
                    PercentualProximoNivel = 50.0 // Placeholder
                })
                .ToList();

            return View(ranking);
        }
    }
}
