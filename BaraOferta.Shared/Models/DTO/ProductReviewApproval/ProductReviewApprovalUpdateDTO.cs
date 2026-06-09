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
    public class ProductReviewApprovalUpdateDTO
    {
        public Guid Id { get; set; }
        public ProductReviewStatusEnum Status { get; set; }
    }
}
