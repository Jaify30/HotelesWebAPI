namespace HotelesWebAPI.Models
{
    public class ImagenUploadRequestHotel
    {
        public List<IFormFile> Archivos { get; set; } = new(); // <-- clave
        public int IdHotel { get; set; }
    }
}