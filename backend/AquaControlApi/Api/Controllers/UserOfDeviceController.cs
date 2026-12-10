using Entity;
using Logic;
using Api.Model;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{

    [ApiController]
    public class UserOfDeviceController : ControllerBase
    {

        [Authorize(AuthenticationSchemes = "Bearer", Roles = ("Administrador,Operador"), Policy = "HasDevice")]
        [ValidateModelFilter]
        [Route("api/userOfDevice/device/{idDevice}")]
        [HttpPost]
        public async Task<IActionResult> AddUserOfDevice([FromBody] UserDeviceDto userDeviceDto, string idDevice)
        {

            try
            {
                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDeviceToken) return StatusCode(403, new { message = "No tiene acceso a este dipositivo de riego" });

                Device device = await new Ldevice().GetDeviceById(idDevice);

                if (device is null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                User user = await new Luser().GetUserById(userDeviceDto.IdUser);

                if (user == null) return StatusCode(404, new { message = "Usuario no encontrado" });

                UserDevice userDevice = new UserDevice(user, userDeviceDto.Role, null);

                await new LuserOfDevice().AddUserDevice(device, userDevice);

                return Ok(true);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = ex.Message });
            }

        }


        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpPut]
        [Route("api/userOfDevice/device/{idDevice}")]
        public async Task<IActionResult> UpdateUserOfDevice([FromBody] UserDeviceDto userDeviceDto, string idDevice)
        {
            try
            {
                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDeviceToken) return StatusCode(403, new { message = "No tiene accesso a este dipositivo de riego" });

                Device device = await new Ldevice().GetDeviceById(idDevice);

                if (device is null) return StatusCode(404, new { message = "Dispositivo no encontrado" });

                User user = await new Luser().GetUserById(userDeviceDto.IdUser);

                if (user == null) return StatusCode(404, new { message = "Usuario no encontrado" });

                UserDevice userDevice = new UserDevice(user, userDeviceDto.Role, null);

                await new LuserOfDevice().UpdateUserDevice(device, userDevice);

                return Ok(userDevice);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });

            }
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrador,Operador", Policy = "HasDevice")]
        [ValidateModelFilter]
        [HttpDelete]
        [Route("api/userOfDevice/device/{idDevice}/user/{idUser}")]
        public async Task<IActionResult> DeleteUserOfDevice(string idDevice, int idUser)
        {
            try
            {
                string idDeviceToken = User.FindFirst("IdDevice").Value;

                if (idDevice != idDeviceToken) return StatusCode(403, new { message = "No tiene accesso a este dipositivo de riego" });

                Device device = await new Ldevice().GetDeviceById(idDevice);

                if (device is null) throw new Exception("Dispositivo no encontrado");

                List<UserDevice> usersDevice = await new LuserOfDevice().UsersDevice(idDevice);
                UserDevice userDevice = usersDevice.Where(ud => ud.User.Id == idUser).FirstOrDefault();

                if (userDevice == null) throw new Exception("Usuario no encontrado en el dispositivo indicado");

                await new LuserOfDevice().DeleteUserDevice(device, userDevice);

                return Ok(userDevice);
            }
            catch (Exception ex)
            {
                return StatusCode(404, new { message = ex.Message });

            }
        }

    }
}
