using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;


[Table("WaterTankLogs")]
public partial class WaterTankLog
{
    public int Id { get; set; }


    [Required(ErrorMessage = "Debe indicar el porcentaje de nivel de agua del tanque")]
    [Range(0, 100, ErrorMessage = "Porcentaje de agua debe estar entre 0 y 100")]
    public decimal Percentege { get; set; }

    public WaterPlantationLog? WaterPlantationMostNearly { get; set; }
    public DateTime DatetimeLog { get; set; }

    [Required(ErrorMessage = "Debe indicar tanque al que pertenece el registro de nivel de agua")]
    public virtual Tank Tank { get; set; }
    public int IdTank { get; set; }
    public string IdDevice { get; set; }
    public WaterTankLog() { }

    public WaterTankLog(int id, decimal percentege, Tank tank, WaterPlantationLog? waterPlantationMostNearly, DateTime datetimeLog)
    {

        Id = id;
        Percentege = percentege;
        Tank = tank;
        WaterPlantationMostNearly = waterPlantationMostNearly;
        DatetimeLog = datetimeLog;

    }

}
