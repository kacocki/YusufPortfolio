namespace YusufPortfolio.Models;

public class SkillCategory
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public List<SkillItem> Skills { get; set; } = new();
}

public class SkillItem
{
    public string Name { get; set; } = string.Empty;
    public int Proficiency { get; set; } // 0-100
    public string Level { get; set; } = string.Empty; // Expert, Advanced, Intermediate
}
