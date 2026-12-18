using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Models;

namespace NationalBankManagementSystem.Data;

public class BankDbContext : DbContext
{
    private const string DefaultConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=NationalBankManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public BankDbContext() { }

    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(DefaultConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);
    }
}
