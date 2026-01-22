

namespace backend_sys.DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        public string? Contraseña { get; set; }

        public string? Email { get; set; }

        public bool Estado { get; set; }
        public bool IsAdmin { get; set; }

    }
}
