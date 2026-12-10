using Entity;
using Api.Model;
using Logic;
using Api.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{

    [ApiController]
    public class UserDeviceTokenController : ControllerBase
    {
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Cliente,Operador,Lector", Policy = "HasUser")]
        [ValidateModelFilter]
        [HttpPost]
        [Route("api/userDeviceToken")]
        public async Task<ActionResult> VerifyIfExistsUserDeviceToken([FromBody] UserDeviceTokenDto userDeviceTokenDto)
        {
            try

            {

                int idUser = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                if (userDeviceTokenDto.IdUser != idUser)
                    return StatusCode(403, new { message = "Usuario del token del dispositivo movil ingresado, no coindice con el logueado" });

                UserDeviceToken userDeviceTokenFound = await new LuserDeviceToken().GetUserDeviceTokenById(userDeviceTokenDto.Id);

                User user = await new Luser().GetUserById(userDeviceTokenDto.IdUser);

                if (user == null) return StatusCode(404, new { message = "Usuario no encontrado" });

                UserDeviceToken userDeviceToken = new UserDeviceToken(userDeviceTokenDto.Id, userDeviceTokenDto.Token, user, null, null);

                if (userDeviceTokenFound == null)
                {

                    await new LuserDeviceToken().Add(userDeviceToken);
                }
                else if (userDeviceTokenFound.Token != userDeviceToken.Token)
                {
                    await new LuserDeviceToken().Update(userDeviceToken);
                }


                return StatusCode(201, true);

            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = ex.Message });
            }
        }


    }
}
