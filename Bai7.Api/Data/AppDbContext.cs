using Bai7.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai7.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Food> Foods => Set<Food>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.Property(user => user.Username).UseCollation("NOCASE").HasMaxLength(50).IsRequired();
            entity.HasIndex(user => user.Username).IsUnique();
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.Property(user => user.FullName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
        });

        modelBuilder.Entity<Food>(entity =>
        {
            entity.Property(food => food.Name).HasMaxLength(120).IsRequired();
            entity.Property(food => food.Description).HasMaxLength(1000).IsRequired();
            entity.Property(food => food.Address).HasMaxLength(300).IsRequired();
            entity.Property(food => food.ImageUrl).HasMaxLength(2048).IsRequired();
            entity.HasOne(food => food.User)
                .WithMany(user => user.Foods)
                .HasForeignKey(food => food.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
