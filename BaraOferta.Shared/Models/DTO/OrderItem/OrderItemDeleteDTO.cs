using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;
using BaraOferta.Shared.Models.DTO.Product;

namespace BaraOferta.Shared.Models.DTO.OrderItem
{
    public class OrderItemDeleteDTO : IDelete
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
