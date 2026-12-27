using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sanad.Models.Data;

namespace Sanad.Infrastructure.Persistence.Configurations;

public sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.HasOne(a => a.Law)
            .WithMany(l => l.Articles)
            .HasForeignKey(a => a.LawId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
