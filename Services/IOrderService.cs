using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyWebApi.Models;

namespace Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrder(Order order);
    }
}
