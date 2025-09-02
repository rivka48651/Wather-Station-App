using Dal.Api;
using Dal.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bl.Serves;
using Bl.Models;

namespace Bl.Serves
{
    public class MeasurmentService : Api.IMeasurment
    {

        IDal dal;
        public MeasurmentService(IDal? dl)
        {
            dal = dl;
        }



        static Dictionary<string, Dictionary<string, List<Measurement>>> measurements = new();


        //פונקציה שמוסיפה את כל המדידות שהיו עד היום למילון
        public void addToDictionery()
        {
            (string[] jsonFileNames, string[] jsonFilePath) = dal.Measure.GetJsonFileNames();



            //  Console.WriteLine("index of -" + index);
            //  Console.WriteLine("index of ." + jsonFileNames[0].IndexOf('.'));




            int mone = 0;
            foreach (var file in jsonFileNames)
            {
                int index = file.IndexOf('-'); // מיקום המקב מההתחלה
                int dot = file.IndexOf('.');// מיקום הנקודה מההתחלה
                string name = file.Substring(0, index);
                string date = file.Substring(index + 1, dot - index - 1);
                List<Measurement> ListMeas = dal.Measure.ConvertMeas(jsonFilePath[mone++]);
                index = file.IndexOf('-');
                if (index >= 0)
                {
                    name = file.Substring(0, index);
                }
                if (measurements.ContainsKey(name))
                {
                    if (measurements[name].ContainsKey(date))
                    {
                        Console.WriteLine("מדידה זו כבר הוכנסה היום");
                        //throw new Exception("כבר הכניסו את המדידה להיום ");
                    }
                    else
                    {
                        measurements[name].Add(date, ListMeas);
                    }
                }
                else
                {
                    //measurements.Add(name, new Dictionary<string, List<Measurement>>m(date, ListMeas));
                    measurements.Add(name, new Dictionary<string, List<Measurement>> { { date, ListMeas } });
                }
            }
        }



        //פונקציה שמקבלת ניתוב לקובץ מדידה ומוסיפה אותו למילון
        public void addToDictionery(string path)
        {
            int index = path.IndexOf('-');
            int dot = path.IndexOf('.');
            string name = path.Substring(0, index);
            Console.WriteLine("index of -" + index);
            Console.WriteLine("index of ." + path.IndexOf('.'));
            string date = path.Substring(index + 1, dot);
            List<Measurement> ListMeas = dal.Measure.ConvertMeas(path);

            if (measurements.ContainsKey(name))
            {
                if (measurements[name].ContainsKey(date))
                {
                    throw new Exception("כבר הכניסו את המדידה להיום ");
                }
                measurements[name].Add(date, ListMeas);
            }
            else
            {
                //measurements.Add(name, new Dictionary<string, List<Measurement>>m(date, ListMeas));
                measurements.Add(name, new Dictionary<string, List<Measurement>> { { date, ListMeas } });
            }
        }

        List<BMeasurement> Api.IMeasurment.GetBMeasurements()
        {
            List<BMeasurement> bMeasurements = new List<BMeasurement>(100);

            //List<Measurement> measurementList=new List<Measurement>();
            foreach (var outerEntry in measurements)
            {
                string outerKey = outerEntry.Key; // המפתח הראשון
                var innerDictionary = outerEntry.Value; // המילון הפנימי

                // מעבר על כל המפתח השני במילון הפנימי
                foreach (var innerEntry in innerDictionary)
                {
                    string innerKey = innerEntry.Key; // המפתח השני
                    List<Measurement> measurementList = innerEntry.Value; // רשימת ה-Measurement
                    foreach (var measurement in measurementList)
                    {
                        BMeasurement b = new BMeasurement(measurement.Temperature, measurement.Rain, measurement.WindSpeed);
                        bMeasurements.Add(b);
                    }
                }
            }
            return bMeasurements;
        }

        public List<BMeasurement> GetBMeasurementsByName(string name)
        {
            List<BMeasurement> bMeasurements = new List<BMeasurement>(100);
            var innerDictionary = measurements[name];
            foreach (var innerEntry in innerDictionary)
            {
                string innerKey = innerEntry.Key; // המפתח השני
                List<Measurement> measurementList = innerEntry.Value; // רשימת ה-Measurement
                foreach (var measurement in measurementList)
                {
                    BMeasurement b = new BMeasurement(measurement.Temperature, measurement.Rain, measurement.WindSpeed);
                    bMeasurements.Add(b);
                }
            }
            return bMeasurements;
        }


    }
}
