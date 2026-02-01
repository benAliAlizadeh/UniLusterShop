using System.Text;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Shop_Domain.Services.Notification;

public class NotificationModel
{
    public string Id { get; set; }
    public bool IsToastAlert { get; set; }

    public string Title { get; set; }

    public byte[] TitleBytes
    {
        set
        {
            Title = $"[{string.Join(',', value)}]";
        }
    }

    public string Message { get; set; }
    public byte[] MessageBytes
    {
        set
        {
            Message = $"[{string.Join(',', value)}]";
        }
    }

    public string Status { get; set; }
    public string Position { get; set; }
    public int Timer { get; set; }
}