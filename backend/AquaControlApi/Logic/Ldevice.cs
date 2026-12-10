using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Ldevice
    {
        public async Task Add(Device device)
        {
            if (device is null) throw new Exception("Debe indicar una dispositivo a agregar");
            await new DeviceRepository().Add(device);

        }
        public async Task Update(Device device)
        {
            if (device is null) throw new Exception("Debe indicar una dispositivo a actualizar");

            await new DeviceRepository().Update(device);

        }
        public async Task Delete(Device device)
        {
            if (device is null) throw new Exception("Debe indicar una dispositivo a eliminar");

            await new DeviceRepository().Delete(device);

        }

        public async Task<List<Device>> GetDevicesByIdUser(int idUser)
        {
            List<Device> devices = new List<Device>();

            devices = await new DeviceRepository().GetDevicesByIdUser(idUser);

            return devices;

        }

        public async Task<Device> GetDeviceById(string idDevice)
        {
            Device device = await new DeviceRepository().GetDeviceById(idDevice);
            return device;
        }

    }

}
