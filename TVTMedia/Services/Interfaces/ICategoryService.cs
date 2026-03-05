using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;

namespace TVTMedia.Services.Interfaces;

public interface ICategoryService
{
    Task<Category> CreateAsync(CategoryCreateDto dto, CancellationToken ct = default);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Category>> ListAsync(CategoryListQueryDto q, CancellationToken ct = default);
    Task<Category> UpdateAsync(Guid id, CategoryUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
