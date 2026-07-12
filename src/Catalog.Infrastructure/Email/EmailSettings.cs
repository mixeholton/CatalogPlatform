namespace Catalog.Infrastructure.Email;

public sealed class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>"Smtp" or "Log". Default "Log" — writes the email to logs (great for dev).</summary>
    public string Provider { get; set; } = "Log";

    public string FromAddress { get; set; } = "no-reply@catalog.local";
    public string FromName { get; set; } = "Catalog Platform";

    public SmtpOptions Smtp { get; set; } = new();
}

public sealed class SmtpOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string? Username { get; set; }
    public string? Password { get; set; }
}
