using Plugin.Maui.Health;
using Plugin.Maui.Health.Enums;

namespace StepsCounter.Services;

// Adaptador del paquete Plugin.Maui.Health para los datos de pasos que necesita la aplicación.
public class HealthService : IHealthService
{
    private readonly IHealth _health;

    public HealthService(IHealth health) => _health = health;

    public async Task<bool> RequestPermissionsAsync()
    {
        // Evita solicitar permisos en plataformas o dispositivos no compatibles.
        if (!_health.IsSupported) return false;

        return await _health.RequestPermissionAsync(HealthParameter.StepCount, PermissionType.Read);
    }

    public async Task<int> GetTodayStepsAsync()
    {
        // Consulta el intervalo desde el inicio del día local hasta el momento actual.
        double steps = await _health.ReadCountAsync(HealthParameter.StepCount, DateTimeOffset.Now.Date, DateTimeOffset.Now);

        return (int)steps;
    }
}
