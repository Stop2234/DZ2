using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Repositories
{
    public interface IBankAccountRepository
    {
        void Add(BankAccount account);
        BankAccount? GetById(int id);
        IEnumerable<BankAccount> GetAll();
    }

    public interface ICategoryRepository
    {
        void Add(Category category);
        Category? GetById(int id);
        IEnumerable<Category> GetAll();
    }

    public interface IOperationRepository
    {
        void Add(Operation operation);
        IEnumerable<Operation> GetAll();
    }
}
