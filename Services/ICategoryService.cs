using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using Entity.Models;

namespace Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetCategories();
    }
}
