using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Persistence.Configurations;

public class SellerConfiguration : IEntityTypeConfiguration<Seller>
{
    public void Configure(EntityTypeBuilder<Seller> builder)
    {
        builder.ToTable("Sellers");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.StoreName).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Slug).HasMaxLength(250).IsRequired();
        builder.Property(s => s.BusinessEmail).HasMaxLength(256);
        builder.Property(s => s.TaxId).HasMaxLength(50);
        builder.Property(s => s.CommissionRate).HasPrecision(5, 2);
        builder.HasIndex(s => s.Slug).IsUnique();
        builder.HasIndex(s => s.UserId).IsUnique();
    }
}
