using ClientDesk.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClientDesk.Infrastructure;

public sealed record SeedSettings(string? AdminEmail, string? AdminPassword, string? DemoClientEmail, string? DemoClientPassword);

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, SeedSettings settings)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var roles = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var db = sp.GetRequiredService<AppDbContext>();

        foreach (var name in new[] { Roles.Admin, Roles.Client })
            if (!await roles.RoleExistsAsync(name))
                await roles.CreateAsync(new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = name });

        await EnsureUserAsync(settings.AdminEmail, settings.AdminPassword, "Administrator", Roles.Admin, null);

        var acme = await db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Name == "Acme Corp");
        if (acme is not null)
            await EnsureUserAsync(settings.DemoClientEmail, settings.DemoClientPassword, "Acme Demo User", Roles.Client, acme.Id);

        async Task EnsureUserAsync(string? email, string? password, string fullName, string role, Guid? clientId)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
            email = email.Trim().ToLowerInvariant();
            if (await users.FindByEmailAsync(email) is not null) return;

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true,
                FullName = fullName, ClientId = clientId,
            };
            var created = await users.CreateAsync(user, password);
            if (created.Succeeded) await users.AddToRoleAsync(user, role);
            else logger.LogError("Seeding user {Email} failed: {Errors}", email, string.Join(" ", created.Errors.Select(e => e.Description)));
        }
    }
}