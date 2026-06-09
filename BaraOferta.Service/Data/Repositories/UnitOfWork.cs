using BaraOferta.Service.Data.Interfaces;

namespace BaraOferta.Service.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BaraOfertaDbContext _dbContext;

        public IProductRepository ProductRepository { get;}
        public IOrderRepository OrderRepository { get;}
        public IOrderItemRepository OrderItemRepository { get;}
        public IShippingAddressRepository ShippingAddressRepository { get;}
        public IPaymentRepository PaymentRepository { get;}

        public UnitOfWork(BaraOfertaDbContext dbContext, IProductRepository productRepository, IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IShippingAddressRepository shippingAddressRepository, IPaymentRepository paymentRepository)
        {
            _dbContext = dbContext;
            ProductRepository = productRepository;
            OrderRepository = orderRepository;
            OrderItemRepository = orderItemRepository;
            ShippingAddressRepository = shippingAddressRepository;
            PaymentRepository = paymentRepository;
        }

        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
