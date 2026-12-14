using Microsoft.Extensions.DependencyInjection;
using HuperNewsletter.Ai.Agents;
using HuperNewsletter.Ai.Providers;
using HuperNewsletter.Ai.Providers.Abstractions;
using HuperNewsletter.Core.Agents.Abstractions;
using HuperNewsletter.Core.Enums;
using HuperNewsletter.Core.Models;

namespace HuperNewsletter.Ai;

public static class DependencyInjection
{
    public static IServiceCollection AddAgents(this IServiceCollection services)
    {
        services.AddKeyedTransient<IAgent<IEnumerable<Article>, string>, TitleGeneratorAgent>(AgentType.TitleGenerator);
        services.AddKeyedTransient<IAgent<IEnumerable<Article>, string>, NewsletterGeneratorAgent>(AgentType.NewsletterGenerator);
        services.AddKeyedTransient<IPromptProvider, FilePromptProvider>(PromptProvider.File);

        return services;
    }
}