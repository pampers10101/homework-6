using System;

class Program
{
    static void Main()
    {
        var account = new Account(1000m);

        Console.WriteLine($"Начальный баланс: {account.Balance}");

        account.Credit(500m);
        Console.WriteLine($"После пополнения: {account.Balance}");

        bool success = account.Debit(200m);
        Console.WriteLine(success ? "Списание прошло" : "Недостаточно средств");

        success = account.Debit(1500m);
        Console.WriteLine(success ? "Списание прошло" : "Недостаточно средств");

        Console.WriteLine($"Итоговый баланс: {account.Balance}");
    }
}
