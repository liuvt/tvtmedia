namespace TVTMedia.Libraries.Entities;

public sealed record CartAddDto(
    Guid ProductId,
    string Sku,
    string Name,
    decimal UnitPrice,
    int Quantity,
    string? ThumbnailUrl
);

public sealed record CartSetQtyDto(
    Guid ProductId,
    int Quantity
);

public sealed record CartRemoveDto(
    Guid ProductId
);

public sealed record CartSummaryDto(
    int TotalQty,
    int TotalLines,
    decimal SubTotal
);