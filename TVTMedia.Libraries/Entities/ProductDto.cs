namespace TVTMedia.Libraries.Entities;

// ===== PRODUCT =====
public sealed record ProductCreateDto(
    Guid CategoryId,
    string Sku,
    string Name,
    string Slug,
    decimal Price,
    decimal? SalePrice,
    int StockQty,
    string? ThumbnailUrl,
    string? Description,
    bool IsActive
);

public sealed record ProductUpdateDto(
    Guid CategoryId,
    string Name,
    string Slug,
    decimal Price,
    decimal? SalePrice,
    int StockQty,
    string? ThumbnailUrl,
    string? Description,
    bool IsActive
);

public sealed record ProductListQueryDto(
    Guid? CategoryId,
    bool? IsActive,
    string? Keyword,
    decimal? MinPrice,
    decimal? MaxPrice,
    int Page = 1,
    int PageSize = 20
);

