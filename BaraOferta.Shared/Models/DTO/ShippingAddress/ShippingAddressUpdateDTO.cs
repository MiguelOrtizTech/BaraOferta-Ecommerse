using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models.DTO.ShippingAddress
{
    public class ShippingAddressUpdateDTO
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(150)]
        public string AddressLine1 { get; set; }
        [StringLength(150)]
        public string? AddressLine2 { get; set; }
        public string ZipCode { get; set; }
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        [Required]
        [StringLength(50)]
        public string Country { get; set; }
        [Required]
        [StringLength(50)]
        public string Neighborhood { get; set; }
        public bool MainAddress { get; set; } = false;
        public byte[] RowVersion { get; set; }
    }
}
