// Services/IHealthService.cs
namespace StepsCounter.Services;

// Contrato que desacopla la vista del proveedor concreto de datos de salud.
public interface IHealthService
{
    Task<bool> RequestPermissionsAsync();
    Task<int> GetTodayStepsAsync();
    Task<double> GetTodayDistanceKmAsync();
}
