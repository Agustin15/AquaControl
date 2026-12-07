using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DeviceRepository
    {

        public async Task Add(Device device)
        {

            IDbContextTransaction transaction = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    transaction = await context.Database.BeginTransactionAsync();

                    await context.Database.ExecuteSqlAsync($"EXEC AddDevice @idDevice={device.Id},@placeName={device.PlaceName}");

                    foreach (UserDevice userOfDevice in device.UsersDevice)
                    {
                        await new UserDeviceRepository().AddUserDeviceWithTransaction(device, userOfDevice, context);
                    }

                    await transaction.CommitAsync();

                }
                catch (SqlException ex)
                {
                    if (transaction != null)
                        await transaction.RollbackAsync();

                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task Update(Device device)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"EXEC UpdateDevice @idDevice={device.Id},@placeName={device.PlaceName}");
                }

                catch (SqlException ex)
                {

                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task Delete(Device device)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {


                    await context.Database.ExecuteSqlAsync($"EXEC DeleteDevice @idDevice={device.Id}");
                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }


        public async Task<Device> GetDeviceById(string idDevice)
        {

            Device device = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    device = await context.Devices.Where(d => d.Id == idDevice).Include(d => d.UsersDevice).FirstOrDefaultAsync();
                }
                catch (SqlException ex)
                {

                    throw new Exception(ex.Message);
                }

            }

            return device;
        }
        public async Task<List<Device>> GetDevicesByIdUser(int idUser)
        {

            List<Device> devices = new List<Device>();
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    devices = await context.Devices.Where(d => d.UsersDevice.Any(ud => ud.IdUser == idUser)).
                        Include(d => d.UsersDevice).ThenInclude(ud => ud.User).ToListAsync();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            return devices;

        }


    }

}
