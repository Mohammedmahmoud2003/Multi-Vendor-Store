namespace MultiVendorECommerce.Infrastructure.Settings;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    public string UploadsRoot { get; set; } = "wwwroot/uploads";
    public string PublicBasePath { get; set; } = "/uploads";
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
}
