using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models
{
    public class ShippingAddress: IDeleteWithRowVersion
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [StringLength(150)]
        public string AddressLine1 { get; set; }
        [StringLength(150)]
        public string? AddressLine2 { get; set; }
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        [Required]
        [StringLength(20)]
        public string ZipCode { get; set; }
        [Required]
        [StringLength(50)]
        public string Country { get; set; }
        [Required]
        public string UserId { get; set; }
        [Required]
        [StringLength(50)]
        public string Neighborhood { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        public bool MainAddress { get; set; } = false;
        public bool IsActive { get; set; } = true;

    }
}
