using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidCommentException(string message) : DomainException(message);