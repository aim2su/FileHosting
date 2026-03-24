using FileHosting.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileHosting.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    public DbSet<FileEntity> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FileEntity>()
            .HasIndex(f => f.UniqueSlug)
            .IsUnique();

        modelBuilder.Entity<FileEntity>()
            .Property(f => f.FileSize)
            .HasPrecision(18, 2);
    }
}
