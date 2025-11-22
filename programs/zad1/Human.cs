using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad1
{
    public class Human
    {
        public string Name { get; set; } = null!;
        public int Age { get; set; }

        public Human(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void DoWork()
        {
            Console.WriteLine($"Людина {Name} працює!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            Console.WriteLine($"Ім'я: {Name}");
            Console.WriteLine($"Вік: {Age}");
            return sb.ToString();
        }
    }
}
