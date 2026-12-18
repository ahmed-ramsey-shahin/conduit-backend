namespace Conduit.Domain.Entities;

public sealed class UserFollowEntity
{
    public Guid FollowerId { get; }
    public Guid FolloweeId { get; }
    public UserEntity? Follower { get; private set; }
    public UserEntity? Followee { get; private set; }
    
    private UserFollowEntity() {}

    private UserFollowEntity(Guid followerId, Guid followeeId)
    {
        if (followerId == Guid.Empty)
        {
            throw new InvalidFollowException("Invalid follower ID");
        }

        if (followeeId == Guid.Empty)
        {
            throw new InvalidFollowException("Invalid followee ID");
        }

        if (followerId == followeeId)
        {
            throw new InvalidFollowException("Users cannot follow themselves");
        }
        
        FollowerId = followerId;
        FolloweeId = followeeId;
    }

    public static UserFollowEntity Create(Guid followerId, Guid followeeId)
    {
        return new UserFollowEntity(followerId, followeeId);
    }
}