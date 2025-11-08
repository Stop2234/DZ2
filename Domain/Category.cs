using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2.Domain
{
    public enum CategoryType
    {
        Income,
        Expense
    }

    public class Category
    {
        public int Id { get; private set; }
        public CategoryType Type { get; private set; }
        public string Name { get; private set; }

        public Category(int id, CategoryType type, string name)
        {
            Id = id;
            Type = type;
            Name = name;
        }

        public override string ToString() => $"{Name} ({Type})";
    }
}
