using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("HumidityPlantationLogs")]
public partial class HumidityPlantationLog
{

    public int Id { get; set; }

    [Required(ErrorMessage = "Debe indicar el porcentaje de humedad de la planta")]
    [Range(0, 100, ErrorMessage = "Porcentaje de humedad debe estar entre 0 y 100")]
    public int Percentege { get; set; }

    public DateTime DatetimeLog { get; set; }

    [NotMapped]
    [Required(ErrorMessage = "Debe indicar informacion del clima")]
    public WeatherData WeatherData { get; set; }


    [Required(ErrorMessage = "Debe indicar la plantacion a la que pertenece el registro de humedad")]
    public virtual Plantation Plantation { get; set; }

    public int IdPlantation { get; set; }
    public string IdDevice { get; set; }

    public HumidityPlantationLog() { }

    public HumidityPlantationLog(int id, int percentege, Plantation plantation, WeatherData weatherData, DateTime datetimeLog)
    {
        Id = id;
        Percentege = percentege;
        Plantation = plantation;
        WeatherData = weatherData;
        DatetimeLog = datetimeLog;
    }
}
