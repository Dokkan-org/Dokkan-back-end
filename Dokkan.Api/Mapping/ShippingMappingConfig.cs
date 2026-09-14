using Dokkan.Api.Contracts.Shipping;
using Dokkan.Api.Entities;
using Mapster;

namespace Dokkan.Api.Mapping;

public class ShippingMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ShippingRule, ShippingRuleResponse>()
            .Map(dest => dest.Type, src => src.Type.ToString());

        config.NewConfig<ShippingRuleRequest, ShippingRule>()
            .Map(dest => dest.IsActive, _ => true);

        config.NewConfig<TaxConfig, TaxConfigResponse>();
        config.NewConfig<TaxConfigRequest, TaxConfig>()
            .Map(dest => dest.IsActive, _ => true);
    }
}
