using Microsoft.Extensions.DependencyInjection;
using HuperNewsletter.Core.Repositories.Abstractions;
using HuperNewsletter.Core.Services.Abstractions;
using HuperNewsletter.Infra.Repositories;
using HuperNewsletter.Infra.Services;

namespace HuperNewsletter.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<INewsletterService, NewsletterService>();
        services.AddScoped<IEmailService, EmailService>();
        
        return services;
    } 
    
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ISubscriberRepository, SubscriberRepository>();
        
        return services;
    } 
}