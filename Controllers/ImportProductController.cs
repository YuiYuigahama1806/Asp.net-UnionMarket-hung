using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;      // <<< BẮT BUỘC PHẢI CÓ
using UnionMarket.Data;
using UnionMarket.Models.Entities;

namespace UnionMarket.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportProductController : ControllerBase
    {
        private readonly UnionMarketContext _context;

        public ImportProductController(UnionMarketContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.ImportProducts
                .OrderByDescending(x => x.Created)
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Import_Product model)
        {
            model.Id = Guid.NewGuid();
            model.Created = DateTime.Now;

            _context.ImportProducts.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }
    }
}
