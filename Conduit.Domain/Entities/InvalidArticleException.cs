using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidArticleException(string message) : DomainException(message);