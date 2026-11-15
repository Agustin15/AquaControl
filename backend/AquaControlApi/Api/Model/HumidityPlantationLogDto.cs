using Entities;
using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class HumidityPlantationLogDto
    {
        public int id;
        public double percentege;
        public int idPlantation;
        public WeatherData weatherData;
    }
}
