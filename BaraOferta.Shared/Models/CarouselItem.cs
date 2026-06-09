using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models
{
    public class CarouselItem :IDelete
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [Url]
        public string ImageUrl { get; set; }
        [StringLength(50)]
        public string? Title { get; set; }      
        [StringLength(100)]
        public string? Description { get; set; }
        [Url]
        public string? LinkUrl { get; set; }
        [Range(1,20)]
        public int Order { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
