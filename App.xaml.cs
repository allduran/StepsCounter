namespace StepsCounter;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();
        // Se resuelve la página inicial desde DI y se habilita navegación basada en NavigationPage.
        MainPage = new NavigationPage(services.GetRequiredService<MainPage>());
    }
}
