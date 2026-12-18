using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidTagException(string message) : DomainException(message);