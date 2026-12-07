using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Tanks")]
public partial class Tank
{

    [Required(ErrorMessage = "Debe indicar el numero de tanque")]
    [Range(0, int.MaxValue, ErrorMessage = "Numero de tanque debe ser un valor positivo")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe indicar altura del tanque")]
    [Range(15, 800, ErrorMessage = "Altura del tanque debe estar entre 15 y 800 CM")]
    public decimal Height { get; set; }


    [Required(ErrorMessage = "Tanque debe pertenecer a un dispositivo de riego")]
    public Device Device { get; set; }
    public string IdDevice { get; set; }

    public Tank() { }

    public Tank(int id, decimal height, Device device)
    {

        Id = id;
        Height = height;
        Device = device;


    }


}
