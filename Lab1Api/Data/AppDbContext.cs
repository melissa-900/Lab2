using Lab1Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace Lab1Api.Data;

public class AppDbContext : DbContext
{
    public DbSet<Studio> Studios => Set<Studio>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Game> Games => Set<Game>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}