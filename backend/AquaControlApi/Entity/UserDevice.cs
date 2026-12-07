using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Users_Devices")]
public partial class UserDevice
{

    [AllowedValues(["Operador", "Lector"], ErrorMessage = "Rol no valido")]
    public string Role { get; set; }
    public DateTime? Joined { get; set; }

    [Required(ErrorMessage = "Debe indicar un usuario")]
    public virtual User User { get; set; }
    public int IdUser { get; set; }
    public string IdDevice { get; set; }


    public UserDevice() { }

    public UserDevice(User user, string role, DateTime joined)
    {
        User = user;
        Role = role;
        Joined = joined;
    }

}
