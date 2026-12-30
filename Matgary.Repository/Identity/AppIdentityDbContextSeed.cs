using System;
using System.Linq;
using Matgary.Core.Entities.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Deterministic ASP.NET Core Identity seed data.
/// User password hashes use the Identity V3 PBKDF2-HMAC-SHA256 format.
/// These are development-only accounts and must never be used in production.
/// </summary>
public static class AppIdentityDbContextSeed
{
    private const int DemoUserCount = 25;
    private const int FirstAddressId = 1001;

    // All demo users use this development-only password:
    // MatgryDemo@2026!
    // Each row has a distinct salt. The value is already hashed; plaintext
    // passwords are never stored in the database.
    private static readonly string[] PasswordHashes =
    [
        "AQAAAAEAAYagAAAAEOsoUNAudSLsSZ2Hvmh3xFuvuAvQ/wsnsrQkbUZfvdVg8isGauhUANnACbQr5MvJ9g==",
        "AQAAAAEAAYagAAAAEJSfh2+S06EstB2wHOBIWK8fUGipjeiykzDT87UBRH0IGoU07KAPBQSus1v6y5ltUw==",
        "AQAAAAEAAYagAAAAEDdzbPFoZreupj7c59U9BPohb22zEHGJ9LMN2LtmdXWnewudAF/DA34KZ+dD4+htrQ==",
        "AQAAAAEAAYagAAAAEGxMnJrb/+IlnyUZyL0GSNhQR0W2mx3pwaI+gHffwCNV8Gu4iBCAm9qiwDC2nhu8fg==",
        "AQAAAAEAAYagAAAAECDWCEUrIsfOhc8AqI+PZVCsXCXvg4bMw2MkV4fwxLcuHsKtSI5t86G152+4YO4cWA==",
        "AQAAAAEAAYagAAAAEDaj3GT8cPDQtx2FcVSywn0gp5bNwFllldVRlQM2Cz1JkYdCTy0bNmphwRQtft6BFw==",
        "AQAAAAEAAYagAAAAEEiWR4CJhXvE3XE0sqyGuQnLGIzAQ1DOlUmHbfcw6KxJdE8orvuhwC5w+vkqDNk3Qg==",
        "AQAAAAEAAYagAAAAELmWblhc5uV1T/MbarsKMPFYyPUfaiS7IrwsVyG+x5py2X72g+ea3i1bI3WdJEUQFQ==",
        "AQAAAAEAAYagAAAAEAXYsmMZdgXt09L/VH1wZ81VMcArFw9WXMPtW51jYrANZa56itlPxCyFubB36kB8Aw==",
        "AQAAAAEAAYagAAAAENaYMo1YCrJG6BPG3hKq6e7VYwT4QTmTBQV9cJSx2H+71D+mxJrh5wVKBzaYR7LpFw==",
        "AQAAAAEAAYagAAAAEHuSW8Dc0vamm0XHHe/gbVqCE8DTcWyeYRmwfdhZc5CZ6PbzwTQRGNYZqBGto/1NdA==",
        "AQAAAAEAAYagAAAAEK34xc2ytDm5O3JgsWoMQZtVl0d4ApcL5QfH0pP2s3zp/GmGEUkJfGHCoiiiG2Y4PQ==",
        "AQAAAAEAAYagAAAAEGztZ/ZjX82DydEI3SDu46V+DWRp04fQQni4qaOcrJ8Qis3k7xOAmjjHLuMMAZ4Pww==",
        "AQAAAAEAAYagAAAAELLhTl0grB+k8iKOSmp5+l4O9QzRx66OjZmZP0lSk9/zPZhuAbbvbBOVYRASXedVbw==",
        "AQAAAAEAAYagAAAAEGcx1UGUQmRAgkkIe7Zo6XTg5VAk9hMDdyiGmmHXlEWNVGIYi3fWvmthkXsW5fvsbA==",
        "AQAAAAEAAYagAAAAEMUddwQoBCEMpK+EtRVkXxR1a7Ed7+8ka7i+q4gZBlmngqVQS5ZtYRH8gsAsqNaYcw==",
        "AQAAAAEAAYagAAAAEH8gBSf/42DeUTYdfgw3+9odliPvO7uoPeSjw0zCQBzig1GnSiZelcaxFmtdiBGH8A==",
        "AQAAAAEAAYagAAAAEK7FlDwCuITqDuLjYh3ntP7HO6BnKvzV6Jy0/Hgk4QePpwF8ACiy3DFRBrgfAP8r2w==",
        "AQAAAAEAAYagAAAAEL3F2wZXEhfgcok5V6yaQI1E4F7zobX1NUhJAw9D0g7DqTbXNpkh+TofOSP3jBC36w==",
        "AQAAAAEAAYagAAAAEAyZgzA1xz0C4s5n5i4HQKQPISOYIhktfGKgCXPxIJWEH9tba91sTGCPOi+YQzMS/w==",
        "AQAAAAEAAYagAAAAEEj780V5n5fveb23hdtiCKxa7+Kac5zxt1DTvMQ96UJTRcb1IngKoOsQGkheOdmThw==",
        "AQAAAAEAAYagAAAAEJlGaze8Pr6+zP7wPrNd37zKNg7vyi+R1FH1K8Id5tAEGw8UnK5P0kC0xPWmsKV/UA==",
        "AQAAAAEAAYagAAAAEJGbcQ6EpYV07g1Mb1Ok5R/Wk9iJXU88cfekFHIqCVxVjf5h/uOu5eSM/h9Ypff7YQ==",
        "AQAAAAEAAYagAAAAEA1dpE9JsSPPAAzH3UFdHxkgfapviOpek/+I89fV9GlDnxGGPdL/w54ygbfOYI0ngg==",
        "AQAAAAEAAYagAAAAELvzOs19ltawRxDXS7oIXZjC6UzqHCYZRRb/Qbm1Hv2jDwa2373kBRFG42kB3Dtf2w=="
    ];

