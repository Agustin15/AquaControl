using Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class HumidityPlantationLogDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Registro de humedad debe tener un porcentaje")]
        [Range(0, 100, ErrorMessage = "Porcentaje de humedad debe estar entre 0 y 100")]
        public int Percentege { get; set; }
        public DateTime DatetimeLog { get; set; }

        [Required(ErrorMessage = "Informacion del clima no puede estar vacia")]
        public string WeatherData { get; set; }

        [Required(ErrorMessage = "Registro de humedad debe pertenecer a una plantacion")]
        public int IdPlantation { get; set; }

        public HumidityPlantationLogDto()
        {
        }
        public HumidityPlantationLogDto(int id, int percentege, int idPlantation, string weatherData, DateTime datetimeLog)
        {
            Id = id;
            Percentege = percentege;
            IdPlantation = idPlantation;
            WeatherData = weatherData;
            DatetimeLog = datetimeLog;
        }

    }
}
