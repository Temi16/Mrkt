using Microsoft.EntityFrameworkCore;
using Mrkt.Domain.Entities;

namespace Mrkt.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<KycRecord> KycRecords => Set<KycRecord>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Email).HasMaxLength(256);
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<KycRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.KycRecords).HasForeignKey(x => x.UserId);
            e.Property(x => x.DocumentUrl).HasMaxLength(1000);
        });

        modelBuilder.Entity<Property>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Agent).WithMany(u => u.Properties).HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
            e.Property(x => x.Title).HasMaxLength(300);
            e.Property(x => x.Location).HasMaxLength(500);
        });

        modelBuilder.Entity<PropertyImage>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Property).WithMany(p => p.Images).HasForeignKey(x => x.PropertyId);
            e.Property(x => x.ImageUrl).HasMaxLength(1000);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.Payments).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Property).WithMany(p => p.Payments).HasForeignKey(x => x.PropertyId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Reference).HasMaxLength(100);
            e.HasIndex(x => x.Reference).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId);
            e.Property(x => x.Token).HasMaxLength(500);
        });
    }
}
