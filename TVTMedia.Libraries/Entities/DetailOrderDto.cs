namespace TVTMedia.Libraries.Entities;

// DTO trả về chi tiết đơn
public sealed record OrderItemDto(
    Guid ProductId,
    string Sku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal
);

public sealed record OrderDetailDto(
    Guid Id,
    string OrderCode,
    string UserId,
    short OrderStatus,
    short PaymentStatus,
    string PaymentMethod,
    decimal SubTotal,
    decimal DiscountTotal,
    decimal ShippingFee,
    decimal GrandTotal,
    string CustomerName,
    string CustomerPhone,
    string ShippingAddress,
    string? Note,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items
);

// Kết quả phân trang tối giản
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int Total
);
