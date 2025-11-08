using DZ2.Domain;
using DZ2.Facades;
using DZ2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Infrastructure.Import
{
    public class CsvImporter : ImportTemplate
    {
        public CsvImporter(FinanceFacade facade, DomainFactory factory) : base(facade, factory) { }

        protected override void ParseAndApply(string text)
        {
            using var reader = new StringReader(text);

            // Пропускаем заголовок
            string? line = reader.ReadLine();

            while (true)
            {
                line = reader.ReadLine();
                if (line == null)
                    break;

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(';');
                if (parts.Length < 4)
                    continue;

                var typeStr = parts[0].Trim();
                var accountName = parts[1].Trim();
                var categoryName = parts[2].Trim();
                var amountStr = parts[3].Trim();
                var description = parts.Length > 4 ? parts[4].Trim() : null;
                var dateStr = parts.Length > 5 ? parts[5].Trim() : null;

                if (string.IsNullOrWhiteSpace(typeStr) ||
                    string.IsNullOrWhiteSpace(accountName) ||
                    string.IsNullOrWhiteSpace(categoryName))
                {
                    continue;
                }

                if (!decimal.TryParse(amountStr, out var amount))
                    continue;

                var isIncome = typeStr.Equals("Income", StringComparison.OrdinalIgnoreCase);
                var catType = isIncome ? CategoryType.Income : CategoryType.Expense;
                var opType = isIncome ? OperationType.Income : OperationType.Expense;

                var account = EnsureAccount(accountName);
                var category = EnsureCategory(catType, categoryName);

                // Если дата указана и распарсилась — используем перегрузку с DateTime
                if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out var dt))
                {
                    Facade.AddOperation(opType, account, category, amount, dt, description);
                }
                else
                {
                    // Иначе создаём операцию с текущей датой/временем
                    Facade.AddOperation(opType, account, category, amount, description);
                }
            }
        }
    }
}
