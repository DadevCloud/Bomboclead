using Bomboclead.App.Services.Database;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bomboclead.App.ViewModels.Auth;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;
    [ObservableProperty]
    private bool useBiometricLogin;

    public RegisterViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "Crear cuenta";
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ClearError();

        if (string.IsNullOrWhiteSpace(Name))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar su nombre o alias.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar un correo válido.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe ingresar una contraseña.", "Aceptar");
            return;
        }

        var existingUser = await _databaseService.GetUserByEmailAsync(Email.Trim());

        if (existingUser != null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Este correo ya está registrado.", "Aceptar");
            return;
        }

        var newUser = new AppUser
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            Password = Password,
            UseBiometricLogin = UseBiometricLogin
        };

        await _databaseService.RegisterUserAsync(newUser);

        await Application.Current.MainPage.DisplayAlert(
            "Registro exitoso",
            "Cuenta creada correctamente. Ahora puedes iniciar sesión.",
            "Aceptar");

        await Application.Current.MainPage.Navigation.PopAsync();
    }

    [RelayCommand]
    private async Task BackToLoginAsync()
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }
}