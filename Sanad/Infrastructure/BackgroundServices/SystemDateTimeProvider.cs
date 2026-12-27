using Sanad.Domain.Interfaces.Services;

namespace Sanad.Infrastructure.BackgroundServices;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
