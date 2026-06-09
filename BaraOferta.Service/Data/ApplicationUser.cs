using BaraOferta.Shared.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BaraOferta.Service.Data
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        [StringLength(150)]
        public string? FullName { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<ShippingAddress> Addresses { get; set; } = new List<ShippingAddress>();
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public bool IsActive { get; set; } = true;
    }
}
