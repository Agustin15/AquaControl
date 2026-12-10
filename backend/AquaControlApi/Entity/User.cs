using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity;

[Table("Users")]
public partial class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }

    public string? Password { get; set; }
    public string Role { get; set; }

    public DateTime? Joined { get; set; }

    public User() { }

    public User(int id, string username, string email, string? password, string role, DateTime? joined)
    {

        Id = id;
        Username = username?.Trim();
        Email = email?.Trim();
        Password = password?.Trim();
        Role = role?.Trim();
        Joined = joined;

    }



}
