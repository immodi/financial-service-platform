using System;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;
public abstract class Wallet
{
    public Guid WalletID { get; protected set; }
    public decimal Balance { get; protected set; }

    internal Wallet()
    {
        WalletID = Guid.NewGuid();
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
    }
}