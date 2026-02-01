namespace Shop_Domain.Services.Notification;

public enum NotificationStatus
{
    Error,
    Warning,
    Success,
    Info,
    None
}
public enum NotificationPosition
{
    Center,
    Top,
    Bottom,
    CenterRight,
    CenterLeft,
    TopRight,
    TopLeft,
    BottomRight,
    BottomLeft
}

public interface INotification
{
    void AddNotificationsToHeader();
    void AddNotify(string title, string message = "", NotificationStatus status = NotificationStatus.Success, NotificationPosition position = NotificationPosition.Center, int timer = 5000);
    void AddToastNotify(string title, string message = "", NotificationStatus status = NotificationStatus.Success, NotificationPosition position = NotificationPosition.Top, int timer = 5000);
    List<NotificationModel> GetNotifications();
    void RemoveAllNotifications();
    void RemoveAllNotifications(string secretKey);
    void RemoveNotification(NotificationModel notification);

}