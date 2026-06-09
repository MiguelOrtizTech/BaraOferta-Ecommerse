using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models
{
    public class Payment
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [Column(TypeName ="decimal(18,2)")]
        public decimal Amount { get; set; }
        [Required]
        public DateTime PaidAt { get; set; }
        [Required]
        [StringLength(50)]
        public string Status { get; set; }
        [Required]
        public Guid OrderId { get; set; }
        public virtual Order Order { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }

    }
}
