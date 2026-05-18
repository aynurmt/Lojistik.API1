using Lojistik.API1.Models; // Context de Ilan da burada olduğu için tek bir using yeterli!
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lojistik.API1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IlanController : ControllerBase
    {
        private readonly LojistikContext _context;

        // Context artık Models içinde olduğu için tık diye tanıyacak
        public IlanController(LojistikContext context)
        {
            _context = context;
        }

        // GET: api/Ilan/ilanliste
        [HttpGet("ilanliste")]
        public async Task<IActionResult> GetIlanlar()
        {
            var ilanlar = await _context.Ilanlar.ToListAsync();
            return Ok(ilanlar);
        }

        // POST: api/Ilan/ilanekle
        [HttpPost("ilanekle")]
        public async Task<IActionResult> IlanEkle([FromBody] Ilan ilan)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Ilanlar.Add(ilan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetIlanlar), new { id = ilan.ID }, ilan);
        }

        // DELETE: api/Ilan/ilansil/5
        [HttpDelete("ilansil/{id}")]
        public async Task<IActionResult> IlanSil(int id)
        {
            var ilan = await _context.Ilanlar.FindAsync(id);
            if (ilan == null)
            {
                return NotFound(new { Mesaj = "İlan bulunamadı." });
            }

            _context.Ilanlar.Remove(ilan);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}