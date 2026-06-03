namespace Bomboclead.App.Services.Connectivity;

public class ConnectivityService
{
    public bool HasInternet()
    {
        return Microsoft.Maui.Networking.Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
    }

    public async Task<bool> ValidateInternetAsync()
    {
        if (HasInternet())
            return true;

        await Application.Current.MainPage.DisplayAlert(
            "Sin conexión",
            "Se perdió la conexión a internet. No puedes continuar hasta recuperar la conexión.",
            "Aceptar");

        return false;
    }
}