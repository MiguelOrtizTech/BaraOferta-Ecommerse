using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models.DTO.Carousel
{
    public class CarouselItemInsertDTO
    {
        [Required]
        [Url]
        public string ImageUrl { get; set; }
        [StringLength(100)]
        [Required]
        public string? Title { get; set; }
        [StringLength(450)]
        [Required]
        public string? Description { get; set; }
        [Url]
        public string? LinkUrl { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
