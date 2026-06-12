using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models.ViewModels;
using BarberCRM.Models;
using System;

namespace BarberCRM.Controllers
{
    public class CampanhasController : Controller
    {
        private readonly AppDbContext _context;

        public CampanhasController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var campanhas = await _context.Campanhas.ToListAsync();
            var clientes = await _context.Clientes.Include(c => c.Cortes).Where(c => c.Ativo).ToListAsync();
            
            var list = campanhas.Select(c => {
                int publicoAlvo = 0;
                var hoje = DateTime.Now;
                
                if (c.Tipo == "15d")
                {
                    publicoAlvo = clientes.Count(cl => cl.DiasDesdeUltimoCorte >= 15 && cl.DiasDesdeUltimoCorte < 30);
                }
                else if (c.Tipo == "30d")
                {
                    publicoAlvo = clientes.Count(cl => cl.DiasDesdeUltimoCorte >= 30);
                }
                else if (c.Tipo == "VIP")
                {
                    publicoAlvo = clientes.Count(cl => cl.NivelVip == "Ouro" || cl.NivelVip == "Diamante");
                }
                else if (c.Tipo == "Aniversariante")
                {
                    publicoAlvo = clientes.Count(cl => cl.DataNascimento.HasValue && cl.DataNascimento.Value.Month == hoje.Month);
                }

                return new CampanhaCardViewModel
                {
                    CampanhaId = c.Id,
                    Nome = c.Nome,
                    Tipo = c.Tipo,
                    PublicoAlvo = publicoAlvo,
                    Template = c.TemplateMensagem
                };
            }).ToList();

            return View(list);
        }
    }
}
