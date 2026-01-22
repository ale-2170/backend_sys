using backend_sys.DTOs;
using backend_sys.Interface;
using backend_sys.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_sys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarios _IUsuarios;

        public UsuarioController(IUsuarios _IUsuarios)
        {
            this._IUsuarios = _IUsuarios;
        }

        [HttpGet("GetAllUsers")]
        public async Task<List<Usuario>> GetAllUsers() =>
            await _IUsuarios.GetAllUsers();

        [HttpGet("GetUserbyId")]
        public async Task<Usuario> GetUserbyId(int id) =>
            await _IUsuarios.GetUsuarioById(id);

        [HttpPost("GetPaginationUsers")]
        public async Task<PaginatedResultDTO<UserDTO>> GetPaginationUsers(paginationDTO obj)
            => await _IUsuarios.GetPaginationUsers(obj);

        [HttpPost("SetUsuario")]
        public async Task<ActionResult> SetUsuario(UsuarioDTO obj)
        {
            string result = await _IUsuarios.SetUsuario(obj);

            if(result == "Ok")
                return Ok(new {message = "Usuario registrado"});
            else
                return BadRequest(new {message = result });
        }

        [HttpPost("UpdateUsuario")]
        public async Task<ActionResult> UpdateUsuario(UsuarioDTO obj)
        {
            string result = await _IUsuarios.UpdateUsuario(obj);

            if (result == "Ok")
                return Ok(new { message = "Usuario actualizado" });
            else
                return BadRequest(new { message = result });
        }
    }
}
