using System.ComponentModel.DataAnnotations;

namespace TVTMedia.Libraries.Models;

public class Category
{
    public Guid Id { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = default!;

    [MaxLength(250)]
    public string Slug { get; set; } = default!;

    public Guid? ParentId { get; set; }
    public Category? Parent { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
