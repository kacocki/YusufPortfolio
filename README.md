# Yusuf Hacıoğlu — Portfolio Website

---

## Project Structure

```
YusufPortfolio/
├── Controllers/
│   └── HomeController.cs
├── Data/                          
│   ├── profile.json
│   ├── experiences.json
│   ├── projects.json
│   ├── skills.json
│   ├── achievements.json
│   └── certifications.json
├── Models/
│   ├── Profile.cs
│   ├── Experience.cs
│   ├── Project.cs
│   ├── Skill.cs
│   └── Achievement.cs
├── ViewModels/
│   └── HomeViewModel.cs
├── Services/
│   ├── IPortfolioService.cs
│   └── PortfolioService.cs
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/
│   │   ├── site.css
│   │   └── animations.css
│   ├── js/
│   │   └── site.js
│   └── images/               
│       ├── profile-placeholder.jpg
│       └── project-placeholder.jpg
├── Program.cs
├── appsettings.json
└── YusufPortfolio.csproj
```
---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 9 MVC |
| Language | C# 13 |
| Data | JSON files (no database) |
| DI | Built-in ASP.NET Core DI |
| Caching | Response Caching (300s) |
| Frontend | Vanilla CSS + JS (no build step) |
| Icons | Feather Icons (CDN) |
| Fonts | Inter, JetBrains Mono, Fraunces |
