using Entity;
using Logic;
using Api.Model;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    public class HumidityPlantationLogController : ControllerBase
    {
        [Authorize(AuthenticationSchemes = "Esp32Bearer", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPost]
        [Route("api/humidityPlantationLog")]
        public async Task<ActionResult> Add([FromBody] HumidityPlantationLogDto humidityPlantationLogDto)
        {
            try
            {

                string idDevice = User.FindFirst("IdDevice").Value;

                List<Plantation> plantations = await new Lplantation().GetAllPlantationsByDevice(idDevice);

                Plantation plantationFound = plantations.Where(p => p.Id == humidityPlantationLogDto.IdPlantation).FirstOrDefault();

                if (plantationFound == null)
                    return StatusCode(404, new { message = "No se encontró la plantación especificada" });

                if (idDevice != plantationFound.Device.Id)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea agregar el monitoreo de humedad" });

                HumidityPlantationLog humidityPlantationLog = new HumidityPlantationLog(humidityPlantationLogDto.Id,
                    humidityPlantationLogDto.Percentege, plantationFound, humidityPlantationLogDto.WeatherData, null);

                await new LhumidityPlantationLog().Add(humidityPlantationLog);

                return StatusCode(201, true);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador,Lector", Policy = "HasDevice")]
        [HttpGet]
        [Route("api/humidityPlantationLog/plantation/{idPlantation}/device/{idDevice}/lastWeek")]
        public async Task<ActionResult> GetHumidityPlantationLogsLastWeek(int idPlantation, string idDevice)
        {
            try
            {

                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDeviceToken)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego" });

                List<HumidityPlantationLog> humidityPlantationLogs = await new LhumidityPlantationLog().GetHumidityPlantationLogsLastWeek(idPlantation, idDevice);

                if (humidityPlantationLogs.Count == 0)
                    throw new Exception("No se encontraron registros sobre monitoreos de humedad en este dia");

                return Ok(humidityPlantationLogs);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });
            }
        }
    }
}