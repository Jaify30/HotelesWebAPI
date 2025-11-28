namespace HotelesWebAPI.Models
{
    public class ImagenUploadRequestHabitacion
    {
        public List<IFormFile> Archivos { get; set; } = new(); // <-- clave
        public int IdHabitacion { get; set; }
    }
}