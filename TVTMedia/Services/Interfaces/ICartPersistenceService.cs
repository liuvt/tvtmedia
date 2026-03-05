namespace TVTMedia.Services.Interfaces;

public interface ICartPersistenceService
{
    Task RestoreAsync(CancellationToken ct = default);
    Task FlushAsync(CancellationToken ct = default);
    Task ClearStorageAsync(CancellationToken ct = default);
}
