using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sacracaps.Data;
using sacracaps.Models;
namespace sacracaps.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GorraController : Controller
    {
        private readonly ApplicationDbContext _context;


        public GorraController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: GorraController`

        public async Task<IActionResult> Index()
        {
            return View(await _context.Gorras.ToListAsync());

        }
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Crear(Gorra nuevaGorra)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nuevaGorra);
                await _context.SaveChangesAsync(); 
                return RedirectToAction(nameof(Index));
            }
            return View(nuevaGorra);
        }
        // ---------------------------------------------------
        // EDITAR (GET): Muestra el formulario con los datos cargados
        // ---------------------------------------------------
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var gorra = await _context.Gorras.FindAsync(id);
            if (gorra == null) return NotFound();

            return View(gorra); // Reutilizamos la vista, o creamos una "Editar.cshtml"
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Gorra gorra)
        {
            if (id != gorra.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(gorra);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gorra);
        }

        
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null) return NotFound();

            var gorra = await _context.Gorras.FirstOrDefaultAsync(m => m.Id == id);
            if (gorra == null) return NotFound();

            return View(gorra);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var gorra = await _context.Gorras.FindAsync(id);
            if (gorra != null)
            {
                _context.Gorras.Remove(gorra);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
