using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class Produk
{
    public int ProdukId { get; set; }

    public string NamaProduk { get; set; } = null!;

    public double Harga { get; set; }

    public double HargaJual { get; set; }

    public int Stok { get; set; }

    public string? Foto { get; set; }

    public int? KategoriId { get; set; }

    public virtual ICollection<DetailPenjualan> DetailPenjualans { get; set; } = new List<DetailPenjualan>();

    public virtual Kategory? Kategori { get; set; }
}
