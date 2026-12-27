using Sanad.Application.Common;
using Sanad.Application.DTOs;

namespace Sanad.Application.Interfaces;

public interface IContactService
{
    Task<Result> SubmitContactRequestAsync(ContactUsDto dto, CancellationToken ct = default);
}
