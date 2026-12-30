namespace FinancialServicesPlatform.Domain.Entities;

public class Client
{
    public Guid ClientID { get; protected set; } = Guid.NewGuid();
    public string Username { get; init; }
    public string Name { get; init; }
    public string? PhoneNumber { get; set; }
    public string Email { get; init; }
    public string? Address { get; init; }

    private readonly List<Account> _accounts = [];

    public IReadOnlyCollection<Account> Accounts => _accounts.AsReadOnly();

    public Client(string username, string name, string phoneNumber, string email, string address)
    {
        Username = username;
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
        Address = address;
    }

    internal void AddAccount(Account account)
    {
        _accounts.Add(account);
    }
}
