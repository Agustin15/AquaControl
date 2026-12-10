using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class UserDto

    {
        public int Id { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe ingresar un nombre de usuario")]
        [MaxLength(15, ErrorMessage = "Nombre de usuario no debe pasar de 15 caracteres")]
        public string Username { get; set; } = null!;


        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe ingresar un correo")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Formato de correo incorrecto")]
        public string Email { get; set; } = null!;

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe ingresar una contraseña")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{13,}$", ErrorMessage = "Formato de contraseña incorrecto")]
        public string Password { get; set; }

        [AllowedValues(["Administrador", "Cliente"], ErrorMessage = "Rol no valido")]
        public string Role { get; set; }

        public DateTime? Joined { get; set; }


        public UserDto()
        {

        }
        public UserDto(int id, string username, string email, string password, string role, DateTime? joined)
        {

            Id = id;
            Username = username?.Trim();
            Email = email?.Trim();
            Password = password?.Trim();
            Role = role?.Trim();
            Joined = joined;

        }
    }

}
