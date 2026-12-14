using HuperNewsletter.Ai.Providers.Abstractions;

namespace HuperNewsletter.Ai.Providers;

public class AzureStoragePromptProvider : IPromptProvider
{
    public Task<string> GetPromptAsync(string agentName)
    {
        throw new NotImplementedException();
    }
}