using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HotelesWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelesWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController] // 👈 activa validación automática de DataAnnotations
    public class UsuarioController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public UsuarioController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // 🔹 GET: api/Usuario/Lista
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get()
        {
            var listaUsuarios = await context.Usuarios.Where( u=>u.Estado== false).ToListAsync();
            return Ok(listaUsuarios);
        }

        // 🔹 GET: api/Usuario/Obtener/5
        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var usuario = await context.Usuarios
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Apellido,
                    u.DniPasaporte,
                    u.Correo,
                    u.Telefono,
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(usuario);
        }

        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] Usuario obj)
        {
            // Validación básica del modelo
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 🔹 Verificar si el correo ya existe
            var correoExistente = await context.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == obj.Correo.ToLower());

            if (correoExistente)
            {
                return Conflict(new { mensaje = "El correo electrónico ya está registrado." });
            }

            await context.Usuarios.AddAsync(obj);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario creado correctamente", id = obj.Id });
        }

        // 🔹 PUT: api/Usuario/Editar
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Usuario obj)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExistente = await context.Usuarios.AsNoTracking().FirstOrDefaultAsync(e => e.Id == obj.Id);
            if (usuarioExistente == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            context.Usuarios.Update(obj);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(e => e.Id == id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            // ✅ En lugar de eliminarlo, cambiamos el estado
            usuario.Estado = false;

            context.Usuarios.Update(usuario);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario dado de baja correctamente" });
        }

    }
}
