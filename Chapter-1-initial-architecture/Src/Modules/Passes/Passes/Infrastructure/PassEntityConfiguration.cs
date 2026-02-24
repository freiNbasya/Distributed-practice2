namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EvolutionaryArchitecture.Fitnet.Passes.Domain;

internal sealed class PassEntityConfiguration : IEntityTypeConfiguration<Pass>
{
    public void Configure(EntityTypeBuilder<Pass> builder)
    {
        builder.ToTable("Passes");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.CustomerId).IsRequired();
        builder.Property(p => p.From).IsRequired();
        builder.Property(p => p.To).IsRequired();
    }
}
