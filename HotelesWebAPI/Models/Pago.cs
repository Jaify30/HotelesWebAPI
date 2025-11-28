using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelesWebAPI.Models
{
    public partial class Pago
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID de la reserva es obligatorio.")]
        public int IdReserva { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio.")]
        [StringLength(50, ErrorMessage = "El método de pago no puede superar los 50 caracteres.")]
        public string Metodo { get; set; } = null!;

        [Required(ErrorMessage = "El monto es obligatorio.")]
        [Range(1, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha del pago es obligatoria.")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "El estado del pago es obligatorio.")]
        [StringLength(20, ErrorMessage = "El estado no puede superar los 20 caracteres.")]
        public string? Estado { get; set; }

        public virtual Reserva IdReservaNavigation { get; set; } = null!;
    }
}
