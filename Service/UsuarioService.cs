using backend_sys.DTOs;
using backend_sys.Interface;
using backend_sys.Models;
using backend_sys.Segurity;
using Microsoft.EntityFrameworkCore;

namespace backend_sys.Service
{
    public class UsuarioService : IUsuarios
    {
        private readonly TempSysContext _context;
        private readonly Sensure _segurity;

        public UsuarioService(TempSysContext _context, Sensure _segurity)
        {
            this._context = _context;
            this._segurity = _segurity;
        }

        public async Task<List<Usuario>> GetAllUsers()
        {
            var ListUsuarios = await _context.Usuarios.ToListAsync();
            return ListUsuarios;
        }

        public async Task<PaginatedResultDTO<UserDTO>> GetPaginationUsers(paginationDTO obj)
        {
            if (obj.page <= 0 || obj.pageSize <= 0)
                return null;

            var query = _context.Usuarios
                .OrderBy(u => u.Id); // SIEMPRE ordena

            var totalItems = await query.CountAsync();

            var users = await query
                .Skip((obj.page - 1) * obj.pageSize)
                .Take(obj.pageSize)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    Estado = u.Estado,
                    IsAdmin = u.IsAdmin ?? false
                })
                .ToListAsync();

            var result = new PaginatedResultDTO<UserDTO>
            {
                Page = obj.page,
                PageSize = obj.pageSize,
                TotalItems = totalItems,
                Items = users
            };

            return result;
        }

        public async Task<Usuario> GetUsuarioById(int Id)
        {
            var usuario = await _context.Usuarios.FindAsync(Id);

            return usuario;
        }

        public async Task<string> SetUsuario(UsuarioDTO obj)
        {
            try
            {
                var setUsuario = new Usuario
                {
                    Id = obj.Id,
                    Nombre = obj.Nombre,
                    Contraseña = _segurity.EncriptarClave(obj.Contraseña),
                    Email = obj.Email,
                    Estado = obj.Estado,
                    IsAdmin = obj.IsAdmin
                };

                _context.Usuarios.Add(setUsuario);
                await _context.SaveChangesAsync();

                return "Ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<string> UpdateUsuario(UsuarioDTO obj)
        {
            try
            {
                Usuario UsuarioEncontrado = await _context.Usuarios.FindAsync(obj.Id);

                if (UsuarioEncontrado == null)
                {
                    return "El usuario no existe";
                }

                if(!string.IsNullOrEmpty(obj.Nombre) && obj.Nombre != UsuarioEncontrado.Nombre)
                     UsuarioEncontrado.Nombre = obj.Nombre;

                if(!string.IsNullOrEmpty(obj.Contraseña))
                    UsuarioEncontrado.Contraseña = _segurity.EncriptarClave(obj.Contraseña);
                
                if(!string.IsNullOrEmpty(obj.Email) && obj.Nombre != UsuarioEncontrado.Email)
                    UsuarioEncontrado.Email = obj.Email;

                if (obj.Estado != UsuarioEncontrado.Estado)
                    UsuarioEncontrado.Estado = obj.Estado;

                if (obj.IsAdmin != UsuarioEncontrado.IsAdmin)
                    UsuarioEncontrado.IsAdmin = obj.IsAdmin;

                _context.Usuarios.Update(UsuarioEncontrado);
                await _context.SaveChangesAsync();

                return "Ok";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
//interrupcion LN 38