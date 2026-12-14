namespace HeritageTrail.Services;

// Dich vu luu anh cuc bo vao wwwroot/uploads/<folder>, kiem soat duoi file va dung luong toi da 5MB
public class LocalImageStorageService(IWebHostEnvironment environment) : IImageStorageService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB theo quy dinh bao mat eProject

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        if (file is null || file.Length == 0)
            throw new InvalidOperationException("Invalid or empty image file.");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("Image file size exceeds the 5MB maximum limit.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Only JPG, PNG, and WEBP image formats are supported.");

        var directory = Path.Combine(environment.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var stream = File.Create(Path.Combine(directory, fileName));
        await file.CopyToAsync(stream);
        return $"/uploads/{folder}/{fileName}";
    }
}
