using AppointmentPlatform.API.Helpers;
using Microsoft.AspNetCore.Identity;

namespace AppointmentPlatform.API.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<long>>>();

            string[] roles =
            {
                Roles.SuperAdmin,
                Roles.Owner,
                Roles.Manager,
                Roles.Staff,
                Roles.Customer
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<long>
                    {
                        Name = role
                    });
                }
            }
        }
    }
}