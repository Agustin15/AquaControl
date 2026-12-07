using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Plantations")]
public partial class Plantation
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
    public virtual Device Device { get; set; }
    public string IdDevice { get; set; }

    [Required(ErrorMessage = "Debe indicar el tipo de plantacion")]
    public virtual CropType CropType { get; set; }
    public string Name { get; set; }

    public Plantation() { }

    public Plantation(int id, CropType cropType, int humidityMin, int humidityMax, string image, int amountPlants, bool indoor, Device device)
    {

        Id = id;
        CropType = cropType;
        HumidityMin = humidityMin;
        HumidityMax = humidityMax;
        Image = image;
        AmountPlants = amountPlants;
        Indoor = indoor;
        Device = device;

    }

    public Plantation(int id, CropType cropType, int humidityMin, int humidityMax, int amountPlants, bool indoor, Device device)
    {

        Id = id;
        CropType = cropType;
        HumidityMin = humidityMin;
        HumidityMax = humidityMax;
        AmountPlants = amountPlants;
        Indoor = indoor;
        Device = device;

    }
    public void ValidationHumidity()
    {
        if (HumidityMax <= HumidityMin) throw new Exception("Humedad maxima no puede ser menor o igual a humedad minima");

    }

}
