namespace HeritageTrail.Services;

// Dich vu luu anh cuc bo vao wwwroot/uploads/<folder>, kiem soat duoi file va dung luong toi da 5MB
public class LocalImageStorageService(IWebHostEnvironment environment) : IImageStorageService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB theo quy dinh bao mat eProject

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        if (file is null || file.Length == 0)
            throw new InvalidOperationException("File ảnh không hợp lệ hoặc bị rỗng.");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("Dung lượng ảnh vượt quá giới hạn tối đa 5MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Chỉ hỗ trợ định dạng ảnh JPG, PNG hoặc WEBP.");

        var directory = Path.Combine(environment.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var stream = File.Create(Path.Combine(directory, fileName));
        await file.CopyToAsync(stream);
        return $"/uploads/{folder}/{fileName}";
    }
}
