using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Plantations")]
public partial class Plantation
{
    public int Id { get; set; }

    public int HumidityMin { get; set; }

    public int HumidityMax { get; set; }

    public int AmountPlants { get; set; }

    public bool Indoor { get; set; }

    public string? Image { get; set; }

    public virtual Device Device { get; set; }
    public string IdDevice { get; set; }
    public virtual CropType CropType { get; set; }
    public string CropName { get; set; }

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

}
