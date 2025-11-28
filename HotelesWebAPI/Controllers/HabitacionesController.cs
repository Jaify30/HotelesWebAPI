using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitacionesController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public HabitacionesController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // 🔹 LISTAR TODAS LAS HABITACIONES
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get()
        {
            var listaHabitaciones = await context.Habitaciones
                .Include(h => h.IdHotelNavigation)
                .Include(h => h.ImgHabitaciones)
                .Select(h => new
                {
                    h.Id,
                    h.Tipo,
                    h.Caracteristicas,
                    h.Precio,
                    h.MaxHuespedes,
                    h.IdHotel,
                    Hotel = h.IdHotelNavigation != null ? h.IdHotelNavigation.Nombre : null,
                    Imagenes = h.ImgHabitaciones.Select(img => img.Url).ToList()
                })
                .ToListAsync();

            return Ok(listaHabitaciones);
        }

        // 🔹 OBTENER HABITACIÓN POR ID
        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var habitacion = await context.Habitaciones
                .Include(h => h.ImgHabitaciones)
                .Include(h => h.IdHotelNavigation)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (habitacion == null)
                return NotFound(new { mensaje = "Habitación no encontrada." });

            return Ok(habitacion);
        }

        // 🔹 LISTAR HABITACIONES POR HOTEL
        [HttpGet]
        [Route("ListaPorHotel/{idHotel:int}")]
        public async Task<IActionResult> GetByHotel(int idHotel)
        {
            var habitaciones = await context.Habitaciones
                .Where(h => h.IdHotel == idHotel)
                .Include(h => h.ImgHabitaciones)
                .ToListAsync();

            if (habitaciones == null || habitaciones.Count == 0)
                return NotFound(new { mensaje = "No se encontraron habitaciones para este hotel." });

            return Ok(habitaciones);
        }

        // 🔹 CREAR NUEVA HABITACIÓN
        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] Habitacione obj)
        {
            if (obj == null)
                return BadRequest(new { mensaje = "No se recibió información de la habitación." });

            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { mensaje = "Errores de validación", errores });
            }

            // ✅ Validar hotel existente
            var hotelExiste = await context.Hoteles.AnyAsync(h => h.Id == obj.IdHotel);
            if (!hotelExiste)
                return BadRequest(new { mensaje = "El hotel asociado no existe." });

            // ✅ Validaciones lógicas
            if (obj.Precio <= 0)
                return BadRequest(new { mensaje = "El precio debe ser mayor que 0." });

            if (obj.MaxHuespedes <= 0)
                return BadRequest(new { mensaje = "Debe haber al menos 1 huésped permitido." });

            if (string.IsNullOrWhiteSpace(obj.Tipo))
                return BadRequest(new { mensaje = "El tipo de habitación es obligatorio." });

            await context.Habitaciones.AddAsync(obj);
            await context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Habitación registrada correctamente.",
                id = obj.Id
            });
        }

        // 🔹 EDITAR HABITACIÓN
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Habitacione obj)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { mensaje = "Errores de validación", errores });
            }

            var habitacionExistente = await context.Habitaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == obj.Id);

            if (habitacionExistente == null)
                return NotFound(new { mensaje = "Habitación no encontrada." });

            if (obj.Precio <= 0)
                return BadRequest(new { mensaje = "El precio debe ser mayor que 0." });

            if (obj.MaxHuespedes <= 0)
                return BadRequest(new { mensaje = "Debe haber al menos 1 huésped permitido." });

            context.Habitaciones.Update(obj);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Habitación actualizada correctamente." });
        }

        // 🔹 ELIMINAR HABITACIÓN
        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var habitacion = await context.Habitaciones
                .Include(h => h.Reservas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (habitacion == null)
                return NotFound(new { mensaje = "Habitación no encontrada." });

            if (habitacion.Reservas.Any())
                return BadRequest(new { mensaje = "No se puede eliminar porque tiene reservas asociadas." });

            context.Habitaciones.Remove(habitacion);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Habitación eliminada correctamente." });
        }
    }
}
