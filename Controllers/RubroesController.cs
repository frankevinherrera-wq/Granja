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
    public class RubroesController : ControllerBase
    {
        private readonly tarea8Context _context;

        public RubroesController(tarea8Context context)
        {
            _context = context;
        }

        // GET: api/Rubroes
        [HttpGet]
        public async Task<ActionResult> GetRubro()
        {
            // Usamos Select para crear una respuesta personalizada con el conteo
            var listaConConteo = await _context.Rubro
                .Select(r => new {
                    id = r.Id,
                    nombre = r.Nombre,
                    cantidadGranjas = _context.Granja.Count(g => g.RubroId == r.Id)
                })
                .ToListAsync();

            return Ok(listaConConteo);
        }

        // GET: api/Rubroes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rubro>> GetRubro(int id)
        {
            var rubro = await _context.Rubro.FindAsync(id);

            if (rubro == null)
            {
                return NotFound();
            }

            return rubro;
        }

        // PUT: api/Rubroes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRubro(int id, Rubro rubro)
        {
            if (id != rubro.Id)
            {
                return BadRequest();
            }

            _context.Entry(rubro).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RubroExists(id))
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

        // POST: api/Rubroes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Rubro>> PostRubro(Rubro rubro)
        {
            _context.Rubro.Add(rubro);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRubro", new { id = rubro.Id }, rubro);
        }

        // DELETE: api/Rubroes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRubro(int id)
        {
            var rubro = await _context.Rubro.FindAsync(id);
            if (rubro == null)
            {
                return NotFound();
            }

            _context.Rubro.Remove(rubro);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RubroExists(int id)
        {
            return _context.Rubro.Any(e => e.Id == id);
        }
    }
}
