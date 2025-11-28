using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelesWebAPI.Models
{
    public class HotelCuenta
    {
        public int Id { get; set; }

        [Required]
        public int IdHotel { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreUsuario { get; set; } = null!;

        [Required]
        public byte[] ContrasenaHash { get; set; } = null!;


        public byte[] ContrasenaSalt { get; set; } = null!;

        // 🔗 Navegación al hotel
        [ForeignKey("IdHotel")]
        public virtual Hotele Hotel { get; set; } = null!;
    }
}
