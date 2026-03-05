using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;

namespace TVTMedia.Services.Interfaces;

public interface IProductService
{
    Task<Product> CreateAsync(ProductCreateDto dto, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);
    Task<PagedResult<Product>> ListAsync(ProductListQueryDto q, CancellationToken ct = default);
    Task<Product> UpdateAsync(Guid id, ProductUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);

    // tùy chọn: trừ kho / cộng kho
    Task<bool> AdjustStockAsync(Guid productId, int deltaQty, CancellationToken ct = default);

    //Lấy slug làm url cho detail product
    Task<Product?> GetBySlugsAsync(string categorySlug, string productSlug, CancellationToken ct = default);

    
}
