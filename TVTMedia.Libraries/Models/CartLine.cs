namespace TVTMedia.Libraries.Models;
public sealed class CartLine
{
    public Guid ProductId { get; set; }

    // Snapshot để hiển thị giỏ (không cần join DB lại)
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ThumbnailUrl { get; set; }

    // Snapshot giá tại thời điểm add (khi tạo Order vẫn snapshot lại lần nữa trong OrderService)
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}