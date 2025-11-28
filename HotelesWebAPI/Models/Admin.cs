using System;
using System.Collections.Generic;

namespace HotelesWebAPI.Models;

public partial class Admin
{
    public int Id { get; set; }

    public string Usuario { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }
}
