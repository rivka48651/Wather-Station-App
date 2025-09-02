using System;
using System.Collections.Generic;

namespace Dal.Model;

public partial class Station
{
    public int Id { get; set; }

    public int? StationNum { get; set; }

    public string? Addres { get; set; }

    public string? City { get; set; }

    public string? Owner { get; set; }
}
