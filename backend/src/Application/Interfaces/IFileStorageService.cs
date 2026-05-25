namespace MultiVendorECommerce.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveImageAsync(Stream stream, string fileName, string folder, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string? relativeUrl, CancellationToken cancellationToken = default);
    bool IsValidImage(string fileName, long fileSize);
}
