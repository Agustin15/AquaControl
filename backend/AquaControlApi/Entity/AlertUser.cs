using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Alerts_Users")]
public partial class AlertUser
{
    public int IdAlert { get; set; }

    public bool Seen { get; set; }

    public virtual User User { get; set; }
    public int IdUser { get; set; }

    public AlertUser() { }
    public AlertUser(bool seen, User user)
    {
        Seen = false;
        User = user;
    }
}
