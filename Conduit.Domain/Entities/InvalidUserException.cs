using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidUserException(string message) : DomainException(message);