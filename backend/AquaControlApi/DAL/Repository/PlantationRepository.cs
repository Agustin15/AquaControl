using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DAL.Repository;
using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DAL
{
    public class PlantationRepository
    {

        public async Task Add(Plantation plantation)
        {

            string urlNewImage = "";
            IDbContextTransaction transaction = null;

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    if (plantation.Image != null)
                        urlNewImage = await CloudinaryClient.Instance.AddImage(plantation);


                    transaction = await context.Database.BeginTransactionAsync();
                    FormattableString sql = $@"EXEC AddPlantation @id={plantation.Id},@idDevice={plantation.Device.Id},@type={plantation.CropType.Name},
                        @humidityMin={plantation.HumidityMin},@humidityMax={plantation.HumidityMax},@amountPlants={plantation.AmountPlants},
                        @indoor={plantation.Indoor},@image={(plantation.Image != null ? plantation.Image : DBNull.Value)}";

                    await context.Database.ExecuteSqlAsync(sql);

                    string topic = "device/" + plantation.Device.Id + "/plantation";

                    await MqttClient.Instance.PublishMessage(topic,
                        new
                        {
                            idPlantation = plantation.Id,
                            indoor = plantation.Indoor,
                            humidityMax = plantation.HumidityMax,
                            humidityMin = plantation.HumidityMin,
                            option = "add"

                        }, false);

                    await transaction.CommitAsync();

                }
                catch (SqlException ex)
                {
                    if (transaction != null) await transaction.RollbackAsync();
                    if (urlNewImage.Length > 0) await CloudinaryClient.Instance.DeleteImage(plantation);

                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task Update(Plantation plantation)
        {
            Plantation plantationFound = null;
            string urlNewImage = "";
            IDbContextTransaction transaction = null;

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    plantationFound = context.Plantations.Where(p => p.Id == plantation.Id && p.Device.Id == plantation.Device.Id).FirstOrDefault();

                    if (plantationFound == null) throw new Exception("Plantacion no encontrada");

                    if (plantationFound.Image != plantation.Image)
                    {
                        if (plantationFound.Image != null && String.IsNullOrEmpty(plantation.Image))
                            await CloudinaryClient.Instance.DeleteImage(plantationFound);
                        else if (plantationFound.Image == null && !String.IsNullOrEmpty(plantation.Image))
                            urlNewImage = await CloudinaryClient.Instance.AddImage(plantation);

                    }
                }

                catch (Exception ex)
                {
                    if (urlNewImage.Length > 0) await CloudinaryClient.Instance.DeleteImage(plantation);
                    throw new Exception(ex.Message);
                }

                try
                {

                    transaction = await context.Database.BeginTransactionAsync();

                    FormattableString sql = $@"EXEC AddPlantation @id={plantation.Id},@idDevice={plantation.Device.Id},@type={plantation.CropType.Name},
                        @humidityMin={plantation.HumidityMin},@humidityMax={plantation.HumidityMax},@amountPlants={plantation.AmountPlants},
                        @indoor={plantation.Indoor},@image={(plantation.Image != null ? plantation.Image : DBNull.Value)}";

                    await context.Database.ExecuteSqlAsync(sql);

                    string topic = "device/" + plantation.Device.Id + "/plantation";

                    await MqttClient.Instance.PublishMessage(topic,
                    new
                    {
                        idPlantation = plantation.Id,
                        humidityMax = plantation.HumidityMax,
                        humidityMin = plantation.HumidityMin,
                        indoor = plantation.Indoor,
                        option = "update"
                    }, false);

                    await transaction.CommitAsync();

                }
                catch (SqlException ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }

            }

        }

        public async Task Delete(Plantation plantation)
        {

            IDbContextTransaction transaction = null;

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    transaction = await context.Database.BeginTransactionAsync();

                    await context.Database.ExecuteSqlAsync($"EXEC DeletePlantation @id={plantation.Id},@idDevice={plantation.Device.Id}");

                    if (plantation.Image != null)
                        await CloudinaryClient.Instance.DeleteImage(plantation);

                    string topic = "device/" + plantation.Device.Id + "/plantation";

                    await MqttClient.Instance.PublishMessage(topic, new
                    {
                        idPlantation = plantation.Id,
                        humidityMax = 0,
                        humidityMin = 0,
                        indoor = false,
                        option = "delete"
                    }, false);

                    await transaction.CommitAsync();

                }
                catch (SqlException ex)
                {
                    if (transaction != null) await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }

            }
        }


        public async Task<List<Plantation>> GetAllPlantationsByDevice(string idDevice)
        {

            List<Plantation> plantations = new List<Plantation>();


            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    plantations = await context.Plantations.Where(p => p.Device.Id == idDevice).Include(p => p.CropType).Include(p => p.Device)
                        .ThenInclude(d => d.UsersDevice).ThenInclude(ud => ud.User).ToListAsync();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }


                return plantations;
            }
        }


    }

}
