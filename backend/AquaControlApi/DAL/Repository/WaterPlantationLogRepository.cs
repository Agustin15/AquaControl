using CloudinaryDotNet.Actions;
using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DAL
{
    public class WaterPlantationLogRepository
    {
        public async Task<int> Add(WaterPlantationLog waterPlantationLog)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    FormattableString sql = @$"EXEC AddWaterPlantationLog @type={waterPlantationLog.Type},@levelTankBefore={waterPlantationLog.LevelTankBefore},
                                            @humidityBefore={waterPlantationLog.HumidityBefore},@idTank={waterPlantationLog.Tank.Id},
                                            @idPlantation={waterPlantationLog.Plantation.Id},@idDevice ={waterPlantationLog.Tank.Device.Id}";

                    int IdGenerated = await context.Database.ExecuteSqlAsync(sql);

                    return IdGenerated;

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);

                }
            }

        }
        public async Task UpdateWaterPlantationLogFinished(WaterPlantationLog waterPlantationLog)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    FormattableString sql = @$"EXEC UpdateWaterPlantationLogFinished @id={waterPlantationLog.Id},@state={waterPlantationLog.State},
                                           @levelTankAfter={waterPlantationLog.LevelTankAfter},@humidityAfter={waterPlantationLog.HumidityAfter}";

                    await context.Database.ExecuteSqlAsync(sql);

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);

                }
            }

        }

        public async Task<WaterPlantationLog> GetLastWaterPlantationLog(int idPlantation, int idTank, string idDevice)
        {

            WaterPlantationLog waterPlantationLog = null;

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    waterPlantationLog = await context.WaterPlantationLogs.Where(wp => wp.Plantation.Id == idPlantation
                    && wp.Tank.Id == idTank && wp.Tank.Device.Id == idDevice && wp.DatetimeEnd == DateTime.MinValue).
                    Include(wp => wp.Tank).ThenInclude(t => t.Device).Include(wp => wp.Plantation).ThenInclude(p => p.Device).FirstOrDefaultAsync();

                }

                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            return waterPlantationLog;
        }


        internal async Task<WaterPlantationLog> GetWaterPlantationLogMostNearylToWaterTank(int idTank, string idDevice, DateTime? waterTankLogDatetime, decimal levelTank)
        {

            WaterPlantationLog waterPlantationLog = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    waterPlantationLog = await context.WaterPlantationLogs.Where(wp => wp.Tank.Id == idTank && wp.Tank.Device.Id == idDevice && wp.DatetimeStart <= waterTankLogDatetime
                     && wp.LevelTankAfter == levelTank).Include(wp => wp.Tank).ThenInclude(t => t.Device).Include(wp => wp.Plantation).ThenInclude(p => p.Device)
                       .OrderByDescending(wp => wp.DatetimeStart).FirstOrDefaultAsync();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

            return waterPlantationLog;
        }


        public async Task<int> GetAmountWaterPlantationLogs(int idTank, int idPlantation, string idDevice)
        {

            int amount = 0;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    amount = await context.WaterPlantationLogs.Where(wp => wp.Plantation.Id == idPlantation
                    && wp.Tank.Id == idTank && wp.Tank.Device.Id == idDevice && wp.DatetimeEnd != null).CountAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

            return amount;


        }
        public async Task<List<WaterPlantationLog>> GetWaterPlantationLogsOffset(int idTank, int idPlant, string idDevice, int offset)
        {

            List<WaterPlantationLog> waterPlantationLogs = new List<WaterPlantationLog>();

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    FormattableString sql = @$"EXEC RecordWaterPlantationOffset @idTank={idTank}, @idPlantation={idPlant}, @idDevice={idDevice}, @offset={offset}";

                    waterPlantationLogs = await context.WaterPlantationLogs.FromSql(sql).ToListAsync();

                    foreach (var log in waterPlantationLogs)
                    {
                        log.Tank = await context.Tanks.Include(t => t.Device).FirstOrDefaultAsync(t => t.Id == log.Tank.Id);
                        log.Plantation = await context.Plantations.Include(p => p.Device).FirstOrDefaultAsync(p => p.Id == log.Plantation.Id);
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

            return waterPlantationLogs;
        }

    }

}
