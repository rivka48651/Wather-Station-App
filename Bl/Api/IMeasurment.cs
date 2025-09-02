using Bl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bl.Api
{
    public interface IMeasurment
    {
        public void addToDictionery();
        public void addToDictionery(string path);
        public List<BMeasurement> GetBMeasurements();
        List<BMeasurement> GetBMeasurementsByName(string name);
    }
}
