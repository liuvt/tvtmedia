using TVTMedia.Libraries.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TVTMedia.Data.FluentAPIs;
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {

        b.ToTable("Products");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.CategoryId).IsRequired();

        b.Property(x => x.Sku).HasMaxLength(80).IsRequired();
        b.HasIndex(x => x.Sku).IsUnique();

        b.Property(x => x.Name).HasMaxLength(300).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(300).IsRequired();

        // Slug unique theo Category
        b.HasIndex(x => new { x.CategoryId, x.Slug }).IsUnique();

        b.Property(x => x.Price).HasPrecision(18, 2);
        b.Property(x => x.SalePrice).HasPrecision(18, 2);

        b.Property(x => x.StockQty).HasDefaultValue(0);

        b.Property(x => x.ThumbnailUrl).HasMaxLength(1000);
        b.Property(x => x.Description).HasColumnType("nvarchar(max)");

        b.Property(x => x.IsActive).HasDefaultValue(true);
        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        b.HasOne(x => x.Category)
         .WithMany(x => x.Products)
         .HasForeignKey(x => x.CategoryId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => x.IsActive);
    }
}
