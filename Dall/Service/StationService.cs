using Dal.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Model;

namespace Dal.Service
{
    public class StationService: IStation
    {
        mycontext mycontext;
        public StationService(mycontext? mycont)
        {
            mycontext = mycont;
        }


        public async Task<List<Station>> GetStations()
        {
            return mycontext.Stations.ToList();
        }
    }
}
