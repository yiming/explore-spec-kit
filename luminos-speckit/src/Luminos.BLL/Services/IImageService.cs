using Microsoft.AspNetCore.Http;

namespace Luminos.BLL.Services;

public interface IImageService
{
    Task<(AuthResult Result, string Path)> UploadAsync(IFormFile file, int productId);
    Task<AuthResult> DeleteAsync(int imageId);
    Task<AuthResult> ReorderAsync(List<ImageReorderItem> items);
    Task<List<ImageDto>> GetByProductIdAsync(int productId);
}

public record ImageDto(int Id, string ImagePath, int SortOrder);
public record ImageReorderItem(int Id, int SortOrder);
