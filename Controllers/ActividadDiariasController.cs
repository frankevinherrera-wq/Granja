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
    public class ActividadDiariasController : ControllerBase
    {
        private readonly tarea8Context _context;

        public ActividadDiariasController(tarea8Context context)
        {
            _context = context;
        }

        // GET: api/ActividadDiarias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActividadDiaria>>> GetActividadDiaria()
        {
            return await _context.ActividadDiaria.ToListAsync();
        }

        // GET: api/ActividadDiarias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActividadDiaria>> GetActividadDiaria(int id)
        {
            var actividadDiaria = await _context.ActividadDiaria.FindAsync(id);

            if (actividadDiaria == null)
            {
                return NotFound();
            }

            return actividadDiaria;
        }

        // PUT: api/ActividadDiarias/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActividadDiaria(int id, ActividadDiaria actividadDiaria)
        {
            if (id != actividadDiaria.Id)
            {
                return BadRequest();
            }

            _context.Entry(actividadDiaria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActividadDiariaExists(id))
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

        // POST: api/ActividadDiarias
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ActividadDiaria>> PostActividadDiaria(ActividadDiaria actividadDiaria)
        {
            _context.ActividadDiaria.Add(actividadDiaria);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetActividadDiaria", new { id = actividadDiaria.Id }, actividadDiaria);
        }

        // DELETE: api/ActividadDiarias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActividadDiaria(int id)
        {
            var actividadDiaria = await _context.ActividadDiaria.FindAsync(id);
            if (actividadDiaria == null)
            {
                return NotFound();
            }

            _context.ActividadDiaria.Remove(actividadDiaria);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ActividadDiariaExists(int id)
        {
            return _context.ActividadDiaria.Any(e => e.Id == id);
        }
    }
}
