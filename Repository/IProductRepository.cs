using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using MyWebApi.Models;

namespace Repository
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc,
            int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}
//Task<(List<Product> Items, int TotalCount)>
//public async Task<(List<Product> Items, int TotalCount)> getProducts(int position, int skip, string? desc
//int?[] categoryIds)