namespace Sanad.Domain.Interfaces.Services;

public interface ICurrentUserService
{
    Guid? GetCurrentUserId();
    bool IsAuthenticated { get; }
}
