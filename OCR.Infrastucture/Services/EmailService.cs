using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace OCR.Infrastucture.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task<bool> SendInvitationEmailAsync(string to, string userName, string invitationLink);
        Task<bool> SendPasswordResetEmailAsync(string to, string userName, string resetLink);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _senderEmail;
        private readonly string _senderName;
        private readonly bool _useSsl;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            // Obtener configuración de correo electrónico
            var emailConfig = _configuration.GetSection("EmailSettings");
            _smtpServer = emailConfig["SmtpServer"];
            _smtpPort = int.Parse(emailConfig["SmtpPort"] ?? "587");
            _smtpUsername = emailConfig["SmtpUsername"];
            _smtpPassword = emailConfig["SmtpPassword"];
            _senderEmail = emailConfig["SenderEmail"];
            _senderName = emailConfig["SenderName"];
            _useSsl = bool.Parse(emailConfig["UseSsl"] ?? "true");
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                // Verificar si el servicio de correo está configurado
                if (string.IsNullOrEmpty(_smtpServer) || string.IsNullOrEmpty(_smtpUsername))
                {
                    _logger.LogWarning("El servicio de correo no está configurado correctamente. Email no enviado.");
                    return false;
                }

                // Crear mensaje de correo
                var message = new MailMessage
                {
                    From = new MailAddress(_senderEmail, _senderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };
                message.To.Add(new MailAddress(to));

                // Configurar cliente SMTP
                var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
                    EnableSsl = _useSsl
                };

                // Enviar correo
                await client.SendMailAsync(message);
                _logger.LogInformation($"Correo enviado exitosamente a {to}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar correo a {to}");
                return false;
            }
        }

        public async Task<bool> SendInvitationEmailAsync(string to, string userName, string invitationLink)
        {
            string subject = "Invitación a OCR";
            string body = $@"
                <html>
                <body>
                    <h2>¡Bienvenido/a a OCR!</h2>
                    <p>Hola {userName},</p>
                    <p>Has sido invitado/a a unirte a nuestra plataforma de OCR.</p>
                    <p>Por favor, completa tu registro haciendo clic en el siguiente enlace:</p>
                    <p><a href='{invitationLink}'>Completar registro</a></p>
                    <p>Este enlace caducará en 24 horas.</p>
                    <p>Si no solicitaste esta invitación, puedes ignorar este correo.</p>
                    <p>Saludos,<br>El equipo de OCR</p>
                </body>
                </html>";

            return await SendEmailAsync(to, subject, body, true);
        }

        public async Task<bool> SendPasswordResetEmailAsync(string to, string userName, string resetLink)
        {
            string subject = "Restablecimiento de contraseña en OCR";
            string body = $@"
                <html>
                <body>
                    <h2>Restablecimiento de contraseña</h2>
                    <p>Hola {userName},</p>
                    <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>
                    <p>Por favor, haz clic en el siguiente enlace para crear una nueva contraseña:</p>
                    <p><a href='{resetLink}'>Restablecer mi contraseña</a></p>
                    <p>Este enlace caducará en 1 hora.</p>
                    <p>Si no solicitaste el cambio de contraseña, puedes ignorar este correo.</p>
                    <p>Saludos,<br>El equipo de OCR</p>
                </body>
                </html>";

            return await SendEmailAsync(to, subject, body, true);
        }
    }
} 