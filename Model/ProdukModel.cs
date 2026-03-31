namespace Backend_Kasir.Model
{
    public class ProdukModel
    {
        public IFormFile FotoFile { get; set; }
        public string NamaProduk { get; set; }
        public double Harga { get; set; }
        public double HargaJual { get; set; }
        public int Stok { get; set; }
        public string CustomFileName { get; set; } // Nama file kustom
        public int? KategoriId { get; set; } 
    }
}
