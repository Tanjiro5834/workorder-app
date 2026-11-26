using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkOrderApi.Data;
using WorkOrderApi.Models;

namespace WorkOrderApp.Data.Seed;

public class DbSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public DbSeeder(
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        await _dbContext.Database.MigrateAsync();

        var adminEmail = _configuration["SeedAdmin:Email"] ?? "admin@workorder.local";
        var adminPassword = _configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var exists = await _dbContext.Users.AnyAsync(u => u.Email == adminEmail);
        if (exists)
        {
            return;
        }

        var admin = new User
        {
            Email = adminEmail.Trim().ToLowerInvariant(),
            Role = Role.Admin
        };

        admin.PasswordHash = _passwordHasher.HashPassword(admin, adminPassword);

        _dbContext.Users.Add(admin);
        await _dbContext.SaveChangesAsync();
    }
}