using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Data;
using NationalBankManagementSystem.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var context = new BankDbContext();
context.Database.Migrate();

bool running = true;
while (running)
{
    PrintMenu();
    string? rawChoice = Console.ReadLine()?.Trim();

    if (!int.TryParse(rawChoice, out int choice))
    {
        PrintError("Invalid input. Please enter a number from the menu.");
        Pause();
        continue;
    }

    switch (choice)
    {
        case 1:
            AddNewCustomer(context);
            Pause();
            break;
        case 2:
            OpenNewAccountForCustomer(context);
            Pause();
            break;
        case 3:
            UpdateAccountStatus(context);
            Pause();
            break;
        case 4:
            RemoveAccountFromCustomer(context);
            Pause();
            break;
        case 5:
            ListAllCustomersWithAccounts(context);
            Pause();
            break;
        case 0:
            running = false;
            Console.WriteLine("Exiting National Bank Management System. Goodbye!");
            break;
        default:
            PrintError("Invalid menu option. Please choose a valid option (0-5).");
            Pause();
            break;
    }
}

static void PrintMenu()
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("        National Bank Management        ");
    Console.WriteLine("========================================");
    Console.WriteLine("1) Add a new Customer");
    Console.WriteLine("2) Open a new Account for a Customer");
    Console.WriteLine("3) Update Account Status (Active / Closed)");
    Console.WriteLine("4) Remove an Account from a Customer");
    Console.WriteLine("5) List all Customers (with accounts)");
    Console.WriteLine("0) Exit");
    Console.WriteLine("========================================");
    Console.Write("Enter choice: ");
}

static void AddNewCustomer(BankDbContext context)
{
    Console.WriteLine("\nAdd New Customer");

    string fullName = ReadNonEmptyString("Full Name: ");
    string nationalId = ReadNonEmptyString("National ID: ");

    if (context.Customers.Any(c => c.NationalId == nationalId))
    {
        PrintError($"A customer with National ID '{nationalId}' already exists.");
        return;
    }

    DateTime dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");
    string email = ReadValidEmail("Email: ");
    string phone = ReadNonEmptyString("Phone: ");
    string address = ReadNonEmptyString("Address: ");

    Console.WriteLine("Customer Type:");
    Console.WriteLine("1) Individual");
    Console.WriteLine("2) Business");
    int typeChoice = ReadIntInRange("Choice: ", 1, 2);
    CustomerType customerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business;

    var customer = new Customer
    {
        FullName = fullName,
        NationalId = nationalId,
        DateOfBirth = dateOfBirth,
        Email = email,
        PhoneNumber = phone,
        Address = address,
        CustomerType = customerType
    };

    context.Customers.Add(customer);
    context.SaveChanges();

    Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
}

static void OpenNewAccountForCustomer(BankDbContext context)
{
    Console.WriteLine("\nOpen New Account");

    string accountNumber = ReadNonEmptyString("Account Number: ");

    Console.WriteLine("Account Type:");
    Console.WriteLine("1) Savings");
    Console.WriteLine("2) Current");
    Console.WriteLine("3) Business");
    int typeChoice = ReadIntInRange("Choice: ", 1, 3);
    AccountType accountType = typeChoice switch
    {
        1 => AccountType.Savings,
        2 => AccountType.Current,
        _ => AccountType.Business
    };

    string branchCode = ReadNonEmptyString("Branch Code: ");
    int customerId = ReadPositiveInt("Customer Id: ");

    Console.WriteLine("Ownership Role:");
    Console.WriteLine("1) Primary");
    Console.WriteLine("2) CoHolder");
    int roleChoice = ReadIntInRange("Choice: ", 1, 2);
    OwnershipType ownershipType = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

    Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

    var branch = context.Branches.Find(branchCode);
    if (branch is null)
    {
        PrintError($"Branch with code '{branchCode}' was not found.");
        return;
    }

    var customer = context.Customers.Find(customerId);
    if (customer is null)
    {
        PrintError($"Customer #{customerId} was not found.");
        return;
    }

    var existingAccount = context.Accounts.Find(accountNumber);
    if (existingAccount is null)
    {
        existingAccount = new Account
        {
            AccountNumber = accountNumber,
            CurrentBalance = 0m,
            AccountType = accountType,
            OpeningDate = DateTime.UtcNow,
            BranchCode = branch.Code
        };
        context.Accounts.Add(existingAccount);
    }

    bool alreadyLinked = context.CustomerAccounts.Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
    if (alreadyLinked)
    {
        PrintError($"Customer #{customerId} is already linked to account '{accountNumber}'.");
        return;
    }

    var link = new CustomerAccount
    {
        CustomerId = customerId,
        AccountNumber = accountNumber,
        OwnershipType = ownershipType,
        OwnershipStartDate = DateTime.UtcNow,
        AccountStatus = AccountStatus.Active
    };

    context.CustomerAccounts.Add(link);
    context.SaveChanges();

    Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
}

