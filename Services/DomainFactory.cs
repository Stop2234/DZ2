using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Services
{
    public class DomainFactory
    {
        private int _nextAccountId = 1;
        private int _nextCategoryId = 1;
        private int _nextOperationId = 1;

        public BankAccount CreateAccount(string name, decimal initialBalance = 0)
        {
            return new BankAccount(_nextAccountId++, name, initialBalance);
        }

        public Category CreateCategory(CategoryType type, string name)
        {
            return new Category(_nextCategoryId++, type, name);
        }
        public Operation CreateOperation(OperationType type, BankAccount account, Category category, decimal amount, string? description = null)
        {
            return new Operation(_nextOperationId++, type, account.Id, category.Id, amount, DateTime.Now, description);
        }

        public Operation CreateOperation(OperationType type, BankAccount account, Category category, decimal amount, DateTime date, string? description = null)
        {
            return new Operation(_nextOperationId++, type, account.Id, category.Id, amount, date, description);
        }
    }
}
