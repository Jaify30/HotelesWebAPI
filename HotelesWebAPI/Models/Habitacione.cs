using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelesWebAPI.Models
{
    public partial class Habitacione
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El tipo de habitación es obligatorio.")]
        [StringLength(50, ErrorMessage = "El tipo no puede superar los 50 caracteres.")]
        public string Tipo { get; set; } = null!;

        [Required(ErrorMessage = "Las características son obligatorias.")]
        [StringLength(300, ErrorMessage = "Las características no pueden superar los 300 caracteres.")]
        public string? Caracteristicas { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El máximo de huéspedes es obligatorio.")]
        [Range(1, 20, ErrorMessage = "El número de huéspedes debe estar entre 1 y 20.")]
        public int MaxHuespedes { get; set; }

        [Required(ErrorMessage = "Debe especificar el hotel al que pertenece la habitación.")]
        [Column("ID_Hotel")]
        public int IdHotel { get; set; }

        public virtual Hotele? IdHotelNavigation { get; set; }

        public virtual ICollection<ImgHabitacione> ImgHabitaciones { get; set; } = new List<ImgHabitacione>();

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
