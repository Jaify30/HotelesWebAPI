using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public ReservaController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get()
        {
            var lista = await context.Reservas
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHotelNavigation)
                .Include(r => r.IdHabitacionNavigation)
                .Select(r => new
                {
                    r.Id,
                    r.IdCliente, 
                    r.IdHotel,       
                    ClienteNombre = r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido,
                    ClienteDni = r.IdClienteNavigation.DniPasaporte,
                    HotelNombre = r.IdHotelNavigation.Nombre,
                    HabitacionTipo = r.IdHabitacionNavigation.Tipo,
                    r.FechaEntrada,
                    r.FechaSalida,
                    r.CantidadHuespedes,
                    r.Estado
                })
                .ToListAsync();

            return Ok(lista);
        }

        [HttpPut]
        [Route("Cancelar/{idReserva}")]
        public async Task<IActionResult> Cancelar(int idReserva)
        {
            var reserva = await context.Reservas.FindAsync(idReserva);

            if (reserva == null)
                return NotFound("Reserva no encontrada.");

            reserva.Estado = "Cancelada";

            await context.SaveChangesAsync();
            return Ok("Reserva cancelada.");
        }

        [HttpPut]
        [Route("Activar/{idReserva}")]
        public async Task<IActionResult> Activar(int idReserva)
        {
            var reserva = await context.Reservas.FindAsync(idReserva);
            if (reserva == null)
                return NotFound("Reserva no encontrada.");

            reserva.Estado = "Activa"; // ✔ o el estado que uses

            await context.SaveChangesAsync();
            return Ok("Reserva activada.");
        }

        [HttpGet]
        [Route("ListaPorHotel/{idHotel}")]
        public async Task<IActionResult> ListaPorHotel(int idHotel)
        {
            var reservas = await context.Reservas
                .Where(r => r.IdHotel == idHotel)
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHabitacionNavigation)
                .Select(r => new
                {
                    r.Id,
                    ClienteNombre = r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido,
                    HabitacionTipo = r.IdHabitacionNavigation.Tipo,
                    r.FechaEntrada,
                    r.FechaSalida,
                    r.CantidadHuespedes,
                    r.Estado
                })
                .ToListAsync();

            return Ok(reservas);
        }


        // 🔹 OBTENER POR ID
        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var reserva = await context.Reservas
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHotelNavigation)
                .Include(r => r.IdHabitacionNavigation)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada" });

            return Ok(reserva);
        }

        // 🔹 CREAR NUEVA RESERVA
        [HttpPost]
        [Route("Nuevo")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Nuevo([FromBody] Reserva obj)
        {
            // ✅ Validar modelo con DataAnnotations
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    mensaje = "Errores de validación",
                    errores
                });
            }

            // ✅ Validar que las fechas sean lógicas
            if (obj.FechaEntrada >= obj.FechaSalida)
            {
                return BadRequest(new
                {
                    mensaje = "La fecha de salida debe ser posterior a la fecha de entrada."
                });
            }

            // ✅ Verificar que el hotel y cliente existan
            var hotelExiste = await context.Hoteles.AnyAsync(h => h.Id == obj.IdHotel);
            var clienteExiste = await context.Usuarios.AnyAsync(u => u.Id == obj.IdCliente);
            var habitacionExiste = await context.Habitaciones.AnyAsync(h => h.Id == obj.IdHabitacion);

            if (!hotelExiste || !clienteExiste || !habitacionExiste)
            {
                return BadRequest(new
                {
                    mensaje = "Hotel, cliente o habitación no existen en el sistema."
                });
            }

            await context.Reservas.AddAsync(obj);
            await context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Reserva creada correctamente.",
                id = obj.Id
            });
        }

        // 🔹 EDITAR RESERVA EXISTENTE
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Reserva obj)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    mensaje = "Errores de validación",
                    errores
                });
            }

            var reservaExistente = await context.Reservas.AsNoTracking().FirstOrDefaultAsync(r => r.Id == obj.Id);
            if (reservaExistente == null)
                return NotFound(new { mensaje = "Reserva no encontrada" });

            if (obj.FechaEntrada >= obj.FechaSalida)
            {
                return BadRequest(new { mensaje = "La fecha de salida debe ser posterior a la fecha de entrada." });
            }

            context.Reservas.Update(obj);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Reserva actualizada correctamente." });
        }

        // 🔹 ELIMINAR RESERVA
        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var reserva = await context.Reservas.FirstOrDefaultAsync(r => r.Id == id);
            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            context.Reservas.Remove(reserva);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Reserva eliminada correctamente." });
        }
    }
}
