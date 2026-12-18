using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace PrimeVideo.Services;

/// <summary>
/// Implementación de IEmailSender para confirmación de correo.
/// Si no hay SMTP configurado, registra un aviso y no bloquea el registro.
/// Configuración: Email:SmtpHost, Email:SmtpPort, Email:Username, Email:Password,
/// Email:FromName (user-secrets); también acepta las claves Smt:* anteriores.
/// </summary>
public sealed class SmtpEmailSender : IEmailSender<IdentityUser>, IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
        => SendCoreAsync(email, subject, htmlMessage);

    public Task SendEmailAsync(IdentityUser user, string subject, string htmlMessage)
        => SendCoreAsync(user.Email ?? string.Empty, subject, htmlMessage);

    public Task SendConfirmationLinkAsync(IdentityUser user, string email, string confirmationLink)
        => SendCoreAsync(email, "Confirma tu cuenta de PrimeVideo",
            $"<p>Confirma tu cuenta haciendo clic <a href=\"{confirmationLink}\">aquí</a>.</p>");

    public Task SendPasswordResetLinkAsync(IdentityUser user, string email, string resetLink)
        => SendCoreAsync(email, "Restablece tu contraseña de PrimeVideo",
            $"<p>Restablece tu contraseña haciendo clic <a href=\"{resetLink}\">aquí</a>.</p>");

    public Task SendPasswordResetCodeAsync(IdentityUser user, string email, string resetCode)
        => SendCoreAsync(email, "Código de restablecimiento de PrimeVideo",
            $"<p>Tu código de restablecimiento es: <strong>{resetCode}</strong></p>");

    private async Task SendCoreAsync(string email, string subject, string htmlMessage)
    {
        var host = _configuration["Email:SmtpHost"] ?? _configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(email))
        {
            _logger.LogWarning("SMTP no configurado: no se envió correo a {Email}.", email);
            return;
        }

        var portValue = _configuration["Email:SmtpPort"] ?? _configuration["Smtp:Port"];
        var port = int.TryParse(portValue, out var p) ? p : 587;
        var user = _configuration["Email:Username"] ?? _configuration["Smtp:User"];
        var password = _configuration["Email:Password"] ?? _configuration["Smtp:Password"];
        var fromName = _configuration["Email:FromName"] ?? _configuration["Smtp:From"] ?? "PrimeVideo";
        var fromAddress = user ?? _configuration["Smtp:From"] ?? "no-reply@primevideo.local";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(user, password)
        };
        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };
        message.To.Add(email);
        try
        {
            await client.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            // Un fallo SMTP no debe impedir el registro ni el login de la aplicación.
            _logger.LogWarning(ex, "No se pudo enviar correo a {Email}: {Message}", email, ex.Message);
        }
    }
}
