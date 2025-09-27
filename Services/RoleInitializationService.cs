using Microsoft.AspNetCore.Identity;

namespace pc2_vargasmedinaRenatoSebastian.Services
{
    public interface IRoleInitializationService
    {
        Task InitializeRolesAsync();
    }

    public class RoleInitializationService : IRoleInitializationService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<RoleInitializationService> _logger;

        public RoleInitializationService(
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager,
            ILogger<RoleInitializationService> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task InitializeRolesAsync()
        {
            try
            {
                // Crear rol Broker si no existe
                if (!await _roleManager.RoleExistsAsync("Broker"))
                {
                    var brokerRole = new IdentityRole("Broker");
                    var result = await _roleManager.CreateAsync(brokerRole);
                    
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Rol Broker creado exitosamente");
                    }
                    else
                    {
                        _logger.LogError("Error creando rol Broker: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }

                // Crear rol Cliente si no existe (para el futuro)
                if (!await _roleManager.RoleExistsAsync("Cliente"))
                {
                    var clienteRole = new IdentityRole("Cliente");
                    var result = await _roleManager.CreateAsync(clienteRole);
                    
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Rol Cliente creado exitosamente");
                    }
                }

                // Crear usuario Broker de prueba si no existe
                await CreateTestBrokerAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inicializando roles");
            }
        }

        private async Task CreateTestBrokerAsync()
        {
            const string brokerEmail = "broker@inmobiliaria.com";
            const string brokerPassword = "Broker123!";

            var existingBroker = await _userManager.FindByEmailAsync(brokerEmail);
            if (existingBroker == null)
            {
                var brokerUser = new IdentityUser
                {
                    UserName = brokerEmail,
                    Email = brokerEmail,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(brokerUser, brokerPassword);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(brokerUser, "Broker");
                    _logger.LogInformation("Usuario Broker de prueba creado: {Email}", brokerEmail);
                }
                else
                {
                    _logger.LogError("Error creando usuario Broker: {Errors}", 
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}