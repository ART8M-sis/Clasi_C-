using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programs
{
    public class SensorDisplay : Display
    {
        public string SensorType { get; set; }

        public SensorDisplay(
            string model,
            string? firm,
            string displayType,
            string sensorType): base(model,firm,displayType)
        {
            SensorType = SensorType;
        }

        public void OnToutch(object? touch)
        {
            Console.WriteLine($"Toutch on display {Model} in point {touch}");
        }

        public override void Show(object? data)
        {
            Console.WriteLine("Sensor display shows: ");

            base.Show(data);
        }

        //public override bool Equals(object? obj)
        //{
        //    if (obj is SensorDisplay display)
        //    {
        //        return this.Model == display.Model
        //            && this.Firm == display.Firm
        //            && this.DisplayType == display.DisplayType
        //            && this.SensorType == display.SensorType;
        //    }
        //}

        public override string ToString()
        {
            return $"Model: {Model}\nFirm: {Firm}\nDisplay Type:{DisplayType}\nSensor Type: {SensorType}";
        }
    }
}
