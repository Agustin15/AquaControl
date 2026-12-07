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
    public class UserDeviceRepository
    {


        internal async Task AddUserDeviceWithTransaction(Device device, UserDevice userOfDevice, AquaControlContext context)
        {
            try
            {

                await context.Database.ExecuteSqlAsync($"EXEC AddUserDevice @idUser={userOfDevice.User.Id}, @idDevice={device.Id}, @role={userOfDevice.Role}");

            }
            catch (SqlException ex)
            {
                throw ex;
            }

        }

        public async Task AddUserDevice(Device device, UserDevice userOfDevice)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"EXEC AddUserDevice @idUser={userOfDevice.User.Id}, @idDevice={device.Id}, @role={userOfDevice.Role}");

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task DeleteUserDevice(Device device, UserDevice userOfDevice)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"EXEC DeleteUserDevice @idUser={userOfDevice.User.Id}, @idDevice={device.Id}");

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task UpdateUserDevice(Device device, UserDevice userOfDevice)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"EXEC UpdateUserDevice @idUser={userOfDevice.User.Id}, @idDevice={device.Id}, @role={userOfDevice.Role}");

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<List<UserDevice>> UsersDevice(string idDevice)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    Device device = await context.Devices.Where(d => d.Id == idDevice).Include(d => d.UsersDevice).ThenInclude(ud => ud.User).FirstOrDefaultAsync();
                    return device.UsersDevice.ToList();

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}
