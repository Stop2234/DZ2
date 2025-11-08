using DZ2.Domain;
using DZ2.Facades;
using DZ2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Import
{
    public class JsonImporter : ImportTemplate
    {
        public JsonImporter(FinanceFacade facade, DomainFactory factory) : base(facade, factory) { }

        private class JsonModel
        {
            public List<AccountModel>? accounts { get; set; }
            public List<CategoryModel>? categories { get; set; }
            public List<OperationModel>? operations { get; set; }
        }
        private class AccountModel { public string? name { get; set; } public decimal balance { get; set; } }
        private class CategoryModel { public string? type { get; set; } public string? name { get; set; } }
        private class OperationModel
        {
            public string? type { get; set; }
            public string? account { get; set; }
            public string? category { get; set; }
            public decimal amount { get; set; }
            public string? description { get; set; }
            public string? date { get; set; }
        }

        protected override void ParseAndApply(string text)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<JsonModel>(text, options) ?? new JsonModel();

            if (data.accounts != null)
            {
                foreach (var a in data.accounts)
                {
                    if (string.IsNullOrWhiteSpace(a.name)) continue;
                    EnsureAccount(a.name!, a.balance);
                }
            }

            if (data.categories != null)
            {
                foreach (var c in data.categories)
                {
                    if (string.IsNullOrWhiteSpace(c.name) || string.IsNullOrWhiteSpace(c.type)) continue;
                    var type = c.type!.Equals("Income", StringComparison.OrdinalIgnoreCase)
                        ? CategoryType.Income : CategoryType.Expense;
                    EnsureCategory(type, c.name!);
                }
            }

            if (data.operations != null)
            {
                foreach (var o in data.operations)
                {
                    if (o == null) continue;
                    if (string.IsNullOrWhiteSpace(o.type) ||
                        string.IsNullOrWhiteSpace(o.account) ||
                        string.IsNullOrWhiteSpace(o.category)) continue;

                    var acc = EnsureAccount(o.account!);
                    var catType = o.type!.Equals("Income", StringComparison.OrdinalIgnoreCase)
                        ? CategoryType.Income : CategoryType.Expense;
                    var cat = EnsureCategory(catType, o.category!);

                    var opType = o.type!.Equals("Income", StringComparison.OrdinalIgnoreCase)
                        ? OperationType.Income : OperationType.Expense;

                    // прочитать дату
                    DateTime? parsedDate = null;
                    if (!string.IsNullOrWhiteSpace(o.date))
                    {
                        if (DateTime.TryParse(o.date, out var dt))
                            parsedDate = dt;
                    }

                    if (parsedDate.HasValue)
                    {
                        // используем перегрузку AddOperation с DateTime
                        Facade.AddOperation(opType, acc, cat, o.amount, parsedDate.Value, o.description);
                    }
                    else
                    {
                        // дата отсутствует — берём текущую
                        Facade.AddOperation(opType, acc, cat, o.amount, o.description);
                    }
                }
            }

        }
    }
}
