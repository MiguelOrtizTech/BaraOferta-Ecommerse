using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models
{
    public class ProductReview:IDelete
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } 
        [Required]
        [StringLength(250)]
        public string Comment { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; }
        [Required]
        public string UserId { get; set; }
        [Required]
        public ProductReviewStatusEnum Status { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
