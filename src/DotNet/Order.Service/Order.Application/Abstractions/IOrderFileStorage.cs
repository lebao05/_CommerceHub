namespace Order.Application.Abstractions;

/// <summary>Order-owned file storage boundary, implemented by the AWS-backed infrastructure adapter.</summary>
public interface IOrderFileStorage
{
    Task<string> UploadAsync(Stream content, string fileName, string contentType,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
