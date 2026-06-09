using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.ApplicationUser;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Product;

namespace BaraOferta.Shared.Models.DTO.ProductReviewApproval
{
    public class ProductReviewApprovalDTO
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid ProductId { get; set; }
        public ProductDTO Product { get; set; }
        public ProductReviewStatusEnum Status { get; set; }
        public string UserId { get; set; }
        public virtual ApplicationUserDTO User { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
