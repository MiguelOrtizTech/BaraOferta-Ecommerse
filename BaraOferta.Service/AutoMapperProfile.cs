using AutoMapper;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.Category;
using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Models.DTO.ProductReview;
using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Models.DTO.Carousel;
using BaraOferta.Service.Data;
using BaraOferta.Shared.Models.DTO.ApplicationUser;

namespace BaraOferta.Service
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //Product
            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>()
                .ForMember(d => d.CategoryDTO, opt => opt.MapFrom(c => c.Category))
                .ReverseMap();
            CreateMap<Product, ProductInsertDTO>().ReverseMap();
            CreateMap<Product, ProductUpdateDTO>().ReverseMap();
            CreateMap<Product, ProductDeleteDTO>().ReverseMap();
            //Category
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Category, CategoryInsertDTO>().ReverseMap();
            CreateMap<Category, CategoryUpdateDTO>().ReverseMap();
            CreateMap<Category, CategoryDeleteDTO>().ReverseMap();
            //Order
            CreateMap<Order, OrderDTO>().ReverseMap();
            CreateMap<Order, OrderInsertDTO>().ReverseMap();
            CreateMap<Order, OrderUpdateDTO>().ReverseMap();
            //OrderItem
            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
            CreateMap<OrderItem, OrderItemInsertDTO>().ReverseMap();
            CreateMap<OrderItem, OrderItemUpdateDTO>().ReverseMap();
            //Payment
            CreateMap<Payment, PaymentDTO>().ReverseMap();
            CreateMap<Payment, PaymentInsertDTO>().ReverseMap();
            CreateMap<Payment, PaymentUpdateDTO>().ReverseMap();
            //ProductReview
            CreateMap<ProductReview, ProductReviewDTO>().ReverseMap();
            CreateMap<ProductReview, ProductReviewInsertDTO>().ReverseMap();
            CreateMap<ProductReview, ProductReviewUpdateDTO>().ReverseMap();
            CreateMap<ProductReview, ProductReviewDeleteDTO>().ReverseMap();
            //ShippingAddress
            CreateMap<ShippingAddress, ShippingAddressDTO>().ReverseMap();
            CreateMap<ShippingAddress, ShippingAddressDTO>()
                .ForMember(s => s.UserId, option => option.MapFrom(d => d.UserId));
            CreateMap<ShippingAddress, ShippingAddressInsertDTO>().ReverseMap();
            CreateMap<ShippingAddress, ShippingAddressUpdateDTO>().ReverseMap();
            CreateMap<ShippingAddress, ShippingAddressDeleteDTO>().ReverseMap();
            //CarouselItem
            CreateMap<CarouselItem, CarouselItemDTO>().ReverseMap();
            CreateMap<CarouselItem, CarouselItemInsertDTO>().ReverseMap();
            CreateMap<CarouselItem, CarouselItemUpdateDTO>().ReverseMap();
            CreateMap<CarouselItem, CarouselItemDeleteDTO>().ReverseMap();

            //ApplicationUser
            CreateMap<ApplicationUser, ApplicationUserDTO>().ReverseMap();

        }
    }
}
