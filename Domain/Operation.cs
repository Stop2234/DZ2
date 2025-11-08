using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Domain
{
    public enum OperationType
    {
        Income,
        Expense
    }

    public class Operation
    {
        public int Id { get; private set; }
        public OperationType Type { get; private set; }
        public int BankAccountId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }
        public string? Description { get; private set; }
        public int CategoryId { get; private set; }

        public Operation(int id, OperationType type, int accountId, int categoryId, decimal amount, DateTime date, string? description = null)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма операции должна быть положительной.");

            Id = id;
            Type = type;
            BankAccountId = accountId;
            CategoryId = categoryId;
            Amount = amount;
            Date = date;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Date:d}: {Type} {Amount}₽ ({Description})";
        }
    }
}
