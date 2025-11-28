using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public AuthController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // ============================================================
        // 🔹 LOGIN GENERAL (usuarios, admin, cuentas hotel)
        // ============================================================
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            string user = login.Correo;
            string pass = login.Contraseña;

            // ============================================================
            // 🔸 1. LOGIN USUARIO NORMAL
            // ============================================================
            var usuario = await context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == user);

            if (usuario != null)
            {
                if (usuario.Contraseña == pass)
                {
                    return Ok(new
                    {
                        mensaje = "Login exitoso",
                        rol = "user",
                        datos = new
                        {
                            usuario.Id,
                            usuario.Nombre,
                            usuario.Apellido,
                            usuario.Correo,
                            usuario.DniPasaporte
                        }
                    });
                }
            }

            // ============================================================
            // 🔸 2. LOGIN ADMIN
            // ============================================================
            var admin = await context.Admins
                .FirstOrDefaultAsync(a => a.Usuario == user || a.Correo == user);

            if (admin != null)
            {
                if (admin.Contraseña == pass)
                {
                    return Ok(new
                    {
                        mensaje = "Login exitoso",
                        rol = "admin",
                        datos = new
                        {
                            admin.Id,
                            Nombre = admin.Usuario,
                            admin.Correo
                        }
                    });
                }
            }

            // ============================================================
            // 🔸 3. LOGIN CUENTA DE HOTEL (PBKDF2 + SALT)
            // ============================================================
            var cuenta = await context.HotelCuentas
                .Include(c => c.Hotel)
                .FirstOrDefaultAsync(c => c.NombreUsuario == user);

            if (cuenta != null)
            {
                // Verificar contraseña con PBKDF2
                if (VerifyPassword(pass, cuenta.ContrasenaHash, cuenta.ContrasenaSalt))
                {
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
            }

            // ============================================================
            // ❌ SI NADIE COINCIDE
            // ============================================================
            return Unauthorized(new { mensaje = "Credenciales incorrectas" });
        }



        // ==================================================================
        // 🔐 PBKDF2 — HASH + COMPARACIÓN
        // ==================================================================
        private static bool VerifyPassword(string password, byte[] hash, byte[] salt)
        {
            var hashToCompare = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                350000,
                HashAlgorithmName.SHA256,
                32
            );

            return CryptographicOperations.FixedTimeEquals(hashToCompare, hash);
        }
    }

    // DTO LOGIN
    public class LoginRequest
    {
        public string Correo { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
    }
}
