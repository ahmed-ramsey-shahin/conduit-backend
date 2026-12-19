using Conduit.Application.Common.Results;

namespace Conduit.Application.Common.Services;

public interface IEmailService
{
    Task<IResult> SendEmailAsync(EmailMessage message, CancellationToken cancellationToken=default);
}