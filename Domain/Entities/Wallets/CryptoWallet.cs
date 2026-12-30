using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class CryptoWallet : Wallet
{
    public CryptoAsset AssetCode { get; }

    public override string GetAssetCode()
    {
        return AssetCode.ToString();
    }

    internal CryptoWallet(Account account, CryptoAsset asset) : base(account)
    {
        AssetCode = asset;
    }
}
