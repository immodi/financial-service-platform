namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public abstract class Wallet
{
    public Guid WalletID { get; protected set; } = Guid.NewGuid();
    public decimal Balance { get; protected set; }

    internal Account Account { get; }

    internal Wallet(Account account)
    {
        Account = account;
    }

    public abstract string GetAssetCode();

    internal void Credit(decimal amount)
    {
        Balance += amount;
    }
}
