namespace YusufPortfolio.Models;

public class Achievement
{
    public string Metric { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class Certification
{
    public string Name { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string CredentialUrl { get; set; } = string.Empty;
    public bool IsPending { get; set; }
    public string BadgeImage { get; set; } = string.Empty;
}
