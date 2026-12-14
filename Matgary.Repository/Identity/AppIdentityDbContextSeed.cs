
using Matgary.Core.Entities.Entity;
using Microsoft.AspNetCore.Identity;

public static class AppIdentityDbContextSeed
{
    public static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager)
    {
        if (await userManager.FindByNameAsync("amfathy") == null)
        {
            var user = new ApplicationUser()
            {
                DisplayName = "Ahmed Mohamed",
                Email = "ahmed@example.com",
                UserName = "amfathy",
                PhoneNumber = "01000000000"
            };

            var result = await userManager.CreateAsync(
                user,
                "Ahmed@123"
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description)
                );

                throw new Exception(
                    $"User seeding failed: {errors}"
                );
            }
        }
    }
}
