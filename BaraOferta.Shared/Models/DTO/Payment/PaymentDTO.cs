using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Models.DTO.Enums;
using System.ComponentModel.DataAnnotations;


namespace BaraOferta.Shared.Models.DTO.Payment
{
    public class PaymentDTO
    {
        public Guid Id { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public DateTime PaidAt { get; set; }
        [Required]
        public PaymentStatusEnum Status { get; set; }
        [Required]
        public Guid OrderId { get; set; }
        public OrderDTO Order { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
