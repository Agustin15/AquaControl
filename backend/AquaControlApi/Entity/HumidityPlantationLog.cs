using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("HumidityPlantationLogs")]
public partial class HumidityPlantationLog
{

    public int Id { get; set; }

    public int Percentege { get; set; }

    public DateTime? DatetimeLog { get; set; }
    public string WeatherData { get; set; }
    public virtual Plantation Plantation { get; set; }

    public int IdPlantation { get; set; }
    public string IdDevice { get; set; }

    public HumidityPlantationLog() { }

    public HumidityPlantationLog(int id, int percentege, Plantation plantation, string weatherData, DateTime? datetimeLog)
    {
        Id= id;
        Percentege = percentege;
        Plantation = plantation;
        WeatherData = weatherData;
        DatetimeLog = datetimeLog;
    }
}
