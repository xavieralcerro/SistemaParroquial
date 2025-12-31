using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaParroquial.Data;
using SistemaParroquial.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaParroquial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SacramentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SacramentosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Sacramentos/ReporteCompleto
        [HttpGet("ReporteCompleto")]
        public async Task<ActionResult<IEnumerable<object>>> GetReporteCompleto()
        {
            var reporte = await _context.Personas
                .Select(p => new
                {
                    Id = p.Id,
                    DNI = p.DNI,
                    Nombres = p.Nombres,
                    Apellidos = p.Apellidos,
                    FechaNacimiento = p.FechaNacimiento,
                    Telefono = p.Telefono,
                    Direccion = p.Direccion,
                    Bautismo = _context.Bautismos
                        .Where(b => b.PersonaId == p.Id)
                        .Select(b => new
                        {
                            b.Fecha,
                            b.Lugar,
                            b.Ministro,
                            b.Padrino,
                            b.Madrina,
                            b.Libro,
                            b.Folio,
                            b.Acta
                        })
                        .FirstOrDefault(),
                    Confirmacion = _context.Confirmaciones
                        .Where(c => c.PersonaId == p.Id)
                        .Select(c => new
                        {
                            c.Fecha,
                            c.Lugar,
                            c.Ministro,
                            c.NombreObispo,
                            c.Padrino,
                            c.EsObispo,
                            c.Libro,
                            c.Folio,
                            c.Acta
                        })
                        .FirstOrDefault()
                })
                .OrderBy(p => p.Apellidos)
                .ThenBy(p => p.Nombres)
                .ToListAsync();

            return Ok(reporte);
        }

        // POST: api/Sacramentos/Bautismo
        [HttpPost("Bautismo")]
        public async Task<ActionResult<Bautismo>> RegistrarBautismo(Bautismo bautismo)
        {
            // Verificar que la persona existe
            var persona = await _context.Personas.FindAsync(bautismo.PersonaId);
            if (persona == null)
            {
                return BadRequest(new { error = "Persona no encontrada" });
            }

            _context.Bautismos.Add(bautismo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBautismo", new { id = bautismo.Id }, bautismo);
        }

        // POST: api/Sacramentos/Confirmacion
        [HttpPost("Confirmacion")]
        public async Task<ActionResult<Confirmacion>> RegistrarConfirmacion(Confirmacion confirmacion)
        {
            var persona = await _context.Personas.FindAsync(confirmacion.PersonaId);
            if (persona == null)
            {
                return BadRequest(new { error = "Persona no encontrada" });
            }

            _context.Confirmaciones.Add(confirmacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetConfirmacion", new { id = confirmacion.Id }, confirmacion);
        }

        // GET: api/Sacramentos/Bautismo/{id}
        [HttpGet("Bautismo/{id}")]
        public async Task<ActionResult<Bautismo>> GetBautismo(int id)
        {
            var bautismo = await _context.Bautismos
                .Include(b => b.Persona)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bautismo == null)
            {
                return NotFound();
            }

            return bautismo;
        }

        // GET: api/Sacramentos/Confirmacion/{id}
        [HttpGet("Confirmacion/{id}")]
        public async Task<ActionResult<Confirmacion>> GetConfirmacion(int id)
        {
            var confirmacion = await _context.Confirmaciones
                .Include(c => c.Persona)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (confirmacion == null)
            {
                return NotFound();
            }

            return confirmacion;
        }
    }
}