static void UpdateAccountStatus(BankDbContext context)
{
    Console.WriteLine("\nUpdate Account Status");

    string accountNumber = ReadNonEmptyString("Account Number: ");
    int customerId = ReadPositiveInt("Customer Id: ");

    var link = context.CustomerAccounts.Find(customerId, accountNumber);
    if (link is null)
    {
        PrintError($"No account link found for Account Number '{accountNumber}' and Customer Id {customerId}.");
        return;
    }

    Console.WriteLine("New Status:");
    Console.WriteLine("1) Active");
    Console.WriteLine("2) Closed");
    int statusChoice = ReadIntInRange("Choice: ", 1, 2);
    AccountStatus newStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;

    link.AccountStatus = newStatus;
    context.SaveChanges();

    Console.WriteLine($"Status updated to {newStatus}.");
}

static void RemoveAccountFromCustomer(BankDbContext context)
{
    Console.WriteLine("\nRemove Account From Customer");

    string accountNumber = ReadNonEmptyString("Account Number: ");
    int customerId = ReadPositiveInt("Customer Id: ");

    var link = context.CustomerAccounts.Find(customerId, accountNumber);
    if (link is null)
    {
        PrintError($"No ownership link found for Account Number '{accountNumber}' and Customer Id {customerId}.");
        return;
    }

    context.CustomerAccounts.Remove(link);
    context.SaveChanges();
    Console.WriteLine("Ownership link deleted.");

    int remainingOwnersCount = context.CustomerAccounts.Count(ca => ca.AccountNumber == accountNumber);
    if (remainingOwnersCount == 0)
    {
        var account = context.Accounts.Find(accountNumber);
        if (account is not null)
        {
            context.Accounts.Remove(account);
            context.SaveChanges();
            Console.WriteLine("That was the last owner");
            Console.WriteLine($"account '{accountNumber}' was also removed.");
        }
    }
}

static void ListAllCustomersWithAccounts(BankDbContext context)
{
    Console.WriteLine("\nAll Customers");

    var customers = context.Customers
        .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
                .ThenInclude(a => a.Branch)
        .OrderBy(c => c.Id)
        .ToList();

    if (customers.Count == 0)
    {
        Console.WriteLine("No customers found.");
        return;
    }

    foreach (var customer in customers)
    {
        Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

        if (customer.CustomerAccounts.Count == 0)
        {
            Console.WriteLine("(no accounts)");
            continue;
        }

        foreach (var ca in customer.CustomerAccounts)
        {
            string typeCode = ca.Account.AccountType switch
            {
                AccountType.Savings => "SAV",
                AccountType.Current => "CUR",
                _ => "BUS"
            };
            string branchName = ca.Account.Branch?.Name ?? ca.Account.BranchCode;
            Console.WriteLine($"{ca.Account.AccountNumber}-{typeCode} Current Balance: {ca.Account.CurrentBalance:N2} {ca.OwnershipType} {ca.AccountStatus} @{branchName}");
        }
    }
}

static string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(input))
        {
            return input;
        }
        PrintError("Input cannot be empty. Please try again.");
    }
}

static string ReadValidEmail(string prompt)
{
    while (true)
    {
        string email = ReadNonEmptyString(prompt);
        if (email.Contains('@') && email.Contains('.'))
        {
            return email;
        }
        PrintError("Please enter a valid email address.");
    }
}

static DateTime ReadDate(string prompt)
{
    string[] formats = { "yyyy-MM-dd", "yyyy-M-d", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy" };
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(input) &&
            DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }
        PrintError("Invalid date format. Try yyyy-MM-dd or yyyy-M-d (e.g., 1998-10-05 or 1998-10-5).");
    }
}

static int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }
        PrintError($"Invalid choice. Please enter a number between {min} and {max}.");
    }
}

static int ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (int.TryParse(input, out int value) && value > 0)
        {
            return value;
        }
        PrintError("Please enter a valid positive number.");
    }
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {message}");
    Console.ResetColor();
}

static void Pause()
{
    Console.Write("Press any key to return to the menu...");
    Console.ReadKey(intercept: true);
}
