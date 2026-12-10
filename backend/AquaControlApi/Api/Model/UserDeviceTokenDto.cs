using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class UserDeviceTokenDto
    {

        [Required(ErrorMessage = "ID del dispositivo movil no puede estar vacio")]
        [MaxLength(16, ErrorMessage = "El Id de dispositivo movil no puede tener mas de 16 caracteres")]
        public string Id { get; set; }

        [Required(ErrorMessage = "Debe indicar token")]
        [MaxLength(300, ErrorMessage = "El token no puede exceder los 300 caracteres")]
        public string Token { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? LastModified { get; set; }

        [Required(ErrorMessage = "Debe indicar un un usuario")]
        public int IdUser { get; set; }

        public UserDeviceTokenDto()
        {
        }
        public UserDeviceTokenDto(string id, string token, int idUser, DateTime? created, DateTime? lastModified)
        {
            Id = id;
            Token = token;
            IdUser = idUser;
            Created = created;
            LastModified = lastModified;
        }
    }
}