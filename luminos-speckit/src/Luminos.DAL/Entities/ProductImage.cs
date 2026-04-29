using System.ComponentModel.DataAnnotations;

namespace Luminos.DAL.Entities;

public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Required, MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;

    public int SortOrder { get; set; } = 0;
}
