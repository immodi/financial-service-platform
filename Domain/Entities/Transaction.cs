using System;
using FinancialServicesPlatform.Domain.Enums;
namespace FinancialServicesPlatform.Domain.Entities;

public class Transaction
{
    public Guid TransactionID { get; } = Guid.NewGuid();
    public Guid WalletID { get; }
    public TransactionType Type { get; }
    public decimal Amount { get; }
    public string AssetCode { get; }
    public TransactionStatus Status { get; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    internal Transaction(
        Guid walletID,
        TransactionType type,
        decimal amount,
        string assetCode,
        TransactionStatus status)
    {
        WalletID = walletID;
        Type = type;
        Amount = amount;
        AssetCode = assetCode;
        Status = status;
    }
}