using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Users_Devices")]
public partial class UserDevice
{
    public string Role { get; set; }
    public DateTime? Joined { get; set; }
    public virtual User User { get; set; }
    public int IdUser { get; set; }
    public string IdDevice { get; set; }


    public UserDevice() { }

    public UserDevice(User user, string role, DateTime? joined)
    {
        User = user;
        Role = role;
        Joined = joined;
    }

}
