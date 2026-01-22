using System.Net;
using System.Net.Mail;

namespace backend_sys.Service
{
    public interface IServiceEmail
    {
        Task SentEmail(string EmailReceptor, string tema, string cuerpo);
    }
    public class ServiceEmail : IServiceEmail
    {
        private readonly IConfiguration configuration;
        public ServiceEmail(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async Task SentEmail(string EmailReceptor, string tema, string cuerpo)
        {
            var EmailEmisor = configuration.GetValue<string>("CONFIGURATION_EMAIL:EMAIL");
            var passwor = configuration.GetValue<string>("CONFIGURATION_EMAIL:PASSWORD");
            var host = configuration.GetValue<string>("CONFIGURATION_EMAIL:HOST");
            var port = configuration.GetValue<int>("CONFIGURATION_EMAIL:PORT");

            var smtpCliente = new SmtpClient(host, port);
            smtpCliente.EnableSsl = true;
            smtpCliente.UseDefaultCredentials = false;

            smtpCliente.Credentials = new NetworkCredential(EmailEmisor,passwor);
            var mensaje = new MailMessage(EmailEmisor!,EmailReceptor,tema,cuerpo);
            await smtpCliente.SendMailAsync(mensaje);
        }
    }
}
