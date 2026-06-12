using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models;
using BarberCRM.Models.ViewModels;

namespace BarberCRM.Controllers
{
    public class RelatoriosController : Controller
    {
        private readonly AppDbContext _context;

        public RelatoriosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Relatorios
        public async Task<IActionResult> Index()
        {
            var viewModel = new RelatorioViewModel();
            try
            {
                var hoje = DateTime.Now.Date;
                var seisMesesAtras = hoje.AddMonths(-6);
                var limite30Dias = hoje.AddDays(-30);

                if (_context == null) return View(viewModel);

                // === Faturamento por mês (últimos 6 meses) ===
                var cortesUltimos6Meses = await _context.Cortes
                    .Where(c => c.DataCorte >= seisMesesAtras)
                    .ToListAsync();
                if (cortesUltimos6Meses == null) cortesUltimos6Meses = new List<Corte>();

                var faturamentoPorMes = new List<FaturamentoMensalViewModel>();
                var cortesPorMes = new List<CortesMensalViewModel>();

                for (int i = 5; i >= 0; i--)
                {
                    var mesRef = hoje.AddMonths(-i);
                    var inicioMes = new DateTime(mesRef.Year, mesRef.Month, 1);
                    var fimMes = inicioMes.AddMonths(1).AddDays(-1);

                    var cortesDoMes = cortesUltimos6Meses
                        .Where(c => c.DataCorte >= inicioMes && c.DataCorte <= fimMes)
                        .ToList();

                    var nomeMes = inicioMes.ToString("MMM/yyyy",
                        new System.Globalization.CultureInfo("pt-BR"));

                    faturamentoPorMes.Add(new FaturamentoMensalViewModel
                    {
                        Mes = nomeMes,
                        Valor = cortesDoMes.Sum(c => (decimal?)c.ValorPago) ?? 0
                    });

                    cortesPorMes.Add(new CortesMensalViewModel
                    {
                        Mes = nomeMes,
                        Quantidade = cortesDoMes.Count
                    });
                }

                // === Top 10 clientes mais fiéis (por quantidade de cortes) ===
                var clientesMaisFieis = await _context.Clientes
                    .Include(c => c.Cortes)
                    .Where(c => c.Cortes.Any())
                    .Select(c => new ClienteRankingViewModel
                    {
                        Nome = c.Nome,
                        Telefone = c.Telefone,
                        TotalCortes = c.Cortes.Count,
                        TotalGasto = c.Cortes.Sum(ct => (decimal?)ct.ValorPago) ?? 0,
                        UltimoCorte = c.Cortes.Max(ct => (DateTime?)ct.DataCorte)
                    })
                    .OrderByDescending(c => c.TotalCortes)
                    .Take(10)
                    .ToListAsync();
                if (clientesMaisFieis == null) clientesMaisFieis = new List<ClienteRankingViewModel>();

                // === Top 10 clientes que mais gastaram ===
                var clientesMaisGastaram = await _context.Clientes
                    .Include(c => c.Cortes)
                    .Where(c => c.Cortes.Any())
                    .Select(c => new ClienteRankingViewModel
                    {
                        Nome = c.Nome,
                        Telefone = c.Telefone,
                        TotalCortes = c.Cortes.Count,
                        TotalGasto = c.Cortes.Sum(ct => (decimal?)ct.ValorPago) ?? 0,
                        UltimoCorte = c.Cortes.Max(ct => (DateTime?)ct.DataCorte)
                    })
                    .OrderByDescending(c => c.TotalGasto)
                    .Take(10)
                    .ToListAsync();
                if (clientesMaisGastaram == null) clientesMaisGastaram = new List<ClienteRankingViewModel>();

                // === Clientes inativos (30+ dias sem cortar) ===
                var todosClientes = await _context.Clientes
                    .Where(c => c.Ativo)
                    .Include(c => c.Cortes)
                    .ToListAsync();
                if (todosClientes == null) todosClientes = new List<Cliente>();

                var clientesInativos = todosClientes
                    .Select(c =>
                    {
                        var ultimoCorte = c.Cortes != null && c.Cortes.Any()
                            ? c.Cortes.Max(ct => (DateTime?)ct.DataCorte)
                            : (DateTime?)null;

                        var diasSemCortar = ultimoCorte.HasValue
                            ? (hoje - ultimoCorte.Value.Date).Days
                            : (hoje - c.DataCadastro.Date).Days;

                        return new { Cliente = c, UltimoCorte = ultimoCorte, DiasSemCortar = diasSemCortar };
                    })
                    .Where(c => c.DiasSemCortar >= 30)
                    .OrderByDescending(c => c.DiasSemCortar)
                    .Select(c => new ClienteRankingViewModel
                    {
                        Nome = c.Cliente.Nome,
                        Telefone = c.Cliente.Telefone,
                        TotalCortes = c.Cliente.Cortes?.Count ?? 0,
                        TotalGasto = c.Cliente.Cortes?.Sum(ct => (decimal?)ct.ValorPago) ?? 0,
                        UltimoCorte = c.UltimoCorte,
                        DiasSemCortar = c.DiasSemCortar
                    })
                    .ToList();

                viewModel.FaturamentoPorMes = faturamentoPorMes;
                viewModel.CortesPorMes = cortesPorMes;
                viewModel.ClientesMaisFieis = clientesMaisFieis;
                viewModel.ClientesMaisGastaram = clientesMaisGastaram;
                viewModel.ClientesInativos = clientesInativos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RELATORIOS ERROR]: {ex.Message} \n {ex.StackTrace}");
                if (ex.InnerException != null) {
                    Console.WriteLine($"[RELATORIOS INNER ERROR]: {ex.InnerException.Message}");
                }
                
                // Garantir listas vazias
                if (viewModel.FaturamentoPorMes == null) viewModel.FaturamentoPorMes = new List<FaturamentoMensalViewModel>();
                if (viewModel.CortesPorMes == null) viewModel.CortesPorMes = new List<CortesMensalViewModel>();
                if (viewModel.ClientesMaisFieis == null) viewModel.ClientesMaisFieis = new List<ClienteRankingViewModel>();
                if (viewModel.ClientesMaisGastaram == null) viewModel.ClientesMaisGastaram = new List<ClienteRankingViewModel>();
                if (viewModel.ClientesInativos == null) viewModel.ClientesInativos = new List<ClienteRankingViewModel>();
            }

            return View(viewModel);
        }
    }
}
