using System.Text.RegularExpressions;

namespace Conduit.Domain.Entities;

public sealed partial class UserEntity: IEquatable<UserEntity>
{
    public Guid Id { get; }
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string? ImagePath { get; private set; }
    public string? Bio { get; private set; }
    public const int BioMaxLength = 500;
    public const int ImageMaxLength = 2048;
    [GeneratedRegex("^[A-Za-z0-9_]{3,25}$")]
    private static partial Regex UsernameRegex { get; }
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex { get; }

    private UserEntity() {}
    
    private UserEntity(Guid id, string username, string email, string passwordHash, string? imagePath, string? bio)
    {
        if (id == Guid.Empty)
        {
            throw new InvalidUserException("Invalid user id");
        }

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidUserException("Invalid user name");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidUserException("Invalid email address");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new InvalidUserException("Invalid passwordHash");
        }

        if (string.IsNullOrWhiteSpace(bio))
        {
            bio = null;
        }
        else if (bio.Trim().Length > BioMaxLength)
        {
            throw new InvalidUserException($"Bio must not be longer than {BioMaxLength} characters");
        }

        username = username.Trim().ToLowerInvariant();
        email = email.Trim().ToLowerInvariant();

        if (!UsernameRegex.IsMatch(username))
        {
            throw new InvalidUserException("Invalid username");
        }

        if (!EmailRegex.IsMatch(email))
        {
            throw new InvalidUserException("Invalid email address");
        }

        Id = id;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        ImagePath = NormalizeImage(imagePath);
        Bio = bio?.Trim();
    }

    public static UserEntity Create(Guid id, string username, string email, string passwordHash, string? imagePath,
        string? bio)
    {
        return new UserEntity(id, username,  email, passwordHash, imagePath, bio);
    }

    public static UserEntity Create(Guid id, string username, string email, string passwordHash)
    {
        return new UserEntity(id, username, email, passwordHash, null, null);
    }

    public void UpdateUser(string? username, string? email, string? passwordHash, string? imagePath, string? bio)
    {
        if (!string.IsNullOrWhiteSpace(username))
        {
            username = username.Trim().ToLowerInvariant();

            if (!UsernameRegex.IsMatch(username))
            {
                throw new InvalidUserException("Invalid username");
            }

            Username = username;
        }

        if (!string.IsNullOrWhiteSpace(passwordHash))
        {
            PasswordHash = passwordHash;
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            email = email.Trim().ToLowerInvariant();

            if (!EmailRegex.IsMatch(email))
            {
                throw new InvalidUserException("Invalid email");
            }

            Email = email;
        }

        if (!string.IsNullOrWhiteSpace(imagePath))
        {
            imagePath = NormalizeImage(imagePath);
        }

        ImagePath = imagePath;

        if (string.IsNullOrWhiteSpace(bio)) bio = null;
        if (bio?.Trim().Length > BioMaxLength)
        {
            throw new InvalidUserException($"Bio must not be longer than {BioMaxLength} characters");
        }
        Bio = bio?.Trim();
    }

    private static string? NormalizeImage(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return null;
        }

        imagePath = imagePath.Trim();

        if (imagePath.Length > ImageMaxLength)
        {
            throw new InvalidUserException($"Image must not be longer than {ImageMaxLength} characters");
        }

        if (!Uri.TryCreate(imagePath, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidUserException("Image must be a valid http or https URL");
        }

        return imagePath;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj) || obj is UserEntity other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
    
    public bool Equals(UserEntity? other)
    {
        if (other is null) return false;
        return ReferenceEquals(this, other) || Id.Equals(other.Id);
    }

    public static bool operator ==(UserEntity? left, UserEntity? right) => Equals(left, right);
    public static bool operator !=(UserEntity? left, UserEntity? right) => !Equals(left, right);
}