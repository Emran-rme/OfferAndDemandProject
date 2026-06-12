using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<DemandRequest> DemandRequests => Set<DemandRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        ApplyBaseEntityConfiguration(modelBuilder);
    }

    private static void ApplyBaseEntityConfiguration(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model
            .GetEntityTypes()
            .Where(e => typeof(BaseEntity).IsAssignableFrom(e.ClrType));

        foreach (var entityType in entityTypes)
        {
            modelBuilder.Entity(entityType.ClrType, builder =>
            {
                builder.Property(nameof(BaseEntity.CreatedAt))
                    .IsRequired();

                builder.Property(nameof(BaseEntity.CreatedUser))
                    .HasMaxLength(100);

                builder.Property(nameof(BaseEntity.UpdatedUser))
                    .HasMaxLength(100);

                builder.Property(nameof(BaseEntity.IsActive))
                    .IsRequired();

                builder.Property(nameof(BaseEntity.IsDeleted))
                    .IsRequired();
            });
        }
    }
}