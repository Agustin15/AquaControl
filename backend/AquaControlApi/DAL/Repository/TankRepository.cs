using DAL.Repository;
using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Transactions;

namespace DAL
{
    public class TankRepository
    {
        public async Task Add(Tank tank)
        {

            IDbContextTransaction transaction = null;

            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {

                    transaction = await context.Database.BeginTransactionAsync();

                    await context.Database.ExecuteSqlAsync($"AddTank @id={tank.Id},@idDevice={tank.Device.Id},@height={tank.Height}");

                    string topic = "device/" + tank.Device.Id + "/tank";

                    await MqttClient.Instance.PublishMessage(topic, new { idTank = tank.Id, height = tank.Height, option = "add" }, false);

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

        public async Task Update(Tank tank)
        {

            IDbContextTransaction transaction = null;
            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    transaction = await context.Database.BeginTransactionAsync();

                    await context.Database.ExecuteSqlAsync($"UpdateTank @id={tank.Id},@idDevice={tank.Device.Id},@height={tank.Height}");

                    string topic = "device/" + tank.Device.Id + "/tank";

                    await MqttClient.Instance.PublishMessage(topic, new { idTank = tank.Id, height = tank.Height, option = "update" }, false);

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task Delete(Tank tank)
        {

            IDbContextTransaction transaction = null;
            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {

                    transaction = await context.Database.BeginTransactionAsync();

                    await context.Database.ExecuteSqlAsync($"DeleteTank @id={tank.Id},@idDevice={tank.Device.Id}");

                    string topic = "device/" + tank.Device.Id + "/tank";

                    await MqttClient.Instance.PublishMessage(topic, new { idTank = tank.Id, option = "delete" }, false);

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        await transaction.RollbackAsync();

                    throw new Exception(ex.Message);
                }

            }
        }


        public async Task<List<Tank>> GetAllTanksByDevice(string idDevice)
        {

            List<Tank> tanks = new List<Tank>();
            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    tanks = await context.Tanks.Where(t => t.Device.Id == idDevice).Include(t => t.Device).ThenInclude(d => d.UsersDevice).ToListAsync();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }
            return tanks;
        }

    }

}
