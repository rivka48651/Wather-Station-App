using System.Data.SqlTypes;
using System.IO;
using System.Text.Json;
using Bl.Api;
using Bl.Models;
using Bl.Serves;
namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {

            IBl bl = new BlManager();
            bl.measure.addToDictionery();//הוספת המדידות למילון 
            //List<BMeasurement> lst = bl.measure.GetBMeasurements();//הצגת כל המדידות
            //List<BMeasurement> lst2 = bl.measure.GetBMeasurementsByName("2222");//הצגת מדידות לפי תחנה שהתקבלה
            bl.state.AddMeasToStation();//הוספת המדידות לכל תחנה
            List<BStation> lst4 = bl.state.ViewListBStation();//קבלת התחנות לאחר שהוספנו את המדידות 
            //foreach (var m in lst4)
            //{
            //    Console.WriteLine("the station number " + m.StationName);
            //    //Console.WriteLine("***************************");
            //    //Console.WriteLine("***************************");
            //    Console.WriteLine("aaaaaa");
            //    Console.WriteLine(m.Id);
            //    Console.WriteLine("aaaaaa");
            //    Console.WriteLine(m.Addres);
            //    //Console.WriteLine("aaaaaa");
            //    //Console.WriteLine(m.Owner);
            //    //Console.WriteLine("aaaaa");
            //    //Console.WriteLine(m.City);
            //    //Console.WriteLine("aaaaaa");
            //    //Console.WriteLine(m.StationName);
            //    Console.WriteLine("lets see how the measurments added");
            //    foreach (var m2 in m.ListMeas)
            //    {
            //        //Console.WriteLine("time");
            //        //Console.WriteLine(m2.Time);
            //        ////.ToString(@"hh\:mm\:ss"));
            //        //Console.WriteLine("rain");
            //        //Console.WriteLine(m2.Rain);
            //        //Console.WriteLine("Date");
            //        //Console.WriteLine(m2.Date.ToString("yyyy-MM-dd"));
            //        //Console.WriteLine("WindSpeed");
            //        //Console.WriteLine(m2.WindSpeed);
            //        //Console.WriteLine("Temperatura");
            //        Console.WriteLine(m2.Temperature);
            //        Console.WriteLine(" ");
            //    }

            //    Console.WriteLine("                               ");
            //}










            ////foreach (var m in lst2)
            ////{
            ////    Console.WriteLine("time");
            ////    Console.WriteLine(m.Time);
            ////    //.ToString(@"hh\:mm\:ss"));
            ////    Console.WriteLine("rain");
            ////    Console.WriteLine(m.Rain);
            ////    Console.WriteLine("Date");
            ////    Console.WriteLine(m.Date.ToString("yyyy-MM-dd"));
            ////    Console.WriteLine("WindSpeed");
            ////    Console.WriteLine(m.WindSpeed);
            ////    Console.WriteLine("Temperatura");
            ////    Console.WriteLine(m.Temperature);
            ////    Console.WriteLine("                               ");
            ////}
            ////Console.WriteLine("mispar haeivarim bareshima");
            ////Console.WriteLine(lst.Count);
            ////foreach (var m in lst)
            ////{
            ////    Console.WriteLine("time");
            ////    Console.WriteLine(m.Time.ToString(@"hh\:mm\:ss"));
            ////    Console.WriteLine("rain");
            ////    Console.WriteLine(m.Rain);
            ////    Console.WriteLine("Date");
            ////    Console.WriteLine(m.Date.ToString("yyyy-MM-dd"));
            ////    Console.WriteLine("WindSpeed");
            ////    Console.WriteLine(m.WindSpeed);
            ////    Console.WriteLine("Temperatura");
            ////    Console.WriteLine(m.Temperature);
            ////}



            bl.summery.CreateBSummery("1111");

        }
    }


}