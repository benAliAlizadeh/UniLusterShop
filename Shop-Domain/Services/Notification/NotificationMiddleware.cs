
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Shop_Domain.Helpers;

namespace Shop_Domain.Services.Notification;

public static class NotificationMiddleware
{
    public static IServiceCollection AddNotificationsService(this IServiceCollection services)
    => services.AddScoped<INotification, Notification>();

    public static IApplicationBuilder UseNotifications(this WebApplication app)
    {

        return app.Use(async (context, next) =>
        {
            context.GenerateNotificationEncryptedSecretKeyCookie();


            if (context.Request.Method.ToUpper() == "POST" &&
                context.Request.Headers.Any(h => h.Key == "get-notifications" && bool.Parse(h.Value)))
            {
                using (IServiceScope scope = app.Services.CreateScope())
                {
                    INotification notification =
                        scope.ServiceProvider.GetRequiredService<INotification>();

                    notification.AddNotificationsToHeader();
                }
            }
            else
            {
                await next();
            }
        });
    }
}