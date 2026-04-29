using Luminos.DAL;
using Microsoft.EntityFrameworkCore;

namespace Luminos.BLL.Services;

public class SearchService : ISearchService
{
    private readonly LuminosDbContext _db;
    public SearchService(LuminosDbContext db) => _db = db;

    public async Task<SearchResultDto> SearchAsync(string query)
    {
        var q = query.Trim();
        var articles = await _db.Articles
            .Where(a => a.IsPublished && (EF.Functions.Like(a.Title, $"%{q}%") || EF.Functions.Like(a.Summary ?? "", $"%{q}%")))
            .OrderByDescending(a => a.PublishedAt)
            .Select(a => new ArticleDto(a.Id, a.Title, a.Slug, a.Summary, a.CoverImage, a.CategoryId, a.IsPublished, a.PublishedAt, a.CreatedAt))
            .Take(20)
            .ToListAsync();

        var products = await _db.Products
            .Include(p => p.Images)
            .Where(p => p.IsActive && (EF.Functions.Like(p.Name, $"%{q}%") || EF.Functions.Like(p.Description, $"%{q}%")))
            .OrderByDescending(p => p.CreatedAt)
            .Take(20)
            .ToListAsync();

        var productDtos = products.Select(p => new ProductDto(
            p.Id, p.Name, p.Slug, p.Price, p.Stock, p.CategoryId, p.IsActive,
            p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.ImagePath,
            p.CreatedAt)).ToList();

        return new SearchResultDto(articles, productDtos, q);
    }
}
