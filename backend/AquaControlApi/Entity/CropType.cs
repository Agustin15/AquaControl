using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("CropsTypes")]
public partial class CropType
{
    public string Name { get; set; }

    public string Image { get; set; }
    public int HumidityMin { get; set; }
    public int HumidityMax { get; set; }

    public CropType() { }

    public CropType(string name, string image, int humidityMin, int humidityMax)
    {
        Name = name;
        Image = image;
        HumidityMin = humidityMin;
        HumidityMax = humidityMax;

    }

}
