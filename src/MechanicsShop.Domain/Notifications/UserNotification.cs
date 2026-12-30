namespace MechanicShop.Domain.Notifications;

public sealed class UserNotification(string userId, string title, string link, DateTimeOffset createdAtUtc)
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string UserId { get; private set; } = userId;

    public string Title { get; private set; } = title;

    public string Link { get; private set; } = link;

    public DateTimeOffset CreatedAtUtc { get; private set; } = createdAtUtc;

    public DateTimeOffset? ReadAtUtc { get; private set; }
}
