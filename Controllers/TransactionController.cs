using Backend_Kasir.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Backend_Kasir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(KasirContext _context, IConfiguration _config) : ControllerBase
    {
        KasirContext _context = _context;

        private string GenerateTransactionToken(Pelanggan pelanggan, List<DetailPenjualan> detailPenjualans)
        {

            var claims = new List<Claim>
            {
                new Claim("Name", pelanggan.NamaPelanggan),
                new Claim("PhoneNumber", pelanggan.NomorTelepon ?? ""),
                new Claim("Address", pelanggan.Alamat ?? "")
            };

            foreach (var detail in detailPenjualans)
            {
                claims.Add(new Claim("ProdukId", detail.ProdukId.ToString()));
                claims.Add(new Claim("ProdukNama", detail.Produk.NamaProduk));
                claims.Add(new Claim("JumlahProduk", detail.JumlahProduk.ToString()));
                claims.Add(new Claim("Subtotal", detail.Subtotal.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims, expires: DateTime.Now.AddDays(7), signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost, Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> Transaction(TransactionRequest request)
        {
            if (request == null || request.DetailPenjualans == null || request.DetailPenjualans.Count == 0)
            {
                return BadRequest(new { message = "Data transaksi tidak valid." });
            }

            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized(new { message = "Email not found in token" });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return NotFound(new { message = "User  not found" });
            }


            var penjualan = new Penjualan
            {
                TanggalPenjualan = DateTime.Now,
                TotalHarga = 0,
                PelangganId = request?.PelangganId == 0 ? null : request?.PelangganId,
                UserId = user.UserId
            };

            _context.Penjualans.Add(penjualan);
            await _context.SaveChangesAsync();

            var detailPenjualans = new List<DetailPenjualan>();

            foreach (var detail in request.DetailPenjualans)
            {
                var produk = await _context.Produks.FindAsync(detail.ProdukID);
                if (produk == null)
                {
                    return BadRequest(new { message = $"Produk dengan ID {detail.ProdukID} tidak ditemukan." });
                }

                if (produk.Stok < detail.JumlahProduk)
                {
                    return BadRequest(new { message = $"Stok produk {produk.NamaProduk} tidak cukup." });
                }

                var subtotal = detail.JumlahProduk * produk.HargaJual;

                var detailPenjualan = new DetailPenjualan
                {
                    PenjualanId = penjualan.PenjualanId,
                    ProdukId = detail.ProdukID,
                    JumlahProduk = detail.JumlahProduk,
                    Subtotal = subtotal
                };

                penjualan.TotalHarga += subtotal;
                _context.DetailPenjualans.Add(detailPenjualan);
                detailPenjualans.Add(detailPenjualan);

                produk.Stok -= detail.JumlahProduk;
                _context.Produks.Update(produk);
            }

            _context.Penjualans.Update(penjualan);
            await _context.SaveChangesAsync();


            var result = _context.Penjualans.Where(f => f.PenjualanId == penjualan.PenjualanId).Select(f => new
            {
                PenjualanId = f.PenjualanId,
                TotalHarga = f.TotalHarga,
                Pelanggan = f.Pelanggan != null ? new
                {
                    pelangganId = f.Pelanggan.PelangganId,
                    NamaPelanggan = f.Pelanggan.NamaPelanggan,
                    AlamatPelanggan = f.Pelanggan.Alamat,
                } : null
            });


            return Ok(result);
        }




        [HttpGet("History"), Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> GetHistoriTransaction(string? search, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Penjualans.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(f => f.Pelanggan.NamaPelanggan.Contains(search));
            }
            if (startDate != null && endDate != null)
            {
                query = query.Where(f => f.TanggalPenjualan.Date >= startDate && f.TanggalPenjualan.Date <= endDate);
            }

            var result = await query.Include(p => p.Pelanggan).Include(p => p.DetailPenjualans).ThenInclude(dp => dp.Produk).Select(p => new
            {
                PenjualanId = p.PenjualanId,
                TanggalPenjualan = p.TanggalPenjualan,
                TotalHarga = (double)p.TotalHarga,
                NamaPelanggan = p.Pelanggan.NamaPelanggan,
                DetailPenjualans = p.DetailPenjualans.Select(dp => new
                {
                    ProdukId = dp.ProdukId,
                    NamaProduk = dp.Produk.NamaProduk,
                    foto = dp.Produk.Foto,
                    harga = dp.Produk.Harga,
                    JumlahProduk = dp.JumlahProduk,
                    Subtotal = (double)dp.Subtotal
                }).ToList()
            }).ToListAsync();


            return Ok(result);
        }


        public class PelangganModel
        {
            public string NamaPelanggan { get; set; }
            public string Alamat { get; set; }
            public string NomorTelepon { get; set; }
        }

        public class DetailPenjualanModel
        {
            public int ProdukID { get; set; }
            public int JumlahProduk { get; set; }
        }

        public class TransactionRequest
        {
            public int PelangganId { get; set; }
            public List<DetailPenjualanModel> DetailPenjualans { get; set; }
        }

        public class TransactionResponse
        {
            public int PenjualanId { get; set; }
            public double TotalHarga { get; set; }
            public PelangganModelRespone Pelanggan { get; set; }
        }

        public class PelangganModelRespone
        {
            public int PelangganId { get; set; }
            public string NamaPelanggan { get; set; }
            public string Alamat { get; set; }
            public string NomorTelepon { get; set; }
        }





    }
}
