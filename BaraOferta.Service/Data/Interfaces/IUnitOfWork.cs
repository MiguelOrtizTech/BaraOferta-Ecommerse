namespace BaraOferta.Service.Data.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository ProductRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        IShippingAddressRepository ShippingAddressRepository { get; }
        IPaymentRepository PaymentRepository { get; }
        Task<int> CompleteAsync();
    }
}
