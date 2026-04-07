using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tarea8.Data;
using tarea8.model;

namespace tarea8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GranjasController : ControllerBase
    {
        private readonly tarea8Context _context;

        public GranjasController(tarea8Context context)
        {
            _context = context;
        }

        // GET: api/Granjas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Granja>>> GetGranja()
        {
            return await _context.Granja.ToListAsync();
        }

        // GET: api/Granjas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Granja>> GetGranja(int id)
        {
            var granja = await _context.Granja.FindAsync(id);

            if (granja == null)
            {
                return NotFound();
            }

            return granja;
        }

        // PUT: api/Granjas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGranja(int id, Granja granja)
        {
            if (id != granja.Id)
            {
                return BadRequest();
            }

            _context.Entry(granja).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GranjaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Granjas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Granja>> PostGranja(Granja granja)
        {
            granja.Id = 0;
            _context.Granja.Add(granja);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGranja", new { id = granja.Id }, granja);
        }

        // DELETE: api/Granjas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGranja(int id)
        {
            var granja = await _context.Granja.FindAsync(id);
            if (granja == null)
            {
                return NotFound();
            }

            _context.Granja.Remove(granja);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GranjaExists(int id)
        {
            return _context.Granja.Any(e => e.Id == id);
        }
    }
}
