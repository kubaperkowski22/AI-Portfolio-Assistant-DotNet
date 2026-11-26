namespace AiPortfolioAssistant.Api.Models.Portfolio;

public sealed record PortfolioContent(
    string NameTitle,
    NavigationContent Nav,
    AboutContent About,
    string CvButton,
    ContactContent ContactPage,
    ProjectsContent ProjectsPage);

public sealed record NavigationContent(
    string ToggleAll,
    string About,
    string Projects,
    string Contact);

public sealed record AboutContent(
    string Title,
    string BasicInfoTitle,
    string BasicInfoDesc,
    string ExperienceTitle,
    ExperienceContent[] Experience,
    string ProjectsTitle,
    DescriptionContent[] Projects,
    string EducationTitle,
    DescriptionContent[] Education,
    string SkillsTitle,
    string[] SkillsList,
    string LanguagesTitle,
    string[] LanguagesList);

public sealed record ExperienceContent(
    string Company,
    string Dates,
    string[] Tasks);

public sealed record DescriptionContent(
    string Name,
    string Description);

public sealed record ContactContent(
    string Name,
    string Location,
    string Email,
    string Phone,
    string LinkedinUrl,
    string LinkedinText);

public sealed record ProjectsContent(
    string Title,
    string Subtitle,
    ProjectLabels Labels,
    Dictionary<string, string> StatusLabels,
    Dictionary<string, string> TypeLabels,
    ProjectContent[] Projects,
    string BackToProjects,
    Dictionary<string, string> DetailLabels);

public sealed record ProjectLabels(
    string Featured,
    string ViewDetails,
    string Github,
    string Technologies,
    string Highlights);

public sealed record ProjectContent(
    string Slug,
    string Name,
    string Type,
    string Status,
    bool Featured,
    string Summary,
    string[] Technologies,
    string[] Highlights,
    string? GithubUrl,
    string? LiveUrl,
    Dictionary<string, string?> Details);