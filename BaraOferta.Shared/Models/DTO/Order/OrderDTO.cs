using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.ApplicationUser;


namespace BaraOferta.Shared.Models.DTO.Order
{
    public class OrderDTO
    {
        public Guid Id { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public OrderStatusEnum Status { get; set; }
        [Required]
        public string UserId { get; set; }
        public ApplicationUserDTO User { get; set; }
        public Guid ShippingAddressId { get; set; }
        public ShippingAddressDTO ShippingAddress { get; set; }
        public PaymentDTO Payment { get; set; }
        public ICollection<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
        public byte[] RowVersion { get; set; }
    }

}
