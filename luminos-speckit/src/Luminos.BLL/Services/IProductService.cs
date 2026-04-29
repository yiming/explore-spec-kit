namespace Luminos.BLL.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, string? categorySlug = null, string? sort = null, bool activeOnly = true);
    Task<ProductDetailDto?> GetBySlugAsync(string slug, bool activeOnly = true);
    Task<ProductDetailDto?> GetByIdAsync(int id);
    Task<(AuthResult Result, int Id)> CreateAsync(CreateProductRequest req);
    Task<AuthResult> UpdateAsync(int id, CreateProductRequest req);
    Task<AuthResult> ToggleActiveAsync(int id);
    Task<AuthResult> DeleteAsync(int id);
}

public record ProductDto(int Id, string Name, string Slug, decimal Price, int Stock, int CategoryId, bool IsActive, string? MainImage, DateTime CreatedAt);
public record ProductDetailDto(int Id, string Name, string Slug, string Description, decimal Price, int Stock, int CategoryId, bool IsActive, List<string> Images);
public record CreateProductRequest(string Name, string Slug, string Description, decimal Price, int Stock, int CategoryId);
