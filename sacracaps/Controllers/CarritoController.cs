using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sacracaps.Data;
using sacracaps.Models;
using sacracaps.Util;
namespace sacracaps.Controllers
{
    [Authorize]
    public class CarritoController : Controller

    {
        private readonly ApplicationDbContext _context;

        public CarritoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CarritoController

        public IActionResult Index()
        {
            return View(HttpContext.Session.GetObject<List<Carrito>>("Carrito") ?? new List<Carrito>());
        }

        public async Task<IActionResult> Agregar(int id, string origen = null)
        {
            var gorra = await _context.Gorras.FindAsync(id);
            if (gorra == null) return NotFound();

            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito") ?? new List<Carrito>();
            var itemExistente = carrito.FirstOrDefault(c => c.Producto.Id == id);

            int cantidadEnCarrito = itemExistente != null ? itemExistente.Cantidad : 0;

            if (cantidadEnCarrito + 1 > gorra.Stock)
            {
                TempData["Error"] = $"¡Solo quedan {gorra.Stock} unidades de esta gorra!";

                if (origen == "Home") return RedirectToAction("Index", "Home");
                return RedirectToAction(nameof(Index));
            }

            if (itemExistente != null)
            {
                itemExistente.Cantidad++;
            }
            else
            {
                carrito.Add(new Carrito { Producto = gorra, Cantidad = 1 });
            }
            HttpContext.Session.SetObject("Carrito", carrito);

            if (origen == "Home") return RedirectToAction("Index", "Home");
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Eliminar(int id)
        {
            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito");
            if (carrito != null)
            {
                var item = carrito.FirstOrDefault(c => c.Producto.Id == id);
                if (item != null)
                {
                    carrito.Remove(item);
                    HttpContext.Session.SetObject("Carrito", carrito);
                }
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> ComprarAhora(int id)
        {
            var gorra = await _context.Gorras.FindAsync(id);
            if (gorra == null) return NotFound();

            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito") ?? new List<Carrito>();
            var itemExistente = carrito.FirstOrDefault(c => c.Producto.Id == id);

            int cantidadEnCarrito = itemExistente != null ? itemExistente.Cantidad : 0;
            if (cantidadEnCarrito + 1 > gorra.Stock)
            {
                TempData["Error"] = $"¡Solo quedan {gorra.Stock} unidades, no puedes comprar más!";
                return RedirectToAction("Index", "Home");
            }
            if (itemExistente != null)
            {
                itemExistente.Cantidad++;
            }
            else
            {
                carrito.Add(new Carrito { Producto = gorra, Cantidad = 1 });
            }

            HttpContext.Session.SetObject("Carrito", carrito);
            return RedirectToAction("Pagar", "Compra");
        }
        public IActionResult Aumentar(int id)
        {
            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito");
            var item = carrito?.FirstOrDefault(c => c.Producto.Id == id);

            if (carrito != null && item != null)
            {
                item.Cantidad++;
                HttpContext.Session.SetObject("Carrito", carrito);
            }

            return RedirectToAction("Index");
        }
        public IActionResult Disminuir(int id)
        {
            var carrito = HttpContext.Session.GetObject<List<Carrito>>("Carrito");
            var item = carrito?.FirstOrDefault(c => c.Producto.Id == id);

            if (carrito != null && item != null)
            {
                if (item.Cantidad > 1)
                {
                    item.Cantidad--;
                }
                else
                {
                    carrito.Remove(item);
                }
                HttpContext.Session.SetObject("Carrito", carrito);
            }

            return RedirectToAction("Index");
        }
    }

}
