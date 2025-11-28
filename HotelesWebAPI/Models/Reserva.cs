using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelesWebAPI.Models
{
    public partial class Reserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID del cliente es obligatorio.")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El ID del hotel es obligatorio.")]
        public int IdHotel { get; set; }

        [Required(ErrorMessage = "El ID de la habitación es obligatorio.")]
        public int IdHabitacion { get; set; }

        [Required(ErrorMessage = "La fecha de entrada es obligatoria.")]
        public DateTime FechaEntrada { get; set; }

        [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
        [DateGreaterThan("FechaEntrada", ErrorMessage = "La fecha de salida debe ser posterior a la fecha de entrada.")]
        public DateTime FechaSalida { get; set; }

        [Required(ErrorMessage = "La cantidad de huéspedes es obligatoria.")]
        [Range(1, 20, ErrorMessage = "La cantidad de huéspedes debe estar entre 1 y 20.")]
        public int CantidadHuespedes { get; set; }

        [Required(ErrorMessage = "El estado de la reserva es obligatorio.")]
        [StringLength(20, ErrorMessage = "El estado no puede superar los 20 caracteres.")]
        public string? Estado { get; set; }

        // ✔ NAVIGATIONS
        public virtual Usuario IdClienteNavigation { get; set; } = null!;
        public virtual Habitacione IdHabitacionNavigation { get; set; } = null!;
        public virtual Hotele IdHotelNavigation { get; set; } = null!;

        public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

        // ⭐⭐⭐ ← ESTA ERA LA PROPIEDAD QUE FALTABA
        public virtual ICollection<Reseña> Reseñas { get; set; } = new List<Reseña>();
    }

    // 🔹 Validación personalizada: FechaSalida > FechaEntrada
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentValue = (DateTime?)value;
            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException("La propiedad de comparación no existe.");

            var comparisonValue = (DateTime?)property.GetValue(validationContext.ObjectInstance);

            if (currentValue.HasValue && comparisonValue.HasValue && currentValue <= comparisonValue)
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
