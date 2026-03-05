using System.ComponentModel.DataAnnotations;

namespace TVTMedia.Libraries.Models;

public class DetailOrder
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = default!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;

    [MaxLength(300)]
    public string ProductName { get; set; } = default!;

    [MaxLength(80)]
    public string Sku { get; set; } = default!;

    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
