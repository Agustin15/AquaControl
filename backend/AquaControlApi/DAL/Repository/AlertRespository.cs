using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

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

                catch (Exception ex)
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

                catch (Exception ex)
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
                    List<Alert> alerts = await context.Alerts.Where(a => a.Device.Id == idDevice).Include(a => a.Device).
                        Include(a => a.AlertUsers).ThenInclude(au => au.User).ToListAsync();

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
                    alertsOffset = await context.Alerts.Where(a => a.Device.Id == idDevice && a.AlertUsers.Any(au => au.User.Id == idUser))
                        .Include(a => a.AlertUsers).ThenInclude(au => au.User).Skip(offset).Take(10).ToListAsync();


                    if (alertsOffset.Count() != 0)
                    {
                        foreach (Alert alert in alertsOffset)
                        {
                            foreach (AlertUser alertUser in alert.AlertUsers)
                            {
                                alertUser.User.Password = null;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);

                }
            }


            return alertsOffset;
        }

    }

}
