using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("WaterPlantationLogs")]
public partial class WaterPlantationLog
{
    public int Id { get; set; }

    public DateTime? DatetimeStart { get; set; }

    public DateTime? DatetimeEnd { get; set; }
    public string Type { get; set; } = null!;

    public string State { get; set; } = null!;
    public decimal LevelTankBefore { get; set; }
    public decimal? LevelTankAfter { get; set; }
    public int HumidityBefore { get; set; }
    public int? HumidityAfter { get; set; }
    public virtual Plantation Plantation { get; set; }
    public int IdPlantation { get; set; }
    public virtual Tank Tank { get; set; }
    public int IdTank { get; set; }
    public string IdDevice { get; set; }

    public WaterPlantationLog() { }


    public WaterPlantationLog(int id, string type, string state, decimal levelTankBefore, decimal? levelTankAfter,
        int humidityBefore, int? humidityAfter, Tank tank, Plantation plantation, DateTime? datetimeStart, DateTime? datetimeEnd)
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
