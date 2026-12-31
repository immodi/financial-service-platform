using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class FiatWallet : Wallet
{
    public CurrencyCode CurrencyCode { get; }

    public override string GetAssetCode()
    {
        return CurrencyCode.ToString();
    }

    internal FiatWallet(Account account, CurrencyCode currency) : base(account)
    {
        CurrencyCode = currency;
    }
}
