using TVTMedia.Libraries.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TVTMedia.Data.FluentAPIs;
public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {

        b.ToTable("Categories");

        b.HasKey(x => x.Id);

        // Guid do app tự set: Guid.NewGuid()
        b.Property(x => x.Id).ValueGeneratedNever();
        // Nếu muốn DB tự sinh: b.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(250).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();

        b.Property(x => x.Description).HasMaxLength(1000);

        b.Property(x => x.SortOrder).HasDefaultValue(0);
        b.Property(x => x.IsActive).HasDefaultValue(true);

        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()"); // Lưu ý: Không dùng DateTime.UtcNow vì sẽ bị set lúc app khởi động, không phải lúc tạo Category

        // Category tree
        b.HasOne(x => x.Parent)
         .WithMany(x => x.Children)
         .HasForeignKey(x => x.ParentId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.ParentId, x.SortOrder });
    }
}
