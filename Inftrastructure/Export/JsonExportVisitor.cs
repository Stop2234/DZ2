using DZ2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Export
{
    public class JsonExportVisitor : IExportVisitor
    {
        private readonly StringBuilder _accounts = new();
        private readonly StringBuilder _categories = new();
        private readonly StringBuilder _operations = new();
        private bool _firstAccount = true;
        private bool _firstCategory = true;
        private bool _firstOperation = true;

        public string GetResult()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"accounts\":[");
            sb.Append(_accounts);
            sb.Append("],");
            sb.Append("\"categories\":[");
            sb.Append(_categories);
            sb.Append("],");
            sb.Append("\"operations\":[");
            sb.Append(_operations);
            sb.Append("]}");
            return sb.ToString();
        }

        public void Visit(BankAccount a)
        {
            if (!_firstAccount) _accounts.Append(",");
            _accounts.Append($"{{\"id\":{a.Id},\"name\":\"{Escape(a.Name)}\",\"balance\":{a.Balance}}}");
            _firstAccount = false;
        }

        public void Visit(Category c)
        {
            if (!_firstCategory) _categories.Append(",");
            _categories.Append($"{{\"id\":{c.Id},\"type\":\"{c.Type}\",\"name\":\"{Escape(c.Name)}\"}}");
            _firstCategory = false;
        }

        public void Visit(Operation o)
        {
            if (!_firstOperation) _operations.Append(",");
            var desc = o.Description != null ? $"\"{Escape(o.Description)}\"" : "null";
            _operations.Append($"{{\"id\":{o.Id},\"type\":\"{o.Type}\",\"bank_account_id\":{o.BankAccountId},\"category_id\":{o.CategoryId},\"amount\":{o.Amount},\"date\":\"{o.Date:yyyy-MM-dd}\",\"description\":{desc}}}");
            _firstOperation = false;
        }

        private static string Escape(string s) => s.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
