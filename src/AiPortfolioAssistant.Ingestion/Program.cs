using System.Reflection;
using AiPortfolioAssistant.Application.Abstractions.AI;
using AiPortfolioAssistant.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

if (args.Length != 1 || args[0] != "embedding-smoke")
{
    Console.WriteLine(
        "Usage: dotnet run -- embedding-smoke");

    return;
}

var root = Directory.GetCurrentDirectory();

var settingsPath = Path.Combine(
    root,
    "src",
    "AiPortfolioAssistant.Api",
    "appsettings.json");

if (!File.Exists(settingsPath))
{
    throw new FileNotFoundException(
        "Run this command from the solution root.",
        settingsPath);
}

var builder = Host.CreateApplicationBuilder(
    Array.Empty<string>());

builder.Configuration.AddJsonFile(
    settingsPath,
    optional: false,
    reloadOnChange: false);

builder.Configuration.AddUserSecrets(
    Assembly.GetExecutingAssembly(),
    optional: false);

builder.Configuration.AddEnvironmentVariables();

builder.Services.AddInfrastructure(
    builder.Configuration);

using var host = builder.Build();

var embeddingService = host.Services
    .GetRequiredService<IEmbeddingService>();

Console.WriteLine("Generating test embedding...");

var embedding = await embeddingService.GenerateEmbeddingAsync(
    "I am a .NET developer experienced in ASP.NET Core.");

Console.WriteLine($"Dimensions: {embedding.Length}");
Console.WriteLine(
    $"First values: {string.Join(", ", embedding.Take(3))}");

Console.WriteLine("Embedding generated successfully.");