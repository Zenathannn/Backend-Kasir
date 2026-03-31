using Backend_Kasir.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend_Kasir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(KasirContext _context) : ControllerBase
    {
        KasirContext _context = _context;


        [HttpGet("laba")]
        public IActionResult GetLaba(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.DetailPenjualans.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(d => d.Penjualan.TanggalPenjualan.Date >= startDate.Value && d.Penjualan.TanggalPenjualan.Date <= endDate.Value);
            }

            var totalPenjualan = query.Sum(d => d.JumlahProduk * d.Produk.HargaJual);
            var labaKotor = query.Sum(d => d.JumlahProduk * (d.Produk.HargaJual - d.Produk.Harga));
            var jumlahTransaksi = query.Select(d => d.PenjualanId).Distinct().Count();

            var result = new LabaResponse
            {
                TotalPenjualan = totalPenjualan,
                LabaKotor = labaKotor,
                JumlahTransaksi = jumlahTransaksi
            };

            double biayaOperasional = totalPenjualan * 0.1;
            result.BiayaOperasional = biayaOperasional;
            result.LabaBersih = labaKotor - biayaOperasional;

            return Ok(result);
        }

        [HttpGet("laba-per-produk")]
        public IActionResult GetLabaPerProduk(DateTime? startDate, DateTime? endDate)
        {
            var detailPerProduk = _context.DetailPenjualans
                .Include(f => f.Produk)
                .Include(f => f.Penjualan)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                detailPerProduk = detailPerProduk.Where(d => d.Penjualan.TanggalPenjualan.Date >= startDate.Value &&
                                                             d.Penjualan.TanggalPenjualan.Date <= endDate.Value);
            }

            var result = detailPerProduk
                .GroupBy(d => new { d.Produk.NamaProduk, d.Produk.Harga, d.Produk.HargaJual })
                .Select(g => new
                {
                    NamaProduk = g.Key.NamaProduk,
                    HargaBeli = g.Key.Harga,
                    HargaJual = g.Key.HargaJual,
                    JumlahTerjual = g.Sum(d => d.JumlahProduk),
                    TotalPenjualan = g.Sum(d => d.JumlahProduk * d.Produk.HargaJual),
                    LabaKotor = g.Sum(d => d.JumlahProduk * (d.Produk.HargaJual - d.Produk.Harga))
                })
                .ToList();

            return Ok(result);
        }

    }

    public class LabaResponse
    {
        public double TotalPenjualan { get; set; }
        public double LabaKotor { get; set; }
        public double BiayaOperasional { get; set; } // Jika ada
        public double LabaBersih { get; set; }
        public int JumlahTransaksi { get; set; }
    }

}
