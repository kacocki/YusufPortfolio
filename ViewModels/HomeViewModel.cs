using YusufPortfolio.Models;

namespace YusufPortfolio.ViewModels;

public class HomeViewModel
{
    public Profile Profile { get; set; } = new();
    public List<Experience> Experiences { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<SkillCategory> SkillCategories { get; set; } = new();
    public List<Achievement> Achievements { get; set; } = new();
    public List<Certification> Certifications { get; set; } = new();
    public List<Project> FeaturedProjects => Projects.Where(p => p.IsFeatured).ToList();
}
