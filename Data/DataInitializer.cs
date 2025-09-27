using Microsoft.AspNetCore.Identity;

namespace pc2_vargasmedinaRenatoSebastian.Data
{
    public static class DataInitializer
    {
        public static async Task SeedRolesAndUsers(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Crear rol Broker si no existe
            const string brokerRole = "Broker";
            if (!await roleManager.RoleExistsAsync(brokerRole))
            {
                await roleManager.CreateAsync(new IdentityRole(brokerRole));
            }

            // Crear usuario broker de prueba si no existe
            const string brokerEmail = "broker@inmobiliaria.com";
            var brokerUser = await userManager.FindByEmailAsync(brokerEmail);
            
            if (brokerUser == null)
            {
                brokerUser = new IdentityUser
                {
                    UserName = brokerEmail,
                    Email = brokerEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(brokerUser, "Broker123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(brokerUser, brokerRole);
                }
            }
            else
            {
                // Asegurar que el usuario tenga el rol
                if (!await userManager.IsInRoleAsync(brokerUser, brokerRole))
                {
                    await userManager.AddToRoleAsync(brokerUser, brokerRole);
                }
            }
        }
    }
}