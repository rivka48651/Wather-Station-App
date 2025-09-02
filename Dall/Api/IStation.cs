using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Model;
using Dal.Api;

namespace Dal.Api
{
    public interface IStation
    {
    public Task<List<Station>> GetStations();
    }
}
