using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("UserDevicesTokens")]
public partial class UserDeviceToken
{
    public string Id { get; set; }
    public string Token { get; set; }

    public DateTime? Created { get; set; }

    public DateTime? LastModified { get; set; }
    public virtual User User { get; set; }
    public int IdUser { get; set; }

    public UserDeviceToken() { }

    public UserDeviceToken(string id, string token, User user, DateTime? created, DateTime? lastModified)
    {
        Id = id;
        Token = token;
        User = user;
        Created = created;
        LastModified = lastModified;
    }
}
