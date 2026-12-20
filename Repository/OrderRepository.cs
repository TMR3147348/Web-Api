using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class OrderRepository:IOrderRepository
    {
        JewlaryShopContext db;

        public OrderRepository(JewlaryShopContext db)
        {
            this.db = db;
        }
        public async Task<Order> CreateOrder(Order order)
        {
            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();
            return await db.Orders
                .Include(o => o.OrderItems)
                     .ThenInclude(i => i.Product)
                .FirstAsync(o => o.Id == order.Id);
        }

        
    }
}
