namespace Conduit.Domain.Entities;

public sealed class UserFavoriteEntity
{
    public Guid UserId { get; }
    public Guid ArticleId { get; }
    
    public UserEntity? User { get; private set; }
    public ArticleEntity? Article { get; private set; }
    
    private UserFavoriteEntity() {}

    private UserFavoriteEntity(Guid userId, Guid articleId)
    {
        if (userId == Guid.Empty)
        {
            throw new InvalidUserFavoriteException("Invalid user id");
        }

        if (articleId == Guid.Empty)
        {
            throw new InvalidUserFavoriteException("Invalid article id");
        }
        
        UserId = userId;
        ArticleId = articleId;
    }

    public static UserFavoriteEntity Create(Guid userId, Guid articleId)
    {
        return new UserFavoriteEntity(userId, articleId);
    }
}