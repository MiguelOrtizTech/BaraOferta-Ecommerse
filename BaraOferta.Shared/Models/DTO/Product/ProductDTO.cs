using System.ComponentModel.DataAnnotations;
using BaraOferta.Shared.Models.DTO.Category;

namespace BaraOferta.Shared.Models.DTO.Product
{
    public class ProductDTO
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [StringLength(450)]
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Stock { get; set; }
        [Required]
        [Url]
        public string ImageUrl { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
        public CategoryDTO CategoryDTO { get; set; }
        public byte[] RowVersion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
