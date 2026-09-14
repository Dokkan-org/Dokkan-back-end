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

        builder.Property(x => x.OverridePrice)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UpdatedBy)
            .WithMany()
            .HasForeignKey(x => x.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
