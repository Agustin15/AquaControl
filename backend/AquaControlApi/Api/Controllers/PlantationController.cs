using Entity;
using Logic;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Api.Model;

namespace Api.Controllers
{
    [ApiController]
    public class PlantationController : ControllerBase
    {

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPost]
        [Route("api/plantation")]
        public async Task<ActionResult> Add([FromBody] PlantationDto plantationDto)
        {
            try
            {

                string idDevice = User.FindFirst("IdDevice").Value;

                if (idDevice != plantationDto.IdDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea agregar registro de esta planta" });

                List<Plantation> plantsOfDevice = await new Lplantation().GetAllPlantationsByDevice(plantationDto.IdDevice);

                Device device = await new Ldevice().GetDeviceById(plantationDto.IdDevice);
                if (device == null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                CropType cropType = await new LcropType().GetCropTypeByName(plantationDto.CropName);

                if (cropType == null) return StatusCode(404, new { message = "Tipo de cultivo no encontrado" });

                Plantation plantation = new Plantation(0, cropType, plantationDto.HumidityMin, plantationDto.HumidityMax,
                    plantationDto.Image, plantationDto.AmountPlants, plantationDto.Indoor, device);

                if (plantsOfDevice.Count == 0) plantation.Id = 1;
                else plantation.Id = plantsOfDevice.Count + 1;

                await new Lplantation().Add(plantation);

                return StatusCode(201, true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPut]
        [Route("api/plantation")]
        public async Task<ActionResult> Update([FromBody] PlantationDto plantationDto)
        {
            try
            {


                string idDevice = User.FindFirst("IdDevice").Value;

                if (idDevice != plantationDto.IdDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea actualizar el registro de esta planta" });

                Device device = await new Ldevice().GetDeviceById(plantationDto.IdDevice);
                if (device == null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                CropType cropType = await new LcropType().GetCropTypeByName(plantationDto.CropName);

                if (cropType == null) return StatusCode(404, new { message = "Tipo de cultivo no encontrado" });

                Plantation plantation = new Plantation(plantationDto.Id, cropType, plantationDto.HumidityMin, plantationDto.HumidityMax,
                    plantationDto.Image, plantationDto.AmountPlants, plantationDto.Indoor, device);


                await new Lplantation().Update(plantation);

                return Ok(plantation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpDelete]
        [Route("api/plantation/{idDevice}/{idPlantation}")]
        public async Task<ActionResult> Delete(string idDevice, int idPlantation)
        {
            try
            {

                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea eliminar el registro de esta planta" });

                List<Plantation> plantations = await new Lplantation().GetAllPlantationsByDevice(idDevice);

                Plantation plantation = plantations.Where(p => p.Id == idPlantation).FirstOrDefault();

                if (plantation == null) throw new Exception("Plantacion no encontrada");

                await new Lplantation().Delete(plantation);

                return Ok(plantation);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador,Lector", Policy = "HasDevice")]
        [HttpGet]
        [Route("api/plantation/device/{idDevice}")]
        public async Task<ActionResult> GetAllPlantsByDevice(string idDevice)
        {
            try
            {

                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDeviceToken != idDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego" });

                List<Plantation> plants = await new Lplantation().GetAllPlantationsByDevice(idDevice);

                if (plants.Count == 0) throw new Exception("No hay registros de plantas en este dispositivo de riego");

                return Ok(plants);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });
            }
        }
    }
}