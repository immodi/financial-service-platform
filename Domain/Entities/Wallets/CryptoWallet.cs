using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class CryptoWallet : Wallet
{
    public CryptoAsset AssetCode { get; }
    protected override string GetAssetCode()
    {
        return AssetCode.ToString();
    }
    public CryptoWallet(Account account, CryptoAsset asset) : base(account)
    {
        AssetCode = asset;
    }
}