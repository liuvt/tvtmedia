using System.ComponentModel.DataAnnotations;

namespace TVTMedia.Libraries.Models;

public class Order
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = default!;
    public AppUser User { get; set; } = default!;

    [MaxLength(30)]
    public string OrderCode { get; set; } = default!;

    public short OrderStatus { get; set; } = 1;   // Pending=1...
    public short PaymentStatus { get; set; } = 1; // Unpaid=1...

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "COD";

    public decimal SubTotal { get; set; }
    public decimal DiscountTotal { get; set; } = 0;
    public decimal ShippingFee { get; set; } = 0;
    public decimal GrandTotal { get; set; }

    [MaxLength(200)]
    public string CustomerName { get; set; } = default!;

    [MaxLength(30)]
    public string CustomerPhone { get; set; } = default!;

    [MaxLength(600)]
    public string ShippingAddress { get; set; } = default!;

    [MaxLength(1000)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public ICollection<DetailOrder> Items { get; set; } = new List<DetailOrder>();
}
