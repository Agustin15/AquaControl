using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Tanks")]
public partial class Tank
{

    public int Id { get; set; }
    public decimal Height { get; set; }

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
