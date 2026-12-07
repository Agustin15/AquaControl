using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AlertRepository
    {

        public async Task<int> Add(Alert alert)
        {

            IDbContextTransaction dbContextTransaction = null;

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    int idGenerated = await context.Database.ExecuteSqlAsync($"EXEC AddAlert @title={alert.Title},@message={alert.Message},@type={alert.Type},@idDevice={alert.Device.Id}");
                    alert.Id = idGenerated;

                    dbContextTransaction = await context.Database.BeginTransactionAsync();

                    foreach (AlertUser userOfAlert in alert.AlertUsers)
                    {
                        await new UserAlertRepository().Add(alert, userOfAlert, context);
                    }

                    await dbContextTransaction.CommitAsync();

                    return idGenerated;
                }

                catch (SqlException ex)
                {
                    if (dbContextTransaction != null)
                        await dbContextTransaction.RollbackAsync();

                    throw new Exception(ex.Message);

                }
            }

        }


        public async Task Delete(Alert alert)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"EXEC DeleteAlert @idAlert={alert.Id}");
                }

                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task<Alert> GetAlertById(int idAlert)
        {

            Alert alertFound = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    alertFound = await context.Alerts.Where(a => a.Id == idAlert).Include(a => a.Device).Include(a => a.AlertUsers).FirstOrDefaultAsync();
                }

                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }

            return alertFound;
        }

        public async Task<int> GetAmountAlertsByDeviceAndUser(string idDevice, int idUser)
        {

            int amount = 0;
            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    List<Alert> alerts = await context.Alerts.Where(a => a.Device.Id == idDevice).Include(a => a.Device).Include(a => a.AlertUsers).ToListAsync();

                    amount = alerts.Where(a => a.AlertUsers.Any(au => au.User.Id == idUser)).Count();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }


            return amount;
        }
        public async Task<List<Alert>> GetAlertsByDeviceAndUserOffset(int offset, string idDevice, int idUser)
        {

            List<Alert> alertsOffset = new List<Alert>();
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    alertsOffset = await context.Alerts.FromSql($"EXEC AlertsByUserAndDeviceOffset @offset={offset}, @idDevice={idDevice}, @idUser={idUser}")
                        .Include(a => a.AlertUsers).ToListAsync();

                    foreach (Alert alert in alertsOffset)
                    {
                        alert.Device = await context.Devices.Where(d => d.Id == alert.Device.Id).FirstOrDefaultAsync();

                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);

                }
            }


            return alertsOffset;
        }

    }

}
