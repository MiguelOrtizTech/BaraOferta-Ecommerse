using System.ComponentModel.DataAnnotations;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models.DTO.Payment
{
    public class PaymentUpdateDTO
    {
        public Guid Id { get; set; }
        [Required]
        public PaymentStatusEnum Status { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
