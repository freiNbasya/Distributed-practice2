namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

internal sealed class PassesDesignTimeDbContextFactory : IDesignTimeDbContextFactory<PassesPersistence>
{
    public PassesPersistence CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PassesPersistence>();
        optionsBuilder.UseNpgsql("Host=localhost:5432;Database=fitnet;Username=postgres;Password=mysecretpassword");

        return new PassesPersistence(optionsBuilder.Options);
    }
}
