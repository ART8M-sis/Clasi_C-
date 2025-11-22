using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad1
{
    public class Builder : Human
    {
        public string Posada { get; set; } = null!;

        public Builder(
           string name,
           int age,
           string posada) : base(name, age)
        {
            Posada = posada;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Будівельник {Name} будує!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString());
            sb.AppendLine($"Посада: {Posada}");
            return sb.ToString();
        }
    }
}
