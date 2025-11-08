using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Export
{
    public class CsvExportVisitor : IExportVisitor
    {
        private readonly StringBuilder _accounts = new();
        private readonly StringBuilder _categories = new();
        private readonly StringBuilder _operations = new();
        private bool _headersWritten;

        public string GetResult()
        {
            var sb = new StringBuilder();
            sb.AppendLine("[ACCOUNTS]");
            sb.Append(_accounts);
            sb.AppendLine("[CATEGORIES]");
            sb.Append(_categories);
            sb.AppendLine("[OPERATIONS]");
            sb.Append(_operations);
            return sb.ToString();
        }

        public void Visit(BankAccount account)
        {
            if (!_headersWritten)
            {
                _accounts.AppendLine("id;name;balance");
            }
            _accounts.AppendLine($"{account.Id};{account.Name};{account.Balance}");
        }

        public void Visit(Category category)
        {
            if (!_headersWritten)
            {
                _categories.AppendLine("id;type;name");
            }
            _categories.AppendLine($"{category.Id};{category.Type};{category.Name}");
        }

        public void Visit(Operation operation)
        {
            if (!_headersWritten)
            {
                _operations.AppendLine("id;type;bank_account_id;category_id;amount;date;description");
                _headersWritten = true;
            }
            var desc = operation.Description?.Replace(";", ",");
            _operations.AppendLine($"{operation.Id};{operation.Type};{operation.BankAccountId};{operation.CategoryId};{operation.Amount};{operation.Date:yyyy-MM-dd};{desc}");
        }
    }
}
