using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T2_Condori_Bruce.Data;
using T2_Condori_Bruce.Models;

namespace T2_Condori_Bruce.Controllers
{
    public class DistribuidorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DistribuidorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listado = await _context.Distribuidor.ToListAsync();
            return View(listado);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Distribuidor distribuidor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(distribuidor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(distribuidor);
        }

        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();
            var distribuidor = await _context.Distribuidor.FindAsync(id);
            if (distribuidor == null) return NotFound();
            return View(distribuidor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Distribuidor distribuidor)
        {
            if (id != distribuidor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(distribuidor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(distribuidor);
        }

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null) return NotFound();
            var distribuidor = await _context.Distribuidor.FirstOrDefaultAsync(m => m.Id == id);
            if (distribuidor == null) return NotFound();
            return View(distribuidor);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var distribuidor = await _context.Distribuidor.FindAsync(id);
            if (distribuidor != null)
            {
                _context.Distribuidor.Remove(distribuidor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Nacionales()
        {
            return View();
        }

        public IActionResult Globales()
        {
            return View();
        }

        public IActionResult Estadisticas()
        {
            return View();
        }
    }

}