using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Alerts_Users")]
public partial class AlertUser
{

    public int IdAlert { get; set; }

    [Required(ErrorMessage = "Debe indicar estado de visualizacion de la alerta")]
    public bool Seen { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Debe indicar un usuario")]
    public virtual User User { get; set; }
    public int IdUser { get; set; }
}
