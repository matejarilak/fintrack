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
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();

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
                   "CK_Accounts_OpeningBalance",
                   "CAST(OpeningBalance AS NUMERIC) >= 0");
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

        modelBuilder.Entity<Transaction>(transaction =>
        {
            transaction.ToTable("Transactions");

            transaction.HasDiscriminator<string>("Kind")
                .HasValue<IncomeTransaction>("Income")
                .HasValue<ExpenseTransaction>("Expense")
                .HasValue<TransferTransaction>("Transfer");

            transaction.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            transaction.HasOne(t => t.Account)
                .WithMany()
                .HasForeignKey(t => new { t.UserId, t.AccountId })
                .HasPrincipalKey(a => new { a.UserId, a.Id })
                .OnDelete(DeleteBehavior.Restrict);


            transaction.ToTable("Transactions", table =>
            {
                table.HasCheckConstraint(
                    "CK_Transactions_Amount",
                    "CAST(Amount AS NUMERIC) > 0");

                table.HasCheckConstraint(
                    "CK_Transactions_Kind",
                    """
                    (
                        Kind IN ('Income', 'Expense')
                        AND CategoryId IS NOT NULL
                        AND DestinationAccountId IS NULL
                    )
                    OR
                    (
                        Kind = 'Transfer'
                        AND CategoryId IS NULL
                        AND DestinationAccountId IS NOT NULL
                        AND DestinationAccountId <> AccountId
                    )
                    """);
            });
        });

        modelBuilder.Entity<IncomeTransaction>(income =>
        {
            income.Property(t => t.CategoryId)
                .HasColumnName("CategoryId");

            income.HasOne(t => t.Category)
                .WithMany()
                .HasForeignKey(t => new { t.UserId, t.CategoryId })
                .HasPrincipalKey(c => new { c.UserId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseTransaction>(expense =>
        {
            expense.Property(t => t.CategoryId)
                .HasColumnName("CategoryId");

            expense.HasOne(t => t.Category)
                .WithMany()
                .HasForeignKey(t => new { t.UserId, t.CategoryId })
                .HasPrincipalKey(c => new { c.UserId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TransferTransaction>(transfer =>
        {
            transfer.HasOne(t => t.DestinationAccount)
                .WithMany()
                .HasForeignKey(t => new { t.UserId, t.DestinationAccountId })
                .HasPrincipalKey(a => new { a.UserId, a.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<Budget>(budget =>
        {
            budget.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            budget.HasOne(b => b.Category)
                .WithMany()
                .HasForeignKey(b => new { b.UserId, b.CategoryId })
                .HasPrincipalKey(c => new { c.UserId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);

            budget.HasIndex(b => new { b.UserId, b.CategoryId, b.Year, b.Month })
                .IsUnique();

            budget.ToTable("Budgets", table =>
            {
                table.HasCheckConstraint(
                    "CK_Budgets_Limit",
                    "CAST(\"Limit\" AS NUMERIC) > 0");

                table.HasCheckConstraint(
                    "CK_Budgets_Year",
                    "\"Year\" BETWEEN 1 AND 9999");

                table.HasCheckConstraint(
                    "CK_Budgets_Month",
                    "\"Month\" BETWEEN 1 AND 12");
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