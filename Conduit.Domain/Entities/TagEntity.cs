namespace Conduit.Domain.Entities;

public sealed class TagEntity : IEquatable<TagEntity>
{
    public string Tag { get; } = null!;
    
    private TagEntity() {}
    
    private TagEntity(string tag)
    {
        tag = tag.ToLowerInvariant().Trim();

        if (string.IsNullOrEmpty(tag))
        {
            throw new InvalidTagException("Tag must not be empty");
        }

        if (tag.Length > 50)
        {
            throw new InvalidTagException("Tag must not be longer than 50 characters");
        }

        Tag = tag;
    }

    public static TagEntity Create(string tag)
    {
        return new TagEntity(tag);
    }

    public override bool Equals(Object? obj)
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
}