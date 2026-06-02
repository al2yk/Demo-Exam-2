using System;
using System.Collections.Generic;

namespace ExApp.Models;

public partial class User
{
    public int Id { get; set; }

    public int? Role { get; set; }

    public string? Surname { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? RoleNavigation { get; set; }
}
