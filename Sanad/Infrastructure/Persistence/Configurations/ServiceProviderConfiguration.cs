using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceProviderEntity = Sanad.Models.Data.ServiceProvider;

namespace Sanad.Infrastructure.Persistence.Configurations;

public sealed class ServiceProviderConfiguration : IEntityTypeConfiguration<ServiceProviderEntity>
{
    public void Configure(EntityTypeBuilder<ServiceProviderEntity> builder)
    {
        builder.HasOne(sp => sp.User)
            .WithOne(u => u.ServiceProvider)
            .HasForeignKey<ServiceProviderEntity>(sp => sp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
