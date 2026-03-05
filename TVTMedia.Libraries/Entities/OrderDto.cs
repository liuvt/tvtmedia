namespace TVTMedia.Libraries.Entities;

// ===== ORDER =====
public sealed record OrderCreateItemDto(
    Guid ProductId,
    int Quantity
);

public sealed record OrderCreateDto(
    string UserId,
    string CustomerName,
    string CustomerPhone,
    string ShippingAddress,
    string PaymentMethod,
    decimal ShippingFee,
    decimal DiscountTotal,
    string? Note,
    IReadOnlyList<OrderCreateItemDto> Items
);

public sealed record OrderListQueryDto(
    string? UserId,
    short? OrderStatus,
    short? PaymentStatus,
    DateTime? FromUtc,
    DateTime? ToUtc,
    int Page = 1,
    int PageSize = 20
);

// ===== ORDER STATS =====
public sealed record OrderMonthStatDto(
    int Year,
    int Month,
    int TotalOrders,
    int CancelledOrders,
    int CompletedOrders,
    int PaidOrders,
    decimal PaidAmount
);

public sealed record OrderUserStatsDto(
    IReadOnlyList<int> AvailableYears,
    int Year,
    int TotalOrders,
    int CancelledOrders,
    int CompletedOrders,
    int PaidOrders,
    decimal PaidAmountTotal,
    IReadOnlyList<OrderMonthStatDto> Monthly
);