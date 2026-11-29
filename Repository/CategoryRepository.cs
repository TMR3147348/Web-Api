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
    public class CategoryRepository : ICategoryRepository
    {

        JewlaryShopContext db;

        public CategoryRepository(JewlaryShopContext db)
        {
            this.db = db;
        }

        public async Task<List<Category>> GetCategories()
        {
            return await db.Categories.ToListAsync();
        }

        
    }
}
