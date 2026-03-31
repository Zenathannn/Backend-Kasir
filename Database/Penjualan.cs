using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class Penjualan
{
    public int PenjualanId { get; set; }

    public DateTime TanggalPenjualan { get; set; }

    public double TotalHarga { get; set; }

    public int? PelangganId { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<DetailPenjualan> DetailPenjualans { get; set; } = new List<DetailPenjualan>();

    public virtual Pelanggan? Pelanggan { get; set; }

    public virtual User User { get; set; } = null!;
}
