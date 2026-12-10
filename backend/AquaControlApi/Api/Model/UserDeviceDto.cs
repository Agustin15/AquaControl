using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class UserDeviceDto
    {

        [AllowedValues(["Operador", "Lector"], ErrorMessage = "Rol no valido")]
        public string Role { get; set; }
        public DateTime? Joined { get; set; }

        [Required(ErrorMessage = "Debe indicar un usuario")]
        public int IdUser { get; set; }

        public UserDeviceDto()
        {
        }
        public UserDeviceDto(int idUser, string role, DateTime? joined)
        {
            IdUser = idUser;
            Role = role;
            Joined = joined;
        }

    }
}
