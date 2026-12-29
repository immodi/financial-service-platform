using System;

namespace FinancialServicesPlatform.Domain.Enums;

public enum TransactionStatus
{
    Pending,
    Processing,
    Authorized,
    Successful,
    Failed,
    Cancelled,
    Reversed
}