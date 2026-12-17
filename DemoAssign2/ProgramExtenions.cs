using DemoAssign2.Context;
using DemoAssign2.DataSeeding;
using DemoAssign2.Enteties.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace DemoAssign2
{
    public static class ProgramExtenions
    {
        public static async Task MigrateAndSeddAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var Pending =(await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(Pending.Count > 0)
            {
                logger.LogInformation("Applying {count} pending migrations....", Pending.Count);
                await dbContext.Database.MigrateAsync();
            }
            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.seedAsync(dbContext, seedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.SeedIdentityDataAsync(roleManager, userManager, logger);
        }
    }
}
