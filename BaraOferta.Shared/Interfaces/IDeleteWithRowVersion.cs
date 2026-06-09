namespace BaraOferta.Shared.Interfaces
{
    public interface IDeleteWithRowVersion : IDelete
    {
        public byte[] RowVersion { get; set; }
    }
}
