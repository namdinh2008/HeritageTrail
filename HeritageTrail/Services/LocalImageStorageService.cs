namespace HeritageTrail.Services;

public class LocalImageStorageService(IWebHostEnvironment environment) : IImageStorageService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        if (file.Length == 0) throw new InvalidOperationException("File không hợp lệ.");
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) throw new InvalidOperationException("Chỉ hỗ trợ JPG, PNG hoặc WEBP.");

        var directory = Path.Combine(environment.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var stream = File.Create(Path.Combine(directory, fileName));
        await file.CopyToAsync(stream);
        return $"/uploads/{folder}/{fileName}";
    }
}
