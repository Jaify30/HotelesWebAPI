using System;
using System.Collections.Generic;

namespace HotelesWebAPI.Models;

public partial class ImgHabitacione
{
    public int Id { get; set; }

    public int IdHabitacion { get; set; }

    public string? Url { get; set; }

    public virtual Habitacione IdHabitacionNavigation { get; set; } = null!;
}
