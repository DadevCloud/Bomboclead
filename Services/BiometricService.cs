using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace Bomboclead.App.Services;

public class BiometricService
{
    public async Task<bool> AuthenticateAsync()
    {
        try
        {
            var availability = await CrossFingerprint.Current.GetAvailabilityAsync();

            if (availability != FingerprintAvailability.Available)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Biometría no disponible",
                    $"Estado biométrico: {availability}",
                    "Aceptar");

                return false;
            }

            var request = new AuthenticationRequestConfiguration(
                "Confirmar identidad",
                "Coloca tu huella para continuar al Dashboard")
            {
                CancelTitle = "Cancelar",
                FallbackTitle = "Usar contraseña"
            };

            var result = await CrossFingerprint.Current.AuthenticateAsync(request);

            if (!result.Authenticated)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Resultado biométrico",
                    $"No autenticado. Estado: {result.Status}",
                    "Aceptar");
            }

            return result.Authenticated;
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Error biométrico",
                ex.Message,
                "Aceptar");

            return false;
        }
    }
}