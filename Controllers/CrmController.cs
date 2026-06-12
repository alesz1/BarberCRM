using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models.ViewModels;

namespace BarberCRM.Controllers
{
    public class CrmController : Controller
    {
        private readonly AppDbContext _context;
        public CrmController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.Include(c => c.Cortes).Where(c => c.Ativo && c.Cortes.Any()).ToListAsync();
            var list = clientes.Select(c => {
                double prob = c.StatusRisco == "Verde" ? 90 : c.StatusRisco == "Amarelo" ? 50 : 15;
                var tel = new string((c.Telefone ?? string.Empty).Where(char.IsDigit).ToArray());
                return new CrmRiscoViewModel {
                    ClienteId = c.Id, Nome = c.Nome, NomeCliente = c.Nome, Telefone = tel,
                    NivelVip = c.NivelVip, UltimoCorte = c.UltimoCorte,
                    FrequenciaMedia = (int)Math.Round(c.FrequenciaMediaDias),
                    FrequenciaMediaDias = (int)Math.Round(c.FrequenciaMediaDias),
                    DiasSemCortar = c.DiasDesdeUltimoCorte,
                    StatusRisco = c.StatusRisco,
                    ProbabilidadeRetorno = prob,
                    LinkWhatsApp = $"https://wa.me/55{tel}?text={Uri.EscapeDataString($"Olá {c.Nome.Split(' ')[0]}, notamos que faz {c.DiasDesdeUltimoCorte} dias desde seu último corte. Bora agendar?")}"
                };
            }).OrderBy(c => c.ProbabilidadeRetorno).ToList();
            
            return View(list);
        }
    }
}
