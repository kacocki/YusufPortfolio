using YusufPortfolio.Models;
using YusufPortfolio.ViewModels;

namespace YusufPortfolio.Services;

public interface IPortfolioService
{
    Task<HomeViewModel> GetHomeViewModelAsync();
    Task<Profile> GetProfileAsync();
    Task<List<Experience>> GetExperiencesAsync();
    Task<List<Project>> GetProjectsAsync();
    Task<List<SkillCategory>> GetSkillCategoriesAsync();
    Task<List<Achievement>> GetAchievementsAsync();
    Task<List<Certification>> GetCertificationsAsync();
}
