using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImgHotelesController : ControllerBase
    {
        private readonly SistemaHotelesContext _context;
        private readonly IWebHostEnvironment _env;

        public ImgHotelesController(SistemaHotelesContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 🔹 Obtener todas las imágenes
        [HttpGet("Lista")]
        public async Task<IActionResult> Get()
        {
            var listaImgHoteles = await _context.ImgHoteles.ToListAsync();
            return Ok(listaImgHoteles);
        }

        // 🔹 Obtener una imagen por ID
        [HttpGet("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var imgHotel = await _context.ImgHoteles.FirstOrDefaultAsync(e => e.Id == id);

            if (imgHotel == null)
                return NotFound(new { mensaje = "Imagen no encontrada" });

            return Ok(imgHotel);
        }

        // ✅ MODELO AUXILIAR para Swagger
        public class ImagenUploadRequest
        {
            public IFormFile Archivo { get; set; } = null!;
            public int IdHotel { get; set; }
        }

        // 🔹 Subir una o varias imágenes y guardarlas en la base
        [HttpPost("Subir")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubirImagenes([FromForm] ImagenUploadRequestHotel request)
        {
            var archivos = request.Archivos;
            var idHotel = request.IdHotel;

            if (archivos == null || archivos.Count == 0)
                return BadRequest(new { mensaje = "No se enviaron archivos" });

            // ✅ Corrección: asegurar ruta válida
            string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "hoteles");
            if (!Directory.Exists(carpetaDestino))
                Directory.CreateDirectory(carpetaDestino);

            var imagenesGuardadas = new List<object>();

            foreach (var archivo in archivos)
            {
                if (archivo == null || archivo.Length == 0)
                    continue;

                if (!archivo.ContentType.StartsWith("image/"))
                    return BadRequest(new { mensaje = "Solo se permiten archivos de imagen" });

                string nombreArchivo = $"{Guid.NewGuid()}{Path.GetExtension(archivo.FileName)}";
                string rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                var nuevaImagen = new ImgHotele
                {
                    IdHotel = idHotel,
                    Url = $"/uploads/hoteles/{nombreArchivo}"
                };

                _context.ImgHoteles.Add(nuevaImagen);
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


        // 🔹 Editar (solo si querés actualizar la URL)
        [HttpPut("Editar")]
        public async Task<IActionResult> Editar([FromBody] ImgHotele obj)
        {
            _context.ImgHoteles.Update(obj);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "ok" });
        }

        // 🔹 Eliminar imagen (de disco + base)
        [HttpDelete("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var imgHotel = await _context.ImgHoteles.FirstOrDefaultAsync(e => e.Id == id);
            if (imgHotel == null)
                return NotFound(new { mensaje = "Imagen de hotel no encontrada" });

            // Borrar el archivo físico si existe
            string rutaCompleta = Path.Combine(_env.WebRootPath, imgHotel.Url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(rutaCompleta))
                System.IO.File.Delete(rutaCompleta);

            _context.ImgHoteles.Remove(imgHotel);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Imagen eliminada correctamente" });
        }
    }
}
