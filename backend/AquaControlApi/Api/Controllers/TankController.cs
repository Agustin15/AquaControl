using Entity;
using Logic;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using Api.Model;

namespace Api.Controllers
{
    [ApiController]
    public class TankController : ControllerBase
    {

        [Authorize(AuthenticationSchemes = "Bearer", Roles = ("Administrador,Operador"), Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPost]
        [Route("api/tank")]
        public async Task<ActionResult> Add([FromBody] TankDto tankDto)
        {
            try
            {

                string idDevice = User.FindFirst("IdDevice").Value;

                if (idDevice != tankDto.IdDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea agregar un nuevo registro de este tanque" });

                List<Tank> tanksOfDevice = await new Ltank().GetAllTanksByDevice(idDevice);
                Device device = await new Ldevice().GetDeviceById(tankDto.IdDevice);

                if (device == null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                Tank tank = new Tank(0, tankDto.Height, device);

                if (tanksOfDevice.Count == 0) tank.Id = 1;
                else tank.Id = tanksOfDevice.Count + 1;

                await new Ltank().Add(tank);

                return StatusCode(201, true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = ("Administrador,Operador"), Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPut]
        [Route("api/tank")]
        public async Task<ActionResult> Update([FromBody] TankDto tankDto)
        {
            try
            {

                string idDevice = User.FindFirst("IdDevice").Value;

                if (idDevice != tankDto.IdDevice)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea actualizar el registro de este tanque" });

                Device device = await new Ldevice().GetDeviceById(tankDto.IdDevice);

                if (device == null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                Tank tank = new Tank(tankDto.Id, tankDto.Height, device);

                await new Ltank().Update(tank);

                return Ok(tank);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = ("Administrador,Operador"), Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpDelete]
        [Route("api/tank/{idDevice}/{idTank}")]
        public async Task<ActionResult> Delete(string idDevice, int idTank)
        {
            try
            {

                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDeviceToken)
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego donde desea eliminar el registro de este tanque" });

                List<Tank> tanks = await new Ltank().GetAllTanksByDevice(idDevice);

                Tank tank = tanks.Where(t => t.Id == idTank).FirstOrDefault();

                if (tank == null) throw new Exception("Tanque no encontrado");

                await new Ltank().Delete(tank);

                return Ok(tank);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador, Operador, Lector", Policy = "HasDevice")]
        [HttpGet]
        [Route("api/tank/device/{idDevice}")]
        public async Task<ActionResult> GetAllTanksByDevice(string idDevice)
        {
            try
            {

                string idDeviceToken = User.FindFirst("IdDevice").Value;


                if (idDeviceToken != idDevice)
                {
                    return StatusCode(403, new { message = "No tiene acceso al dispositivo de riego" });

                }
                List<Tank> tanks = await new Ltank().GetAllTanksByDevice(idDevice);

                if (tanks == null || tanks.Count == 0) throw new Exception("No hay registros de tanques en el dispositivo de riego");

                return Ok(tanks);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });
            }
        }
    }
}