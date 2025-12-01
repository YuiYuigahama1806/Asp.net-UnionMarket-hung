using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnionMarket.Models;
using UnionMarket.Models.Entities;
namespace UnionMarket.Data.Repositories
{

    public interface IProductRepository
    {
        Task<PageModelView<Product>> GetAllAsync(Guid userId, PageModel page);
        Task<Product?> GetDetailAsync(string id);
        Task<Product> AddProductAsync(Product x, Guid userid);
        Task<Product?> UpdateProductAsync(string id, Product x);
        Task<bool> DeleteProductAsync(string id);

    }

    public class ProductRepository : IProductRepository
    {
        private readonly UnionMarketContext _context;
      

        public ProductRepository(UnionMarketContext context) { 
            _context = context;
        
        }
        public async Task<Product> AddProductAsync(Product product , Guid userid)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            // Lấy shop của user
            var shop = await _context.Shops
                .FirstOrDefaultAsync(s => s.UserId == userid);

            if (shop == null)
                throw new Exception("User chưa có shop, không thể thêm sản phẩm");

            // Gán shop cho sản phẩm
            product.Id = Guid.NewGuid();      // nếu db không tự sinh
            product.ShopId = shop.Id;         // bắt buộc
            product.CreatedAt = DateTime.Now; // nếu có field này

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;

        }

        public async Task<bool> DeleteProductAsync(string id)
        {
            var guid = Guid.Parse(id);
            var x = await _context.Products.FindAsync(guid);
            if (x == null)
            {
                return false;
            }

            // 3. Nếu tìm thấy, đánh dấu để xóa
            _context.Products.Remove(x);

            // 4. Lưu thay đổi vào database (thực hiện xóa)
            await _context.SaveChangesAsync();

            // 5. Trả về response 204 No Content - đây là response chuẩn cho một
            //    yêu cầu DELETE thành công mà không cần trả về dữ liệu gì.
            return true;
        }

        public async Task<PageModelView<Product>> GetAllAsync(Guid userId, PageModel page)
        {
            var shop = await _context.Shops
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (shop == null)
                return new PageModelView<Product>
                {
                    Data = new List<Product>(),
                    TotalRecords = 0,
                    Page = page.Page,
                    PageSize = page.PageSize,
                    TotalPages = 0
                };

            // Query gốc
            var query = _context.Products
                .Where(p => p.ShopId == shop.Id);

            // Tổng số bản ghi
            var totalRecords = await query.CountAsync();

            // Dữ liệu của trang hiện tại
            var products = await query
                .Skip((page.Page - 1) * page.PageSize)
                .Take(page.PageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / page.PageSize);

            return new PageModelView<Product>
            {
                Data = products,
                TotalRecords = totalRecords,
                Page = page.Page,
                PageSize = page.PageSize,
                TotalPages = totalPages
            };
        }


        public async Task<Product?> GetDetailAsync(string id)
        {
            var guid = Guid.Parse(id);
            return await _context.Products.FindAsync(guid);
            
        }

        public async Task<Product?> UpdateProductAsync(string id, Product x)
        {
            var guid = Guid.Parse(id);
            var productToUpdate = await _context.Products.FindAsync(guid);
            if (productToUpdate == null)
            {
                return null;
            }
            productToUpdate.Name = x.Name;
            productToUpdate.Price = x.Price;
            productToUpdate.Description = x.Description;
            _context.Entry(productToUpdate).State = EntityState.Modified;

            try
            {
                // 4. Lưu các thay đổi vào CSDL
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Guid.TryParse(id, out Guid productId))
                    throw new Exception("Id không đúng định dạng Guid");

                if (!_context.Products.Any(e => e.Id == productId))
                    return null;
            }
            return productToUpdate;
        }
    }
}
