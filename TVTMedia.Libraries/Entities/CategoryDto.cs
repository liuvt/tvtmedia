namespace TVTMedia.Libraries.Entities;

// ===== CATEGORY =====
public sealed record CategoryCreateDto(
    string Name,
    string Slug,
    Guid? ParentId,
    string? Description,
    int SortOrder,
    bool IsActive
);

public sealed record CategoryUpdateDto(
    string Name,
    string Slug,
    Guid? ParentId,
    string? Description,
    int SortOrder,
    bool IsActive
);

public sealed record CategoryListQueryDto(
    Guid? ParentId,
    bool? IsActive,
    string? Keyword,
    int Page = 1,
    int PageSize = 20
);


