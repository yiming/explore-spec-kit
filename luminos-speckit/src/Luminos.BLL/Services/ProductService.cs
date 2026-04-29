using Luminos.DAL;
using Luminos.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Slugify;

namespace Luminos.BLL.Services;

public class ProductService : IProductService
{
    private readonly LuminosDbContext _db;
    private static readonly SlugHelper _slugHelper = new();

    public ProductService(LuminosDbContext db) => _db = db;

    public async Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, string? categorySlug = null, string? sort = null, bool activeOnly = true)
    {
        var query = _db.Products.Include(p => p.Images).AsQueryable();

        if (activeOnly) query = query.Where(p => p.IsActive);

        if (!string.IsNullOrEmpty(categorySlug))
        {
            var cat = await _db.Categories.FirstOrDefaultAsync(c => c.Slug == categorySlug && c.Type == "Product");
            if (cat != null)
            {
                var catIds = await _db.Categories.Where(c => c.ParentId == cat.Id || c.Id == cat.Id).Select(c => c.Id).ToListAsync();
                query = query.Where(p => catIds.Contains(p.CategoryId));
            }
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<ProductDto>(
            items.Select(p => new ProductDto(p.Id, p.Name, p.Slug, p.Price, p.Stock, p.CategoryId, p.IsActive,
                p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.ImagePath, p.CreatedAt)).ToList(),
            total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<ProductDetailDto?> GetBySlugAsync(string slug, bool activeOnly = true)
    {
        var p = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Slug == slug);
        if (p is null || (activeOnly && !p.IsActive)) return null;
        return ToDetail(p);
    }

    public async Task<ProductDetailDto?> GetByIdAsync(int id)
    {
        var p = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
        return p is null ? null : ToDetail(p);
    }

    public async Task<(AuthResult Result, int Id)> CreateAsync(CreateProductRequest req)
    {
        var slug = string.IsNullOrWhiteSpace(req.Slug)
            ? await GenerateUniqueSlugAsync(req.Name)
            : req.Slug;

        if (!string.IsNullOrWhiteSpace(req.Slug) && await _db.Products.AnyAsync(p => p.Slug == slug))
            return (new AuthResult(false, $"Slug '{slug}' 已存在"), 0);

        var product = new Product
        {
            Name = req.Name, Slug = slug, Description = req.Description,
            Price = req.Price, Stock = req.Stock, CategoryId = req.CategoryId
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return (new AuthResult(true), product.Id);
    }

    public async Task<AuthResult> UpdateAsync(int id, CreateProductRequest req)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return new AuthResult(false, "商品不存在");

        var slug = string.IsNullOrWhiteSpace(req.Slug) ? product.Slug : req.Slug;
        if (slug != product.Slug && await _db.Products.AnyAsync(p => p.Slug == slug && p.Id != id))
            return new AuthResult(false, $"Slug '{slug}' 已存在");

        product.Name = req.Name; product.Slug = slug;
        product.Description = req.Description; product.Price = req.Price;
        product.Stock = req.Stock; product.CategoryId = req.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> ToggleActiveAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return new AuthResult(false, "商品不存在");
        product.IsActive = !product.IsActive;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<AuthResult> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return new AuthResult(false, "商品不存在");
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    private async Task<string> GenerateUniqueSlugAsync(string name)
    {
        var base_ = _slugHelper.GenerateSlug(name);
        if (!await _db.Products.AnyAsync(p => p.Slug == base_)) return base_;
        for (int i = 2; i < 100; i++)
        {
            var c = $"{base_}-{i}";
            if (!await _db.Products.AnyAsync(p => p.Slug == c)) return c;
        }
        return $"{base_}-{Guid.NewGuid():N}";
    }

    private static ProductDetailDto ToDetail(Product p) =>
        new(p.Id, p.Name, p.Slug, p.Description, p.Price, p.Stock, p.CategoryId, p.IsActive,
            p.Images.OrderBy(i => i.SortOrder).Select(i => i.ImagePath).ToList());
}
