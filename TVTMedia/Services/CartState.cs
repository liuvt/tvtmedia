using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;
using TVTMedia.Services.Interfaces;

namespace TVTMedia.Services;

public sealed class CartState : ICartService, ICartPersistenceService
{
    private const string StorageKey = "TVTMedia.Cart.v1";

    private readonly ProtectedLocalStorage _pls;

    private readonly object _lock = new();
    private readonly List<CartLine> _items = new();

    private bool _restored;
    private readonly SemaphoreSlim _saveGate = new(1, 1);
    private CancellationTokenSource? _saveDebounceCts;

    public CartState(ProtectedLocalStorage pls) => _pls = pls;

    public event Action? Changed;

    public IReadOnlyList<CartLine> Items
    {
        get { lock (_lock) return _items.Select(Clone).ToList(); }
    }

    public CartSummaryDto Summary
    {
        get
        {
            lock (_lock)
            {
                var totalQty = _items.Sum(x => x.Quantity);
                var totalLines = _items.Count;
                var subTotal = _items.Sum(x => x.LineTotal);
                return new CartSummaryDto(totalQty, totalLines, subTotal);
            }
        }
    }

    // =========================
    // Persistence
    // =========================
    public async Task RestoreAsync(CancellationToken ct = default)
    {
        if (_restored) return;

        try
        {
            var res = await _pls.GetAsync<CartStorageDto>(StorageKey);
            if (res.Success && res.Value is not null)
            {
                lock (_lock)
                {
                    _items.Clear();
                    foreach (var x in res.Value.Items)
                    {
                        if (x.ProductId == Guid.Empty || x.Quantity <= 0) continue;

                        _items.Add(new CartLine
                        {
                            ProductId = x.ProductId,
                            Sku = x.Sku ?? "",
                            Name = x.Name ?? "",
                            ThumbnailUrl = x.ThumbnailUrl,
                            UnitPrice = x.UnitPrice,
                            Quantity = x.Quantity
                        });
                    }
                }
            }

            _restored = true;
            Changed?.Invoke();
        }
        catch
        {
            // Nếu gọi quá sớm (prerender) hoặc JS chưa sẵn sàng -> ignore
            // Layout sẽ gọi lại sau render, hoặc user thao tác cart sẽ tự save lại.
        }
    }

    public Task FlushAsync(CancellationToken ct = default) => SaveNowAsync(ct);

    public async Task ClearStorageAsync(CancellationToken ct = default)
    {
        try { await _pls.DeleteAsync(StorageKey); } catch { }
    }

    // =========================
    // Cart ops
    // =========================
    public void Add(CartAddDto dto)
    {
        if (dto.Quantity <= 0) return;

        lock (_lock)
        {
            var line = _items.FirstOrDefault(x => x.ProductId == dto.ProductId);
            if (line is null)
            {
                _items.Add(new CartLine
                {
                    ProductId = dto.ProductId,
                    Sku = dto.Sku,
                    Name = dto.Name,
                    ThumbnailUrl = dto.ThumbnailUrl,
                    UnitPrice = dto.UnitPrice,
                    Quantity = dto.Quantity
                });
            }
            else
            {
                line.Quantity += dto.Quantity;
            }
        }

        Changed?.Invoke();
        RequestSaveDebounced();
    }

    public void SetQty(CartSetQtyDto dto)
    {
        lock (_lock)
        {
            var line = _items.FirstOrDefault(x => x.ProductId == dto.ProductId);
            if (line is null) return;

            if (dto.Quantity <= 0) _items.Remove(line);
            else line.Quantity = dto.Quantity;
        }

        Changed?.Invoke();
        RequestSaveDebounced();
    }

    public void Remove(CartRemoveDto dto)
    {
        lock (_lock)
        {
            _items.RemoveAll(x => x.ProductId == dto.ProductId);
        }

        Changed?.Invoke();
        RequestSaveDebounced();
    }

    public void Clear()
    {
        lock (_lock) _items.Clear();

        Changed?.Invoke();
        RequestSaveDebounced(deleteIfEmpty: true);
    }

    // =========================
    // Save helpers
    // =========================
    private void RequestSaveDebounced(bool deleteIfEmpty = false)
    {
        // debounce 250ms để tránh spam storage khi bấm +/- liên tục
        _saveDebounceCts?.Cancel();
        _saveDebounceCts?.Dispose();
        _saveDebounceCts = new CancellationTokenSource();

        var ct = _saveDebounceCts.Token;

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(250, ct);

                if (ct.IsCancellationRequested) return;

                // nếu cart rỗng, xóa key cho sạch
                if (deleteIfEmpty && IsEmpty())
                {
                    await ClearStorageAsync(ct);
                    return;
                }

                await SaveNowAsync(ct);
            }
            catch (OperationCanceledException) { }
            catch { }
        }, ct);
    }

    private bool IsEmpty()
    {
        lock (_lock) return _items.Count == 0;
    }

    private async Task SaveNowAsync(CancellationToken ct)
    {
        await _saveGate.WaitAsync(ct);
        try
        {
            CartStorageDto payload;
            lock (_lock)
            {
                payload = new CartStorageDto(
                    _items.Select(x => new CartStorageItemDto(
                        x.ProductId,
                        x.Sku,
                        x.Name,
                        x.UnitPrice,
                        x.Quantity,
                        x.ThumbnailUrl
                    )).ToList()
                );
            }

            // Nếu rỗng thì xóa key
            if (payload.Items.Count == 0)
            {
                await ClearStorageAsync(ct);
                return;
            }

            await _pls.SetAsync(StorageKey, payload);
        }
        catch
        {
            // ignore (JS chưa ready hoặc user block storage)
        }
        finally
        {
            _saveGate.Release();
        }
    }

    private static CartLine Clone(CartLine x) => new()
    {
        ProductId = x.ProductId,
        Sku = x.Sku,
        Name = x.Name,
        ThumbnailUrl = x.ThumbnailUrl,
        UnitPrice = x.UnitPrice,
        Quantity = x.Quantity
    };

    // =========================
    // DTO storage
    // =========================
    private sealed record CartStorageDto(List<CartStorageItemDto> Items);
    private sealed record CartStorageItemDto(
        Guid ProductId,
        string Sku,
        string Name,
        decimal UnitPrice,
        int Quantity,
        string? ThumbnailUrl
    );
}