using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        [StringLength(50)]
        public string Status { get; set; }
        [Required]
        public string UserId { get; set; }
        public Guid? ShippingAddressId { get; set; }
        public virtual ShippingAddress ShippingAddress { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public virtual Payment Payment { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
