using Bl.Api;
using Dal.Api;
using Dal.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bl.Serves
{
    public class SummeryService : Api.ISummery
    {
        IDal dal;
        Bl.Api.IMeasurment measurment;
        public SummeryService(IDal dal, Api.IMeasurment _measurment)
        {
            this.dal = dal;
            measurment = _measurment;
        }

        public void CreateBSummery(string StationName)
        {
            var liss = dal.Summery.GetSummery().Result;
            var id = liss.Max(m => m.Id);
            var ListSummery = dal.Summery.GetSummery();
            var Listmeasurements = measurment.GetBMeasurementsByName(StationName);
            if (ListSummery == null)
            {
                Console.WriteLine("wowww you have mistake");
            }
            else
            {
                Console.WriteLine("you on the wayyyyyyyyy");
            }

           
            // מציאת הטמפרטורה המקסימלית והמינימלית מתוך הרשימה
            double maxTemperature = Listmeasurements.Max(m => m.Temperature);
            double minTemperature = Listmeasurements.Min(m => m.Temperature);
            double RainMax = Listmeasurements.Max(m => m.Rain);
            double RainMin = Listmeasurements.Min(m => m.Rain);
            int stationNum = int.Parse(StationName);
            dal.Summery.CreateSummery(Convert.ToInt32(id+1),stationNum, Convert.ToInt32(maxTemperature), Convert.ToInt32(minTemperature), Convert.ToInt32(RainMax), Convert.ToInt32(RainMin));
        }
    }
}


