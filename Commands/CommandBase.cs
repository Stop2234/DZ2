using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Commands
{
    public abstract class CommandBase : ICommand
    {
        public string Name { get; }

        protected CommandBase(string name)
        {
            Name = name ?? "Command";
        }

        public abstract void Execute();

        protected void Print(string text)
        {
            Console.WriteLine(text);
        }
    }
}
