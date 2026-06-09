using BaraOferta.Shared.Interfaces;

namespace BaraOferta.Shared.Models.DTO.Product
{
    public class ProductDeleteDTO : IDeleteWithRowVersion
    {
        public Guid Id { get; set; }
        public byte[] RowVersion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
