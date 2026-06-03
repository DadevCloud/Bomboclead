using Bomboclead.App.Services.Database;
using Bomboclead.App.Views.Auth;
using Bomboclead.App.Services;
using Bomboclead.App.Views.Dashboard;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

using Bomboclead.App.Services.Connectivity;
namespace Bomboclead.App.ViewModels.Auth;

public partial class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private string userEmail = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    private readonly BiometricService _biometricService;
    private readonly ConnectivityService _connectivityService;

    public LoginViewModel(
    DatabaseService databaseService,
    BiometricService biometricService,
    ConnectivityService connectivityService)
    {
        _databaseService = databaseService;
        _biometricService = biometricService;
        _connectivityService = connectivityService;
        Title = "Iniciar sesión";
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ClearError();
        if (!await _connectivityService.ValidateInternetAsync())
            return;

        if (string.IsNullOrWhiteSpace(UserEmail) || !UserEmail.Contains("@"))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar un correo válido.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar su contraseña.", "Aceptar");
            return;
        }

        var user = await _databaseService.LoginAsync(UserEmail.Trim(), Password);

        if (user == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Correo o contraseña incorrectos.", "Aceptar");
            return;
        }

        if (user.UseBiometricLogin)
        {
            bool biometricOk = await _biometricService.AuthenticateAsync();

            if (!biometricOk)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Huella requerida",
                    "No se pudo validar la huella digital.",
                    "Aceptar");
                return;
            }
        }

        await Application.Current.MainPage.DisplayAlert("Correcto", $"Bienvenida, {user.Name}.", "Aceptar");

        var dashboardPage = App.Current.Handler.MauiContext.Services.GetRequiredService<DashboardPage>();
        await Application.Current.MainPage.Navigation.PushAsync(dashboardPage);
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        var registerPage = App.Current.Handler.MauiContext.Services.GetRequiredService<RegisterPage>();
        await Application.Current.MainPage.Navigation.PushAsync(registerPage);
    }
}