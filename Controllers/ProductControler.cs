using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UnionMarket.Data;
using UnionMarket.DTOs;
using UnionMarket.Models;
using UnionMarket.Models.Entities;
using UnionMarket.Service;
using UnionMarket.Validators;

namespace UnionMarket.Controllers
{
    [ApiController]
    [Route("product")]
    public class ProductControler : ControllerBase
    {
       
        private readonly UnionMarketContext _context;
        private readonly IProductService _productService;

        public ProductControler( UnionMarketContext context,IProductService productService)
        {
           
            _context = context;
            _productService = productService;
        }
       
        [HttpGet("{id}")]
         public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductbyId(string id)
        {
            var x = await _productService.GetByIdAsync(id);
            if (x == null)
            {
                return NotFound();
            }
            return Ok(x);
        }

        //Thêm sản phẩm
        [HttpPost("add")]
        [Authorize(Roles = "SELLER")]
        public async Task<ActionResult<IEnumerable<Product>>> AddProducts([FromBody] Product product)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdStr);
            var x = await _productService.CreateAsync(product,userId);
;         
            return Ok(x);
        }
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "SELLER")]


        public async Task<bool> DeleteProducts(string id)
        {
            var b = await _productService.DeleteAsync(id);
            return b;
        }


        [HttpPost]
        public async Task<ActionResult<PageModelView<Product>>> GetProducts(PageModel page)
        {
            

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null) return NotFound();
            var userId = Guid.Parse(userIdStr);
            var x = await _productService.GetAllProduct(userId,page);
            return Ok(x);
        }


        [HttpPut("update/{id}")]
        [Authorize(Roles = "SELLER")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> UpdateProducts(string id,[FromBody] ProductValidator product)
        {

            var newProduct = new Product
            {
                // Giả sử Product model của bạn có các thuộc tính này
                Name = product.Name,
                Price = product.Price,
                Description = product.Description

                // Sao chép các thuộc tính khác nếu có...
            };
            var x = await _productService.UpdateAsync(id, newProduct);
            if (x != null)
            {
                return Ok(x);
            }
            return NotFound();
            
        }
        [HttpGet("admin")]
        [Authorize(Roles ="SELLER")]
        public async Task<IActionResult> update()
        {
            await _context.SaveChangesAsync();
            return Ok(new { mesagge ="okkkk"});
        }
        
    }
}
