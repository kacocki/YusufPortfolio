using System.Text.Json;
using YusufPortfolio.Models;
using YusufPortfolio.ViewModels;

namespace YusufPortfolio.Services;

public class PortfolioService : IPortfolioService
{
    private readonly string _dataPath;
    private readonly JsonSerializerOptions _jsonOptions;

    public PortfolioService(IWebHostEnvironment env)
    {
        _dataPath = Path.Combine(env.ContentRootPath, "Data");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };
    }

    private async Task<T> ReadJsonAsync<T>(string filename) where T : new()
    {
        var path = Path.Combine(_dataPath, filename);
        if (!File.Exists(path)) return new T();
        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<T>(json, _jsonOptions) ?? new T();
    }

    public async Task<Profile> GetProfileAsync() =>
        await ReadJsonAsync<Profile>("profile.json");

    public async Task<List<Experience>> GetExperiencesAsync() =>
        await ReadJsonAsync<List<Experience>>("experiences.json");

    public async Task<List<Project>> GetProjectsAsync() =>
        await ReadJsonAsync<List<Project>>("projects.json");

    public async Task<List<SkillCategory>> GetSkillCategoriesAsync() =>
        await ReadJsonAsync<List<SkillCategory>>("skills.json");

    public async Task<List<Achievement>> GetAchievementsAsync() =>
        await ReadJsonAsync<List<Achievement>>("achievements.json");

    public async Task<List<Certification>> GetCertificationsAsync() =>
        await ReadJsonAsync<List<Certification>>("certifications.json");

    public async Task<HomeViewModel> GetHomeViewModelAsync()
    {
        var tasks = await Task.WhenAll(
            GetProfileAsync().ContinueWith(t => (object)t.Result),
            GetExperiencesAsync().ContinueWith(t => (object)t.Result),
            GetProjectsAsync().ContinueWith(t => (object)t.Result),
            GetSkillCategoriesAsync().ContinueWith(t => (object)t.Result),
            GetAchievementsAsync().ContinueWith(t => (object)t.Result),
            GetCertificationsAsync().ContinueWith(t => (object)t.Result)
        );

        return new HomeViewModel
        {
            Profile = (Profile)tasks[0],
            Experiences = (List<Experience>)tasks[1],
            Projects = (List<Project>)tasks[2],
            SkillCategories = (List<SkillCategory>)tasks[3],
            Achievements = (List<Achievement>)tasks[4],
            Certifications = (List<Certification>)tasks[5]
        };
    }
}
