using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bl.Models
{
    public class BMeasurement
    {
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public double Temperature { get; set; }
        public double Rain { get; set; }
        public double WindSpeed { get; set; }
        public BMeasurement(double Temperature, double Rain, double WindSpeed)
        {
            DateTime now = DateTime.Now;
            this.Date = now.Date;
            this.Time = now.TimeOfDay;
            this.Temperature = Temperature;
            this.Rain = Rain;
            this.WindSpeed = WindSpeed;

        }
    }

}
