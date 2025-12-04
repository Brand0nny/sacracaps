using Microsoft.AspNetCore.Mvc;
using sacracaps.Data;
using sacracaps.Models;
using sacracaps.Util;

namespace sacracaps.Controllers
{
    public class CompraController : Controller
    {
        private readonly ApplicationDbContext _context;
        // GET: CompraController

        public CompraController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Pagar()
        {
            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito");
            if (carrito == null || carrito.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(carrito);
        }

        [HttpPost]
        public async Task<IActionResult> Procesar() 
        {
            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito");

            foreach (var item in carrito)
            {
                var gorraBD = await _context.Gorras.FindAsync(item.Producto.Id);
                if (gorraBD != null)
                {
                    gorraBD.Stock -= item.Cantidad; 
                    _context.Update(gorraBD);
                }
            }
            await _context.SaveChangesAsync(); 

            // 3. Limpiar y terminar
            HttpContext.Session.Remove("Carrito");
            return RedirectToAction("Exito");
        }

        public IActionResult Exito()
        {
            return View();
        }

    }
}
