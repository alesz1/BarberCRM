using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Data;
using BarberCRM.Models;

namespace BarberCRM.Controllers
{
    public class CortesController : Controller
    {
        private readonly AppDbContext _context;

        public CortesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cortes
        public async Task<IActionResult> Index()
        {
            var cortes = await _context.Cortes
                .Include(c => c.Cliente)
                .Include(c => c.Servico)
                .Include(c => c.Barbeiro)
                .OrderByDescending(c => c.DataCorte)
                .ToListAsync();

            return View(cortes);
        }

        // GET: Cortes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var corte = await _context.Cortes
                .Include(c => c.Cliente)
                .Include(c => c.Servico)
                .Include(c => c.Barbeiro)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (corte == null)
                return NotFound();

            return View(corte);
        }

        // GET: Cortes/Create
        public async Task<IActionResult> Create()
        {
            await PopularDropdowns();
            return View();
        }

        // POST: Cortes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteId,DataCorte,ServicoId,ValorPago,BarbeiroId,Observacoes")] Corte corte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(corte);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Corte registrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            await PopularDropdowns(corte);
            return View(corte);
        }

        // GET: Cortes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var corte = await _context.Cortes.FindAsync(id);
            if (corte == null)
                return NotFound();

            await PopularDropdowns(corte);
            return View(corte);
        }

        // POST: Cortes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClienteId,DataCorte,ServicoId,ValorPago,BarbeiroId,Observacoes")] Corte corte)
        {
            if (id != corte.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(corte);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Corte atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CorteExists(corte.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopularDropdowns(corte);
            return View(corte);
        }

        // GET: Cortes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var corte = await _context.Cortes
                .Include(c => c.Cliente)
                .Include(c => c.Servico)
                .Include(c => c.Barbeiro)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (corte == null)
                return NotFound();

            return View(corte);
        }

        // POST: Cortes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var corte = await _context.Cortes.FindAsync(id);
            if (corte != null)
            {
                _context.Cortes.Remove(corte);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Corte excluído com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CorteExists(int id)
        {
            return _context.Cortes.Any(e => e.Id == id);
        }

        private async Task PopularDropdowns(Corte? corte = null)
        {
            var clientes = await _context.Clientes
                .Where(c => c.Ativo)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            var servicos = await _context.Servicos
                .Where(s => s.Ativo)
                .OrderBy(s => s.Nome)
                .ToListAsync();

            var barbeiros = await _context.Barbeiros
                .Where(b => b.Ativo)
                .OrderBy(b => b.Nome)
                .ToListAsync();

            ViewBag.Clientes = new SelectList(clientes, "Id", "Nome", corte?.ClienteId);
            ViewBag.Servicos = new SelectList(servicos, "Id", "Nome", corte?.ServicoId);
            ViewBag.Barbeiros = new SelectList(barbeiros, "Id", "Nome", corte?.BarbeiroId);
            ViewBag.ServicosLista = servicos;
        }
    }
}
