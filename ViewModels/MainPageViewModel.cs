using System.ComponentModel;
using StepsCounter.Services;

namespace StepsCounter.ViewModels;

// Expone a la interfaz los datos de actividad del día y notifica sus cambios.
public class MainPageViewModel : INotifyPropertyChanged
{
    private readonly IHealthService _healthService;
    private readonly DistanceCalculator _distanceCalculator;
    private IDispatcherTimer? _refreshTimer;

    private int _steps;
    private int _lastNotifiedKm = 0;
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
        System.Diagnostics.Debug.WriteLine($"[VM] Granted: {granted}");
        if (!granted) return;

        // La distancia es una estimación derivada del número de pasos.
        Steps = await _healthService.GetTodayStepsAsync();
        Kilometers = await _healthService.GetTodayDistanceKmAsync();
        System.Diagnostics.Debug.WriteLine($"[VM] Steps: {Steps}, Km: {Kilometers}");

        // La notificación es opcional e independiente del permiso de datos de salud.
        bool notificationsAllowed = await NotificationService.RequestPermissionAsync();
        if (notificationsAllowed)
            NotificationService.ShowStepsNotification(Steps, Kilometers);

        // Notifica un nuevo kilómetro si se ha superado el último notificado.
        int wholeKm = (int)Kilometers;
        if (wholeKm > _lastNotifiedKm)
        {
            if (notificationsAllowed)
                NotificationService.ShowKmMilestoneNotification(wholeKm);

            _lastNotifiedKm = wholeKm;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    // Informa a los enlaces XAML para que refresquen el valor que haya cambiado.
    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // Inicia un temporizador que refresca los datos de pasos y distancia a intervalos regulares.
    public void StartPeriodicRefresh(IDispatcher dispatcher, TimeSpan interval)
    {
        _refreshTimer = dispatcher.CreateTimer();
        _refreshTimer.Interval = interval;
        _refreshTimer.Tick += async (s, e) => await LoadAsync();
        _refreshTimer.Start();
    }

    public void StopPeriodicRefresh() => _refreshTimer?.Stop();
}
