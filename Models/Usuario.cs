using System;
using System.Collections.Generic;

namespace backend_sys.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Contraseña { get; set; }

    public string? Email { get; set; }

    public bool Estado { get; set; }

    public bool? IsAdmin { get; set; }
}
