using BaraOferta.Shared.Interfaces;
using BaraOferta.Shared.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BaraOferta.Service.Data
{
    public class BaraOfertaDbContext : IdentityDbContext<ApplicationUser>
    {
        public BaraOfertaDbContext(DbContextOptions<BaraOfertaDbContext> options) : base(options) { }

        public DbSet<CarouselItem> CarouselItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<ShippingAddress> ShippingAddresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IDelete).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var property = Expression.Property(parameter, nameof(IDelete.IsActive));
                    var isActiveTrue = Expression.Equal(property, Expression.Constant(true));
                    var lambda = Expression.Lambda(isActiveTrue, parameter);

                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }
    }
}
