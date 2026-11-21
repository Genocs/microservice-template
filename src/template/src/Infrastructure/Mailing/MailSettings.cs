namespace Genocs.Microservice.Template.Infrastructure.Mailing;

public class MailSettings
{
    public required string Host { get; init; }
    public required string From { get; init; }
    public int Port { get; set; } = 587;
    public required string UserName { get; init; }
    public required string Password { get;  init; }
    public string? DisplayName { get; set; }
}