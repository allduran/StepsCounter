using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;

namespace StepsCounter.Services;

// Centraliza la autorización y el envío del resumen local de actividad.
public static class NotificationService
{
    public static async Task<bool> RequestPermissionAsync()
    {
        bool granted = await LocalNotificationCenter.Current.RequestNotificationPermission();
        return granted;
    }

    public static void ShowStepsNotification(int steps, double km)
    {
        // El mismo identificador permite actualizar la notificación existente en lugar de duplicarla.
        NotificationRequest notification = new NotificationRequest
        {
            NotificationId = 1000,
            Title = "StepsCounter",
            Description = $"{steps} pasos · {km:F2} km",
            Android =
            {
                // En Android permanece visible hasta que la aplicación la reemplace o elimine.
                Ongoing = true,
                AutoCancel = false,
                ChannelId = "steps_channel"
            }
        };

        LocalNotificationCenter.Current.Show(notification);
    }

    public static void ShowKmMilestoneNotification(int km)
    {
        NotificationRequest notification = new NotificationRequest
        {
            NotificationId = 2000 + km,
            Title = "¡Nuevo kilómetro!",
            Description = $"Has recorrido {km} km hoy."
        };

        LocalNotificationCenter.Current.Show(notification);
    }
}
