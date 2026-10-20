
using Microsoft.EntityFrameworkCore;
using PDKS.Domain.Entities;
using PDKS.Infrastructure.Persistence;

namespace PDKS.UnitTests.Infrastructure;

public sealed class PdksDbContextModelTests
{
    private static PdksDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<PdksDbContext>()
            .UseNpgsql("Host=localhost;Database=pdks_model_test;Username=unused;Password=unused")
            .Options;

        return new PdksDbContext(options);
    }

    [Fact]
    public void Model_ContainsTenantAndCompanyEntities()
    {
        using var context = CreateContext();

        Assert.NotNull(context.Model.FindEntityType(typeof(Tenant)));
        Assert.NotNull(context.Model.FindEntityType(typeof(Company)));
    }

    [Fact]
    public void Company_TenantIdAndCode_HaveUniqueCompositeIndex()
    {
        using var context = CreateContext();

        var companyEntity = context.Model.FindEntityType(typeof(Company));

        Assert.NotNull(companyEntity);

        var uniqueIndex = companyEntity.GetIndexes()
            .SingleOrDefault(index =>
                index.IsUnique &&
                index.Properties.Select(property => property.Name)
                    .SequenceEqual(new[]
                    {
                        nameof(Company.TenantId),
                        nameof(Company.Code)
                    }));

        Assert.NotNull(uniqueIndex);
    }

    [Fact]
    public void Tenant_Code_HasUniqueIndex()
    {
        using var context = CreateContext();

        var tenantEntity = context.Model.FindEntityType(typeof(Tenant));

        Assert.NotNull(tenantEntity);

        var uniqueIndex = tenantEntity.GetIndexes()
            .SingleOrDefault(index =>
                index.IsUnique &&
                index.Properties.Count == 1 &&
                index.Properties[0].Name == nameof(Tenant.Code));

        Assert.NotNull(uniqueIndex);
    }

    [Fact]
    public void Company_ReferencesTenant_WithRestrictDelete()
    {
        using var context = CreateContext();

        var companyEntity = context.Model.FindEntityType(typeof(Company));

        Assert.NotNull(companyEntity);

        var foreignKey = companyEntity.GetForeignKeys()
            .SingleOrDefault(key =>
                key.PrincipalEntityType.ClrType == typeof(Tenant) &&
                key.Properties.Count == 1 &&
                key.Properties[0].Name == nameof(Company.TenantId));

        Assert.NotNull(foreignKey);
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
        Assert.True(foreignKey.IsRequired);
    }
}
