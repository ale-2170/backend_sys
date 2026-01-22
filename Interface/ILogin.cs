using backend_sys.DTOs;

namespace backend_sys.Interface
{
    public interface ILogin
    {
        Task<SystemLoginRespond> LoginUser(LoginDTO obj);

    }
}
