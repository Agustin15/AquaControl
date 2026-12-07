using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Ltank
    {

        public async Task Add(Tank tank)
        {
            if (tank is null) throw new Exception("Debe indicar un tanque a agregar");

            await new TankRepository().Add(tank);

        }

        public async Task Update(Tank tank)
        {
            if (tank is null) throw new Exception("Debe indicar un tanque a actualizar");

            await new TankRepository().Update(tank);

        }

        public async Task Delete(Tank tank)
        {
            if (tank is null) throw new Exception("Debe indicar un tanque a eliminar");

            await new TankRepository().Delete(tank);

        }

        public async Task<List<Tank>> GetAllTanksByDevice(string idDevice)
        {

            List<Tank> listTanks = new List<Tank>();

            listTanks = await new TankRepository().GetAllTanksByDevice(idDevice);

            return listTanks;


        }

    }

}
