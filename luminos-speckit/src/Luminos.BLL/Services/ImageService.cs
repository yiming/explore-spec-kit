using Luminos.DAL;
using Luminos.DAL.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Luminos.BLL.Services;

public class ImageService : IImageService
{
    private readonly LuminosDbContext _db;
    private readonly IWebHostEnvironment _env;
    private static readonly HashSet<string> _allowedExt = [".jpg", ".jpeg", ".png"];
    private const long MaxBytes = 2 * 1024 * 1024;
    private const int MaxImages = 5;

    public ImageService(LuminosDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<(AuthResult Result, string Path)> UploadAsync(IFormFile file, int productId)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExt.Contains(ext))
            return (new AuthResult(false, "只接受 JPG 或 PNG 格式"), string.Empty);
        if (file.Length > MaxBytes)
            return (new AuthResult(false, "圖片不得超過 2MB"), string.Empty);

        var count = await _db.ProductImages.CountAsync(pi => pi.ProductId == productId);
        if (count >= MaxImages)
            return (new AuthResult(false, $"最多上傳 {MaxImages} 張圖片"), string.Empty);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var dir = Path.Combine(_env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(dir);

        await using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
        await file.CopyToAsync(stream);

        var imagePath = $"/uploads/products/{fileName}";
        _db.ProductImages.Add(new ProductImage { ProductId = productId, ImagePath = imagePath, SortOrder = count });
        await _db.SaveChangesAsync();

        return (new AuthResult(true), imagePath);
    }

    public async Task<AuthResult> DeleteAsync(int imageId)
    {
        var image = await _db.ProductImages.FindAsync(imageId);
        if (image is null) return new AuthResult(false, "圖片不存在");

        var count = await _db.ProductImages.CountAsync(pi => pi.ProductId == image.ProductId);
        if (count <= 1) return new AuthResult(false, "至少保留一張圖片");

        var physicalPath = Path.Combine(_env.WebRootPath, image.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(physicalPath)) File.Delete(physicalPath);

        _db.ProductImages.Remove(image);
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> ReorderAsync(List<ImageReorderItem> items)
    {
        foreach (var item in items)
        {
            var image = await _db.ProductImages.FindAsync(item.Id);
            if (image != null) image.SortOrder = item.SortOrder;
        }
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<List<ImageDto>> GetByProductIdAsync(int productId) =>
        await _db.ProductImages
            .Where(pi => pi.ProductId == productId)
            .OrderBy(pi => pi.SortOrder)
            .Select(pi => new ImageDto(pi.Id, pi.ImagePath, pi.SortOrder))
            .ToListAsync();
}
