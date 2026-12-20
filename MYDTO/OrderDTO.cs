using System;
using System.Collections.Generic;
using System.Text;

namespace MYDTO
{
   
        // public record OrderDTO(int Id, int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemResponseDTO> OrderItems);
        public record OrderDTO(int Id, int UserId, DateOnly? OrderDate, decimal TotalSum, ICollection<OrderItemResponseDTO> OrderItems);
        public record OrderRequestDTO(int UserId, decimal TotalSum, ICollection<OrderItemRequestDTO> OrderItems);
    
}
