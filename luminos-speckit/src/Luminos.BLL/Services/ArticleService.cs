using Luminos.DAL;
using Luminos.DAL.Entities;
using Markdig;
using Microsoft.EntityFrameworkCore;
using Slugify;

namespace Luminos.BLL.Services;

public class ArticleService : IArticleService
{
    private readonly LuminosDbContext _db;
    private static readonly SlugHelper _slugHelper = new();
    private static readonly MarkdownPipeline _mdPipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    public ArticleService(LuminosDbContext db) => _db = db;

    public async Task<PagedResult<ArticleDto>> GetPagedAsync(int page, int pageSize, string? categorySlug = null, bool publishedOnly = true)
    {
        var query = _db.Articles.Include(a => a.Category).AsQueryable();

        if (publishedOnly) query = query.Where(a => a.IsPublished);

        if (!string.IsNullOrEmpty(categorySlug))
        {
            var catIds = await GetCategoryIdsAsync(categorySlug);
            query = query.Where(a => catIds.Contains(a.CategoryId));
        }

        query = query.OrderByDescending(a => a.PublishedAt ?? a.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new ArticleDto(a.Id, a.Title, a.Slug, a.Summary, a.CoverImage, a.CategoryId, a.IsPublished, a.PublishedAt, a.CreatedAt))
            .ToListAsync();

        return new PagedResult<ArticleDto>(items, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<ArticleDetailDto?> GetBySlugAsync(string slug, bool publishedOnly = true)
    {
        var a = await _db.Articles.FirstOrDefaultAsync(a => a.Slug == slug);
        if (a is null || (publishedOnly && !a.IsPublished)) return null;
        return ToDetail(a);
    }

    public async Task<ArticleDetailDto?> GetByIdAsync(int id)
    {
        var a = await _db.Articles.FindAsync(id);
        return a is null ? null : ToDetail(a);
    }

    public async Task<(AuthResult Result, int Id)> CreateAsync(CreateArticleRequest req, string authorId)
    {
        var slug = string.IsNullOrWhiteSpace(req.Slug)
            ? await GenerateUniqueSlugAsync(req.Title)
            : req.Slug;

        if (!string.IsNullOrWhiteSpace(req.Slug) && await _db.Articles.AnyAsync(a => a.Slug == slug))
            return (new AuthResult(false, $"Slug '{slug}' 已存在"), 0);

        var article = new Article
        {
            Title = req.Title, Slug = slug, Summary = req.Summary,
            Body = req.Body, CoverImage = req.CoverImage,
            CategoryId = req.CategoryId, AuthorId = authorId
        };
        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return (new AuthResult(true), article.Id);
    }

    public async Task<AuthResult> UpdateAsync(int id, CreateArticleRequest req)
    {
        var article = await _db.Articles.FindAsync(id);
        if (article is null) return new AuthResult(false, "文章不存在");

        var slug = string.IsNullOrWhiteSpace(req.Slug) ? article.Slug : req.Slug;
        if (slug != article.Slug && await _db.Articles.AnyAsync(a => a.Slug == slug && a.Id != id))
            return new AuthResult(false, $"Slug '{slug}' 已存在");

        article.Title = req.Title; article.Slug = slug;
        article.Summary = req.Summary; article.Body = req.Body;
        article.CoverImage = req.CoverImage; article.CategoryId = req.CategoryId;
        article.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> TogglePublishAsync(int id, bool isPublished)
    {
        var article = await _db.Articles.FindAsync(id);
        if (article is null) return new AuthResult(false, "文章不存在");

        article.IsPublished = isPublished;
        if (isPublished && article.PublishedAt is null)
            article.PublishedAt = DateTime.UtcNow;
        article.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> DeleteAsync(int id)
    {
        var article = await _db.Articles.FindAsync(id);
        if (article is null) return new AuthResult(false, "文章不存在");
        _db.Articles.Remove(article);
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    private async Task<string> GenerateUniqueSlugAsync(string title)
    {
        var baseSlug = _slugHelper.GenerateSlug(title);
        if (!await _db.Articles.AnyAsync(a => a.Slug == baseSlug)) return baseSlug;
        for (int i = 2; i < 100; i++)
        {
            var candidate = $"{baseSlug}-{i}";
            if (!await _db.Articles.AnyAsync(a => a.Slug == candidate)) return candidate;
        }
        return $"{baseSlug}-{Guid.NewGuid():N}";
    }

    private async Task<List<int>> GetCategoryIdsAsync(string categorySlug)
    {
        var cat = await _db.Categories.FirstOrDefaultAsync(c => c.Slug == categorySlug);
        if (cat is null) return [];
        var childIds = await _db.Categories.Where(c => c.ParentId == cat.Id).Select(c => c.Id).ToListAsync();
        childIds.Add(cat.Id);
        return childIds;
    }

    private static ArticleDetailDto ToDetail(Article a) =>
        new(a.Id, a.Title, a.Slug, a.Summary, a.Body,
            Markdown.ToHtml(a.Body, _mdPipeline),
            a.CoverImage, a.CategoryId, a.IsPublished, a.PublishedAt);
}
