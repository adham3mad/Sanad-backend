using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Configurations;

public sealed class LawConfiguration : IEntityTypeConfiguration<Law>
{
    public void Configure(EntityTypeBuilder<Law> builder)
    {
        builder.Property(l => l.Title).IsRequired();
    }
}
