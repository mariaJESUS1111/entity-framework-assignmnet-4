using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Models;

namespace NationalBankManagementSystem.Data.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FullName).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(200).IsRequired();
        builder.Property(m => m.PhoneNumber).HasMaxLength(30).IsRequired();
        builder.Property(m => m.HireDate).IsRequired();

        builder.HasData(
            new Manager { Id = 1, FullName = "Hany Abdelrahman", Email = "hany.abdelrahman@nationalbank.example.com", PhoneNumber = "01001112233", HireDate = new DateTime(2021, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Manager { Id = 2, FullName = "Salma Ibrahim", Email = "salma.ibrahim@nationalbank.example.com", PhoneNumber = "01204445566", HireDate = new DateTime(2022, 7, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Code);
        builder.Property(b => b.Code).HasMaxLength(20).IsRequired();
        builder.Property(b => b.Name).HasMaxLength(150).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(300).IsRequired();
        builder.Property(b => b.PhoneNumber).HasMaxLength(30).IsRequired();

        builder.HasOne(b => b.Manager)
               .WithOne(m => m.Branch)
               .HasForeignKey<Branch>(b => b.ManagerId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(b => b.Accounts)
               .WithOne(a => a.Branch)
               .HasForeignKey(a => a.BranchCode)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "10 Tahrir Square, Cairo, Egypt", PhoneNumber = "0227941001", ManagerId = 1 },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "45 Saad Zaghloul St, Alexandria, Egypt", PhoneNumber = "034862002", ManagerId = 2 }
        );
    }
}

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.FullName).HasMaxLength(150).IsRequired();
        builder.Property(c => c.NationalId).HasMaxLength(30).IsRequired();
        builder.HasIndex(c => c.NationalId).IsUnique();
        builder.Property(c => c.DateOfBirth).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(200).IsRequired();
        builder.Property(c => c.PhoneNumber).HasMaxLength(30).IsRequired();
        builder.Property(c => c.Address).HasMaxLength(300).IsRequired();
        builder.Property(c => c.CustomerType).IsRequired();
    }
}

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.AccountNumber);
        builder.Property(a => a.AccountNumber).HasMaxLength(50).IsRequired();
        builder.Property(a => a.CurrentBalance).HasPrecision(18, 2).IsRequired();
        builder.Property(a => a.AccountType).IsRequired();
        builder.Property(a => a.OpeningDate).IsRequired();
        builder.Property(a => a.BranchCode).HasMaxLength(20).IsRequired();

        builder.HasMany(a => a.Transactions)
               .WithOne(t => t.Account)
               .HasForeignKey(t => t.AccountNumber)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });
        builder.Property(ca => ca.AccountNumber).HasMaxLength(50).IsRequired();
        builder.Property(ca => ca.OwnershipType).IsRequired();
        builder.Property(ca => ca.OwnershipStartDate).IsRequired();
        builder.Property(ca => ca.AccountStatus).IsRequired();

        builder.HasOne(ca => ca.Customer)
               .WithMany(c => c.CustomerAccounts)
               .HasForeignKey(ca => ca.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ca => ca.Account)
               .WithMany(a => a.CustomerAccounts)
               .HasForeignKey(ca => ca.AccountNumber)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.TransactionNumber);
        builder.Property(t => t.TransactionNumber).HasMaxLength(60).IsRequired();
        builder.Property(t => t.TransactionDate).IsRequired();
        builder.Property(t => t.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(t => t.TransactionType).IsRequired();
        builder.Property(t => t.Note).HasMaxLength(400);
        builder.Property(t => t.AccountNumber).HasMaxLength(50).IsRequired();
    }
}
