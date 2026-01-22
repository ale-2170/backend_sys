using backend_sys.Service;
using Microsoft.AspNetCore.Mvc;

namespace backend_sys.Controllers
{
    [Route("api/sentEmail")]
    [ApiController]
    public class EmailController: ControllerBase
    {
        private readonly IServiceEmail serviceEmail;

        public EmailController(IServiceEmail serviceEmail)
        {
            this.serviceEmail = serviceEmail;
        }

        [HttpPost]
        public async Task<ActionResult> Sent(string email,string tema,string cuerpo)
        {
            await serviceEmail.SentEmail(email,tema,cuerpo);
            return Ok();
        }
    }
}
