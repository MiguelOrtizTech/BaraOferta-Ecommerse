using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models.DTO.Category
{
    public class CategoryDeleteDTO : IDelete
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
