using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DZ2.Commands;

namespace DZ2.Services
{
    public class CommandInvoker
    {
        public void Run(ICommand command, bool withTiming = true)
        {
            if (withTiming)
            {
                var decorated = new TimingCommandDecorator(command);
                decorated.Execute();
            }
            else
            {
                command.Execute();
            }
        }
    }
}
