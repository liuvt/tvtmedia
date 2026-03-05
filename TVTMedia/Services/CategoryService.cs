using Microsoft.EntityFrameworkCore;
using TVTMedia.Data;
using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;
using TVTMedia.Services.Interfaces;

namespace TVTMedia.Services;
public class CategoryService : ICategoryService
{
    private readonly IDbContextFactory<TVTMediaDBContext> _dbFactory;

    public CategoryService(IDbContextFactory<TVTMediaDBContext> dbFactory)
        => _dbFactory = dbFactory;

    public async Task<Category> CreateAsync(CategoryCreateDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var entity = new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Slug = dto.Slug.Trim(),
            ParentId = dto.ParentId,
            Description = dto.Description,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        db.Categories.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<PagedResult<Category>> ListAsync(CategoryListQueryDto q, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var query = db.Categories.AsNoTracking().AsQueryable();

        if (q.ParentId is not null) query = query.Where(x => x.ParentId == q.ParentId);
        if (q.IsActive is not null) query = query.Where(x => x.IsActive == q.IsActive);
        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            var kw = q.Keyword.Trim();
            query = query.Where(x => x.Name.Contains(kw) || x.Slug.Contains(kw));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Category>(items, q.Page, q.PageSize, total);
    }

    public async Task<Category> UpdateAsync(Guid id, CategoryUpdateDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var entity = await db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Category not found: {id}");

        entity.Name = dto.Name.Trim();
        entity.Slug = dto.Slug.Trim();
        entity.ParentId = dto.ParentId;
        entity.Description = dto.Description;
        entity.SortOrder = dto.SortOrder;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var entity = await db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;

        db.Categories.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }
}