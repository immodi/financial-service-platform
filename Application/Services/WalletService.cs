using FinancialServicesPlatform.Application.Common;
using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Entities.Wallets;
using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Application.Services;

public class WalletService
{
    private readonly AccountService _accountService;

    public WalletService(AccountService accountService)
    {
        _accountService = accountService;
    }

    public FiatWallet CreateFiatWallet(Account account, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (account.FiatWallet != null)
            throw new InvalidOperationException(
                "This account already has a fiat wallet.");

        var wallet = new FiatWallet(account, currency);
        account.SetFiatWallet(wallet);
        return wallet;
    }

    public CryptoWallet CreateCryptoWallet(Account account, CryptoAsset asset)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (account.CryptoWallet != null)
            throw new InvalidOperationException(
                "This account already has a crypto wallet.");

        var wallet = new CryptoWallet(account, asset);
        account.SetCryptoWallet(wallet);
        return wallet;
    }

    public OperationResult Deposit(Wallet wallet, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(wallet);

        var account = wallet.Account;

        if (!_accountService.CanPerformTransactions(account))
            return OperationResult.Failure(
                $"Deposit declined. Your account is currently {account.AccountStatus}."
            );

        if (amount <= 0)
            return OperationResult.Failure(
                "Deposit amount must be greater than zero."
            );

        wallet.Credit(amount);

        var transaction = new Transaction(
            wallet.WalletID,
            TransactionType.Deposit,
            amount,
            wallet.GetAssetCode(),
            TransactionStatus.Successful
        );

        account.RecordTransaction(transaction);

        return OperationResult.Success();
    }
}
