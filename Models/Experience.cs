namespace YusufPortfolio.Models;

public class Experience
{
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
    public string Summary { get; set; } = string.Empty;
    public List<string> Achievements { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
    public string CompanyType { get; set; } = string.Empty;
}
