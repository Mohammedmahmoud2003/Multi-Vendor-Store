using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Infrastructure.Settings;

namespace MultiVendorECommerce.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;
    private readonly string _rootPath;

    public LocalFileStorageService(IOptions<FileStorageSettings> settings)
    {
        _settings = settings.Value;
        _rootPath = Path.IsPathRooted(_settings.UploadsRoot)
            ? _settings.UploadsRoot
            : Path.Combine(Directory.GetCurrentDirectory(), _settings.UploadsRoot);
    }

    public bool IsValidImage(string fileName, long fileSize)
    {
        if (fileSize <= 0 || fileSize > _settings.MaxFileSizeBytes)
        {
            return false;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return _settings.AllowedExtensions.Contains(extension);
    }

    public async Task<string> SaveImageAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var safeFolder = SanitizeFolder(folder);
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var uniqueName = $"{Guid.NewGuid():N}{extension}";
        var directory = Path.Combine(_rootPath, safeFolder);

        Directory.CreateDirectory(directory);

        var fullPath = Path.Combine(directory, uniqueName);
        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(fileStream, cancellationToken);

        return $"{_settings.PublicBasePath.TrimEnd('/')}/{safeFolder}/{uniqueName}";
    }

    public Task DeleteFileAsync(string? relativeUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
        {
            return Task.CompletedTask;
        }

        var relativePath = relativeUrl
            .Replace(_settings.PublicBasePath.TrimEnd('/'), string.Empty, StringComparison.OrdinalIgnoreCase)
            .TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.Combine(_rootPath, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static string SanitizeFolder(string folder) =>
        string.Join("_", folder.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}
