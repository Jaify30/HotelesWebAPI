using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HotelesWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelesWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        

        private readonly SistemaHotelesContext context;

        public AdminController(SistemaHotelesContext _context)
        {
            context = _context;
        } //Inyectas el contexto de la base de datos al controlador

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Get() //Siempre para usar metodos asincronos, usas task
        {
            var listaAdmin = await context.Admins.ToListAsync();//await sinifica que va a esperar que se busquen los datos
            return StatusCode(StatusCodes.Status200OK, listaAdmin);
        }

        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var admin = await context.Admins.FirstOrDefaultAsync(e => e.Id == id);//Busca la primera coinsidencia y te la devuelve
            return StatusCode(StatusCodes.Status200OK, admin);
        }

        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] Admin obj) //frombody se fija que los valores dados, coinsidan con el modelo
        {
            await context.Admins.AddAsync(obj);
            await context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Admin obj) //frombody se fija que los valores dados, coinsidan con el modelo
        {
            context.Admins.Update(obj);
            await context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var admin = await context.Admins.FirstOrDefaultAsync(e => e.Id == id);
            context.Admins.Remove(admin);
            await context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok" });

        }
    }
}
