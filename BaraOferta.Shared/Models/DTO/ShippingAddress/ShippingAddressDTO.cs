using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Models.DTO.ApplicationUser;

namespace BaraOferta.Shared.Models.DTO.ShippingAddress
{
    public class ShippingAddressDTO
    {
        public Guid Id { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string UserId { get; set; }
        public ApplicationUserDTO User { get; set; }
        public string Neighborhood { get; set; }
        public bool MainAddress { get; set; } = false;
        public byte[] RowVersion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
