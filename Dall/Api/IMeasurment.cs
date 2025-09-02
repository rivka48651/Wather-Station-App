using Dal.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Api
{
    public interface IMeasurment
    {
        public List<Measurement> ConvertMeas(string path);

        public (string[], string[]) GetJsonFileNames();

        //Measurement ConvertMease(string path);
        //public string[] GetJsonFileNames();
        //public List<Measurement> ConvertMeasure(Dictionary<string, Dictionary<string, Measurement>> measurements);
        //public List<Measurement> ConvertMeasure(string path);
    }
}
