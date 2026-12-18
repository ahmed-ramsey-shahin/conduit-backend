using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidFollowException(string message) : DomainException(message);