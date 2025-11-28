using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static SistemaHoteles.Controllers.ImgHabitacioneController;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImgHabitacioneController : ControllerBase
    {
        private readonly SistemaHotelesContext _context;
        private readonly IWebHostEnvironment _env;

        public ImgHabitacioneController(SistemaHotelesContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 🔹 Obtener todas las imágenes
        [HttpGet("Lista")]
        public async Task<IActionResult> Get()
        {
            var listaImgHabitaciones = await _context.ImgHabitaciones.ToListAsync();
            return Ok(listaImgHabitaciones);
        }

        // 🔹 Obtener una imagen por ID
        [HttpGet("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var imgHabitacion = await _context.ImgHabitaciones.FirstOrDefaultAsync(e => e.Id == id);

            if (imgHabitacion == null)
                return NotFound(new { mensaje = "Imagen no encontrada" });

            return Ok(imgHabitacion);
        }

        //

        // 🔹 Subir imagen física y guardar en la base
        [HttpPost("SubirVarias")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubirImagenes([FromForm] ImagenUploadRequestHabitacion request)
        {
            var archivos = request.Archivos;
            var idHabitacion = request.IdHabitacion;

            if (archivos == null || archivos.Count == 0)
                return BadRequest(new { mensaje = "No se enviaron archivos" });

            // Crear carpeta si no existe
            string carpetaDestino = Path.Combine(_env.WebRootPath, "uploads", "habitaciones");
            if (!Directory.Exists(carpetaDestino))
                Directory.CreateDirectory(carpetaDestino);

            var imagenesGuardadas = new List<object>();

            foreach (var archivo in archivos)
            {
                if (archivo.Length == 0)
                    continue;

                // Validar tipo de archivo
                if (!archivo.ContentType.StartsWith("image/"))
                    return BadRequest(new { mensaje = "Solo se permiten archivos de imagen" });

                // Generar nombre único
                string nombreArchivo = $"{Guid.NewGuid()}{Path.GetExtension(archivo.FileName)}";
                string rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

                // Guardar físicamente
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                // Guardar en base de datos
                var nuevaImagen = new ImgHabitacione
                {
                    IdHabitacion = idHabitacion,
                    Url = $"/uploads/habitaciones/{nombreArchivo}"
                };

                _context.ImgHabitaciones.Add(nuevaImagen);
                await _context.SaveChangesAsync();

                imagenesGuardadas.Add(new
                {
                    id = nuevaImagen.Id,
                    url = nuevaImagen.Url
                });
            }

            return Ok(new
            {
                mensaje = "Imágenes subidas correctamente",
                imagenes = imagenesGuardadas
            });
        }

       
        // 🔹 Obtener imágenes por ID de hotel
        [HttpGet("ListaPorHotel/{idHotel:int}")]
        public async Task<IActionResult> ListaPorHotel(int idHotel)
        {
            // Obtener habitaciones del hotel
            var habitacionesIds = await _context.Habitaciones
                .Where(h => h.IdHotel == idHotel)
                .Select(h => h.Id)
                .ToListAsync();

            if (!habitacionesIds.Any())
                return Ok(new List<object>()); // Devuelve vacío, NO error

            // Obtener imágenes
            var imagenes = await _context.ImgHabitaciones
                .Where(img => habitacionesIds.Contains(img.IdHabitacion))
                .Select(img => new
                {
                    img.Id,
                    img.IdHabitacion,
                    img.Url
                })
                .ToListAsync();

            return Ok(imagenes);
        }

        // 🔹 Obtener imágenes por ID de Habitación
        [HttpGet("ListaPorHabitacion/{idHabitacion:int}")]
        public async Task<IActionResult> ListaPorHabitacion(int idHabitacion)
        {
            var imagenes = await _context.ImgHabitaciones
                .Where(img => img.IdHabitacion == idHabitacion)
                .Select(img => new
                {
                    img.Id,
                    img.IdHabitacion,
                    img.Url
                })
                .ToListAsync();

            return Ok(imagenes);
        }




        // 🔹 Editar
        [HttpPut("Editar")]
        public async Task<IActionResult> Editar([FromBody] ImgHabitacione obj)
        {
            _context.ImgHabitaciones.Update(obj);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "ok" });
        }

        // 🔹 Eliminar imagen (de disco + base)
        [HttpDelete("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var imgHabitacion = await _context.ImgHabitaciones.FirstOrDefaultAsync(e => e.Id == id);
            if (imgHabitacion == null)
                return NotFound(new { mensaje = "Imagen de habitación no encontrada" });

            // Eliminar archivo físico
            string rutaCompleta = Path.Combine(_env.WebRootPath, imgHabitacion.Url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(rutaCompleta))
                System.IO.File.Delete(rutaCompleta);

            _context.ImgHabitaciones.Remove(imgHabitacion);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Imagen eliminada correctamente" });
        }
    }
}
