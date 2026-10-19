
using PDKS.Domain.Entities;
using Xunit;

namespace PDKS.UnitTests.Domain;

public sealed class TenantTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesActiveTenant()
    {
        // Arrange
        const string name = "  Örnek Müşteri  ";
        const string code = "  musteri01  ";

        // Act
        var tenant = new Tenant(name, code);

        // Assert
        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal("Örnek Müşteri", tenant.Name);
        Assert.Equal("MUSTERI01", tenant.Code);
        Assert.True(tenant.IsActive);
        Assert.True(tenant.CreatedAtUtc <= DateTime.UtcNow);
        Assert.True(tenant.CreatedAtUtc > DateTime.UtcNow.AddMinutes(-1));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_ThrowsArgumentException(
        string name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Tenant(name, "MUSTERI01"));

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
            () => new Tenant("Örnek Müşteri", code));

        Assert.Equal("code", exception.ParamName);
    }

    [Fact]
    public void Constructor_CreatesDifferentIdentifiers()
    {
        var first = new Tenant("Müşteri A", "A");
        var second = new Tenant("Müşteri B", "B");

        Assert.NotEqual(first.Id, second.Id);
    }
}
