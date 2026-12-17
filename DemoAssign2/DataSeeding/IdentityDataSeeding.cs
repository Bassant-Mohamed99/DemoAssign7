using DemoAssign2.Enteties.Identity;
using Microsoft.AspNetCore.Identity;

namespace DemoAssign2.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "Gymadmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "0123456789"
                };
                var admin = new ApplicationUser
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "0107654321"
                };
                var admin2 = new ApplicationUser
                {
                    FirstName = "Aliaa",
                    LastName = "Tarek",
                    UserName = "AliaaTarek",
                    Email = "aliaatarek25@gmail.com",
                    PhoneNumber = "0111111111"
                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                 result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                 result = await userManager.CreateAsync(admin2, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin2, "Admin");

                logger.LogInformation("seed Identity Users.");
            }
        }
    }
}
