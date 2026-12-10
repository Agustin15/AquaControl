using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class PlantationDto
    {
        [Required(ErrorMessage = "Debe indicar el numero de plantacion")]
        [Range(0, int.MaxValue, ErrorMessage = "Numero de tanque debe ser un valor positivo")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe indicar la humedad minima de la plantacion")]
        [Range(0, 100, ErrorMessage = "Humedad minima debe estar entre 0 y 100")]
        public int HumidityMin { get; set; }

        [Required(ErrorMessage = "Debe indicar la humedad maxima de la plantacion")]
        [Range(0, 100, ErrorMessage = "Humedad maxima debe estar entre 0 y 100")]
        public int HumidityMax { get; set; }

        [Required(ErrorMessage = "Debe indicar la cantidad de plantas")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad de plantas debe ser un valor positivo")]
        public int AmountPlants { get; set; }

        public bool Indoor { get; set; }

        public string? Image { get; set; }

        [Required(ErrorMessage = "Plantation debe pertenecer a un dispositivo de riego ")]
        public string IdDevice{ get; set; }

        [Required(ErrorMessage = "Debe indicar el tipo de plantacion")]
        public string CropName { get; set; }

        public PlantationDto() { }

        public PlantationDto(int id, string cropName, int humidityMin, int humidityMax, string image, int amountPlants, bool indoor, string idDevice)
        {

            Id = id;
            CropName = cropName;
            HumidityMin = humidityMin;
            HumidityMax = humidityMax;
            Image = image;
            AmountPlants = amountPlants;
            Indoor = indoor;
            IdDevice= idDevice;

        }

    }
}
