using Lokivo.Application.Common;
using Lokivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Persistence.Seeders
{
    public static class SystemRoleSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                SystemRoles.SystemAdmin,
                SystemRoles.OrganizationAdmin,
                SystemRoles.Employee,
                SystemRoles.Tenant,
                SystemRoles.PropertyOwner,
                SystemRoles.Maintenance
            };

            foreach(var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException($"Nie można utworzyż roli {role}");
                    }
                }
            }
        }
    }
}
