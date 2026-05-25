using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Persistence.Configurations;

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.DiscountValue).HasPrecision(18, 2);
        builder.Property(c => c.MinimumOrderAmount).HasPrecision(18, 2);
        builder.Property(c => c.MaximumDiscountAmount).HasPrecision(18, 2);
        builder.HasIndex(c => c.Code).IsUnique();

        builder.HasOne(c => c.Seller)
            .WithMany(s => s.Coupons)
            .HasForeignKey(c => c.SellerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
