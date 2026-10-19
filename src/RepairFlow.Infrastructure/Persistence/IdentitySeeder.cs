using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RepairFlow.Domain.Entities;

namespace RepairFlow.Infrastructure.Persistence
{
    public class IdentitySeeder
    {
        public static readonly string[] Roles = 
            { "Admin", "Manager", "Receptionist","Technician","InventoryStaff","Customer" };

        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            foreach (var role in Roles)
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<int>(role));

            const string adminEmail = "admin@repairflow.local";
            if (await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var admin = new User { UserName = adminEmail, Email = adminEmail, FullName = "System Admin" };
                await userManager.CreateAsync(admin, "Admin#12345"); 
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    
    }
}
