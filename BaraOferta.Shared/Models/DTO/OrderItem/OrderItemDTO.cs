using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.Product;

namespace BaraOferta.Shared.Models.DTO.OrderItem
{
    public class OrderItemDTO
    {
        public Guid Id { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public decimal UnitPrice { get; set; }
        [Required]
        public Guid OrderId { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public ProductDTO Product { get; set; }
        public bool IsActive { get; set; }
    }
}
