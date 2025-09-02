using Bl.Api;
using Bl.Models;
using Dal.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bl.Serves
{
    public class StationService : Api.IStation
    {
        IDal dal;
        Bl.Api.IMeasurment measurment;
        List<BStation> newList = new List<BStation>();
        public StationService(IDal? dl, Bl.Api.IMeasurment _measurment)
        {
            dal = dl;
            measurment = _measurment;
        }
        public List<BStation> AddMeasToStation()
        {
            var list = dal.Station.GetStations().Result;

            foreach (var stat in list)
            {
                List<BMeasurement> ListMeas = measurment.GetBMeasurementsByName(stat.StationNum.ToString());//לוידת איך עושים את זהה
                newList.Add(new BStation(stat.Id, stat.StationNum, stat.Addres, stat.City,stat.Owner,ListMeas));
                //newList[i++].ListMeas =  new List<Bl.Models.BMeasurement>();
               
            }
            return newList;
        }



        public List<BStation> ViewListBStation()
        {
            return newList;
        }

    }
}
