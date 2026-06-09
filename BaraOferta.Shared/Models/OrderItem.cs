using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models
{
    public class OrderItem : IDelete
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        [Required]
        public Guid OrderId { get; set; }
        [NotMapped]
        public decimal TotalPrice => UnitPrice * Quantity;
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
