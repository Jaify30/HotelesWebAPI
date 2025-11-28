using HotelesWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace SistemaHoteles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        private readonly SistemaHotelesContext context;

        public PagoController(SistemaHotelesContext _context)
        {
            context = _context;
        }

        // 🔹 CREAR NUEVA RESERVA + PAGO (con validación de huéspedes y relaciones)
        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Nuevo([FromBody] PagoReservaDTO dto)
        {
            if (dto == null)
                return BadRequest(new { mensaje = "Datos inválidos." });

            // ✅ Buscar cliente (por DNI o ID)
            var dniLimpio = dto.ClienteDni?.Trim();

            var cliente = await context.Usuarios
                .FirstOrDefaultAsync(u => u.DniPasaporte.Trim() == dniLimpio);

            if (cliente == null)
                return BadRequest(new { mensaje = "El cliente no existe." });

            // ✅ Buscar hotel
            var hotel = await context.Hoteles
                .Include(h => h.Habitaciones)
                .FirstOrDefaultAsync(h => h.Id == dto.HotelId);


            if (hotel == null)
                return BadRequest(new { mensaje = "El hotel especificado no existe." });

            // ✅ Buscar habitación dentro del hotel
            var habitacion = await context.Habitaciones
                .FirstOrDefaultAsync(h => h.IdHotel == hotel.Id && h.Tipo == dto.HabitacionTipo);

            if (habitacion == null)
                return BadRequest(new { mensaje = "No se encontró la habitación especificada para este hotel." });

            // ✅ Validar cantidad de huéspedes
            if (dto.CantidadHuespedes > habitacion.MaxHuespedes)
            {
                return BadRequest(new
                {
                    mensaje = $"La cantidad de huéspedes ({dto.CantidadHuespedes}) supera el máximo permitido para esta habitación ({habitacion.MaxHuespedes})."
                });
            }

            // ✅ Crear nueva reserva
            var nuevaReserva = new Reserva
            {
                IdCliente = cliente.Id,
                IdHotel = hotel.Id,
                IdHabitacion = habitacion.Id,
                FechaEntrada = dto.FechaEntrada,
                FechaSalida = dto.FechaSalida,
                CantidadHuespedes = dto.CantidadHuespedes,
                Estado = "Confirmada"
            };

            context.Reservas.Add(nuevaReserva);
            await context.SaveChangesAsync();

            // ✅ Crear pago vinculado
            var nuevoPago = new Pago
            {
                IdReserva = nuevaReserva.Id,
                Metodo = dto.Metodo,
                Monto = dto.Monto,
                Fecha = DateTime.Now,
                Estado = "Aprobado"
            };

            context.Pagos.Add(nuevoPago);
            await context.SaveChangesAsync();

            // ✅ Incluir relaciones para devolver datos completos
            var reservaCompleta = await context.Reservas
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdHotelNavigation)
                .Include(r => r.IdHabitacionNavigation)
                .FirstOrDefaultAsync(r => r.Id == nuevaReserva.Id);

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Reserva y pago registrados correctamente.",
                reserva = new
                {
                    id = reservaCompleta.Id,
                    clienteNombre = $"{reservaCompleta.IdClienteNavigation.Nombre} {reservaCompleta.IdClienteNavigation.Apellido}",
                    clienteDni = reservaCompleta.IdClienteNavigation.DniPasaporte,
                    hotelNombre = reservaCompleta.IdHotelNavigation.Nombre,
                    habitacionTipo = reservaCompleta.IdHabitacionNavigation.Tipo,
                    fechaEntrada = reservaCompleta.FechaEntrada,
                    fechaSalida = reservaCompleta.FechaSalida,
                    cantidadHuespedes = reservaCompleta.CantidadHuespedes,
                    estado = reservaCompleta.Estado
                },
                pago = new
                {
                    id = nuevoPago.Id,
                    idReserva = nuevoPago.IdReserva,
                    metodo = nuevoPago.Metodo,
                    monto = nuevoPago.Monto,
                    fecha = nuevoPago.Fecha,
                    estado = nuevoPago.Estado
                }
            });
        }
    }

    // 🔹 DTO para crear pago + reserva
    public class PagoReservaDTO
    {
        [JsonPropertyName("clienteDni")]
        public string ClienteDni { get; set; } = "";

        [JsonPropertyName("hotelId")]
        public int HotelId { get; set; }     // ✅ AGREGADO

        [JsonPropertyName("habitacionTipo")]
        public string HabitacionTipo { get; set; } = "";

        [JsonPropertyName("fechaEntrada")]
        public DateTime FechaEntrada { get; set; }

        [JsonPropertyName("fechaSalida")]
        public DateTime FechaSalida { get; set; }

        [JsonPropertyName("cantidadHuespedes")]
        public int CantidadHuespedes { get; set; }

        [JsonPropertyName("metodo")]
        public string Metodo { get; set; } = "";

        [JsonPropertyName("monto")]
        public decimal Monto { get; set; }
    }
}
