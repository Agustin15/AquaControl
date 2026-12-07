using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("UserDevicesTokens")]
public partial class UserDeviceToken
{

    [Required(ErrorMessage = "Debe indicar ID del dispositivo movil")]
    [MaxLength(16, ErrorMessage = "El Id de dispositivo movil no puede tener mas de 16 caracteres")]
    public string Id { get; set; }

    [Required(ErrorMessage = "Debe indicar token")]
    [MaxLength(300, ErrorMessage = "El token no puede exceder los 300 caracteres")]
    public string Token { get; set; }

    public DateTime Created { get; set; }

    public DateTime LastModified { get; set; }

    [Required(ErrorMessage = "Debe indicar un un usuario")]
    public virtual User User { get; set; }
    public int IdUser { get; set; }

    public UserDeviceToken() { }

    public UserDeviceToken(string id, string token, User user, DateTime created, DateTime lastModified)
    {
        Id = id;
        Token = token;
        User = user;
        Created = created;
        LastModified = lastModified;
    }
}
