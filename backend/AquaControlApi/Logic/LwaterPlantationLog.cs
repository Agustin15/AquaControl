using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LwaterPlantationLog
    {

        public async Task<int> Add(WaterPlantationLog waterPlantationLog)

        {
            if (waterPlantationLog is null) throw new Exception("Debe indicar un riego a agregar");
            int idGenerated = await new WaterPlantationLogRepository().Add(waterPlantationLog);
            return idGenerated;

        }
        public async Task UpdateWaterPlantationLogFinished(WaterPlantationLog waterPlantationLog)
        {
            if (waterPlantationLog is null) throw new Exception("Debe indicar un riego a actualizar");

            await new WaterPlantationLogRepository().UpdateWaterPlantationLogFinished(waterPlantationLog);

        }


        public async Task<WaterPlantationLog> GetLastWaterPlantationLog(int idPlantation, int idTank, string idDevice)
        {

            WaterPlantationLog waterPlantationLog = await new WaterPlantationLogRepository().GetLastWaterPlantationLog(idPlantation, idTank, idDevice);

            return waterPlantationLog;
        }


        public async Task<int> GetAmountWaterPlantationLogs(int idTank, int idPlantation, string idDevice)
        {
            int amounts = await new WaterPlantationLogRepository().GetAmountWaterPlantationLogs(idTank, idPlantation, idDevice);

            return amounts;
        }

        public async Task<List<WaterPlantationLog>> GetWaterPlantationLogsOffset(int idTank, int idPlantation, string idDevice, int offset)
        {

            List<WaterPlantationLog> waterPlantationLogs = new List<WaterPlantationLog>();

            waterPlantationLogs = await new WaterPlantationLogRepository().GetWaterPlantationLogsOffset(idTank, idPlantation, idDevice, offset);

            return waterPlantationLogs;

        }
    }

}
