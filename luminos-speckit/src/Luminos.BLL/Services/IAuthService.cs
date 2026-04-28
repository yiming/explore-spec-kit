namespace Luminos.BLL.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string email, string password);
    Task<AuthResult> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
    Task SeedAdminAsync();
}

public record AuthResult(bool Succeeded, string? Error = null);
