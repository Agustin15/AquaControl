using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Alerts")]
public partial class Alert
{
    public int Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Titulo no puede estar vacio")]
    [MaxLength(50, ErrorMessage = "Titulo no puede tener mas de 50 caracteres")]
    public string Title { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Mensaje no puede estar vacio")]
    [MaxLength(60, ErrorMessage = "Mensaje no puede tener mas de 60 caracteres")]
    public string Message { get; set; }

    [Required(ErrorMessage = "Debe indicar el tipo de alerta")]
    [AllowedValues(["Advertencia", "Exito"], ErrorMessage = "Tipo de alerta solo acepta los valores Advertencia o Exito")]
    public string Type { get; set; }

    public DateTime DatetimeAlert { get; set; }

    [Required(ErrorMessage = "Debe indicarse los usuarios de la alerta")]
    [MinLength(1, ErrorMessage = "Debe haber al menos un usuario vinculado a la alerta")]
    public virtual ICollection<AlertUser> AlertUsers { get; set; } = new List<AlertUser>();

    [Required(ErrorMessage = "Alerta debe pertencer a algun dispositivo de riego")]
    public virtual Device Device { get; set; }

    public string IdDevice { get; set; }

    public Alert() { }

    public Alert(int id, string title, string message, string type, List<AlertUser> usersOfAlert, Device device, DateTime dateTimeAlert)
    {
        Id = id;
        Title = title?.Trim();
        Message = message?.Trim();
        Type = type?.Trim();
        AlertUsers = usersOfAlert;
        Device = device;
        DatetimeAlert = dateTimeAlert;

    }

}
