using HuperNewsletter.Core.Models;

namespace HuperNewsletter.Core.Repositories.Abstractions;

public interface ISubscriberRepository
{
    Task<IEnumerable<Subscriber>> GetAllAsync(CancellationToken cancellationToken);
}