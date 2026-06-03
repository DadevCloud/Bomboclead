using Bomboclead.App.Views.Auth;

namespace Bomboclead.App.Views.Splash;

public partial class SplashPage : ContentPage
{
    private readonly LoginPage _loginPage;

    public SplashPage(LoginPage loginPage)
    {
        InitializeComponent();
        _loginPage = loginPage;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadingBar.ProgressTo(0.30, 600, Easing.CubicInOut);
        StatusLabel.Text = "Conectando módulo de seguimiento...";

        await LoadingBar.ProgressTo(0.65, 700, Easing.CubicInOut);
        StatusLabel.Text = "Cargando asistente IA...";

        await LoadingBar.ProgressTo(1.0, 700, Easing.CubicInOut);
        StatusLabel.Text = "Listo";

        await Task.Delay(400);

        Application.Current.MainPage = new NavigationPage(_loginPage);
    }
}