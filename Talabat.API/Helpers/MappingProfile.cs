using AutoMapper;
using Talabat.API.Dtos;
using Talabat_Core.Model;
using Talabat_Core.Model.OrderAggregate;


namespace Talabat.API.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(PD => PD.Brand, O => O.MapFrom(P => P.Brand.Name))
                .ForMember(PT => PT.Category, T => T.MapFrom(T => T.Category.Name))
                .ForMember(P => P.PictureUrl, O => O.MapFrom<ProductPictureUrlResolver>());



            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap< BasketItemDto, BasketItem>();
            CreateMap<AddressDto,Address>();

            CreateMap<Order, OrderToReturnDto>()
                .ForMember(o => o.DeliveryMethod, d => d.MapFrom(P => P.DeliveryMethod.ShortName))
                .ForMember(o => o.DeliveryMethodCost, c => c.MapFrom(d => d.DeliveryMethod.Cost));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(o => o.ProductId, p => p.MapFrom(p => p.Product.ProductId))
                .ForMember(o => o.ProductName, p => p.MapFrom(p => p.Product.ProductName))
                .ForMember(o => o.PictureUrl, p => p.MapFrom(p => p.Product.PictureUrl));
        }
    }
}
