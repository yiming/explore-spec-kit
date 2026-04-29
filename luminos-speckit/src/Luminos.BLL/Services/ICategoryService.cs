using Luminos.DAL.Entities;

namespace Luminos.BLL.Services;

public interface ICategoryService
{
    Task<List<CategoryTreeDto>> GetTreeAsync();
    Task<AuthResult> CreateAsync(string name, string slug, int? parentId, int sortOrder);
    Task<AuthResult> UpdateAsync(int id, string name, string slug, int? parentId, int sortOrder);
    Task<AuthResult> DeleteAsync(int id);
}

public record CategoryTreeDto(int Id, string Name, string Slug, int? ParentId, int SortOrder, bool IsActive, List<CategoryTreeDto> Children);
