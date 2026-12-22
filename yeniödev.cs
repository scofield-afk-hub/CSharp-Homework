using System;
using System.Collections.Generic;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException() : base("Yetersiz bakiye!") { }
}

class Account
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; set; } = DateTime.Now;

    List<string> transactions = new List<string>();

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException("amount");

        Balance += amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} Para yatırma: {amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException("amount");

        if (amount > Balance)
            throw new InsufficientBalanceException();

        Balance -= amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} Para çekme: {amount}");
    }

    public void Statement()
    {
        Console.WriteLine($"Hesap sahibi: {Owner}");
        Console.WriteLine($"Bakiye: {Balance}");

        foreach (string transaction in transactions)
            Console.WriteLine(transaction);

        TimeSpan time = DateTime.Now - OpenedOn;
        Console.WriteLine($"Hesabın açık olduğu gün: {time.Days}");
    }
}

class Program
{
    static void Main()
    {
        Account account = new Account();

        Console.Write("Hesap sahibi: ");
        account.Owner = (Console.ReadLine() ?? "").Trim();

        while (true)
        {
            Console.WriteLine("\n1- Para yatır");
            Console.WriteLine("2- Para çek");
            Console.WriteLine("3- Hesap özeti");
            Console.WriteLine("0- Çıkış");

            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "0")
                break;

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Miktar: ");
                        account.Deposit(decimal.Parse(Console.ReadLine() ?? "0"));
                        break;

                    case "2":
                        Console.Write("Miktar: ");
                        account.Withdraw(decimal.Parse(Console.ReadLine() ?? "0"));
                        break;

                    case "3":
                        account.Statement();
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction finished");
            }
        }
    }
}