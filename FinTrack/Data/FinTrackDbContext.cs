using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FinTrack.Domain.Models;

namespace FinTrack.Data;

public class FinTrackDbContext : DbContext
{

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<Account>(account =>
        {
            account.HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            account.HasIndex(a => new { a.UserId, a.Name })
            .IsUnique();

            account.ToTable("Accounts", table =>
            {
                table.HasCheckConstraint(
                    "CK_Accounts_OpeningBalanceInParas",
                    "OpeningBalanceInParas >= 0");
            });
        });

        modelBuilder.Entity<Category>(category =>
        {
            category.HasOne(c => c.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(c => c.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            category.HasIndex(c => new { c.UserId, c.Type, c.Name })
                .IsUnique();

            category.ToTable("Categories", table =>
            {
                table.HasCheckConstraint("CK_Categories_Type", "Type IN (1, 2)");
                table.HasCheckConstraint("CK_Categories_Name", "length(trim(Name)) > 0");
            });
        });

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        string folder = Path.Combine(localAppData, "FinTrack");
        Directory.CreateDirectory(folder);

        string dbPath = Path.Combine(folder, "fintrack.db");

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath
        };

        optionsBuilder.UseSqlite(connectionString.ToString());
    }
}