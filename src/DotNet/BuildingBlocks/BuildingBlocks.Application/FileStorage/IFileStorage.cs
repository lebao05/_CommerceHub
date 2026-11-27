using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BuildingBlocks.Application.FileStorage
{
    public interface IFileStorage
    {
        /// <summary>
        /// Stores content and returns its opaque storage key.
        /// </summary>
        Task<string> UploadAsync(
            Stream content,
            string fileName,
            string contentType,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens a stored file for reading, or returns null when the key is not found.
        /// The caller is responsible for disposing the returned stream.
        /// </summary>
        Task<Stream?> OpenReadAsync(
            string storageKey,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a stored file by its opaque storage key.
        /// </summary>
        Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default);
    }
}
