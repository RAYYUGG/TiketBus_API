using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SitiketAPI.Models;

namespace SitiketAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JadwalController : ControllerBase
    {
        private readonly JadwalContext context;
        public JadwalController(JadwalContext context)
        {
            this.context = context;
        }

        [HttpGet] 
        public async Task<ActionResult<IEnumerable<Jadwal>>> getJadwal()
        {
            if(context.Jadwal == null)
            {
                return BadRequest();
            }
            return await context.Jadwal.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Jadwal>> postJadwal(Jadwal jadwal)
        {
            context.Jadwal.Add(jadwal);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(getJadwal), new { id_jadwal = jadwal.id_jadwal }, jadwal);
        }

        [HttpDelete]
        public async Task<ActionResult<Jadwal>> delJadwal(string id_jadwal)
        {
            if(context.Jadwal == null)
            {
                return BadRequest();
            }

            var existing = await context.Jadwal.FindAsync(id_jadwal);
            if(existing == null)
            {
                return NotFound();
            }

            context.Jadwal.Remove(existing);
            await context.SaveChangesAsync();
            return NoContent();
        } 
    }
}
