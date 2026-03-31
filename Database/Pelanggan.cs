using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class Pelanggan
{
    public int PelangganId { get; set; }

    public string NamaPelanggan { get; set; } = null!;

    public string? Alamat { get; set; }

    public string NomorTelepon { get; set; } = null!;

    public int? DiskonMember { get; set; }

    public virtual ICollection<Penjualan> Penjualans { get; set; } = new List<Penjualan>();
}
