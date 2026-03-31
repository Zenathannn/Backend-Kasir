using Backend_Kasir.Database;
using Backend_Kasir.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend_Kasir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdukController(KasirContext _context) : ControllerBase
    {
        KasirContext _context = _context;

        [HttpGet]
        public IActionResult getall(string? search, int? kategoriId)
        {
            var query = _context.Produks.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(f => f.NamaProduk.Contains(search));
            }
            if (kategoriId != null)
            {
                query = query.Where(f => f.KategoriId == kategoriId);
            }
            var result = query.Select(f => new
            {
                f.ProdukId,
                f.NamaProduk,
                f.Harga,
                f.HargaJual,
                f.Stok,
                f.Foto,
                f.Kategori.NamaKategori
            }).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var produk = _context.Produks.Include(f => f.Kategori).FirstOrDefault(f => f.ProdukId == id);
            if (produk == null)
            {
                return NotFound(new { message = "Id produk tidak ditemukan"});
            }

            return Ok(new
            {
                produk.ProdukId,
                produk.NamaProduk,
                produk.HargaJual,
                produk.Stok,
                produk.Kategori?.NamaKategori,
                produk.Foto
            });
        }

        [HttpPost, Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> CreateProduct(ProdukModel request)
        {
            if (request.FotoFile == null || request.FotoFile.Length == 0)
            {
                return BadRequest(new { message = "Foto tidak ditemukan atau kosong" });
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var baseFileName = string.IsNullOrWhiteSpace(request.CustomFileName)
                ? $"{Guid.NewGuid()}"
                : request.CustomFileName;

            var extension = Path.GetExtension(request.FotoFile.FileName);
            var fileName = $"{baseFileName}{extension}";

            var filePath = Path.Combine(uploadsFolder, fileName);
            int counter = 1;
            while (System.IO.File.Exists(filePath))
            {
                fileName = $"{baseFileName}_{counter}{extension}";
                filePath = Path.Combine(uploadsFolder, fileName);
                counter++;
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.FotoFile.CopyToAsync(stream);
            }

            Produk produk = new Produk
            {
                NamaProduk = request.NamaProduk,
                Harga = request.Harga,
                HargaJual = request.HargaJual,
                Stok = request.Stok,
                KategoriId = request.KategoriId,
                Foto = fileName // Simpan nama file
            };

            _context.Produks.Add(produk);
            await _context.SaveChangesAsync(); // Simpan perubahan ke database

            return Ok(new
            {
                produk.ProdukId,
                produk.NamaProduk,
                produk.Harga,
                produk.Stok,
                produk.Kategori?.NamaKategori,
                FotoUrl = Url.Content($"{fileName}") // URL untuk mengakses gambar
            });
        }


        [HttpPost("add-stock"), Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> AddStock(AddStockRequest request)
        {
            if (request == null || request.JumlahNambahStok <= 0)
            {
                return BadRequest(new { message = "Data permintaan tidak valid." });
            }

            var produk = await _context.Produks.FindAsync(request.ProdukId);
            if (produk == null)
            {
                return NotFound(new { message = $"Produk dengan ID {request.ProdukId} tidak ditemukan." });
            }

            produk.Stok += request.JumlahNambahStok;

            _context.Produks.Update(produk);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                produk.ProdukId,
                produk.NamaProduk,
                produk.Harga,
                produk.Stok
            });
        }
        [HttpPost("set-kategori"), Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> setKategori(SetKategoriRequest request)
        {
            if (request.ProdukId == 0)
            {
                return BadRequest(new { message = "Data permintaan tidak valid." });
            }

            var produk = await _context.Produks
                .Include(f => f.Kategori)
                .FirstOrDefaultAsync(f => f.ProdukId == request.ProdukId);

            if (produk == null)
            {
                return NotFound(new { message = $"Produk dengan ID {request.ProdukId} tidak ditemukan." });
            }


            var kategori = await _context.Kategories.FindAsync(request.KategoriId);
            if (request.KategoriId == 0)
            {
                produk.KategoriId = request.KategoriId == 0 ? null : request.KategoriId;
            }
            else
            {
                if (kategori == null)
                {
                    return NotFound(new { message = $"Kategori dengan ID {request.KategoriId} tidak ditemukan." });
                }

            }

            produk.KategoriId = request.KategoriId == 0 ? null : request.KategoriId;


            _context.Produks.Update(produk);
            await _context.SaveChangesAsync();

            produk = await _context.Produks
                .Include(f => f.Kategori)
                .FirstOrDefaultAsync(f => f.ProdukId == produk.ProdukId);

            return Ok(new
            {
                produk.ProdukId,
                produk.NamaProduk,
                KategoriNama = produk.Kategori?.NamaKategori, 
            });
        }


        [HttpPut("{id}"), Authorize(Roles = "Admin,Petugas")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProdukModel request)
        {
            var produk = await _context.Produks.FindAsync(id);
            if (produk == null)
            {
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan." });
            }

            produk.NamaProduk = request.NamaProduk;
            produk.Harga = request.Harga;
            produk.HargaJual = request.HargaJual;
            produk.Stok = request.Stok;
            produk.KategoriId = request.KategoriId;

            if (request.FotoFile != null && request.FotoFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(produk.Foto))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", produk.Foto);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath); // Hapus file gambar lama
                    }
                }

                // Simpan foto baru
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var baseFileName = string.IsNullOrWhiteSpace(request.CustomFileName)
                    ? $"{Guid.NewGuid()}"
                    : request.CustomFileName;

                var extension = Path.GetExtension(request.FotoFile.FileName);
                var fileName = $"{baseFileName}{extension}";

                var filePath = Path.Combine(uploadsFolder, fileName);
                int counter = 1;

                while (System.IO.File.Exists(filePath))
                {
                    fileName = $"{baseFileName}_{counter}{extension}";
                    filePath = Path.Combine(uploadsFolder, fileName);
                    counter++;
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.FotoFile.CopyToAsync(stream);
                }

                produk.Foto = fileName; // Update nama file foto
            }

            _context.Produks.Update(produk);
            await _context.SaveChangesAsync(); // Simpan perubahan ke database

            return Ok(new
            {
                produk.ProdukId,
                produk.NamaProduk,
                produk.Harga,
                produk.Stok,
                produk.KategoriId,
                produk.Foto
            });
        }

        [HttpDelete("{id}"), Authorize(Roles = "Admin,Petugas")]
        public IActionResult DeleteProduk(int id)
        {
            var produk = _context.Produks.Find(id);
            if (produk == null)
            {
                return NotFound(new { message = "Produk tidak ditemukan" });
            }

            bool hasRelations = _context.DetailPenjualans.Any(pd => pd.ProdukId == id); // Contoh tabel relasi
            if (hasRelations)
            {
                return BadRequest(new { message = "Produk ini memiliki relasi dengan data detail penjualan (sudah di jual) dan tidak dapat dihapus" });
            }

            if (!string.IsNullOrEmpty(produk.Foto))
            {
                var fileFotoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", produk.Foto);
                if (System.IO.File.Exists(fileFotoPath))
                {
                    System.IO.File.Delete(fileFotoPath);
                }
            }

            _context.Produks.Remove(produk);
            _context.SaveChanges();

            return Ok(new { message = $"Produk '{produk.NamaProduk}' berhasil dihapus" });
        }



        public class AddStockRequest
        {
            public int ProdukId { get; set; }
            public int JumlahNambahStok { get; set; }
        }
        public class SetKategoriRequest
        {
            public int ProdukId { get; set; }
            public int KategoriId { get; set; }
        }
    }
}
