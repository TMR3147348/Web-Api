using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyWebApi.Models;

namespace Services
{
    public class CategoryService:ICategoryService
    {
        ICategoryRepository categoryrepository;
        public CategoryService(ICategoryRepository categoryrepository)
        {
            this.categoryrepository = categoryrepository                            ;
        }



        public async Task<List<Category>> GetCategories()
        {
            return await categoryrepository.GetCategories();
        }

       
    }
}
