using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs.zad2
{
    public class ForeignPassport : Passport
    {
        public string Viza { get; set; } = null!;

        public ForeignPassport(
           string name, 
           string surname, 
           int age,
           double code,
           string viza) : base(name,surname, age,code)
        {
            Viza = viza;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString());
            sb.AppendLine($"Наявні візи: {Viza}");
            return sb.ToString();
        }
    }
}
