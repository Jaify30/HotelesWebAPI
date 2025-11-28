using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HotelesWebAPI.Models;

public partial class ImgHotele
{
    public int Id { get; set; }

    public int IdHotel { get; set; }

    public string? Url { get; set; }

    [JsonIgnore]
    public virtual Hotele IdHotelNavigation { get; set; } = null!;
    
}
