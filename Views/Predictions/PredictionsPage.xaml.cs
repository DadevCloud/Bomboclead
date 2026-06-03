using Bomboclead.App.Services.Database;
using Bomboclead.App.Views.AiAssistant;

namespace Bomboclead.App.Views.Predictions;

public partial class PredictionsPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public PredictionsPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadLastCycleAsync();
    }

    private async Task LoadLastCycleAsync()
    {
        var cycles = await _databaseService.GetCyclesAsync();

        if (cycles.Count == 0)
            return;

        var lastCycle = cycles.OrderByDescending(c => c.StartDate).First();

        LastPeriodPicker.Date = lastCycle.StartDate;
        CycleLengthEntry.Text = lastCycle.CycleLength.ToString();
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        DateTime lastPeriod = LastPeriodPicker.Date ?? DateTime.Today;
        int cycleDays = 28;

        if (!string.IsNullOrWhiteSpace(CycleLengthEntry.Text))
        {
            if (!int.TryParse(CycleLengthEntry.Text, out cycleDays))
            {
                await DisplayAlert("Error", "La duración del ciclo debe ser un número.", "Aceptar");
                return;
            }
        }

        if (cycleDays < 21 || cycleDays > 35)
        {
            await DisplayAlert("Advertencia", "La duración común del ciclo suele estar entre 21 y 35 días.", "Aceptar");
        }

        DateTime nextPeriod = lastPeriod.AddDays(cycleDays);
        DateTime ovulation = nextPeriod.AddDays(-14);
        DateTime fertileStart = ovulation.AddDays(-5);
        DateTime fertileEnd = ovulation.AddDays(1);

        NextPeriodLabel.Text = $"Próximo periodo estimado: {nextPeriod:dd/MM/yyyy}";
        OvulationLabel.Text = $"Ovulación aproximada: {ovulation:dd/MM/yyyy}";
        FertileDaysLabel.Text = $"Días fértiles: {fertileStart:dd/MM/yyyy} - {fertileEnd:dd/MM/yyyy}";

        MessageLabel.Text =
            $"Mensaje inteligente: Según el último ciclo registrado, tu próximo periodo podría iniciar el {nextPeriod:dd/MM/yyyy}. " +
            $"Tu ventana fértil estimada sería del {fertileStart:dd/MM/yyyy} al {fertileEnd:dd/MM/yyyy}.";

        await DisplayAlert("Predicción generada", "Los datos fueron calculados correctamente.", "Aceptar");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnAiAssistantClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<AiAssistantPage>());
    }
}