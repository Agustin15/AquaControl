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
                catch (Exception ex)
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
                catch (Exception ex)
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
                    && wp.Tank.Id == idTank && wp.Tank.Device.Id == idDevice && wp.DatetimeEnd == null).FirstOrDefaultAsync();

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

                    waterPlantationLog = await context.WaterPlantationLogs.Where(wp => wp.Tank.Id == idTank && wp.Tank.Device.Id == idDevice && wp.DatetimeStart < waterTankLogDatetime
                     && wp.LevelTankAfter == levelTank).OrderByDescending(wp => wp.DatetimeStart).Include(wp => wp.Plantation).ThenInclude(p => p.CropType).FirstOrDefaultAsync();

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
        public async Task<List<WaterPlantationLog>> GetWaterPlantationLogsOffset(int idTank, int idPlantation, string idDevice, int offset)
        {

            List<WaterPlantationLog> waterPlantationLogs = new List<WaterPlantationLog>();

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    waterPlantationLogs = await context.WaterPlantationLogs.Where(wp => wp.Plantation.Id == idPlantation && wp.Tank.Id == idTank && wp.Plantation.IdDevice == idDevice).
                         Include(wp => wp.Plantation).ThenInclude(p => p.CropType).Skip(offset).Take(5).ToListAsync();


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
