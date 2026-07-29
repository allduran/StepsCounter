using StepsCounter.ViewModels;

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
    }
}
