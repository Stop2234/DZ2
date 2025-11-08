using DZ2.Domain;
using DZ2.Facades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Commands
{
    public class AddOperationCommand : CommandBase
    {
        private readonly FinanceFacade _facade;
        private readonly BankAccount _account;
        private readonly Category _category;
        private readonly OperationType _type;
        private readonly decimal _amount;
        private readonly string? _description;

        public AddOperationCommand(
            FinanceFacade facade,
            BankAccount account,
            Category category,
            OperationType type,
            decimal amount,
            string? description = null)
            : base("Добавить операцию")
        {
            _facade = facade;
            _account = account;
            _category = category;
            _type = type;
            _amount = amount;
            _description = description;
        }

        public override void Execute()
        {
            _facade.AddOperation(_type, _account, _category, _amount, _description);
        }
    }
}

