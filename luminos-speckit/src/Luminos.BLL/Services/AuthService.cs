using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Luminos.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration config)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _config = config;
    }

    public async Task<AuthResult> RegisterAsync(string email, string password)
    {
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return new AuthResult(false, string.Join(", ", result.Errors.Select(e => e.Description)));

        await EnsureRoleAsync("Consumer");
        await _userManager.AddToRoleAsync(user, "Consumer");
        return new AuthResult(true);
    }

    public async Task<AuthResult> LoginAsync(string email, string password, bool rememberMe)
    {
        var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return new AuthResult(false, "帳號已鎖定，請稍後再試。");
        if (!result.Succeeded)
            return new AuthResult(false, "Email 或密碼錯誤。");

        return new AuthResult(true);
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task SeedAdminAsync()
    {
        await EnsureRoleAsync("Admin");
        await EnsureRoleAsync("Consumer");

        var adminEmail = _config["SeedAdmin:Email"] ?? "admin@luminos.com";
        var adminPassword = _config["SeedAdmin:Password"] ?? "Admin@1234";

        if (await _userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await _userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
            await _roleManager.CreateAsync(new IdentityRole(roleName));
    }
}
