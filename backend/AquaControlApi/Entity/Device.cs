using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Devices")]
public partial class Device
{
    public string Id { get; set; } = null!;
    public string PlaceName { get; set; } = null!;

    public DateTime? Created { get; set; }
    public virtual ICollection<UserDevice> UsersDevice { get; set; } = new List<UserDevice>();

    public Device() { }

    public Device(string id, string placeName, List<UserDevice> usersOfDevice, DateTime? created)
    {

        Id = id;
        PlaceName = placeName?.Trim();
        UsersDevice = usersOfDevice;
        Created = created;

    }

}
