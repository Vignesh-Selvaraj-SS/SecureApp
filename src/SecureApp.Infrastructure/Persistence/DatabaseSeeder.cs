using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Entities;
using SecureApp.Domain.Enums;

namespace SecureApp.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        // 1. Seed Roles
        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole == null)
        {
            adminRole = new Role { Name = "Admin", Description = "Full administrator access." };
            context.Roles.Add(adminRole);
        }

        var managerRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Manager");
        if (managerRole == null)
        {
            managerRole = new Role { Name = "Manager", Description = "Manager level access." };
            context.Roles.Add(managerRole);
        }

        var userRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
        if (userRole == null)
        {
            userRole = new Role { Name = "User", Description = "Standard user access." };
            context.Roles.Add(userRole);
        }

        await context.SaveChangesAsync();

        // 2. Seed Admin User
        var adminEmail = "admin@secureapp.com";
        var adminExists = await context.Users.AnyAsync(u => u.Email == adminEmail);
        if (!adminExists)
        {
            var adminUser = new User
            {
                Email = adminEmail,
                PasswordHash = passwordHasher.HashPassword("Admin123!"),
                FirstName = "System",
                LastName = "Admin",
                PhoneNumber = "+100000000",
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            adminUser.Roles.Add(adminRole);
            context.Users.Add(adminUser);
        }

        // 3. Seed Manager User
        var managerEmail = "manager@secureapp.com";
        var managerExists = await context.Users.AnyAsync(u => u.Email == managerEmail);
        if (!managerExists)
        {
            var managerUser = new User
            {
                Email = managerEmail,
                PasswordHash = passwordHasher.HashPassword("Manager123!"),
                FirstName = "System",
                LastName = "Manager",
                PhoneNumber = "+111111111",
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            managerUser.Roles.Add(managerRole);
            context.Users.Add(managerUser);
        }

        // 4. Seed Standard User
        var userEmail = "user@secureapp.com";
        var userExists = await context.Users.AnyAsync(u => u.Email == userEmail);
        if (!userExists)
        {
            var standardUser = new User
            {
                Email = userEmail,
                PasswordHash = passwordHasher.HashPassword("User123!"),
                FirstName = "System",
                LastName = "User",
                PhoneNumber = "+122222222",
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            standardUser.Roles.Add(userRole);
            context.Users.Add(standardUser);
        }

        await context.SaveChangesAsync();
    }
}
