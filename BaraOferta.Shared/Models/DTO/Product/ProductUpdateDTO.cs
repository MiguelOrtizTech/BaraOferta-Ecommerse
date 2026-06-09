using System.ComponentModel.DataAnnotations;

namespace BaraOferta.Shared.Models.DTO.Product
{
    public class ProductUpdateDTO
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
        public byte[] RowVersion { get; set; }
    }
}
