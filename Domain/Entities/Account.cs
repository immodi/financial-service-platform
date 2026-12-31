using FinancialServicesPlatform.Domain.Enums;
using FinancialServicesPlatform.Domain.Entities.Wallets;

namespace FinancialServicesPlatform.Domain.Entities;

public class Account
{
    public Guid AccountID { get; protected set; } = Guid.NewGuid();
    public Status AccountStatus { get; private set; } = Status.Active;
    public FiatWallet? FiatWallet { get; private set; }
    public CryptoWallet? CryptoWallet { get; private set; }

    private readonly List<Transaction> _transactions = [];

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    internal void SetStatus(Status status)
    {
        AccountStatus = status;
    }

    internal void SetFiatWallet(FiatWallet wallet)
    {
        FiatWallet = wallet;
    }

    internal void SetCryptoWallet(CryptoWallet wallet)
    {
        CryptoWallet = wallet;
    }

    internal void RecordTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
    }
}
