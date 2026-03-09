using Microsoft.AspNetCore.Identity;

namespace MovieRatingApp.Data
{
    public class IdentitySeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;

        public IdentitySeeder(
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAdminAsync()
        {
            const string adminRole = "Admin";
            const string adminEmail = "admin@test.com";
            const string adminPassword = "@Admin123123!"; 

            if (!await _roleManager.RoleExistsAsync(adminRole))
                await _roleManager.CreateAsync(new IdentityRole(adminRole));

            var user = await _userManager.FindByEmailAsync(adminEmail);
            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await _userManager.CreateAsync(user, adminPassword);
            }

            if (!await _userManager.IsInRoleAsync(user, adminRole))
                await _userManager.AddToRoleAsync(user, adminRole);
        }
    }
}