using Lab1Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lab1Api.Data.Configurations;

internal class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasMany(g => g.Studios)
            .WithMany(s => s.Games)
            .UsingEntity("GameStudios");

        builder.HasMany(g => g.Tags)
            .WithMany(t => t.Games)
            .UsingEntity("GameTags");
    }
}