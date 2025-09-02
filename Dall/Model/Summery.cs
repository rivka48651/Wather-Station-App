using System;
using System.Collections.Generic;

namespace Dal.Model;

public partial class Summery
{
    public int ? Id { get; set; }

    public int? StationNum { get; set; }

    public int? MaxTemp { get; set; }

    public int? MinTemp { get; set; }

    public int? RainMax { get; set; }

    public int? RainMin { get; set; }
    public Summery(int ? id,int ? stationNum, int? maxTemp, int? minTemp, int? rainMax, int? rainMin)
    {
        StationNum = stationNum;
        MaxTemp = maxTemp;
        MinTemp = minTemp;
        RainMax = rainMax;
        RainMin = rainMin;
        Id = id;
    }

}
