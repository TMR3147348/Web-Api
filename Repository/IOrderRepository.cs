using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Models;

namespace Repository
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrder(Order order);
    }
}
