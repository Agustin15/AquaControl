using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("WaterPlantationLogs")]
public partial class WaterPlantationLog
{
    public int Id { get; set; }

    public DateTime DatetimeStart { get; set; }

    public DateTime DatetimeEnd { get; set; }


    [Required(ErrorMessage = "Debe indicar el tipo de riego")]
    [AllowedValues(["Automatico", "Manual"], ErrorMessage = "Tipo de riego debe ser manual o automatico")]
    public string Type { get; set; } = null!;


    [Required(ErrorMessage = "Debe indicar el estado del riego")]
    [AllowedValues(["En curso", "Completado", "Fallido", "Interrumpido"],
        ErrorMessage = "Estado de riego solo acepta los valores:Completado - En curso - Fallido - Interrumpido")]
    public string State { get; set; } = null!;

    [Required(ErrorMessage = "Debe indicar el nivel que tiene el tanque previo al riego")]
    [Range(0, 100, ErrorMessage = "Nivel del tanque debe estar entre 0 y 100")]
    public decimal LevelTankBefore { get; set; }

    [Range(0, 100, ErrorMessage = "Nivel del tanque debe estar entre 0 y 100")]
    public decimal? LevelTankAfter { get; set; }

    [Required(ErrorMessage = "Debe indicar el nivel de humedad de la planta previo al riego")]
    [Range(0, 100, ErrorMessage = "Nivel de humedad debe estar entre 0 y 100")]
    public int HumidityBefore { get; set; }

    [Range(0, 100, ErrorMessage = "Nivel de humedad debe estar entre 0 y 100")]
    public int? HumidityAfter { get; set; }


    [Required(ErrorMessage = "Debe ingresar una plantacion")]
    public virtual Plantation Plantation { get; set; }
    public int IdPlantation { get; set; }

    [Required(ErrorMessage = "Debe ingresar un tanque")]
    public virtual Tank Tank { get; set; }
    public int IdTank { get; set; }
    public string IdDevice { get; set; }

    public WaterPlantationLog() { }


    public WaterPlantationLog(int id, string type, string state, decimal levelTankBefore, decimal levelTankAfter,
        int humidityBefore, int humidityAfter, Tank tank, Plantation plantation, DateTime datetimeStart, DateTime datetimeEnd)
    {

        Id = id;
        State = state.Trim();
        Type = type.Trim();
        LevelTankBefore = levelTankBefore;
        LevelTankAfter = levelTankAfter;
        HumidityBefore = humidityBefore;
        HumidityAfter = humidityAfter;
        Tank = tank;
        Plantation = plantation;
        DatetimeStart = datetimeStart;
        DatetimeEnd = datetimeEnd;
    }

}
