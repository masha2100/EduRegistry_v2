using System.Net;
using System.Net.Mail;

namespace EduRegistry.API.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config) => _config = config;

    public async Task SendNewCourseAsync(
        IEnumerable<string> emails, string title, string category, string instructor)
    {
        var smtp = _config.GetSection("Smtp");
        using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]!))
        {
            Credentials = new NetworkCredential(smtp["User"], smtp["Password"]),
            EnableSsl = true
        };

        foreach (var email in emails)
        {
            var msg = new MailMessage
            {
                From    = new MailAddress(smtp["User"]!, "EduRegistry"),
                Subject = $"Новий курс: {title}",
                Body    = $"З'явився новий курс!\n\n📚 {title}\n📂 {category}\n👨‍🏫 {instructor}\n\nУвійдіть щоб записатись.",
                IsBodyHtml = false
            };
            msg.To.Add(email);
            try { await client.SendMailAsync(msg); } catch { }
        }
    }
}