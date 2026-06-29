namespace YusufPortfolio.Models;

public class Profile
{
    public string FullName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string AboutShort { get; set; } = string.Empty;
    public string AboutLong { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string LinkedIn { get; set; } = string.Empty;
    public string GitHub { get; set; } = string.Empty;
    public string ProfileImage { get; set; } = "/images/profile-placeholder.jpg";
    public List<string> KeyValues { get; set; } = new();
}
