using System.Text;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Shop_Domain.Helpers;

namespace Shop_Domain.Services.Notification;

public class Notification : INotification
{
    #region CTOR

    private static List<NotificationModel> _notifications = new();
    private readonly HttpContext _httpContext;
    public Notification(IHttpContextAccessor httpContextAccessor)
    {
        _httpContext = httpContextAccessor.HttpContext;
    }

    #endregion

    #region Get Position

    private string GetPosition(NotificationPosition position)
    {
        switch (position)
        {
            case NotificationPosition.Center: return "center";
            case NotificationPosition.Top: return "top";
            case NotificationPosition.Bottom: return "bottom";
            case NotificationPosition.CenterRight: return "center-end";
            case NotificationPosition.CenterLeft: return "center-start";
            case NotificationPosition.TopRight: return "top-end";
            case NotificationPosition.TopLeft: return "top-start";
            case NotificationPosition.BottomRight: return "bottom-end";
            case NotificationPosition.BottomLeft: return "bottom-start";
            default: return "center";
        }
    }

    #endregion

    #region  Add Notifications To Header

    public void AddNotificationsToHeader()
    {

        var notifications = _notifications.Where(n => n.Id == _httpContext.GetDecryptNotificationCookieSecretKey()).ToList();
        if (notifications.Count > 0)
        {
            var jsonSerialized = JsonConvert.SerializeObject(notifications);

            if (_httpContext.Response.Headers.Any(h => h.Key == "notifications"))
            {
                _httpContext.Response.Headers["notifications"] = jsonSerialized;
            }
            else
            {
                _httpContext.Response.Headers.TryAdd("notifications", jsonSerialized);
            }

            foreach (var notify in notifications)
            {
                _notifications.Remove(notify);
            }
        }
    }

    #endregion

    #region Add Notify Main

    private void AddNotify(bool isToastAlert, string title, string message, NotificationStatus status, NotificationPosition position, int timer)
    {
        title ??= "";
        message ??= "";
        _notifications.Add(new()
        {
            Id = _httpContext.GetDecryptNotificationCookieSecretKey(),
            IsToastAlert = isToastAlert,
            TitleBytes = Encoding.Default.GetBytes(title),
            MessageBytes = Encoding.Default.GetBytes(message),
            Status = status.ToString().ToLower(),
            Position = GetPosition(position),
            Timer = timer
        });

    }

    #endregion

    #region Add Notify

    public void AddNotify(string title, string message = "", NotificationStatus status = NotificationStatus.Success,
        NotificationPosition position = NotificationPosition.Center, int timer = 5000) =>
        AddNotify(false, title, message, status, position, timer);

    #endregion

    #region Add Toast Notify

    public void AddToastNotify(string title, string message = "", NotificationStatus status = NotificationStatus.Success,
        NotificationPosition position = NotificationPosition.Top, int timer = 5000) =>
        AddNotify(true, title, message, status, position, timer);

    #endregion

    #region Get Notifications

    public List<NotificationModel> GetNotifications()
        => _notifications.Where(n => n.Id == _httpContext.GetDecryptNotificationCookieSecretKey()).ToList();

    #endregion

    #region Remove All Notifications

    public void RemoveAllNotifications() => _notifications = new();

    #endregion

    #region Remove All Notifications

    public void RemoveAllNotifications(string secretKey)
    {
        foreach (var notification in _notifications.Where(n => n.Id == secretKey))
        {
            RemoveNotification(notification);
        }
    }

    #endregion

    #region Remove Notification

    public void RemoveNotification(NotificationModel notification)
        => _notifications.Remove(notification);

    #endregion

}