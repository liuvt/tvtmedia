using TVTMedia.Libraries.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TVTMedia.Data.FluentAPIs;
public sealed class DetailOrderConfiguration : IEntityTypeConfiguration<DetailOrder>
{
    public void Configure(EntityTypeBuilder<DetailOrder> b)
    {

        b.ToTable("DetailOrders");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.ProductName).HasMaxLength(300).IsRequired();
        b.Property(x => x.Sku).HasMaxLength(80).IsRequired();

        b.Property(x => x.UnitPrice).HasPrecision(18, 2);
        b.Property(x => x.LineTotal).HasPrecision(18, 2);

        b.Property(x => x.Quantity).IsRequired();

        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()"); // Lưu ý: Không dùng DateTime.UtcNow vì sẽ bị set lúc app khởi động, không phải lúc tạo DetailOrder

        b.HasOne(x => x.Order)
         .WithMany(x => x.Items)
         .HasForeignKey(x => x.OrderId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Product)
         .WithMany(x => x.DetailOrders)
         .HasForeignKey(x => x.ProductId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.OrderId);
        b.HasIndex(x => x.ProductId);

        // Tuỳ chọn: 1 product chỉ xuất hiện 1 dòng trong 1 order
        b.HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
    }
}
