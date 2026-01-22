using backend_sys.DTOs;
using backend_sys.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_sys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILogin _loginService;
        public LoginController(ILogin _loginService)
        {
            this._loginService = _loginService;
        }
        [HttpPost("LoginUser")]
        public async Task<ActionResult> LoginUser(LoginDTO obj)
        {
            SystemLoginRespond result = await _loginService.LoginUser(obj);
            if (result.token != "")
            {
                return Ok(new { message = "Iniciando sesion...", token = result.token, expiracion = result.expiracion, name = result.name, isAdmin = result.IsAdmin});
            }
            else
            {
                return BadRequest(new { message = "Credenciales incorrectas" });
            }
        }
    }
}
