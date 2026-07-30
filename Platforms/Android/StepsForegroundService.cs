using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using StepsCounter.Services;

namespace StepsCounter.Platforms.Android;

[Service(ForegroundServiceType = ForegroundService.TypeHealth, Exported = false)]
public class StepsForegroundService : Service
{
    private const int NotificationId = 1000;
    private const string ChannelId = "steps_channel";
    private CancellationTokenSource? _cts;

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        CreateNotificationChannel();
        StartForeground(NotificationId, BuildNotification("StepsCounter", "Iniciando..."));

        _cts = new CancellationTokenSource();
        _ = RunLoopAsync(_cts.Token);

        return StartCommandResult.Sticky;
    }

    private async Task RunLoopAsync(CancellationToken token)
    {
        var healthService = IPlatformApplication.Current?.Services.GetService<IHealthService>();
        if (healthService == null) return;

        while (!token.IsCancellationRequested)
        {
            try
            {
                var steps = await healthService.GetTodayStepsAsync();
                var km = await healthService.GetTodayDistanceKmAsync();

                var manager = (NotificationManager?)GetSystemService(NotificationService);
                manager?.Notify(NotificationId, BuildNotification($"{steps} pasos", $"{km:F2} km"));
            }
            catch { /* seguir vivo aunque falle una lectura */ }

            await Task.Delay(TimeSpan.FromMinutes(15), token);
        }
    }

    private Notification BuildNotification(string title, string text) =>
        new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle(title)
            .SetContentText(text)
            .SetSmallIcon(global::Android.Resource.Drawable.StatNotifyChat) // sustituye por tu icono real
            .SetOngoing(true)
            .Build();

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(ChannelId, "StepsCounter", NotificationImportance.Low);
            var manager = (NotificationManager?)GetSystemService(NotificationService);
            manager?.CreateNotificationChannel(channel);
        }
    }

    public override void OnDestroy()
    {
        _cts?.Cancel();
        base.OnDestroy();
    }
}