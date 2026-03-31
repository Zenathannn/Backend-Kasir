using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class Role
{
    public int RoleId { get; set; }

    public string NamaRole { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
