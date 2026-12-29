using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class FiatWallet : Wallet
{
    public CurrencyCode CurrencyCode { get; }
    protected override string GetAssetCode()
    {
        return CurrencyCode.ToString();
    }
    public FiatWallet(Account account, CurrencyCode currency) : base(account)
    {
        CurrencyCode = currency;
    }
}