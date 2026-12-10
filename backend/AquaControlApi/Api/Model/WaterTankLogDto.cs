using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class WaterTankLogDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Porcentaje de nivel de agua no puede estar vacio")]
        [Range(0, 100, ErrorMessage = "Porcentaje de agua debe estar entre 0 y 100")]
        public decimal Percentege { get; set; }
        public DateTime? DatetimeLog { get; set; }

        [Required(ErrorMessage = "Registro del nivel de agua debe pertencer a un tanque")]
        public int IdTank { get; set; }

        public WaterTankLogDto()
        {
        }

        public WaterTankLogDto(int id, decimal percentege, int idTank, DateTime? datetimeLog)
        {

            Id = id;
            Percentege = percentege;
            IdTank = idTank;
            DatetimeLog = datetimeLog;

        }
    }
}
