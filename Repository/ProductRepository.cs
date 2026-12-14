using Entity;
using Microsoft.EntityFrameworkCore;
using MyWebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        JewlaryShopContext db;

        public ProductRepository(JewlaryShopContext db)
        {
            this.db = db;
        }

        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc,
            int? minPrice, int? maxPrice, int?[] categoryIds)

        { 

                var query = db.Products.Where(product =>
                (desc == null ? (true) : (product.Description.Contains(desc)))
                && ((minPrice == null) ? (true) : (product.price >= minPrice))
                && ((maxPrice == null) ? (true) : (product.price <= maxPrice))
                && ((categoryIds == null || categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
                .OrderBy(product => product.price);

                Console.WriteLine(query.ToQueryString());
                List<Product> products = await query.Include(product => product.Category)
                    .Skip((position - 1) * skip).Take(skip).ToListAsync();
                var total = await query.CountAsync();
                return (products, total);
        }

       
    }
}
