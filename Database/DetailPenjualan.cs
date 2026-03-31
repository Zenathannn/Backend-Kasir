using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class DetailPenjualan
{
    public int DetailId { get; set; }

    public int PenjualanId { get; set; }

    public int ProdukId { get; set; }

    public int JumlahProduk { get; set; }

    public double Subtotal { get; set; }

    public virtual Penjualan Penjualan { get; set; } = null!;

    public virtual Produk Produk { get; set; } = null!;
}
