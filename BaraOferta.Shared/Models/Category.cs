using System.ComponentModel.DataAnnotations;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models
{
    public class Category: IDelete
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public bool IsActive { get; set; } = true;


    }
}
