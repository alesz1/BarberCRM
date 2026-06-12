using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Models;
using BarberCRM.Models.ViewModels;
using BarberCRM.Data;

namespace BarberCRM.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoje = DateTime.Now.Date;
            var inicioSemana = hoje.AddDays(-(int)hoje.DayOfWeek);
            var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);

            var model = new DashboardExecutivoViewModel();
            model.ClientesAtivos = await _context.Clientes.CountAsync(c => c.Ativo);
            model.ClientesInativos = await _context.Clientes.CountAsync(c => !c.Ativo);

            var clientesScore = await _context.Clientes.Include(c => c.Cortes).ToListAsync(); 

            model.ClientesVIP = clientesScore.Count(c => c.NivelVip == "Ouro" || c.NivelVip == "Diamante");

            model.FaturamentoDiario = await _context.Cortes.Where(c => c.DataCorte.Date == hoje).SumAsync(c => c.ValorPago);
            model.FaturamentoSemanal = await _context.Cortes.Where(c => c.DataCorte.Date >= inicioSemana && c.DataCorte.Date <= hoje).SumAsync(c => c.ValorPago);
            model.FaturamentoMensal = await _context.Cortes.Where(c => c.DataCorte.Date >= inicioMes && c.DataCorte.Date <= hoje).SumAsync(c => c.ValorPago);
            
            var ticketAvg = await _context.Cortes.AverageAsync(c => (decimal?)c.ValorPago);
            model.TicketMedio = ticketAvg ?? 0;

            var ultimos45Dias = hoje.AddDays(-45);
            var clientesRetornaram = clientesScore.Count(c => c.Cortes.Count > 1 && c.Cortes.Any(cort => cort.DataCorte >= ultimos45Dias));
            var totalClientes = clientesScore.Count;
            model.TaxaRetorno = totalClientes > 0 ? (double)clientesRetornaram / totalClientes * 100 : 0;
            model.ScoreMedio = clientesScore.Any() ? (int)clientesScore.Average(c => c.ScoreComercial) : 0;

            var ultimos6Meses = Enumerable.Range(0, 6)
                .Select(i => hoje.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();

            foreach (var mes in ultimos6Meses)
            {
                var inicioMesAtual = new DateTime(mes.Year, mes.Month, 1);
                var fimMesAtual = inicioMesAtual.AddMonths(1).AddDays(-1);
                var faturamento = await _context.Cortes.Where(c => c.DataCorte.Date >= inicioMesAtual && c.DataCorte.Date <= fimMesAtual).SumAsync(c => c.ValorPago);
                
                model.GraficoMensal.Add(new GraficoFaturamento
                {
                    Label = mes.ToString("MMM/yy"),
                    Valor = faturamento
                });
            }

            return View(model);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
