namespace AuthSystem.Application.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "AuthSystem";
    public string Audience { get; set; } = "AuthSystemAudience";
    public string Key { get; set; } = "REPLACE_WITH_A_LONG_RANDOM_SECRET";
    public int ExpirationMinutes { get; set; } = 60;
}
