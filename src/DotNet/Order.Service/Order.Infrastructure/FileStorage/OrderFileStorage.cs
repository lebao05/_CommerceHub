using BuildingBlocks.Application.FileStorage;
using Order.Application.Abstractions;

namespace Order.Infrastructure.FileStorage;

/// <summary>Adapts the shared AWS S3 file-storage abstraction to Order.Service's own boundary.</summary>
public sealed class OrderFileStorage(IFileStorage fileStorage) : IOrderFileStorage
{
    public Task<string> UploadAsync(Stream content, string fileName, string contentType,
        CancellationToken cancellationToken = default) =>
        fileStorage.UploadAsync(content, fileName, contentType, cancellationToken);

    public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default) =>
        fileStorage.OpenReadAsync(storageKey, cancellationToken);

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default) =>
        fileStorage.DeleteAsync(storageKey, cancellationToken);
}
