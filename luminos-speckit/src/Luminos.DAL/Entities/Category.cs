using System.ComponentModel.DataAnnotations;

namespace Luminos.DAL.Entities;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public List<Category> Children { get; set; } = [];

    [MaxLength(20)]
    public string Type { get; set; } = "Article";

    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    public List<Article> Articles { get; set; } = [];
    public List<Product> Products { get; set; } = [];
}
