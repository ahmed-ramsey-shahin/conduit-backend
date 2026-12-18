namespace Conduit.Domain.Entities;

public sealed class TagEntity : IEquatable<TagEntity>
{
    public string Tag { get; } = null!;
    public const int TagMaxLength = 50;

    private TagEntity() {}
    
    private TagEntity(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            throw new InvalidTagException("Tag must not be empty");
        }
        
        tag = tag.ToLowerInvariant().Trim();

        if (tag.Length > TagMaxLength)
        {
            throw new InvalidTagException($"Tag must not be longer than {TagMaxLength} characters");
        }

        Tag = tag;
    }

    public static TagEntity Create(string tag)
    {
        return new TagEntity(tag);
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj) || obj is TagEntity other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Tag.GetHashCode();
    }

    public override string ToString()
    {
        return Tag;
    }

    public bool Equals(TagEntity? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Tag == other.Tag;
    }
    
    public static bool operator ==(TagEntity? left, TagEntity? right) => Equals(left, right);
    public static bool operator !=(TagEntity? left, TagEntity? right) => !Equals(left, right);
}