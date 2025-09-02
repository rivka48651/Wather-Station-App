using Dal.Api;
using Dal.Model;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Dal.Service
{
    public class MeasurmentService : IMeasurment
    {
        mycontext mycontext;
        public MeasurmentService(mycontext ? mycont)
        {
            mycontext = mycontext;
        }


        public (string[], string[]) GetJsonFileNames()
        {
            //string folderPath = @"G:\c#\Meteorological_Service\Dall\Json\";
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\Dall\Json");
            string[] fullPaths = Directory.GetFiles(folderPath, "*.json");
            string[] fileNames = new string[fullPaths.Length];
            for (int i = 0; i < fullPaths.Length; i++)
            {
                fileNames[i] = Path.GetFileName(fullPaths[i]); // חילוץ שם הקובץ
            }
            return (fileNames, fullPaths);
        }



        public List<Measurement> ConvertMeas(string path)
        {
            string Content = File.ReadAllText(path);
            List<Measurement> l = JsonSerializer.Deserialize<List<Measurement>>(Content);
            return l;
        }


        //public Measurement ConvertMease(string path)
        //{
        //    throw new NotImplementedException();
        //}




        // Measurement IMeasurment.ConvertMease(string path)
        // {
        //     string Content = File.ReadAllText(path);
        //     Measurement l = JsonSerializer.Deserialize< Measurement>(Content);
        //     return l;
        //}
    }
}
