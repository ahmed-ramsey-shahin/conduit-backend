namespace Conduit.Domain.Entities;

public sealed class CommentEntity
{
    public Guid Id { get; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public string Body { get; private set; } = null!;
    public Guid AuthorId { get; private set; }
    public Guid ArticleId { get; private set; }
    public UserEntity Author { get; private set; } = null!;
    public ArticleEntity Article { get; private set; } = null!;
    public const int BodyMaxLength = 255;
    public const int BodyMinLength = 1;
    
    private CommentEntity() {}

    private CommentEntity(Guid id, string body, Guid authorId, Guid articleId)
    {
        if (id == Guid.Empty)
        {
            throw new InvalidCommentException("Invalid comment ID");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidCommentException("Invalid comment body");
        }

        if (authorId == Guid.Empty)
        {
            throw new InvalidCommentException("Invalid comment author");
        }

        if (articleId == Guid.Empty)
        {
            throw new InvalidCommentException("Invalid comment article");
        }

        body = body.Trim();

        if (body.Length is > BodyMaxLength or < BodyMinLength)
        {
            throw new InvalidCommentException("Invalid comment body");
        }

        Id = id;
        Body = body;
        AuthorId = authorId;
        ArticleId = articleId;
    }

    public static CommentEntity Create(Guid id, string body, Guid authorId, Guid articleId)
    {
        return new CommentEntity(id, body, authorId, articleId);
    }

    public void Update(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidCommentException("Invalid comment body");
        }

        body = body.Trim();
        
        if (body.Length is > BodyMaxLength or < BodyMinLength)
        {
            throw new InvalidCommentException("Invalid comment body");
        }

        Body = body;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}