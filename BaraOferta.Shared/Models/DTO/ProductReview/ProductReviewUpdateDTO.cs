using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.Enums;

namespace BaraOferta.Shared.Models.DTO.ProductReview
{
    public class ProductReviewUpdateDTO
    {
        public Guid Id { get; set; }
        [Required]
        [Range(1,5)]
        public int Rating { get; set; }
        [Required]
        [StringLength(250)]
        public string Comment { get; set; }
    }
}
