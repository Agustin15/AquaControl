using Entity;
using Api.Model;
using Logic;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    public class UserOfAlertController : ControllerBase
    {
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Operador,Lector", Policy = "HasDevice")]
        [Authorize(Policy = "HasUser")]
        [ValidateModelFilter]
        [HttpPut("api/userOfAlert/{idAlert}")]
        public async Task<ActionResult> UpdateAlertStateToSeen([FromBody] AlertUserDto userOfAlertDto, int idAlert)
        {
            try
            {

                string idDevice = User.FindFirst("IdDevice").Value;
                int idUser = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                Alert alertFound = await new Lalert().GetAlertById(idAlert);

                if (alertFound is null) return StatusCode(404, new { message = "Alerta no encontrada" });

                User user = await new Luser().GetUserById(userOfAlertDto.IdUser);

                if (user is null) return StatusCode(404, new { message = "Usuario no encontrado" });

                AlertUser alertUser = new AlertUser(userOfAlertDto.Seen, user);

                if (alertUser.User.Id != idUser || alertFound.Device.Id != idDevice) return StatusCode(403, "No tiene autorizacion para acceder a esta alerta");

                await new LuserOfAlert().UpdateAlertUserState(alertFound, alertUser);

                return Ok(alertUser);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

    }
}
