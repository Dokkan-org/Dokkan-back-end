using Dokkan.Api.Contracts.Orders;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class OrderMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<OrderItem, OrderItemResponse>()
            .Map(dest => dest.ProductId, src => src.Variant.ProductId)
            .Map(dest => dest.ProductName, src => src.Variant.Product.Name)
            .Map(dest => dest.Color, src => src.Variant.Color)
            .Map(dest => dest.Size, src => src.Variant.Size);

        config.NewConfig<Order, OrderListResponse>()
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.ItemCount, src => src.OrderItems.Count);
    }
}
