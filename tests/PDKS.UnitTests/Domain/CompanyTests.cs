
using PDKS.Domain.Entities;
using Xunit;

namespace PDKS.UnitTests.Domain;

public sealed class CompanyTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesActiveCompany()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        // Act
        var company = new Company(
            tenantId,
            "  Örnek Firma  ",
            "  firma01  ");

        // Assert
        Assert.NotEqual(Guid.Empty, company.Id);
        Assert.Equal(tenantId, company.TenantId);
        Assert.Equal("Örnek Firma", company.Name);
        Assert.Equal("FIRMA01", company.Code);
        Assert.True(company.IsActive);
        Assert.InRange(
            company.CreatedAtUtc,
            DateTime.UtcNow.AddMinutes(-1),
            DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyTenantId_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Company(
                Guid.Empty,
                "Örnek Firma",
                "FIRMA01"));

        Assert.Equal("tenantId", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_ThrowsArgumentException(
        string name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Company(
                Guid.NewGuid(),
                name,
                "FIRMA01"));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithEmptyCode_ThrowsArgumentException(
        string code)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Company(
                Guid.NewGuid(),
                "Örnek Firma",
                code));

        Assert.Equal("code", exception.ParamName);
    }

    [Fact]
    public void Constructor_CreatesDifferentIdentifiers()
    {
        var tenantId = Guid.NewGuid();

        var first = new Company(tenantId, "Firma A", "A");
        var second = new Company(tenantId, "Firma B", "B");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_AssignsCompanyToSpecifiedTenant()
    {
        var firstTenant = new Tenant("Müşteri A", "MUSTERI_A");
        var secondTenant = new Tenant("Müşteri B", "MUSTERI_B");

        var firstCompany = new Company(
            firstTenant.Id,
            "Firma A",
            "FIRMA_A");

        var secondCompany = new Company(
            secondTenant.Id,
            "Firma B",
            "FIRMA_B");

        Assert.Equal(firstTenant.Id, firstCompany.TenantId);
        Assert.Equal(secondTenant.Id, secondCompany.TenantId);
        Assert.NotEqual(firstCompany.TenantId, secondCompany.TenantId);
    }
}
