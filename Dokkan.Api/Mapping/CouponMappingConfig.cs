using Dokkan.Api.Contracts.Coupons;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class CouponMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Coupon, CouponResponse>()
            .Map(dest => dest.DiscountType, src => src.DiscountType.ToString());

        config.NewConfig<CouponRequest, Coupon>()
            .Map(dest => dest.IsActive, _ => true)
            .Map(dest => dest.Code, src => src.Code.Trim().ToUpperInvariant());
    }
}
