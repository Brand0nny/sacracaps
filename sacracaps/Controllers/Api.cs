using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sacracaps.Data;
using sacracaps.Models;

namespace sacracaps.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class GorrasApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GorrasApiController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Gorra>>> GetGorras()
        {
            return await _context.Gorras.ToListAsync();
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<Gorra>> GetGorra(int id)
        {
            var gorra = await _context.Gorras.FindAsync(id);

            if (gorra == null)
            {
                return NotFound();
            }

            return gorra;
        }
    }
}