using MyWebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc,
            int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}
