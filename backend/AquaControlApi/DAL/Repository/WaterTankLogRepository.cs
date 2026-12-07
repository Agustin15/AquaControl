using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class WaterTankLogRepository
    {
        public async Task Add(WaterTankLog waterTankLog)
        {

            try
            {
                using (AquaControlContext context = new AquaControlContext())
                {
                    FormattableString sql = $"EXEC AddWaterTankLog @percentege={waterTankLog.Percentege}, @idTank={waterTankLog.Tank.Id}, @idDevice={waterTankLog.Tank.Device.Id}";
                    await context.Database.ExecuteSqlAsync(sql);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);

            }

        }


        public async Task<List<WaterTankLog>> GetWaterTankLogsLastWeek(int idTank, string idDevice)
        {
            List<WaterTankLog> waterTankLogs = new List<WaterTankLog>();


            try
            {
                using (AquaControlContext context = new AquaControlContext())
                {

                    waterTankLogs = await context.WaterTankLogs.FromSql($"EXEC WaterTankLogsLastWeek {idTank}, {idDevice}").ToListAsync();

                    if (waterTankLogs.Count > 0)
                    {
                        foreach (var wtl in waterTankLogs)
                        {
                            wtl.Tank = await context.Tanks.Where(t => t.Id == wtl.Tank.Id).Include(t => t.Device).FirstOrDefaultAsync();
                            wtl.WaterPlantationMostNearly = await new WaterPlantationLogRepository()
                            .GetWaterPlantationLogMostNearylToWaterTank(wtl.Id, wtl.Tank.Device.Id, wtl.DatetimeLog, wtl.Percentege);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return waterTankLogs;
        }

    }

}
