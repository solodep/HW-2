namespace Finance.Domain.Entities;

public class BankAccount
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(Guid id, string name, decimal balance = 0m)
    {
        Id = id;
        Name = name;
        Balance = balance;
    }

    public void Rename(string name) => Name = name;
    public void SetBalance(decimal value) => Balance = value;
    public void ApplyIncome(decimal amount) => Balance += amount;
    public void ApplyExpense(decimal amount) => Balance -= amount;
}
