
using Campus360.Models;
using Microsoft.AspNetCore.Identity;

namespace Campus360.Seeders
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<int>>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

            // 1. Create roles
            string[] roles = { "Admin", "Faculty", "Student" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole<int>(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            $"Failed to create role {role}: " +
                            string.Join(", ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // 2. Read initial Admin details from configuration
            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            var email = configuration["AdminSeed:Email"];
            var password = configuration["AdminSeed:Password"];

            // Skip Admin creation if credentials are not configured
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            // 3. Check whether Admin already exists
            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new User
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = configuration["AdminSeed:FirstName"] ?? "System",
                    LastName = configuration["AdminSeed:LastName"] ?? "Admin",
                    Address = configuration["AdminSeed:Address"] ?? "Campus360",
                    PhoneNumber = configuration["AdminSeed:PhoneNumber"],
                    CreatedOn = DateTime.Now
                };

                var result = await userManager.CreateAsync(
                    admin, password);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Admin creation failed: " +
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }
            }

            // 4. Assign Admin role
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Admin role assignment failed: " +
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
