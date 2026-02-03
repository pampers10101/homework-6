using System;
using System.Threading;

public class Account
{
    private decimal _balance;
    private readonly object _syncLock = new object();

    public Account(decimal initialBalance)
    {
        if (initialBalance < 0)
            throw new ArgumentException("Начальный баланс не может быть отрицательным.");
        _balance = initialBalance;
    }

    public decimal Balance
    {
        get
        {
            lock (_syncLock)
                return _balance;
        }
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть положительной.");

        lock (_syncLock)
        {
            _balance += amount;
        }
    }

    public bool Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма списания должна быть положительной.");

        lock (_syncLock)
        {
            if (_balance < amount)
                return false;

            _balance -= amount;
            return true;
        }
    }
}
