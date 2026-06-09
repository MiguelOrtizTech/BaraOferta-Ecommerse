using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models.DTO.Order
{
    public class OrderInsertDTO
    {
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public OrderStatusEnum Status { get; set; }
        [Required]
        public string UserId { get; set; }
        public Guid ShippingAddressId { get; set; }
    }
}
