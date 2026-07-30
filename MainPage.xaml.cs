using StepsCounter.ViewModels;
#if ANDROID
using Android.Content;
using Android.OS;
using StepsCounter.Platforms.Android;
#endif

namespace StepsCounter;

public partial class MainPage : ContentPage
{
    private readonly MainPageViewModel _vm;

    public MainPage(MainPageViewModel vm)
    {
        InitializeComponent();
        // El contexto enlaza los valores Steps y Kilometers de la vista XAML.
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Actualiza los datos cada vez que esta página pasa a estar visible.
        await _vm.LoadAsync();
        _vm.StartPeriodicRefresh(Dispatcher, TimeSpan.FromMinutes(5));
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.StopPeriodicRefresh();
    }

    // El método OnRefreshClicked se ejecuta cuando el usuario hace clic en el botón de refrescar.
    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await _vm.LoadAsync();
    }

    private async void OnStartServiceClicked(object sender, EventArgs e)
    {
#if ANDROID
        var status = await Permissions.RequestAsync<Permissions.Sensors>();
        if (status != PermissionStatus.Granted) return;

        var context = global::Android.App.Application.Context;
        var intent = new Intent(context, typeof(StepsForegroundService));
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            context.StartForegroundService(intent);
        else
            context.StartService(intent);
#endif
    }

    private void OnStopServiceClicked(object sender, EventArgs e)
    {
#if ANDROID
        var context = global::Android.App.Application.Context;
        context.StopService(new Intent(context, typeof(StepsForegroundService)));
#endif
    }
}
