using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Model;

namespace Dal.Api
{
    public interface ISummery
    {
        Task<List<Summery>> GetSummery();
        public void CreateSummery(int Id,int StationNum, int MaxTemp, int MinTemp, int RainMax, int RainMin);
    }
}
