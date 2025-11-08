using DZ2.Domain;
using DZ2.Facades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Services
{
    public class AnalyticsService
    {
        private readonly FinanceFacade _facade;

        public AnalyticsService(FinanceFacade facade)
        {
            _facade = facade;
        }

        public decimal GetNetChange(DateTime from, DateTime to)
        {
            decimal income = 0;
            decimal expense = 0;

            foreach (var op in _facade.GetOperations())
            {
                if (op.Date < from || op.Date > to) continue;

                if (op.Type == OperationType.Income)
                    income += op.Amount;
                else
                    expense += op.Amount;
            }

            return income - expense;
        }

        public Dictionary<int, decimal> GetTotalsByCategory(DateTime from, DateTime to)
        {
            var result = new Dictionary<int, decimal>(); // categoryId -> total (доход положит., расход отрицат.)

            foreach (var op in _facade.GetOperations())
            {
                if (op.Date < from || op.Date > to) continue;

                var sign = op.Type == OperationType.Income ? 1m : -1m;

                if (!result.ContainsKey(op.CategoryId))
                    result[op.CategoryId] = 0;

                result[op.CategoryId] += sign * op.Amount;
            }

            return result;
        }
    }
}