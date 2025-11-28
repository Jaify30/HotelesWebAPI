using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelesWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoteleController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public HoteleController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // 🔹 LISTAR TODOS LOS HOTELES
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get()
        {
            var listaHoteles = await context.Hoteles
                .Include(h => h.ImgHoteles)
                .Select(h => new
                {
                    h.Id,
                    h.Nombre,
                    h.Descripcion,
                    h.Direccion,
                    h.Pais,
                    h.Ciudad,
                    h.Telefono,
                    h.Estrellas,
                    ImagenUrl = h.ImgHoteles.FirstOrDefault().Url
                })
                .ToListAsync();

            return Ok(listaHoteles);
        }

        // 🔹 OBTENER HOTEL POR ID
        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var hotel = await context.Hoteles
                .Include(h => h.ImgHoteles)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (hotel == null)
                return NotFound(new { mensaje = "Hotel no encontrado." });

            return Ok(hotel);
        }

        // 🔹 CREAR NUEVO HOTEL
        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] Hotele obj)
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

            // ✅ Validar rango de estrellas
            if (obj.Estrellas < 1 || obj.Estrellas > 5)
            {
                return BadRequest(new
                {
                    mensaje = "La cantidad de estrellas debe estar entre 1 y 5."
                });
            }

            await context.Hoteles.AddAsync(obj);
            await context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Hotel creado correctamente.",
                id = obj.Id
            });
        }

        // 🔹 EDITAR HOTEL EXISTENTE
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Hotele obj)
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

            var hotelExistente = await context.Hoteles.AsNoTracking().FirstOrDefaultAsync(h => h.Id == obj.Id);
            if (hotelExistente == null)
                return NotFound(new { mensaje = "Hotel no encontrado." });

            if (obj.Estrellas < 1 || obj.Estrellas > 5)
                return BadRequest(new { mensaje = "Las estrellas deben estar entre 1 y 5." });

            context.Hoteles.Update(obj);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Hotel actualizado correctamente." });
        }

        // 🔹 ELIMINAR HOTEL
        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var hotel = await context.Hoteles
                .Include(h => h.Habitaciones)
                .Include(h => h.Reservas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (hotel == null)
                return NotFound(new { mensaje = "Hotel no encontrado." });

            // ⚠️ Evitar eliminar si tiene reservas o habitaciones asociadas
            if (hotel.Habitaciones.Any() || hotel.Reservas.Any())
            {
                return BadRequest(new
                {
                    mensaje = "No se puede eliminar el hotel porque tiene habitaciones o reservas asociadas."
                });
            }

            context.Hoteles.Remove(hotel);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Hotel eliminado correctamente." });
        }
    }
}
