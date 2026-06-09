namespace BaraOferta.Shared.Interfaces
{
    public interface IDelete
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
