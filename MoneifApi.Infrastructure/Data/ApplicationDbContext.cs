using Microsoft.EntityFrameworkCore;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Settings> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InviteCode)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(e => e.InviteCode)
                .IsUnique();

            entity.HasMany(e => e.Transactions)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Settings)
                .WithOne(e => e.User)
                .HasForeignKey<Settings>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            entity.Property(e => e.Type)
                .HasConversion(
                    v => v.ToString(),
                    v => Enum.Parse<TransactionType>(v))
                .IsRequired();
            entity.Property(e => e.Category)
                .HasMaxLength(100);
            entity.Property(e => e.Date)
                .IsRequired();

            entity.HasIndex(e => new { e.UserId, e.Date });
            entity.HasIndex(e => e.IsDeleted);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        modelBuilder.Entity<Settings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ExcellentThreshold)
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            entity.Property(e => e.GoodThreshold)
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            entity.Property(e => e.PoorThreshold)
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            entity.Property(e => e.Theme)
                .HasConversion(
                    v => v.ToString(),
                    v => Enum.Parse<Theme>(v))
                .IsRequired();

            entity.HasIndex(e => e.UserId)
                .IsUnique();
        });
    }
}