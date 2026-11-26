using AiPortfolioAssistant.Api.Models.Portfolio;
using AiPortfolioAssistant.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiPortfolioAssistant.Api.Controllers;

public sealed class PortfolioController(
    PortfolioContentService contentService,
    IWebHostEnvironment environment) : Controller
{
    private static readonly string[] SectionOrder =
    [
        "overview",
        "problem",
        "approach",
        "technical_details",
        "evaluation",
        "results",
        "lessons"
    ];

    [HttpGet("/")]
    public IActionResult Index(string? lang)
    {
        return RedirectToAction(nameof(About), new
        {
            lang = PortfolioContentService.NormalizeLanguage(lang)
        });
    }

    [HttpGet("/o-mnie")]
    public async Task<IActionResult> About(
        CancellationToken cancellationToken,
        string? lang = "pl")
    {
        lang = PortfolioContentService.NormalizeLanguage(lang);

        var content = await contentService.LoadAsync(
            lang, cancellationToken);

        return View(new PortfolioPageModel(
            content,
            lang,
            "about",
            content.NameTitle));
    }

    [HttpGet("/projekty")]
    public async Task<IActionResult> Projects(
        CancellationToken cancellationToken,
        string? lang = "pl")
    {
        lang = PortfolioContentService.NormalizeLanguage(lang);

        var content = await contentService.LoadAsync(
            lang, cancellationToken);

        return View(new PortfolioPageModel(
            content,
            lang,
            "projects",
            $"{content.NameTitle} - {content.ProjectsPage.Title}"));
    }

    [HttpGet("/projekty/{slug}")]
    public async Task<IActionResult> ProjectDetail(
        string slug,
        CancellationToken cancellationToken,
        string? lang = "pl")
    {
        lang = PortfolioContentService.NormalizeLanguage(lang);

        var content = await contentService.LoadAsync(
            lang, cancellationToken);

        var page = content.ProjectsPage;

        var project = page.Projects.FirstOrDefault(
            item => item.Slug == slug);

        if (project is null)
        {
            return NotFound();
        }

        var sections = new List<ProjectSection>();

        foreach (var key in SectionOrder)
        {
            if (project.Details.TryGetValue(key, out var text)
                && !string.IsNullOrWhiteSpace(text))
            {
                sections.Add(new ProjectSection(
                    key,
                    page.DetailLabels[key],
                    text));
            }
        }

        return View(new PortfolioPageModel(
            content,
            lang,
            "projects",
            $"{project.Name} - {content.NameTitle}",
            project,
            sections));
    }

    [HttpGet("/kontakt")]
    public async Task<IActionResult> Contact(
        CancellationToken cancellationToken,
        string? lang = "pl")
    {
        lang = PortfolioContentService.NormalizeLanguage(lang);

        var content = await contentService.LoadAsync(
            lang, cancellationToken);

        return View(new PortfolioPageModel(
            content,
            lang,
            "contact",
            $"{content.NameTitle} - {content.Nav.Contact}"));
    }

    [HttpGet("/chat")]
    public async Task<IActionResult> Chat(
        CancellationToken cancellationToken,
        string? lang = "pl")
    {
        lang = PortfolioContentService.NormalizeLanguage(lang);

        var content = await contentService.LoadAsync(
            lang, cancellationToken);

        return View(new PortfolioPageModel(
            content,
            lang,
            "chat",
            $"AI Assistant | {content.NameTitle}"));
    }

    [HttpGet("/download_cv")]
    public IActionResult DownloadCv()
    {
        var filePath = Path.Combine(
            environment.WebRootPath,
            "static",
            "JAKUB_PERKOWSKI_AI_ML_CV.pdf");

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        return PhysicalFile(
            filePath,
            "application/pdf",
            "Jakub_Perkowski_CV.pdf");
    }
}