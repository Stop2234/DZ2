using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Repositories
{
    public class InMemoryStore :
        IBankAccountRepository, ICategoryRepository, IOperationRepository
    {
        private readonly List<BankAccount> _accounts = new();
        private readonly List<Category> _categories = new();
        private readonly List<Operation> _operations = new();

        // ---------- BankAccount ----------
        public void Add(BankAccount account) => _accounts.Add(account);
        public BankAccount? GetById(int id)
        {
            foreach (var a in _accounts)
                if (a.Id == id) return a;
            return null;
        }
        public IEnumerable<BankAccount> GetAll() => _accounts;

        // ---------- Category ----------
        void ICategoryRepository.Add(Category category) => _categories.Add(category);

        Category? ICategoryRepository.GetById(int id)
        {
            foreach (var c in _categories)
                if (c.Id == id) return c;
            return null;
        }

        IEnumerable<Category> ICategoryRepository.GetAll() => _categories;

        // ---------- Operation ----------
        void IOperationRepository.Add(Operation operation) => _operations.Add(operation);
        IEnumerable<Operation> IOperationRepository.GetAll() => _operations;
    }
}
