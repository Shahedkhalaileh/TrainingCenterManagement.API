using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace TrainingCenterManagement.API.Data.Identity;

public static class IdentityRoleSeeder
{
    private static readonly string[] Roles =
    {
        "Admin",
        "Instructor",
        "Student"
    };

    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        var roleManager =
            serviceProvider.GetRequiredService<
                RoleManager<IdentityRole>>();

        foreach (var roleName in Roles)
        {
            var roleExists =
                await roleManager.RoleExistsAsync(roleName);

            if (roleExists)
            {
                continue;
            }

            var result = await roleManager.CreateAsync(
                new IdentityRole(roleName));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {errors}");
            }
        }
    }
}