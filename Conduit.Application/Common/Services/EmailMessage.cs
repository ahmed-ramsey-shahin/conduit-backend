namespace Conduit.Application.Common.Services;

public sealed record EmailMessage(
    string ToEmail,
    string ToName,
    string Subject,
    string Body
);