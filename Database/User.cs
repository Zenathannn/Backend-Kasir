using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string NamaLengkap { get; set; } = null!;

    public string NoHp { get; set; } = null!;

    public int RoleId { get; set; }

    public virtual ICollection<Penjualan> Penjualans { get; set; } = new List<Penjualan>();

    public virtual Role Role { get; set; } = null!;
}
