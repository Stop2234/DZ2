using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Export
{
    public class DataSnapshot
    {
        private readonly IEnumerable<BankAccount> _accounts;
        private readonly IEnumerable<Category> _categories;
        private readonly IEnumerable<Operation> _operations;

        public DataSnapshot(IEnumerable<BankAccount> accounts,
                            IEnumerable<Category> categories,
                            IEnumerable<Operation> operations)
        {
            _accounts = accounts;
            _categories = categories;
            _operations = operations;
        }

        public void Accept(IExportVisitor visitor)
        {
            foreach (var a in _accounts) visitor.Visit(a);
            foreach (var c in _categories) visitor.Visit(c);
            foreach (var o in _operations) visitor.Visit(o);
        }
    }
}
