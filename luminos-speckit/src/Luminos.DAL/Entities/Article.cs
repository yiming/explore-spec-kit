using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Luminos.DAL.Entities;

public class Article
{
    public int Id { get; set; }

    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Summary { get; set; }

    [Required]
    public string Body { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? CoverImage { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required]
    public string AuthorId { get; set; } = string.Empty;
    public IdentityUser Author { get; set; } = null!;

    public bool IsPublished { get; set; } = false;
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
