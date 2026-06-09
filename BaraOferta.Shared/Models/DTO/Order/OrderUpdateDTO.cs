using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models.DTO.Order
{
    public class OrderUpdateDTO
    {
        public Guid Id { get; set; }
        [Required]
        public OrderStatusEnum Status { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
