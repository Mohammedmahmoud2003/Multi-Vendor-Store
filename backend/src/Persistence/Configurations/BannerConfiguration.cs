using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Persistence.Configurations;

public class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> builder)
    {
        builder.ToTable("Banners");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Subtitle).HasMaxLength(500);
        builder.Property(b => b.ImageUrl).HasMaxLength(1000).IsRequired();
        builder.Property(b => b.LinkUrl).HasMaxLength(1000);
        builder.Property(b => b.ButtonText).HasMaxLength(100);
        builder.HasIndex(b => b.DisplayOrder);
        builder.HasIndex(b => b.IsActive);
    }
}
