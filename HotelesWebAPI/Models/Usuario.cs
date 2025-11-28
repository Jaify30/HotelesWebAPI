using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelesWebAPI.Models
{
    public partial class Usuario
    {
        public int Id { get; set; }

        // 🔹 Nombre
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
        public string Nombre { get; set; } = null!;

        // 🔹 Apellido
        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(50, ErrorMessage = "El apellido no puede superar los 50 caracteres.")]
        public string Apellido { get; set; } = null!;

        // 🔹 Fecha de nacimiento
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateOnly? FechaNacimiento { get; set; }

        // 🔹 Correo electrónico
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
        public string Correo { get; set; } = null!;

        // 🔹 Contraseña
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Contraseña { get; set; } = null!;

        // 🔹 Teléfono
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Phone(ErrorMessage = "Debe ingresar un número de teléfono válido.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
        public string? Telefono { get; set; }

        // 🔹 Género
        [Required(ErrorMessage = "El género es obligatorio.")]
        [StringLength(20)]
        public string? Genero { get; set; }

        // 🔹 Nacionalidad
        [Required(ErrorMessage = "La nacionalidad es obligatoria.")]
        [StringLength(50)]
        public string? Nacionalidad { get; set; }

        // 🔹 DNI o Pasaporte
        [Required(ErrorMessage = "El DNI o pasaporte es obligatorio.")]
        [StringLength(30)]
        [Column("DNI_Pasaporte")]
        public string? DniPasaporte { get; set; }

        public bool? Estado { get; set; } = true;

        // 🔹 Relaciones
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
        public virtual ICollection<Reseña> Reseñas { get; set; } = new List<Reseña>();
    }
}
