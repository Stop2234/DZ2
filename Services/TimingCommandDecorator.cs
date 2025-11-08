using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DZ2.Commands;

namespace DZ2.Services
{
    public class TimingCommandDecorator : ICommand
    {
        private readonly ICommand _inner;

        public TimingCommandDecorator(ICommand inner)
        {
            _inner = inner;
        }

        public string Name => _inner.Name;

        public void Execute()
        {
            var sw = Stopwatch.StartNew();
            _inner.Execute();
            sw.Stop();
            Console.WriteLine($"[Timing] {_inner.Name} выполнена за {sw.ElapsedMilliseconds} мс");
        }
    }
}
