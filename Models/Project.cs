namespace YusufPortfolio.Models;

public class Project
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string BusinessProblem { get; set; } = string.Empty;
    public string Solution { get; set; } = string.Empty;
    public string Impact { get; set; } = string.Empty;
    public List<string> Technologies { get; set; } = new();
    public List<string> KeyContributions { get; set; } = new();
    public string ImagePath { get; set; } = "/images/project-placeholder.jpg";
    public bool IsFeatured { get; set; }
    public string Duration { get; set; } = string.Empty;
}
