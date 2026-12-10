using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class DeviceDto
    {

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar identificador del dispositivo de riego")]
        public string Id { get; set; } = null!;

        [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar nombre del lugar al que pertenece el riego")]
        [MaxLength(15, ErrorMessage = "Nombre del lugar no debe pasar de 15 caracteres")]
        public string PlaceName { get; set; } = null!;

        public DateTime? Created { get; set; }

        [MinLength(1, ErrorMessage = "Debe asociar al menos un usuario al dispositivo")]
        public List<UserDeviceDto> UsersDevice { get; set; } = new List<UserDeviceDto>();

        public DeviceDto() { }

        public DeviceDto(string id, string placeName, List<UserDeviceDto> usersOfDevice, DateTime? created)
        {

            Id = id;
            PlaceName = placeName?.Trim();
            UsersDevice = usersOfDevice;
            Created = created;

        }

    }
}
