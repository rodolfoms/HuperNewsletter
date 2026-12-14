using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using HuperNewsletter.Ai.Providers.Abstractions;
using HuperNewsletter.Core;
using HuperNewsletter.Core.Agents.Abstractions;
using HuperNewsletter.Core.Enums;
using HuperNewsletter.Core.Models;
using OllamaSharp;

namespace HuperNewsletter.Ai.Agents;

public class TitleGeneratorAgent(
    ILogger<TitleGeneratorAgent> logger,
    [FromKeyedServices(PromptProvider.File)]
    IPromptProvider promptProvider)
    : IAgent<IEnumerable<Article>, string>
{
    private const string Name = "TitleGeneratorAgent";
    private const string Prompt = "Gere um título para a newsletter semanal com base neste JSON: ";
    private const float Temperature = 0.7f;

    private const string ollamaUrl = "http://localhost:11434";
    private const string model = "gemma4:e4b";

    public async Task<string> RunAsync(
        IEnumerable<Article> data,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("• Gerando o título da newsletter...");

        var handler = new HttpClientHandler();
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(ollamaUrl),
            Timeout = TimeSpan.FromMinutes(3)
        };

        var client = new OllamaApiClient(httpClient);

        var instructions = await promptProvider.GetPromptAsync(Name);

        var agent = client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "CodeReviewerAgent",
            Description = "Agente especialista em revisão de código C# e .NET",
            ChatOptions = new ChatOptions
            {
                ModelId = model,
                Temperature = Temperature,
                Instructions = instructions
            }
        });

        var prompt = $"{Prompt} {JsonSerializer.Serialize(data)}";
        var response = await agent.RunAsync<string>(prompt, cancellationToken: cancellationToken);

        logger.LogInformation("• Título gerado: {Title}", response.Result);

        return response.Result;
    }
}