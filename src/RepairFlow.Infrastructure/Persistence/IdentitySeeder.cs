using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RepairFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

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

            //DevicesType SEED
            var db = services.GetRequiredService<RepairFlowDbContext>();
            if (!await db.DeviceTypes.AnyAsync())
            {
                db.DeviceTypes.AddRange(
                    new DeviceType { Name = "Smartphone" },
                    new DeviceType { Name = "Laptop" },
                    new DeviceType { Name = "Tablet" },
                    new DeviceType { Name = "Console" });
                await db.SaveChangesAsync();
            }
        }
    
    }
}
