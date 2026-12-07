using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LuserOfDevice
    {

        public async Task AddUserDevice(Device device, UserDevice userOfDevice)
        {

            await new UserDeviceRepository().AddUserDevice(device, userOfDevice);

        }

        public async Task UpdateUserDevice(Device device, UserDevice userOfDevice)
        {
            await new UserDeviceRepository().UpdateUserDevice(device, userOfDevice);

        }
        public async Task DeleteUserDevice(Device device, UserDevice userOfDevice)
        {
            await new UserDeviceRepository().DeleteUserDevice(device, userOfDevice);

        }

        public async Task<List<UserDevice>> UsersDevice(string idDevice)
        {
            return await new UserDeviceRepository().UsersDevice(idDevice);

        }


    }
}
