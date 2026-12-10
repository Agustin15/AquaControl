using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{

    public class AlertUserDto
    {

        [Required(ErrorMessage = "Debe indicar estado de visualizacion de la alerta")]
        public bool Seen { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar un usuario")]
        public int IdUser { get; set; }

        public AlertUserDto()
        {
        }
        public AlertUserDto(bool seen, int idUser)
        {
            Seen = false;
            idUser = IdUser;
        }
    }
}
