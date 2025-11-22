using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad1
{
    public class Sailor : Human
    {
        public string Zvanna { get; set; } = null!;

        public Sailor(
           string name,
           int age,
           string zvanna) : base(name, age)
        {
            Zvanna = zvanna;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Моряк {Name} плаває!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString());
            sb.AppendLine($"Звання: {Zvanna}");
            return sb.ToString();
        }
    }
}
