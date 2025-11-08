using DZ2.Domain;
using DZ2.Facades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Services
{
    // Пересчитывает баланс счёта: InitialBalance + Σ(доходы) − Σ(расходы)
    public class BalanceRecalculator
    {
        private readonly FinanceFacade _facade;

        public BalanceRecalculator(FinanceFacade facade)
        {
            _facade = facade;
        }

        public void Recalculate(BankAccount account)
        {
            decimal totalIncome = 0;
            decimal totalExpense = 0;

            foreach (var op in _facade.GetOperations())
            {
                if (op.BankAccountId != account.Id) continue;

                if (op.Type == OperationType.Income)
                    totalIncome += op.Amount;
                else
                    totalExpense += op.Amount;
            }

            var expected = account.InitialBalance + totalIncome - totalExpense;
            var delta = expected - account.Balance;

            if (delta > 0)
                account.Deposit(delta);
            else if (delta < 0)
                account.Withdraw(-delta);
        }
    }
}