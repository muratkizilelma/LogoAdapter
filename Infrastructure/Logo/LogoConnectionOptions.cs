namespace LogoAdapter.Api.Infrastructure.Logo;

public class LogoConnectionOptions
{
    public const string SectionName = "Logo";

    /// <summary>
    /// LOBJECTS.dll dosyasının tam yolu. Her sunucuda farklı olabilir.
    /// Örnek: "C:\Program Files (x86)\Logo\LOBJECTS.dll"
    /// </summary>
    public string? DllPath { get; set; }
    
    public int MaxComUsers { get; set; } = 1;
    public List<LogoUserConfig> Users { get; set; } = new();
    public int ConnectionTimeoutSeconds { get; set; } = 30;
}

public class LogoUserConfig
{
    public string Server { get; set; } = string.Empty;
    public string FirmNo { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
