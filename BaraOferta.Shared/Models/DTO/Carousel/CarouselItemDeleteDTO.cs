using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models.DTO.Carousel
{
    public class CarouselItemDeleteDTO : IDelete
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
