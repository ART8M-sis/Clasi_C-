using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs
{
    public class Display
    {
        public string Model { get; set; } = null!;
        public string? Firm { get; set; }
        public string DisplayType { get; set; } = null!;

        public Display(string model,string? firm,string displayType)
        {
            Model = model;
            Firm = firm;
            DisplayType = displayType;
        }

        public virtual void Show(object? data)
        {
            Console.WriteLine($"display{Model} shows {data}");
        }
    }
}
