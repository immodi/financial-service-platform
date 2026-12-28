using FinancialServicesPlatform.Domain.Enums;
using FinancialServicesPlatform.Domain.Entities.Wallets;

namespace FinancialServicesPlatform.Domain.Entities;
public class Account
{
    public Guid AccountID { get; protected set; }
    public Status AccountStatus { get; private set; } = Status.Active;
    public FiatWallet? FiatWallet { get; private set; }
    public CryptoWallet? CryptoWallet { get; private set; }

    public Account()
    {
        AccountID = Guid.NewGuid();
    }

    public FiatWallet CreateFiatWallet(CurrencyCode currency)
    {
        if (FiatWallet != null)
            throw new InvalidOperationException(
                "This account already has a fiat wallet.");

        var wallet = new FiatWallet(currency);

        FiatWallet = wallet;
        return wallet;
    }
    public CryptoWallet CreateCryptoWallet(CryptoAsset asset)
    {
        if (CryptoWallet != null)
            throw new InvalidOperationException(
                "This account already has a crypto wallet.");

        var wallet = new CryptoWallet(asset);

        CryptoWallet = wallet;
        return wallet;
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
}