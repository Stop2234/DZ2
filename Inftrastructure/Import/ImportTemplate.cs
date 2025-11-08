using DZ2.Domain;
using DZ2.Facades;
using DZ2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ2.Infrastructure.Import
{
    // Load(path) -> ReadFile -> ParseAndApply(text)
    public abstract class ImportTemplate
    {
        protected readonly FinanceFacade Facade;
        protected readonly DomainFactory Factory;

        protected ImportTemplate(FinanceFacade facade, DomainFactory factory)
        {
            Facade = facade;
            Factory = factory;
        }

        public void Load(string path)
        {
            var text = ReadFile(path);
            ParseAndApply(text);
        }

        protected virtual string ReadFile(string path)
        {
            return File.ReadAllText(path);
        }

        protected abstract void ParseAndApply(string text);

        protected BankAccount EnsureAccount(string name, decimal initial = 0)
        {
            foreach (var a in Facade.GetAccounts())
                if (a.Name == name) return a;
            return Facade.AddAccount(name, initial);
        }

        protected Category EnsureCategory(CategoryType type, string name)
        {
            foreach (var c in Facade.GetCategories())
                if (c.Name == name && c.Type == type) return c;
            return Facade.AddCategory(type, name);
        }
    }
}
