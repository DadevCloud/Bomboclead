using Bomboclead.App.Views.Auth;
using Bomboclead.App.Views.AiAssistant;

namespace Bomboclead.App.Views.Settings;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private async void OnPrivacyClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Privacidad",
            "Bomboclead almacena la información de ciclos de forma local en el dispositivo mediante SQLite.",
            "Aceptar");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Cerrar sesión",
            "¿Seguro que deseas cerrar sesión?",
            "Sí",
            "Cancelar");

        if (!confirm)
            return;

        var loginPage = App.Current.Handler.MauiContext.Services.GetService<LoginPage>();
        Application.Current.MainPage = new NavigationPage(loginPage);
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnAiAssistantClicked(object sender, EventArgs e)
    {
        var aiPage = App.Current.Handler.MauiContext.Services.GetService<AiAssistantPage>();
        await Navigation.PushAsync(aiPage);
    }
}