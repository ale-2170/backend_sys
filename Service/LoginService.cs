using backend_sys.DTOs;
using backend_sys.Interface;
using backend_sys.Models;
using backend_sys.Segurity;
using Microsoft.EntityFrameworkCore;

namespace backend_sys.Service
{
    public class LoginService : ILogin
    {
        private TempSysContext _context;
        private Sensure _segurity;

        public LoginService(TempSysContext _context, Sensure _segurity)
        {
            this._context = _context;
            this._segurity = _segurity;
        }
        public async Task<SystemLoginRespond> LoginUser(LoginDTO obj)
        {
            var usuarioEncontrado = await _context.Usuarios.FirstOrDefaultAsync(u =>
            u.Email == obj.Email && u.Contraseña == _segurity.EncriptarClave(obj.clave));

            if (usuarioEncontrado != null)
            {
                var token = _segurity.GenerateJwtToken(usuarioEncontrado);

                SystemLoginRespond respond = new SystemLoginRespond
                {
                    token = token,
                    expiracion = DateTime.UtcNow.AddHours(8),
                    name = usuarioEncontrado.Nombre,
                    IsAdmin = usuarioEncontrado.IsAdmin
                };

                return respond ;
            }
            else
            {
                SystemLoginRespond respond = new SystemLoginRespond
                {
                    token = "",
                    expiracion = DateTime.UtcNow.AddHours(8)
                };

                return respond;
            }
        }
    }
}

