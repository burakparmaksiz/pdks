
namespace PDKS.Domain.Entities;

public sealed class Company
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; }

    public string Code { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Company()
    {
        Name = string.Empty;
        Code = string.Empty;
    }

    public Company(Guid tenantId, string name, string code)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException(
                "Geçerli bir tenant kimliği gereklidir.",
                nameof(tenantId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Firma adı boş olamaz.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Firma kodu boş olamaz.",
                nameof(code));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
