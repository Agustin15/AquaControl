using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Alerts")]
public partial class Alert
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Message { get; set; }

    public string Type { get; set; }

    public DateTime? DatetimeAlert { get; set; }

    public virtual ICollection<AlertUser> AlertUsers { get; set; } = new List<AlertUser>();
    public virtual Device Device { get; set; }

    public string IdDevice { get; set; }

    public Alert() { }

    public Alert(int id, string title, string message, string type, List<AlertUser> usersOfAlert, Device device, DateTime? dateTimeAlert)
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
