using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mrkt.Domain.Entities;
using Mrkt.Domain.Enums;
using Mrkt.Infrastructure.Services;

namespace Mrkt.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var hashService = services.GetRequiredService<IHashService>();

        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            db.Users.Add(new User
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@mrkt.com",
                Phone = "0000000000",
                PasswordHash = hashService.Hash("Admin@1234"),
                Role = UserRole.Admin
            });
            await db.SaveChangesAsync();
        }
    }
}
