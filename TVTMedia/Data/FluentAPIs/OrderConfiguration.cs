using TVTMedia.Libraries.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TVTMedia.Data.FluentAPIs;
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {

        b.ToTable("Orders");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.UserId).IsRequired();

        b.Property(x => x.OrderCode).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.OrderCode).IsUnique();

        b.Property(x => x.OrderStatus).HasConversion<short>();
        b.Property(x => x.PaymentStatus).HasConversion<short>();

        b.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();

        b.Property(x => x.SubTotal).HasPrecision(18, 2);
        b.Property(x => x.DiscountTotal).HasPrecision(18, 2).HasDefaultValue(0);
        b.Property(x => x.ShippingFee).HasPrecision(18, 2).HasDefaultValue(0);
        b.Property(x => x.GrandTotal).HasPrecision(18, 2);

        b.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
        b.Property(x => x.CustomerPhone).HasMaxLength(30).IsRequired();
        b.Property(x => x.ShippingAddress).HasMaxLength(600).IsRequired();
        b.Property(x => x.Note).HasMaxLength(1000);

        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()"); // Lưu ý: Không dùng DateTime.UtcNow vì sẽ bị set lúc app khởi động, không phải lúc tạo Order

        b.HasOne(x => x.User)
         .WithMany(x => x.Orders)
         .HasForeignKey(x => x.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(x => x.Items)
         .WithOne(x => x.Order)
         .HasForeignKey(x => x.OrderId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.UserId, x.CreatedAt });
        b.HasIndex(x => x.OrderStatus);
    }
}
