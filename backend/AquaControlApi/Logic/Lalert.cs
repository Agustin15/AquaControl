using Entity;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Lalert
    {
        public async Task<int> Add(Alert alert)
        {
            if (alert is null) throw new Exception("Debe indicar una alerta a agregar");
            int idGenerated = await new AlertRepository().Add(alert);

            return idGenerated;
        }

        public async Task Delete(Alert alert)
        {
            if (alert is null) throw new Exception("Debe indicar una alerta a eliminar");
            await new AlertRepository().Delete(alert);

        }

        public async Task<Alert> GetAlertById(int idAlert)
        {
            return await new AlertRepository().GetAlertById(idAlert);

        }


        public async Task<int> GetAmountAlertsByDeviceAndUser(string idDevice, int idUser)
        {

            int amount = await new AlertRepository().GetAmountAlertsByDeviceAndUser(idDevice, idUser);

            return amount;
        }
        public async Task<List<Alert>> GetAlertsOffsetByDevice(int offset, string idDevice, int idUser)
        {

            List<Alert> alertsOffset = new List<Alert>();

            alertsOffset = await new AlertRepository().GetAlertsByDeviceAndUserOffset(offset, idDevice, idUser);

            return alertsOffset;
        }

    }

}
