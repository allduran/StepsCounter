using Plugin.Maui.Health;
using Plugin.Maui.Health.Enums;

namespace StepsCounter.Services;

// Adaptador del paquete Plugin.Maui.Health para los datos de pasos y distancia que necesita la aplicación.
public class HealthService : IHealthService
{
    private readonly IHealth _health;

    public HealthService(IHealth health) => _health = health;

    public async Task<bool> RequestPermissionsAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[Health] IsSupported: {_health.IsSupported}");
        if (!_health.IsSupported) return false;

        var granted = await _health.RequestPermissionsAsync(new[]
        {
        (HealthParameter.StepCount, PermissionType.Read),
        (HealthParameter.DistanceWalkingRunning, PermissionType.Read)
    });

        System.Diagnostics.Debug.WriteLine($"[Health] Permissions granted: {granted}");
        return granted;
    }
    public async Task<int> GetTodayStepsAsync()
    {
        // Consulta el intervalo desde el inicio del día local hasta el momento actual.
        double steps = await _health.ReadCountAsync(HealthParameter.StepCount, DateTimeOffset.Now.Date, DateTimeOffset.Now);

        return (int)steps;
    }

    public async Task<double> GetTodayDistanceKmAsync()
    {
        var meters = await _health.ReadCountAsync(
            HealthParameter.DistanceWalkingRunning,
            DateTimeOffset.Now.Date,
            DateTimeOffset.Now);

        return meters / 1000.0;
    }
}
