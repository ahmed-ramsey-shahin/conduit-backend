namespace Conduit.Domain.Entities;

public sealed class ArticleEntity : IEquatable<ArticleEntity>
{
    public Guid Id { get; }
    public string Title { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public Guid AuthorId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public UserEntity? Author { get; private set; }

    private readonly List<TagEntity> _tags = [];
    public IReadOnlyCollection<TagEntity> Tags => _tags.AsReadOnly();
    
    public const int TitleMaxLength = 65;
    public const int TitleMinLength = 5;
    public const int DescriptionMaxLength = 160;
    public const int BodyMaxLength = 100_000;
    public const int BodyMinLength = 5;
    public const int SlugMaxLength = 100;
    public const int SlugMinLength = 2;
    
    private ArticleEntity() {}

    private ArticleEntity(Guid id, string title, string slug, string description, string body, Guid authorId)
    {
        if (id == Guid.Empty)
        {
            throw new InvalidArticleException("Invalid article id");
        }
        
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidArticleException("Invalid article title");
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new InvalidArticleException("Invalid article slug");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidArticleException("Invalid article description");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidArticleException("Invalid article body");
        }

        if (authorId == Guid.Empty)
        {
            throw new InvalidArticleException("Invalid article author");
        }
        
        title = title.Trim();
        description = description.Trim();
        body = body.Trim();
        slug = slug.Trim();

        if (title.Length is > TitleMaxLength or < TitleMinLength || title.Any(char.IsControl) || !title.Any(char.IsLetter))
        {
            throw new InvalidArticleException("Invalid article title");
        }

        if (slug.Length is > SlugMaxLength or < SlugMinLength || slug.Any(char.IsControl) || !(slug.Any(char.IsLetter)))
        {
            throw new InvalidArticleException("Invalid article slug");
        }

        if (description.Length > DescriptionMaxLength || description.Any(char.IsControl))
        {
            throw new InvalidArticleException("Invalid article description");
        }

        if (body.Length is > BodyMaxLength or < BodyMinLength)
        {
            throw new InvalidArticleException("Invalid article body");
        }
        
        AuthorId = authorId;
        Id = id;
        Title = title;
        Description = description;
        Body = body;
        Slug = slug;
    }

    public static ArticleEntity Create(Guid id, string title, string slug, string description, string body,
        Guid authorId, IEnumerable<TagEntity>? tags)
    {
        var article = new ArticleEntity(id, title, slug, description, body, authorId);
        article.SetTags(tags);
        return article;
    }

    public void Update(string? title, string? slug, string? description, string? body)
    {
        var updated = false;
        
        if (!string.IsNullOrWhiteSpace(title))
        {
            title = title.Trim();
            
            if (title.Length is > TitleMaxLength or < TitleMinLength || title.Any(char.IsControl) || !title.Any(char.IsLetter))
            {
                throw new InvalidArticleException("Invalid article title");
            }

            updated |= Title != title;
            Title = title;
        }

        if (!string.IsNullOrWhiteSpace(slug))
        {
            slug = slug.Trim();
            
            if (slug.Length is > SlugMaxLength or < SlugMinLength || slug.Any(char.IsControl) || !(slug.Any(char.IsLetter)))
            {
                throw new InvalidArticleException("Invalid article slug");
            }

            updated |= Slug != slug;
            Slug = slug;
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            description = description.Trim();
            
            if (description.Length > DescriptionMaxLength || description.Any(char.IsControl))
            {
                throw new InvalidArticleException("Invalid article description");
            }
            
            updated |= Description != description;
            Description = description;
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            body = body.Trim();
            
            if (body.Length is > BodyMaxLength or < BodyMinLength)
            {
                throw new InvalidArticleException("Invalid article body");
            }

            updated |= Body != body;
            Body = body;
        }

        if (updated)
        {
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }

    public void SetTags(IEnumerable<TagEntity>? tags)
    {
        var normalized = (tags ?? [])
            .Distinct()
            .ToList();

        if (_tags.Count == normalized.Count && !_tags.Except(normalized).Any())
        {
            return;
        }

        _tags.Clear();
        _tags.AddRange(normalized);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((ArticleEntity)obj);
    }

    public bool Equals(ArticleEntity? other)
    {
        if (other is null) return false;
        return ReferenceEquals(this, other) || Id.Equals(other.Id);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
    
    public static bool operator ==(ArticleEntity? left, ArticleEntity? right) => Equals(left, right);
    public static bool operator !=(ArticleEntity? left, ArticleEntity? right) => !Equals(left, right);
}