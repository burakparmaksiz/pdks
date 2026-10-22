
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PDKS.Infrastructure.Persistence;

public sealed class PdksDbContextFactory
    : IDesignTimeDbContextFactory<PdksDbContext>
{
    public PdksDbContext CreateDbContext(string[] args)
    {
        const string designTimeConnectionString =
            "Host=localhost;Port=5432;Database=pdks_design_time;Username=pdks_design_time";

        var options = new DbContextOptionsBuilder<PdksDbContext>()
            .UseNpgsql(designTimeConnectionString)
            .Options;

        return new PdksDbContext(options);
    }
}
