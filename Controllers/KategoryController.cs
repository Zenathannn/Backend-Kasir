using Backend_Kasir.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Kasir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoryController(KasirContext _context) : ControllerBase
    {
        KasirContext _context = _context;


        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Kategories.Select(f => new
            {
                f.Id,
                f.NamaKategori,
            }).ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetId(int id)
        {
            return Ok(_context.Kategories.Where(f => f.Id == id).Select(f => new
            {
                f.Id,
                f.NamaKategori,
            }).FirstOrDefault());
        }


        [HttpPost(), Authorize(Roles = "Admin,Petugas")]
        public IActionResult Post(KategoriModel request)
        {
            Kategory kategory = new Kategory()
            {
                NamaKategori = request.NamaKategori,
            };
            _context.Kategories.Add(kategory);
            _context.SaveChanges();
            return Ok(kategory);
        }

        [HttpPut("{id}"), Authorize(Roles = "Admin,Petugas")]
        public IActionResult Put(KategoriModel request, int id)
        {
            var kategoriId = _context.Kategories.Find(id);
            if (kategoriId == null)
            {
                return NotFound(new { message = "id kategori tidak di temukan" });
            }
            kategoriId.NamaKategori = request.NamaKategori;
            _context.Kategories.Update(kategoriId);
            _context.SaveChanges();
            return Ok(kategoriId);
        }

        [HttpDelete("{id}"), Authorize(Roles = "Admin,Petugas")]
        public IActionResult Delete(int id)
        {
            var kategoriId = _context.Kategories.Find(id);
            if (kategoriId == null)
            {
                return NotFound(new { message = "id kategori tidak di temukan" });
            }
            if (_context.Produks.Any(f => f.KategoriId == id))
            {
                return BadRequest(new { message = "kategori sedang digunakan, tidak bisa dihapus" });
            }
            _context.Kategories.Remove(kategoriId);
            _context.SaveChanges();
            return Ok(kategoriId);
        }
    }


    public class KategoriModel()
    {
        public required string NamaKategori { get; set; }
    }
}
