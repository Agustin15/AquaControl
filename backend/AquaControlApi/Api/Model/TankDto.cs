using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class TankDto
    {

        [Required(ErrorMessage = "Debe indicar el numero de tanque")]
        [Range(0, int.MaxValue, ErrorMessage = "Numero de tanque debe ser un valor positivo")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe indicar altura del tanque")]
        [Range(15, 800, ErrorMessage = "Altura del tanque debe estar entre 15 y 800 CM")]
        public decimal Height { get; set; }

        [Required(ErrorMessage = "Tanque debe pertenecer a un dispositivo de riego")]
        public string IdDevice { get; set; }

        public TankDto() { }

        public TankDto(int id, decimal height, string idDevice)
        {

            Id = id;
            Height = height;
            IdDevice = idDevice;


        }
    }
}
