namespace DemoFluent.Domain.Entities;

public enum AccountStatus
{
    Active = 1,
    Frozen = 2,
    Closed = 3
}

public class Account
{
    public Guid Id { get; private set; }
    public string AccountHolderName { get; private set; }
    public string Document { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public AccountStatus Status { get; private set; } 


    public Account(string accountHolderName, string document, decimal balance)
    {
        Id = Guid.NewGuid();
        AccountHolderName = accountHolderName;
        Document = document;
        Balance = balance;
        CreatedAt = DateTime.UtcNow;
        Status = AccountStatus.Active;
    }

    private Account() { } // Para o EF Core

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("O valor do depósito deve ser positivo.", nameof(amount));
        }
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException("A conta não está ativa.");
        }
        if (amount <= 0)
        {
            throw new ArgumentException("O valor do saque deve ser positivo.", nameof(amount));
        }
        if (amount > Balance)
        {
            throw new InvalidOperationException("Saldo insuficiente.");
        }

        Balance -= amount;
    }

    // Método para alterar o status da conta
    public void Freeze() => Status = AccountStatus.Frozen;
    public void Activate() => Status = AccountStatus.Active;
}