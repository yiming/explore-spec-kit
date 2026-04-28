using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Luminos.DAL;

public class LuminosDbContext : IdentityDbContext<IdentityUser>
{
    public LuminosDbContext(DbContextOptions<LuminosDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
