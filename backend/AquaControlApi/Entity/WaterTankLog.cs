using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;


[Table("WaterTankLogs")]
public partial class WaterTankLog
{
    public int Id { get; set; }
    public decimal Percentege { get; set; }

    [NotMapped]
    public WaterPlantationLog? WaterPlantationMostNearly { get; set; }
    public DateTime? DatetimeLog { get; set; }

    public virtual Tank Tank { get; set; }
    public int IdTank { get; set; }
    public string IdDevice { get; set; }
    public WaterTankLog() { }


    public WaterTankLog(int id, decimal percentege, Tank tank, WaterPlantationLog? waterPlantationMostNearly, DateTime? datetimeLog)
    {

        Id = id;
        Percentege = percentege;
        Tank = tank;
        WaterPlantationMostNearly = waterPlantationMostNearly;
        DatetimeLog = datetimeLog;

    }

}
