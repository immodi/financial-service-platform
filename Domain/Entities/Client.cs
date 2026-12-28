using System;
using System.Collections.Generic;
using FinancialServicesPlatform.Domain.Entities.BankingAccounts;

namespace FinancialServicesPlatform.Domain.Entities;
public class Client
{
    public Guid ClientID { get; protected set; }
    public required string Username { get; init; }
    public required string Name { get; init; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; init; }
    public required string? Address { get; init; }
    internal List<Account> Accounts { get; init; } = [];

    public Client(string username, string name, string phoneNumber, string email, string address)
    {
        this.Username = username;
        this.Name = name;
        this.PhoneNumber = phoneNumber;
        this.Email = email;
        this.Address = address;
    }

    public Account CreateNewAccount()
    {
        Account account = new CurrentAccount();
        Accounts.Add(account);
        return account;
    }
}