using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class FiatWallet : Wallet
{
    public CurrencyCode Currency { get; }

    public FiatWallet(CurrencyCode currency)
    {
        Currency = currency;
    }
}