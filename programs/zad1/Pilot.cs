using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad1
{
    public class Pilot : Human
    {
        public double KReisov { get; set; }

        public Pilot(
           string name,
           int age,
           double kreisov) : base(name, age)
        {
            KReisov = kreisov;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Пілот {Name} літає!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString());
            sb.AppendLine($"Кількість рейсів: {KReisov}");
            return sb.ToString();
        }
    }
}
