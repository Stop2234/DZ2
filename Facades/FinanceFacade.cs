using DZ2.Domain;
using DZ2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DZ2.Infrastructure.Repositories;


    namespace DZ2.Facades
    {
        public class FinanceFacade
        {
            private readonly DomainFactory _factory;
            private readonly IBankAccountRepository _accounts;
            private readonly ICategoryRepository _categories;
            private readonly IOperationRepository _operations;

            public FinanceFacade(DomainFactory factory,
                                 IBankAccountRepository accounts,
                                 ICategoryRepository categories,
                                 IOperationRepository operations)
            {
                _factory = factory;
                _accounts = accounts;
                _categories = categories;
                _operations = operations;
            }

            public BankAccount AddAccount(string name, decimal initialBalance = 0)
            {
                var account = _factory.CreateAccount(name, initialBalance);
                _accounts.Add(account);
                return account;
            }

            public Category AddCategory(CategoryType type, string name)
            {
                var category = _factory.CreateCategory(type, name);
                _categories.Add(category);
                return category;
            }

            public Operation AddOperation(OperationType type, BankAccount account, Category category, decimal amount, string? description = null)
            {
                var operation = _factory.CreateOperation(type, account, category, amount, description);
                _operations.Add(operation);

                if (type == OperationType.Income)
                    account.Deposit(amount);
                else
                    account.Withdraw(amount);

                return operation;
            }

            public Operation AddOperation(OperationType type, BankAccount account, Category category, decimal amount, DateTime date, string? description = null)
            {
                var operation = _factory.CreateOperation(type, account, category, amount, date, description);
                _operations.Add(operation);

                if (type == OperationType.Income)
                    account.Deposit(amount);
                else
                    account.Withdraw(amount);

                return operation;
            }

            public IEnumerable<Operation> GetOperations() => _operations.GetAll();
            public IEnumerable<BankAccount> GetAccounts() => _accounts.GetAll();
            public IEnumerable<Category> GetCategories() => _categories.GetAll();

            public Category? FindCategoryById(int id) => _categories.GetById(id);
        }
    }


