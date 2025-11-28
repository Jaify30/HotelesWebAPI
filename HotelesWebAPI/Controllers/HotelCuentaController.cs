using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelCuentaController : ControllerBase
    {
        private readonly SistemaHotelesContext _context;

        public HotelCuentaController(SistemaHotelesContext context)
        {
            _context = context;
        }

        // =====================================================
        // 🔹 CREAR CUENTA DE HOTEL
        // =====================================================
        [HttpPost("Crear")]
        public async Task<IActionResult> Crear([FromBody] HotelCuentaInput input)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existe = await _context.HotelCuentas
                .AnyAsync(c => c.NombreUsuario == input.NombreUsuario);

            if (existe)
                return BadRequest(new { mensaje = "El nombre de usuario ya existe" });

            // Crear salt
            byte[] salt = RandomNumberGenerator.GetBytes(32);

            // Crear hash
            byte[] hash = HashPassword(input.Contrasena, salt);

            var cuenta = new HotelCuenta
            {
                IdHotel = input.IdHotel,
                NombreUsuario = input.NombreUsuario,
                ContrasenaHash = hash,
                ContrasenaSalt = salt
            };

            _context.HotelCuentas.Add(cuenta);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cuenta creada correctamente" });
        }

        // =====================================================
        // 🔹 LOGIN
        // =====================================================
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] HotelCuentaLogin input)
        {
            var cuenta = await _context.HotelCuentas
                .Include(c => c.Hotel)
                .FirstOrDefaultAsync(c => c.NombreUsuario == input.NombreUsuario);

            if (cuenta == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            // Verificar contraseña
            if (!VerifyPassword(input.Contrasena, cuenta.ContrasenaHash, cuenta.ContrasenaSalt))
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            return Ok(new
            {
                mensaje = "Login exitoso",
                rol = "hotel",
                datos = new
                {
                    cuenta.Id,
                    cuenta.NombreUsuario,
                    cuenta.IdHotel,
                    HotelNombre = cuenta.Hotel?.Nombre
                }
            });
        }

        // =====================================================
        // 🔐 HASH PBKDF2
        // =====================================================
        private static byte[] HashPassword(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                350000,
                HashAlgorithmName.SHA256,
                32);
        }

        private static bool VerifyPassword(string password, byte[] hash, byte[] salt)
        {
            var hashToCompare = HashPassword(password, salt);
            return CryptographicOperations.FixedTimeEquals(hash, hashToCompare);
        }
    }

    // DTOs
    public class HotelCuentaInput
    {
        public int IdHotel { get; set; }
        public string NombreUsuario { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }

    public class HotelCuentaLogin
    {
        public string NombreUsuario { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }
}
