using FinancialServicesPlatform.Domain.Enums;
using FinancialServicesPlatform.Domain.Entities.Wallets;

namespace FinancialServicesPlatform.Domain.Entities;
public class Account
{
    public Guid AccountID { get; protected set; }
    public Status AccountStatus { get; private set; } = Status.Active;
    public FiatWallet? FiatWallet { get; private set; }
    public CryptoWallet? CryptoWallet { get; private set; }
    private readonly List<Transaction> _transactions = [];

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    public Account()
    {
        AccountID = Guid.NewGuid();
    }

    public FiatWallet CreateFiatWallet(Account account, CurrencyCode currency)
    {
        if (FiatWallet != null)
            throw new InvalidOperationException(
                "This account already has a fiat wallet.");

        var wallet = new FiatWallet(account, currency);

        FiatWallet = wallet;
        return wallet;
    }
    public CryptoWallet CreateCryptoWallet(Account account, CryptoAsset asset)
    {
        if (CryptoWallet != null)
            throw new InvalidOperationException(
                "This account already has a crypto wallet.");

        var wallet = new CryptoWallet(account, asset);

        CryptoWallet = wallet;
        return wallet;
    }

    internal void RecordTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
    }
    
    public void CloseAccount()
    {
        if(AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account is already closed!"
            );
        
        if (AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be shutted down!"
            );
        
        AccountStatus = Status.Closed;
    }
    public void SuspendAccount()
    {
        if(AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account you're trying to suspend is already closed!"
            );
        
        if(AccountStatus == Status.Suspended)
            throw new InvalidOperationException(
                "The account is already suspended!"
            );
        
        if(AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be suspended!"
            );
        
        AccountStatus = Status.Suspended;
    }
    public void Reactivate()
    {
        switch (AccountStatus)
        {
            case Status.Closed:
                throw new InvalidOperationException(
                    "Your account cannot be reactivated. It's permanently closed."
                );

            case Status.Locked:
                throw new InvalidOperationException(
                    "Locked accounts cannot be reactivated. Contact customer support."
                );

            case Status.Active:
                return;

            case Status.Suspended:
                AccountStatus = Status.Active;
                return;
        }
    }
        
    public bool CanPerformTransactions()
    {
        return AccountStatus == Status.Active;
    }
}