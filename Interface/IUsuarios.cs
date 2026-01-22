using backend_sys.DTOs;
using backend_sys.Models;

namespace backend_sys.Interface
{
    public interface IUsuarios
    {
        Task<List<Usuario>> GetAllUsers();
        Task<PaginatedResultDTO<UserDTO>> GetPaginationUsers(paginationDTO obj);
        Task<Usuario> GetUsuarioById(int Id);
        Task<string> SetUsuario(UsuarioDTO obj);
        Task<string> UpdateUsuario(UsuarioDTO obj);
    }
}
