using Entity;
using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class HumidityPlantationLogDto
    {
        public int id;
        public int percentege;
        public int idPlantation;
        public WeatherData weatherData;
    }
}
