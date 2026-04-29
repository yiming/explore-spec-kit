namespace Luminos.BLL.Services;

public interface ISearchService
{
    Task<SearchResultDto> SearchAsync(string query);
}

public record SearchResultDto(List<ArticleDto> Articles, List<ProductDto> Products, string Query);
