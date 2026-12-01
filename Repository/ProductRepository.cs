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
            int?[] categoryIds)

        { 

                var query = db.Products.Where(product =>
                (desc == null ? (true) : (product.Description.Contains(desc)))
                //Where do minPrice and maxPrice come from? They are not declared in this method, so the project does not build
                && ((minPrice == null) ? (true) : (product.Price >= minPrice))
                && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
                && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
                .OrderBy(product => product.Price);

                Console.WriteLine(query.ToQueryString());
                List<Product> products = await query.Skip((position - 1) * skip)
                    .Take(skip).Include(product => product.Category).ToListAsync();
                var total = await query.CountAsync();
                return (products, total);
        }

       
    }
}
