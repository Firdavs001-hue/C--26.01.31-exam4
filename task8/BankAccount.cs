using System.Security.Principal;

namespace task8;

public class BankAccount
{
    public string AccountNumber{get;set;} = string.Empty;
    public decimal Balance{get;set;}
    public AccountTupe Type{get;set;}

    public BankAccount(string accountNumber, decimal balance, AccountTupe accountType)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        Type = accountType;
    }

    public void WithDraw(decimal amoount)
    {
        try
        {
            if (amoount <= 0)
            {
                throw new ArgumentException("The amount that you want to get has to grater than zero.");
            }
            if (amoount > Balance)
            {
                throw new InvalidOperationException("You do not have anought money.");
            }
            Balance -= amoount;
            Console.WriteLine($"You took ${amoount}, Left: ${Balance}");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"AccountNumber: {AccountNumber}, Balance: {Balance}, Type: {Type}");
    }
}
