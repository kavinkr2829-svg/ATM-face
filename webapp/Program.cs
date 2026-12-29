using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
// At most 5 send attempts a minute, for all visitors together
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("send", _ => RateLimitPartition.GetFixedWindowLimiter("all",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRateLimiter();

app.MapPost("/api/send", async (MailForm form, IConfiguration config, ILogger<Program> log) =>
{
    var user = config["SMTP_USER"];
    var password = config["SMTP_APP_PASSWORD"];
    var code = config["SEND_CODE"];
    if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(code))
        return Results.Json(new { message = "Email is not set up on the server yet." }, statusCode: 503);

    if (!CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(form.Code ?? "")),
            SHA256.HashData(Encoding.UTF8.GetBytes(code))))
        return Results.Json(new { message = "Wrong access code." }, statusCode: 401);

    if (!MailAddress.TryCreate(form.To, out var to))
        return Results.BadRequest(new { message = "Enter one valid email address." });

    try
    {
        using var mail = new MailMessage(new MailAddress(user), to)
        {
            Subject = (form.Subject ?? "").ReplaceLineEndings(" "),
            Body = form.Body ?? ""
        };
        using var smtp = new SmtpClient("smtp.gmail.com", 587) { EnableSsl = true, Credentials = new NetworkCredential(user, password) };
        await smtp.SendMailAsync(mail);
        return Results.Ok(new { message = "Sent." });
    }
    catch (Exception ex)
    {
        log.LogError(ex, "Sending failed");
        return Results.Json(new { message = "Sending failed. Check the Gmail address and app password." }, statusCode: 502);
    }
}).RequireRateLimiting("send");

app.Run();

record MailForm(string? To, string? Subject, string? Body, string? Code);
