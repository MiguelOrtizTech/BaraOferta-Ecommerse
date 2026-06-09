using Microsoft.AspNetCore.Identity;

namespace BaraOferta.Service.Data
{
    public static class IdentitySeedData
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string adminEmail = "admin@baraoferta.com";
            string adminPass = "M1#ig3!2u*7e!2Orlz4It1&5!1el#7$g%2A9n";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail, 
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Administrador principal",
                    PhoneNumber = "5555555555",
                };

                var result = await userManager.CreateAsync(newAdmin, adminPass);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin,"Admin");
                }
            }
        }
    }
}
