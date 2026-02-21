using KNN.Helpers;
using System;
using System.Collections.Generic;

namespace KNN.Models;

public partial class Car
{
    public int Id { get; set; }

    public decimal EngineVolume { get; set; }

    public int HorsePower { get; set; }

    public decimal FuelConsumption { get; set; }

    public string Maintenance { get; set; }

    public string TypeOfClass { get; set; } = null!;
}
