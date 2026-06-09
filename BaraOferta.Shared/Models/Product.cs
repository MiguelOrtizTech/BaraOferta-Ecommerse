
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models
{
    public class Product : IDeleteWithRowVersion
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [StringLength(150)]
        public string Name { get; set; }
        [Required]
        [StringLength (500)]
        public string Description { get; set; }
        [Required]
        [Column(TypeName ="decimal(18,2)")]
        [Range(0,100000)]
        public decimal Price { get; set; }
        [Required]
        [Range(0,10000)]
        public int Stock { get; set; }
        [Required]
        public string ImageUrl { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        [Timestamp]
        public byte[] RowVersion { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
