using Microsoft.EntityFrameworkCore;
using SecResearch.Domain.Entities;
using Pgvector;

namespace SecResearch.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Filing> Filings => Set<Filing>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Ticker).IsUnique();
            entity.Property(e => e.Ticker).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Filing>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SecAccessionNumber).IsUnique();
            entity.Property(e => e.SecAccessionNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FilingType).IsRequired().HasMaxLength(10);

            entity.HasOne<Company>()
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ExtractedText).IsRequired();
            entity.Property(e => e.Embedding)
                .HasColumnType("vector(1536)")
                .HasConversion(
                    v => v == null ? null : new Vector(v),
                    v => v == null ? null : v.ToArray()
                );

            entity.HasOne<Filing>()
                .WithMany()
                .HasForeignKey(e => e.FilingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
