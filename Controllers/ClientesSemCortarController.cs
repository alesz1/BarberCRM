using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models.ViewModels;

namespace BarberCRM.Controllers
{
    public class ClientesSemCortarController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesSemCortarController(AppDbContext context)
        {
            _context = context;
        }

        // GET: ClientesSemCortar?dias=30
        public async Task<IActionResult> Index(int dias = 30)
        {
            var hoje = DateTime.Now.Date;

            // Buscar todos os clientes ativos com seus cortes
            var clientesAtivos = await _context.Clientes
                .Where(c => c.Ativo)
                .Include(c => c.Cortes)
                .ToListAsync();

            // Calcular dias desde último corte para cada cliente
            var clientesComDias = clientesAtivos.Select(c =>
            {
                var ultimoCorte = c.Cortes.Any()
                    ? c.Cortes.Max(ct => ct.DataCorte)
                    : (DateTime?)null;

                var diasSemCortar = ultimoCorte.HasValue
                    ? (hoje - ultimoCorte.Value.Date).Days
                    : (hoje - c.DataCadastro.Date).Days;

                return new
                {
                    Cliente = c,
                    UltimoCorte = ultimoCorte,
                    DiasSemCortar = diasSemCortar,
                    TotalCortes = c.Cortes.Count,
                    TotalGasto = c.Cortes.Sum(ct => ct.ValorPago)
                };
            }).ToList();

            // Contadores para as abas de filtro
            var totalClientes15Dias = clientesComDias.Count(c => c.DiasSemCortar >= 15);
            var totalClientes30Dias = clientesComDias.Count(c => c.DiasSemCortar >= 30);
            var totalClientes45Dias = clientesComDias.Count(c => c.DiasSemCortar >= 45);
            var totalClientes60Dias = clientesComDias.Count(c => c.DiasSemCortar >= 60);

            // Filtrar pelo parâmetro de dias
            var clientesFiltrados = clientesComDias
                .Where(c => c.DiasSemCortar >= dias)
                .OrderByDescending(c => c.DiasSemCortar)
                .Select(c =>
                {
                    var primeiroNome = c.Cliente.Nome.Split(' ')[0];
                    var mensagem = $"Fala {primeiroNome}, tudo certo? Já faz {c.DiasSemCortar} dias desde seu último corte. Bora renovar o visual essa semana?";
                    var telefoneLimpo = new string(c.Cliente.Telefone.Where(char.IsDigit).ToArray());
                    var linkWhatsApp = $"https://wa.me/55{telefoneLimpo}?text={Uri.EscapeDataString(mensagem)}";

                    return new ClienteSemCortarViewModel
                    {
                        ClienteId = c.Cliente.Id,
                        Nome = c.Cliente.Nome,
                        Telefone = c.Cliente.Telefone,
                        UltimoCorte = c.UltimoCorte,
                        DiasDesdeUltimoCorte = c.DiasSemCortar,
                        DiasSemCortar = c.DiasSemCortar,
                        TotalCortes = c.TotalCortes,
                        TotalGasto = c.TotalGasto,
                        MensagemWhatsApp = mensagem,
                        LinkWhatsApp = linkWhatsApp
                    };
                })
                .ToList();

            var viewModel = new ClientesSemCortarListViewModel
            {
                FiltroAtual = dias,
                Clientes = clientesFiltrados,
                TotalClientes15Dias = totalClientes15Dias,
                TotalClientes30Dias = totalClientes30Dias,
                TotalClientes45Dias = totalClientes45Dias,
                TotalClientes60Dias = totalClientes60Dias
            };

            return View(viewModel);
        }
    }
}
