using Luminos.DAL;
using Luminos.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Luminos.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly LuminosDbContext _db;
    public CategoryService(LuminosDbContext db) => _db = db;

    public async Task<List<CategoryTreeDto>> GetTreeAsync()
    {
        var all = await _db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync();
        return BuildTree(all, null);
    }

    public async Task<AuthResult> CreateAsync(string name, string slug, int? parentId, int sortOrder)
    {
        if (await _db.Categories.AnyAsync(c => c.Slug == slug))
            return new AuthResult(false, $"Slug '{slug}' 已存在");

        _db.Categories.Add(new Category { Name = name, Slug = slug, ParentId = parentId, SortOrder = sortOrder });
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> UpdateAsync(int id, string name, string slug, int? parentId, int sortOrder)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat is null) return new AuthResult(false, "分類不存在");
        if (await _db.Categories.AnyAsync(c => c.Slug == slug && c.Id != id))
            return new AuthResult(false, $"Slug '{slug}' 已存在");

        cat.Name = name; cat.Slug = slug; cat.ParentId = parentId; cat.SortOrder = sortOrder;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> DeleteAsync(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat is null) return new AuthResult(false, "分類不存在");

        var articleCount = await _db.Articles.CountAsync(a => a.CategoryId == id);
        if (articleCount > 0)
            return new AuthResult(false, $"此分類下有 {articleCount} 篇文章，無法刪除");

        var hasChildren = await _db.Categories.AnyAsync(c => c.ParentId == id);
        if (hasChildren)
            return new AuthResult(false, "此分類下有子分類，請先刪除子分類");

        _db.Categories.Remove(cat);
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    private static List<CategoryTreeDto> BuildTree(List<Category> all, int? parentId) =>
        all.Where(c => c.ParentId == parentId)
           .Select(c => new CategoryTreeDto(c.Id, c.Name, c.Slug, c.ParentId, c.SortOrder, c.IsActive, BuildTree(all, c.Id)))
           .ToList();
}
