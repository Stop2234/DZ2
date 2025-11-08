using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Repositories
{
    public class CachingProxy :
        IBankAccountRepository, ICategoryRepository, IOperationRepository
    {
        private readonly IBankAccountRepository _accountRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IOperationRepository _operationRepo;

        private readonly List<BankAccount> _accountsCache = new();
        private readonly List<Category> _categoriesCache = new();
        private readonly List<Operation> _operationsCache = new();

        private bool _initialized;

        public CachingProxy(
            IBankAccountRepository accountRepo,
            ICategoryRepository categoryRepo,
            IOperationRepository operationRepo)
        {
            _accountRepo = accountRepo;
            _categoryRepo = categoryRepo;
            _operationRepo = operationRepo;
        }

        private void EnsureInit()
        {
            if (_initialized) return;
            foreach (var a in _accountRepo.GetAll()) _accountsCache.Add(a);
            foreach (var c in _categoryRepo.GetAll()) _categoriesCache.Add(c);
            foreach (var o in _operationRepo.GetAll()) _operationsCache.Add(o);
            _initialized = true;
        }

        // ---------- BankAccount ----------
        public void Add(BankAccount account)
        {
            EnsureInit();
            _accountsCache.Add(account);
            _accountRepo.Add(account);
        }
        public BankAccount? GetById(int id)
        {
            EnsureInit();
            foreach (var a in _accountsCache)
                if (a.Id == id) return a;
            return null;
        }
        public IEnumerable<BankAccount> GetAll()
        {
            EnsureInit();
            return _accountsCache;
        }

        // ---------- Category ----------
        void ICategoryRepository.Add(Category category)
        {
            EnsureInit();
            _categoriesCache.Add(category);
            _categoryRepo.Add(category);
        }

        Category? ICategoryRepository.GetById(int id)
        {
            EnsureInit();
            foreach (var c in _categoriesCache)
                if (c.Id == id) return c;
            return null;
        }

        IEnumerable<Category> ICategoryRepository.GetAll()
        {
            EnsureInit();
            return _categoriesCache;
        }

        // ---------- Operation ----------
        void IOperationRepository.Add(Operation operation)
        {
            EnsureInit();
            _operationsCache.Add(operation);
            _operationRepo.Add(operation);
        }

        IEnumerable<Operation> IOperationRepository.GetAll()
        {
            EnsureInit();
            return _operationsCache;
        }
    }
}