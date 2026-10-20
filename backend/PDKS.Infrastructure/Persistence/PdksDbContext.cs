
using Microsoft.EntityFrameworkCore;
using PDKS.Domain.Entities;

namespace PDKS.Infrastructure.Persistence;

public sealed class PdksDbContext : DbContext
{
    public PdksDbContext(DbContextOptions<PdksDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("tenants");

            entity.HasKey(tenant => tenant.Id);

            entity.Property(tenant => tenant.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(tenant => tenant.Code)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(tenant => tenant.Code)
                .IsUnique();

            entity.Property(tenant => tenant.IsActive)
                .IsRequired();

            entity.Property(tenant => tenant.CreatedAtUtc)
                .IsRequired();
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("companies");

            entity.HasKey(company => company.Id);

            entity.Property(company => company.TenantId)
                .IsRequired();

            entity.Property(company => company.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(company => company.Code)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(company => new
            {
                company.TenantId,
                company.Code
            })
                .IsUnique();

            entity.Property(company => company.IsActive)
                .IsRequired();

            entity.Property(company => company.CreatedAtUtc)
                .IsRequired();

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(company => company.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
