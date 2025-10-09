using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GestaoControleBragancell.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Este é um ESPAÇO RESERVADO.
            // Em produção, você usaria um serviço real como SendGrid, Mailgun, ou SMTP.
            // Por agora, apenas registra no log que um email seria enviado.
            _logger.LogInformation($"Simulando Envio de E-mail (DEV): Para: {email}, Assunto: {subject}");
            _logger.LogInformation($"Mensagem HTML: {htmlMessage}");

            return Task.CompletedTask;
        }
    }
}