using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnionMarket.Data;
using UnionMarket.Models.Entities;

namespace UnionMarket.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportProductController : ControllerBase
    {
        private readonly UnionMarketContext _context;
        public ExportProductController(UnionMarketContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExportProduct>>> Get()
        {
            return await _context.ExportProducts.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<ExportProduct>> Post(ExportProduct product)
        {
            _context.ExportProducts.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }
    }
}
