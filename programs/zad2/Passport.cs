using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad2
{
    public class Passport
    {
        public string Name { get; set; } = null!;
        public string SurName { get; set; } = null!;
        public int Age { get; set; }
        public double Code { get; set; }

        public Passport(string name, string surname, int age, double code)
        {
            Name = name;
            SurName = surname;
            Age = age;
            Code = code;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            Console.WriteLine($"Ім'я: {Name}");
            Console.WriteLine($"Прізвище: {SurName}");
            Console.WriteLine($"Вік: {Age}");
            Console.WriteLine($"Ідеттифікаційний код: {Code}");
            return sb.ToString();
        }
    }
}
