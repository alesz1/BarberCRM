using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models;

namespace BarberCRM.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly BarberCRM.Services.ITenantProvider _tenantProvider;
        private const int TamanhoPagina = 20;

        public ClientesController(AppDbContext context, BarberCRM.Services.ITenantProvider tenantProvider)
        {
            _context = context;
            _tenantProvider = tenantProvider;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = TamanhoPagina;
            var query = _context.Clientes.Include(c => c.Cortes).Where(c => c.Ativo);
            var total = await query.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.CurrentPage = page;
            var clientes = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Cortes)
                    .ThenInclude(ct => ct.Servico)
                .Include(c => c.Cortes)
                    .ThenInclude(ct => ct.Barbeiro)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Telefone,DataNascimento,Observacoes,Ativo")] Cliente cliente)
        {
            try 
            {
                // Remove validação de propriedades que não vêm do form (para não impedir ModelState.IsValid)
                ModelState.Remove("Empresa");

                if (ModelState.IsValid)
                {
                    int empresaId = 0;
                    
                    try 
                    {
                        // Fallback temporário para propriedades que o ITenantProvider não possui
                        // Pega do HttpContext ou banco
                    } catch {}

                    if (empresaId == 0)
                    {
                        var primeiraEmpresa = await _context.Empresas.FirstOrDefaultAsync();
                        if (primeiraEmpresa != null)
                        {
                            empresaId = primeiraEmpresa.Id;
                        }
                        else
                        {
                            var demoEmpresa = new Empresa { Nome = "Empresa Demo" }; // Removido Subdominio
                            _context.Empresas.Add(demoEmpresa);
                            await _context.SaveChangesAsync();
                            empresaId = demoEmpresa.Id;
                        }
                    }

                    cliente.EmpresaId = empresaId;
                    cliente.DataCadastro = DateTime.Now;
                    
                    if (cliente.Observacoes == null) cliente.Observacoes = string.Empty;

                    _context.Add(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Cliente cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    Console.WriteLine("[CLIENTE CREATE VALIDATION ERRORS]: " + string.Join(", ", errors));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENTE CREATE ERROR]: {ex.Message} \n {ex.StackTrace}");
                ModelState.AddModelError("", "Ocorreu um erro interno ao salvar o cliente.");
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Telefone,DataNascimento,Observacoes,DataCadastro,Ativo")] Cliente cliente)
        {
            if (id != cliente.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Cliente atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Cortes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Cliente excluído com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}
