namespace wirachain_backend.Shared.Settings;

public class EmailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
    // Base URL of the web application, used to build the password reset link.
    public string FrontendUrl { get; set; } = "http://localhost:5173";
}
