using System.ComponentModel.DataAnnotations;

namespace TVTMedia.Libraries.Models;

public class Product
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    [MaxLength(80)]
    public string Sku { get; set; } = default!;

    [MaxLength(300)]
    public string Name { get; set; } = default!;

    [MaxLength(300)]
    public string Slug { get; set; } = default!;

    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }

    public int StockQty { get; set; } = 0;

    [MaxLength(1000)]
    public string? ThumbnailUrl { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<DetailOrder> DetailOrders { get; set; } = new List<DetailOrder>();
}
