using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReseniasController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public ReseniasController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // 🔹 LISTAR TODAS
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get()
        {
            var lista = await context.Reseñas
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHotelNavigation)
                .Include(r => r.IdReservaNavigation)
                .Select(r => new
                {
                    r.Id,
                    r.Fecha,
                    r.Descripcion,
                    r.Estrellas,
                    r.IdHotel,
                    r.IdCliente,
                    r.IdReserva,
                    ClienteNombre = r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido,
                    ClienteDni = r.IdClienteNavigation.DniPasaporte,
                    HotelNombre = r.IdHotelNavigation.Nombre
                })
                .ToListAsync();

            return Ok(lista);
        }

        // 🔹 LISTAR POR HOTEL
        [HttpGet]
        [Route("ListaPorHotel/{idHotel:int}")]
        public async Task<IActionResult> GetByHotel(int idHotel)
        {
            var reseñas = await context.Reseñas
                .Include(r => r.IdClienteNavigation)
                .Where(r => r.IdHotel == idHotel)
                .Select(r => new
                {
                    r.Id,
                    r.Descripcion,
                    r.Estrellas,
                    r.Fecha,
                    r.IdHotel,
                    r.IdCliente,
                    ClienteNombre = r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido
                })
                .ToListAsync();

            if (!reseñas.Any())
                return NotFound(new { mensaje = "No hay reseñas para este hotel." });

            return Ok(reseñas);
        }

        // 🔹 OBTENER POR ID
        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var reseña = await context.Reseñas
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHotelNavigation)
                .Include(r => r.IdReservaNavigation)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (reseña == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            return Ok(reseña);
        }

        // 🔹 NUEVA RESEÑA
        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] ReseñaInput input)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existe = await context.Reseñas
                .AnyAsync(r => r.IdReserva == input.IdReserva);

            if (existe)
                return BadRequest(new { mensaje = "Esta reserva ya tiene una reseña." });

            var nueva = new Reseña
            {
                Descripcion = input.Descripcion,
                Estrellas = input.Estrellas,
                IdCliente = input.IdCliente,
                IdHotel = input.IdHotel,
                IdReserva = input.IdReserva,
                Fecha = DateTime.Now
            };

            context.Reseñas.Add(nueva);
            await context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Reseña creada correctamente.",
                reseña = nueva
            });
        }

        // 🔹 EDITAR RESEÑA
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] ReseñaInputEditar input)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await context.Reseñas
                .FirstOrDefaultAsync(r => r.Id == input.Id);

            if (existente == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            // 🔥 Actualizar SOLO campos editables
            existente.Descripcion = input.Descripcion;
            existente.Estrellas = input.Estrellas;
            existente.Fecha = DateTime.Now; // actualizar fecha de edición

            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Reseña actualizada correctamente." });
        }

        // 🔹 ELIMINAR
        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var reseña = await context.Reseñas.FirstOrDefaultAsync(r => r.Id == id);

            if (reseña == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            context.Reseñas.Remove(reseña);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Reseña eliminada correctamente." });
        }
    }
}

// DTO para crear reseña
public class ReseñaInput
{
    [Required]
    public int IdHotel { get; set; }

    [Required]
    public int IdCliente { get; set; }

    [Required]
    public int IdReserva { get; set; }

    [Required, StringLength(500)]
    public string Descripcion { get; set; } = null!;

    [Required, Range(1, 5)]
    public int Estrellas { get; set; }
}
public class ReseñaInputEditar
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; } = null!;

    [Required]
    [Range(1, 5)]
    public int Estrellas { get; set; }
}
