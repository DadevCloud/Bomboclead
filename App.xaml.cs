using Bomboclead.App.Views.Splash;

namespace Bomboclead.App;

public partial class App : Application
{
    private bool wasDisconnected = false;

    public App(SplashPage splashPage)
    {
        InitializeComponent();

        MainPage = new NavigationPage(splashPage);

        Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
    }

    private async void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        if (Current?.MainPage == null)
            return;

        if (e.NetworkAccess != NetworkAccess.Internet)
        {
            if (!wasDisconnected)
            {
                wasDisconnected = true;

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Current.MainPage.DisplayAlert(
                        "📡 Sin conexión",
                        "Se perdió la conexión a internet. Algunas funciones de Bomboclead estarán bloqueadas.",
                        "Aceptar");
                });
            }
        }
        else
        {
            if (wasDisconnected)
            {
                wasDisconnected = false;

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Current.MainPage.DisplayAlert(
                        "✅ Conexión restaurada",
                        "La conexión a internet fue recuperada correctamente.",
                        "Aceptar");
                });
            }
        }
    }
}