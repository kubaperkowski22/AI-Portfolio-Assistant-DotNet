namespace AiPortfolioAssistant.Api.Models.Portfolio;

public sealed record PortfolioPageModel(
    PortfolioContent Content,
    string Language,
    string ActivePage,
    string Title,
    ProjectContent? Project = null,
    IReadOnlyList<ProjectSection>? Sections = null)
{
    public string MainClass =>
        ActivePage == "projects"
            ? "projects-layout"
            : string.Empty;
}

public sealed record ProjectSection(
    string Id,
    string Title,
    string Text);