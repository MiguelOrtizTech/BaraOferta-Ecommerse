using System.ComponentModel.DataAnnotations;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models.DTO.Payment
{
    public class PaymentInsertDTO
    {
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public DateTime PaidAt { get; set; }
        [Required]
        public PaymentStatusEnum Status { get; set; }
        [Required]
        public Guid OrderId { get; set; }
    }
}
