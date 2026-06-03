namespace Bomboclead.App.Views.Tracking;

public partial class DayDetailPage : ContentPage
{
    public DayDetailPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Registro", "Más adelante se guardará la información del día.", "Aceptar");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}