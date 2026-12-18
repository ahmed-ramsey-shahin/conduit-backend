using Conduit.Domain.Common;

namespace Conduit.Domain.Entities;

public class InvalidUserFavoriteException(string message) : DomainException(message);