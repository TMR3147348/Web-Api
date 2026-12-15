using System;
using System.Collections.Generic;
using System.Text;

namespace MYDTO
{
   

        public record OrderItemResponseDTO(string ProductName, int Quantity);
        public record OrderItemRequestDTO(int ProductId, int Quantity);
    
}
