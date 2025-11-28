using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelesWebAPI.Models
{
    public partial class Hotele
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del hotel es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(150, ErrorMessage = "La dirección no puede superar los 150 caracteres.")]
        public string? Direccion { get; set; }

        [Required(ErrorMessage = "El país es obligatorio.")]
        [StringLength(50, ErrorMessage = "El país no puede superar los 50 caracteres.")]
        public string? Pais { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(50, ErrorMessage = "La ciudad no puede superar los 50 caracteres.")]
        public string? Ciudad { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Phone(ErrorMessage = "Debe ingresar un número de teléfono válido.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "La cantidad de estrellas es obligatoria.")]
        [Range(1, 5, ErrorMessage = "Las estrellas deben estar entre 1 y 5.")]
        public int? Estrellas { get; set; }

        public virtual ICollection<Habitacione> Habitaciones { get; set; } = new List<Habitacione>();

        public virtual ICollection<ImgHotele> ImgHoteles { get; set; } = new List<ImgHotele>();

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public virtual ICollection<Reseña> Reseñas { get; set; } = new List<Reseña>();
    }
}
