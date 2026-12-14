using HuperNewsletter.Core.Models;

namespace HuperNewsletter.Core.Repositories.Abstractions;

public interface IArticleRepository
{
    Task<IEnumerable<Article>> GetFromLastWeekAsync(CancellationToken cancellationToken);
}