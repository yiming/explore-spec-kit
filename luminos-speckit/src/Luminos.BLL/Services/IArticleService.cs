namespace Luminos.BLL.Services;

public interface IArticleService
{
    Task<PagedResult<ArticleDto>> GetPagedAsync(int page, int pageSize, string? categorySlug = null, bool publishedOnly = true);
    Task<ArticleDetailDto?> GetBySlugAsync(string slug, bool publishedOnly = true);
    Task<ArticleDetailDto?> GetByIdAsync(int id);
    Task<(AuthResult Result, int Id)> CreateAsync(CreateArticleRequest req, string authorId);
    Task<AuthResult> UpdateAsync(int id, CreateArticleRequest req);
    Task<AuthResult> TogglePublishAsync(int id, bool isPublished);
    Task<AuthResult> DeleteAsync(int id);
}

public record ArticleDto(int Id, string Title, string Slug, string? Summary, string? CoverImage, int CategoryId, bool IsPublished, DateTime? PublishedAt, DateTime CreatedAt);
public record ArticleDetailDto(int Id, string Title, string Slug, string? Summary, string Body, string BodyHtml, string? CoverImage, int CategoryId, bool IsPublished, DateTime? PublishedAt);
public record CreateArticleRequest(string Title, string Slug, string? Summary, string Body, string? CoverImage, int CategoryId);
public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);