    /// <summary>
    /// Adds Identity users, roles, user-role links, and addresses to the
    /// Identity EF model. A migration will insert the rows.
    /// </summary>
    public static void SeedModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>().HasData(CreateUsers());
        modelBuilder.Entity<IdentityRole>().HasData(CreateRoles());
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(CreateUserRoles());
        modelBuilder.Entity<Address>().HasData(CreateAddresses());
    }

    public static string GetDemoUserId(int index) =>
        $"00000000-0000-0000-0000-{index:D12}";

    private static ApplicationUser[] CreateUsers() =>
        Enumerable.Range(1, DemoUserCount).Select(index => new ApplicationUser
        {
            Id = GetDemoUserId(index),
            UserName = $"demo.user{index:00}",
            NormalizedUserName = $"DEMO.USER{index:00}",
            Email = $"demo.user{index:00}@matgry.local",
            NormalizedEmail = $"DEMO.USER{index:00}@MATGRY.LOCAL",
            EmailConfirmed = true,
            PasswordHash = PasswordHashes[index - 1],
            SecurityStamp = GetStableGuid(2000 + index),
            ConcurrencyStamp = GetStableGuid(3000 + index),
            PhoneNumber = $"+20100000{index:0000}",
            PhoneNumberConfirmed = true,
            TwoFactorEnabled = false,
            LockoutEnabled = true,
            AccessFailedCount = 0
        }).ToArray();

    private static IdentityRole[] CreateRoles()
    {
        string[] roleNames = ["Admin", "Customer", "Seller", "Support", "Warehouse"];

        return roleNames.Select((name, index) => new IdentityRole
        {
            Id = GetRoleId(index + 1),
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = GetRoleId(index + 1)
        }).ToArray();
    }

    private static IdentityUserRole<string>[] CreateUserRoles() =>
        Enumerable.Range(1, DemoUserCount).Select(index => new IdentityUserRole<string>
        {
            UserId = GetDemoUserId(index),
            RoleId = GetRoleId(GetRoleNumber(index))
        }).ToArray();

    private static Address[] CreateAddresses() =>
        Enumerable.Range(1, DemoUserCount).Select(index => new Address
        {
            Id = FirstAddressId + index - 1,
            FirstName = $"DemoFirst{index:00}",
            LastName = $"DemoLast{index:00}",
            Street = $"{index} Sample Street",
            City = index % 2 == 0 ? "Giza" : "Cairo",
            Country = "Egypt",
            PhoneNumber = $"+20100000{index:0000}",
            UserId = GetDemoUserId(index),
            User = null!
        }).ToArray();

    private static int GetRoleNumber(int userIndex) => userIndex switch
    {
        1 => 1,       // Admin
        21 => 3,      // Seller
        22 => 4,      // Support
        23 => 5,      // Warehouse
        _ => 2        // Customer
    };

    private static string GetRoleId(int index) =>
        $"10000000-0000-0000-0000-{index:D12}";

    private static string GetStableGuid(int value) =>
        $"20000000-0000-0000-0000-{value:D12}";
}
