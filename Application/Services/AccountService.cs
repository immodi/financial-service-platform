using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Entities.BankingAccounts;
using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Application.Services;

public class AccountService
{
    public Account CreateAccount(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        var account = new CurrentAccount();
        client.AddAccount(account);
        return account;
    }

    public void CloseAccount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (account.AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account is already closed!"
            );

        if (account.AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be shutted down!"
            );

        account.SetStatus(Status.Closed);
    }

    public void SuspendAccount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (account.AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account you're trying to suspend is already closed!"
            );

        if (account.AccountStatus == Status.Suspended)
            throw new InvalidOperationException(
                "The account is already suspended!"
            );

        if (account.AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be suspended!"
            );

        account.SetStatus(Status.Suspended);
    }

    public void ReactivateAccount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        switch (account.AccountStatus)
        {
            case Status.Closed:
                throw new InvalidOperationException(
                    "Your account cannot be reactivated. It's permanently closed."
                );

            case Status.Locked:
                throw new InvalidOperationException(
                    "Locked accounts cannot be reactivated. Contact customer support."
                );

            case Status.Active:
                return;

            case Status.Suspended:
                account.SetStatus(Status.Active);
                return;
        }
    }

    public bool CanPerformTransactions(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return account.AccountStatus == Status.Active;
    }
}
