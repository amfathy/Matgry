using Matgary.Core.Entities.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Matgary.Repository.Identity;

public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public AppIdentityDbContext(
        DbContextOptions<AppIdentityDbContext> options
    ) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly(),
            type => type.Namespace == "Matgary.Repository.Identity.Configurations"
        );

        // Identity users, roles, role links, and user addresses are migration seeds.
        AppIdentityDbContextSeed.SeedModel(modelBuilder);
    }

    public DbSet<Address> Addresses { get; set; }
}
