using Dokkan.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dokkan.Api.Persistence.EntitiesConfigurations;

public class VariantConfig : IEntityTypeConfiguration<Variant>
{
    public void Configure(EntityTypeBuilder<Variant> builder)
    {
        builder.HasIndex(x => new { x.ProductId, x.Color, x.Size }).IsUnique();

        builder.HasIndex(x => x.SKU).IsUnique();
    }
}
