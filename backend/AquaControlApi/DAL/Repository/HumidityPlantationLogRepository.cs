using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace DAL
{
    public class HumidityPlantationLogRepository
    {
        public async Task Add(HumidityPlantationLog humidityPlantationLog)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    FormattableString sql = $@"EXEC AddHumidityPlantationLog @percentege={humidityPlantationLog.Percentege},
                                           @weatherData={JsonSerializer.Serialize(humidityPlantationLog.WeatherData)},@idPlantation={humidityPlantationLog.Plantation.Id},
                                           @idDevice={humidityPlantationLog.Plantation.Device.Id}";

                    await context.Database.ExecuteSqlAsync(sql);

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

        }

        public async Task<List<HumidityPlantationLog>> GetHumidityPlantationLogsLastWeek(int idPlantation, string idDevice)
        {

            List<HumidityPlantationLog> humidityPlantLogs = new List<HumidityPlantationLog>();
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    FormattableString sql = $@"EXEC HumidityPlantationLogsLastWeek @idPlantation={idPlantation}, @idDevice={idDevice}";

                    humidityPlantLogs = await context.HumidityPlantationLogs.FromSql(sql).ToListAsync();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

            return humidityPlantLogs;
        }


    }

}
