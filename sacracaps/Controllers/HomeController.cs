using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sacracaps.Data;
using sacracaps.Models;

namespace sacracaps.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Gorras.ToListAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult ClienteApi()
    {
        return View();
    }
    public async Task<IActionResult> Detalle(int id)
{
    var gorra = await _context.Gorras.FindAsync(id);
    if (gorra == null) return NotFound();
    return View(gorra);
}
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
