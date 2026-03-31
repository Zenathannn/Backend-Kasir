using System;
using System.Collections.Generic;

namespace Backend_Kasir.Database;

public partial class Kategory
{
    public int Id { get; set; }

    public string NamaKategori { get; set; } = null!;

    public virtual ICollection<Produk> Produks { get; set; } = new List<Produk>();
}
