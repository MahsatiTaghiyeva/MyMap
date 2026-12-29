using Microsoft.EntityFrameworkCore;
using MyMap.Web.Models;

namespace MyMap.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<UserCountry> UserCountries => Set<UserCountry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserCountry>()
            .HasOne(uc => uc.User)
            .WithMany()
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserCountry>()
            .HasOne(uc => uc.Country)
            .WithMany(c => c.UserCountries)
            .HasForeignKey(uc => uc.CountryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserCountry>()
            .HasIndex(uc => new { uc.UserId, uc.CountryId })
            .IsUnique();
    }
}