using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class CryptoWallet : Wallet
{
    public CryptoAsset AssetCode { get; }

    public CryptoWallet(CryptoAsset asset)
    {
        AssetCode = asset;
    }
}