using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Model
{
    public class Measurement
    {
        //public DateTime Date { get; set; }צריך לעשות בBL        
        public string Time { get; set; }
        public double Temperature { get; set; }
        public double Rain { get; set; }
        public double WindSpeed { get; set; }
        public Measurement(/*DateTime date, */string time, double temperature, double rain, double windSpeed)
        {
            /* Date = date*/
            Time = time;
            Temperature = temperature;
            Rain = rain;
            WindSpeed = windSpeed;
        }
        public Measurement()
        {
        }

    }
}
