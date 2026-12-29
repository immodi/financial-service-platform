using System;
using FinancialServicesPlatform.Domain.Enums;
using FinancialServicesPlatform.Domain.Common;
namespace FinancialServicesPlatform.Domain.Entities.Wallets;
public abstract class Wallet
{
    public Guid WalletID { get; protected set; }
    public decimal Balance { get; protected set; }
    protected abstract string GetAssetCode();
    protected Account Account { get; set; }

    internal Wallet(Account account)
    {
        WalletID = Guid.NewGuid();
        Account = account;
    }

    public OperationResult Deposit(decimal amount)
    {
        if (!Account.CanPerformTransactions())
            return OperationResult.Failure(
                $"Deposit declined. Your account is currently {Account.AccountStatus}."
            );

        if (amount <= 0)
            return OperationResult.Failure(
                "Deposit amount must be greater than zero."
            );

        Balance += amount;

        var transaction = new Transaction(
            WalletID,
            TransactionType.Deposit,
            amount,
            GetAssetCode(),
            TransactionStatus.Successful
        );

        Account.RecordTransaction(transaction);

        return OperationResult.Success();
    }
}