using FinancialServicesPlatform;
using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Entities.Wallets;

Client ClientOne = new Client("giddyteddy", "Ted Goodman", "+1 3052025746", "giddyteddy@proton.me", "Earth 616")
{
	Username = "giddyteddy",
	Name = "Ted Goodman",
	Email = "giddyteddy@proton.me",
	Address = "Cairo, Egypt"
};

Account ClientOneAccount = ClientOne.CreateNewAccount();

CryptoWallet ClientOneWallet = ClientOneAccount.CreateCryptoWallet(
    ClientOneAccount,
    FinancialServicesPlatform.Domain.Enums.CryptoAsset.BTC
);

ClientOneWallet.Deposit(2500m);

Console.WriteLine($"{ClientOne.Username}\nWallet Balance: {ClientOneWallet.Balance} {ClientOneWallet.AssetCode}");


var depositResult = ClientOneWallet.Deposit(500m);

if (depositResult.IsSuccess)
{
    Console.WriteLine("Deposit completed successfully.");
	Console.WriteLine($"{ClientOne.Username}\nWallet Balance: {ClientOneWallet.Balance} {ClientOneWallet.AssetCode}");
}
else
{
    Console.WriteLine($"Deposit failed: {depositResult.Error}");
}

foreach (var transaction in ClientOneAccount.Transactions)
{
    Console.WriteLine(
        $"{transaction.Type} | {transaction.Amount} " +
        $"{transaction.AssetCode} | {transaction.Status}"
    );
}