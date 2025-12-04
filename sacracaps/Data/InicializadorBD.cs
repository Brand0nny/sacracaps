using System;
using Microsoft.AspNetCore.Identity;

namespace sacracaps.Data;

public static class InicializadorBD
{
    public static async Task Inicializar(IServiceProvider serviceProvider)
    {
        // Recuperamos los gestores de Usuarios y Roles
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string rolAdmin = "Admin";
        if (!await roleManager.RoleExistsAsync(rolAdmin))
        {
            await roleManager.CreateAsync(new IdentityRole(rolAdmin));
        }

        string rolCliente = "Cliente";
        if (!await roleManager.RoleExistsAsync(rolCliente))
        {
            await roleManager.CreateAsync(new IdentityRole(rolCliente));
        }

        var emailAdmin = "admin@sacracaps.com";
        var usuarioAdmin = await userManager.FindByEmailAsync(emailAdmin);

        if (usuarioAdmin == null)
        {
            usuarioAdmin = new IdentityUser
            {
                UserName = emailAdmin,
                Email = emailAdmin,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(usuarioAdmin, "Admin123*"); 
            
            await userManager.AddToRoleAsync(usuarioAdmin, rolAdmin);
        }
    }
}