using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("CropsTypes")]
public partial class CropType
{
    [Required(ErrorMessage = "Debe indicar el nombre del cultivo")]
    [StringLength(30, ErrorMessage = "El nombre del cultivo no puede exceder los 30 caracteres")]
    public string Name { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Debe proporcionar una imagen del cultivo")]
    public string Image { get; set; }

    [Required(ErrorMessage = "Debe indicar humedad minima")]
    [Range(0, 100, ErrorMessage = "Humedad minima debe estar entre 0 y 100")]
    public int HumidityMin { get; set; }


    [Required(ErrorMessage = "Debe indicar humedad maxima")]
    [Range(0, 100, ErrorMessage = "Humedad maxima debe estar entre 0 y 100")]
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
