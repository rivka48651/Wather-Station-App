using Dal.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Model;

namespace Dal.Service
{
    public class SummeryService : ISummery
    {
        mycontext mycontext;
        public SummeryService(mycontext mycontext)
        {
            this.mycontext = mycontext;
        }

        public void CreateSummery(int Id,int StationNum, int MaxTemp, int MinTemp, int RainMax, int RainMin)
        {
            if (Id ==null ||StationNum==null || MaxTemp==null || MinTemp==null || RainMax==null || RainMin == null)
            {
                throw new Exception("cannot add null value");
            }
            mycontext.Summeries.Add(new Summery(Id, StationNum, MaxTemp,MinTemp,RainMax,RainMin));
            mycontext.SaveChanges();
        }

       

        public async Task<List<Summery>> GetSummery()
        {
            return mycontext.Summeries.ToList();
        }
    }
}
