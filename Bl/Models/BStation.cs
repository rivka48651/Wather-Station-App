using Dal.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bl.Models
{
    public class BStation
    {
        public int Id { get; set; }

        public int? StationName { get; set; }

        public string? Addres { get; set; }

        public string? City { get; set; }

        public string? Owner { get; set; }

        public List<BMeasurement> ListMeas { get; set; }
        public BStation()
        {
            ListMeas = new List<BMeasurement>();
        }
        public BStation(int Id, int? StationName, string? Addres, string? City, string? Owner, List<BMeasurement> ListMeas)
        {
            this.Id = Id;
            this.StationName = StationName;
            this.Addres = Addres;
            this.City = City;
            this.Owner = Owner;
            this.ListMeas = ListMeas;
        }
    }
}
