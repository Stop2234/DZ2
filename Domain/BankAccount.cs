using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Domain
{
    public class BankAccount
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Balance { get; private set; }

        public decimal InitialBalance { get; private set; }

        public BankAccount(int id, string name, decimal balance = 0)
        {
            Id = id;
            Name = name;
            Balance = balance;
            InitialBalance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной.");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма списания должна быть положительной.");
            if (amount > Balance)
                throw new InvalidOperationException("Недостаточно средств.");
            Balance -= amount;
        }

        public override string ToString()
        {
            return $"{Name} (Баланс: {Balance}₽)";
        }
    }
}

