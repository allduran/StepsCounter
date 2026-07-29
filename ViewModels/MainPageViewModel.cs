using System.ComponentModel;
using StepsCounter.Services;

namespace StepsCounter.ViewModels;

// Expone a la interfaz los datos de actividad del día y notifica sus cambios.
public class MainPageViewModel : INotifyPropertyChanged
{
    private readonly IHealthService _healthService;
    private readonly DistanceCalculator _distanceCalculator;

    private int _steps;
    private double _kilometers;

    public int Steps
    {
        get => _steps;
        private set { _steps = value; OnPropertyChanged(nameof(Steps)); }
    }

    public double Kilometers
    {
        get => _kilometers;
        private set { _kilometers = value; OnPropertyChanged(nameof(Kilometers)); }
    }

    public MainPageViewModel(IHealthService healthService, DistanceCalculator distanceCalculator)
    {
        _healthService = healthService;
        _distanceCalculator = distanceCalculator;
    }

    // Solicita permisos, consulta los pasos de hoy y publica el resumen mediante una notificación.
    public async Task LoadAsync()
    {
        bool granted = await _healthService.RequestPermissionsAsync();
        if (!granted) return;

        // La distancia es una estimación derivada del número de pasos.
        Steps = await _healthService.GetTodayStepsAsync();
        Kilometers = _distanceCalculator.StepsToKilometers(Steps);

        // La notificación es opcional e independiente del permiso de datos de salud.
        bool notificationsAllowed = await NotificationService.RequestPermissionAsync();
        if (notificationsAllowed)
            NotificationService.ShowStepsNotification(Steps, Kilometers);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    // Informa a los enlaces XAML para que refresquen el valor que haya cambiado.
    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
