using Microsoft.EntityFrameworkCore;
using TVTMedia.Data;
using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;
using TVTMedia.Services.Interfaces;

namespace TVTMedia.Services;

public class ProductService : IProductService
{
    private readonly IDbContextFactory<TVTMediaDBContext> _dbFactory;

    public ProductService(IDbContextFactory<TVTMediaDBContext> dbFactory)
        => _dbFactory = dbFactory;

    public async Task<Product> CreateAsync(ProductCreateDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        // Optional: verify category exists
        var categoryExists = await db.Categories.AnyAsync(x => x.Id == dto.CategoryId, ct);
        if (!categoryExists) throw new InvalidOperationException("CategoryId not found.");

        var entity = new Product
        {
            Id = Guid.NewGuid(),
            CategoryId = dto.CategoryId,
            Sku = dto.Sku.Trim(),
            Name = dto.Name.Trim(),
            Slug = dto.Slug.Trim(),
            Price = dto.Price,
            SalePrice = dto.SalePrice,
            StockQty = dto.StockQty,
            ThumbnailUrl = dto.ThumbnailUrl,
            Description = dto.Description,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        db.Products.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        sku = sku.Trim();
        return await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Sku == sku, ct);
    }

    public async Task<PagedResult<Product>> ListAsync(ProductListQueryDto q, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var query = db.Products.AsNoTracking().AsQueryable();

        if (q.CategoryId is not null) query = query.Where(x => x.CategoryId == q.CategoryId);
        if (q.IsActive is not null) query = query.Where(x => x.IsActive == q.IsActive);

        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            var kw = q.Keyword.Trim();
            query = query.Where(x => x.Name.Contains(kw) || x.Sku.Contains(kw) || x.Slug.Contains(kw));
        }

        if (q.MinPrice is not null) query = query.Where(x => x.Price >= q.MinPrice);
        if (q.MaxPrice is not null) query = query.Where(x => x.Price <= q.MaxPrice);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>(items, q.Page, q.PageSize, total);
    }

    public async Task<Product> UpdateAsync(Guid id, ProductUpdateDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var entity = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Product not found: {id}");

        entity.CategoryId = dto.CategoryId;
        entity.Name = dto.Name.Trim();
        entity.Slug = dto.Slug.Trim();
        entity.Price = dto.Price;
        entity.SalePrice = dto.SalePrice;
        entity.StockQty = dto.StockQty;
        entity.ThumbnailUrl = dto.ThumbnailUrl;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var entity = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;

        db.Products.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> AdjustStockAsync(Guid productId, int deltaQty, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == productId, ct);
        if (p is null) return false;

        var newQty = p.StockQty + deltaQty;
        if (newQty < 0) throw new InvalidOperationException("StockQty cannot be negative.");

        p.StockQty = newQty;
        p.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return true;
    }

    // Lấy slug làm url cho detail product
    public async Task<Product?> GetBySlugsAsync(string categorySlug, string productSlug, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        categorySlug = categorySlug.Trim();
        productSlug = productSlug.Trim();

        // cần Include Category hoặc join theo navigation
        return await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p =>
                p.Slug == productSlug &&
                p.Category.Slug == categorySlug &&
                p.IsActive, ct);
    }

}