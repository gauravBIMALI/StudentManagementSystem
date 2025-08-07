using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public class SeedData
    {
        public static async Task SeedDatabase(IServiceProvider serviceProvider)
        {
            //var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            //var userManager = serviceProvider.GetRequiredService<UserManager<Users>>();
            //// Create roles if they do not exist
            //string[] roleNames = { "Admin", "Student", "Teacher" };
            //foreach (var roleName in roleNames)
            //{
            //    if (!await roleManager.RoleExistsAsync(roleName))
            //    {
            //        await roleManager.CreateAsync(new IdentityRole(roleName));
            //    }
            //}
            //// Create default admin user
            //var adminUser = new Users
            //{
            //    UserName = "admin@example.com",
            //    Email = "admin@example.com",
            //    EmailConfirmed = true
            //};
            //var result = await userManager.CreateAsync(adminUser, "Admin@123");
            //if (result.Succeeded)
            //{
            //    await userManager.AddToRoleAsync(adminUser, "Admin");
            //}

            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedData>>();


            // Ensure the database is created
            try
            {
                logger.LogInformation("Ensuring database is created...");
                await context.Database.EnsureCreatedAsync();

                //adding roles now
                //string[] roleNames = { "Admin", "Student", "Teacher" };
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("Student"));
                await roleManager.CreateAsync(new IdentityRole("Teacher"));
                logger.LogInformation("Roles created successfully.");

                // Adding default admin user
                logger.LogInformation("Creating default admin user...");
                var adminEmail = "admin@example.com";
                if (await userManager.FindByEmailAsync(adminEmail) == null)
                {
                    var adminUsers = new Users
                    {
                        UserName = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        NormalizedUserName = adminEmail.ToUpper(),
                        PasswordHash = userManager.PasswordHasher.HashPassword(null, "Admin@123"), // Hash the password
                        Email = adminEmail,
                        EmailConfirmed = true,
                        FullName = "Admin User",
                        DOB = new DateOnly(1990, 11, 06), // Example date of birth
                        Address = "Biratnagar-1",
                        SecurityStamp = Guid.NewGuid().ToString() // Ensure SecurityStamp is set
                    };
                    var result = await userManager.CreateAsync(adminUsers, "Admin@123 ");


                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUsers, "Admin");
                        logger.LogInformation("Default admin user created successfully.");
                    }
                    else
                    {
                        logger.LogError("Failed to create default admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }

            }

            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating the database.");
                throw;
            }

        }
        private static async Task CreateRoleIfNotExists(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded)
                {
                    Console.WriteLine($"Role '{roleName}' created successfully.");
                }
                else
                {
                    Console.WriteLine($"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}
