using System.ComponentModel.DataAnnotations;

namespace HotelesWebAPI.Models
{
    public class Reseña
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required, StringLength(500)]
        public string Descripcion { get; set; } = null!;

        [Required, Range(1, 5)]
        public int Estrellas { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdHotel { get; set; }

        [Required]
        public int IdReserva { get; set; }

        public virtual Usuario IdClienteNavigation { get; set; } = null!;
        public virtual Hotele IdHotelNavigation { get; set; } = null!;
        public virtual Reserva IdReservaNavigation { get; set; } = null!;
    }
}
