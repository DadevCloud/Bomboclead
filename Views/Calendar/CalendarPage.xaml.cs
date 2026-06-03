using System.Collections.ObjectModel;
using Bomboclead.App.Services.Database;
using Bomboclead.App.Views.AiAssistant;

namespace Bomboclead.App.Views.Calendar;

public partial class CalendarPage : ContentPage
{
    private ObservableCollection<CycleItem> cycles = new();
    private readonly DatabaseService _databaseService;
    private int editingCycleId = 0;

    public CalendarPage(DatabaseService databaseService)
    {
        InitializeComponent();

        _databaseService = databaseService;
        CyclesCollectionView.ItemsSource = cycles;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCyclesAsync();
    }

    private async Task LoadCyclesAsync()
    {
        cycles.Clear();

        var savedCycles = await _databaseService.GetCyclesAsync();

        foreach (var cycle in savedCycles)
        {
            cycles.Add(new CycleItem
            {
                Id = cycle.Id,
                StartDate = cycle.StartDate,
                EndDate = cycle.EndDate,
                CycleLength = cycle.CycleLength,
                MainSymptom = cycle.MainSymptom,
                Notes = cycle.Notes,
                NextPeriodDate = cycle.NextPeriodDate,

                StartDateText = $"Inicio: {cycle.StartDate:dd/MM/yyyy}",
                EndDateText = $"Fin: {cycle.EndDate:dd/MM/yyyy}",
                SymptomText = $"Síntoma: {cycle.MainSymptom}",
                NextPeriodText = $"Próximo periodo estimado: {cycle.NextPeriodDate:dd/MM/yyyy}",
                NotesText = string.IsNullOrWhiteSpace(cycle.Notes)
        ? "Notas: Sin observaciones"
        : $"Notas: {cycle.Notes}"
            });
        }
    }

    private async void OnSaveCycleClicked(object sender, EventArgs e)
    {
        DateTime startDate = StartDatePicker.Date ?? DateTime.Today;
        DateTime endDate = EndDatePicker.Date ?? DateTime.Today;
        string symptom = SymptomPicker.SelectedItem?.ToString() ?? string.Empty;
        string notes = NotesEditor.Text ?? string.Empty;

        if (endDate < startDate)
        {
            await DisplayAlert("Error", "La fecha de fin no puede ser menor que la fecha de inicio.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(symptom))
        {
            await DisplayAlert("Error", "Debe seleccionar un síntoma principal.", "Aceptar");
            return;
        }

        int cycleDays = 28;

        if (!string.IsNullOrWhiteSpace(CycleLengthEntry.Text))
        {
            if (!int.TryParse(CycleLengthEntry.Text, out cycleDays))
            {
                await DisplayAlert("Error", "La duración del ciclo debe ser un número.", "Aceptar");
                return;
            }
        }

        DateTime nextPeriod = startDate.AddDays(cycleDays);

        var cycle = new MenstrualCycleLocal
        {
            Id = editingCycleId,
            StartDate = startDate,
            EndDate = endDate,
            CycleLength = cycleDays,
            MainSymptom = symptom,
            Notes = notes,
            NextPeriodDate = nextPeriod
        };

        if (editingCycleId == 0)
        {
            await _databaseService.SaveCycleAsync(cycle);
            await DisplayAlert("Ciclo guardado", "El ciclo fue guardado en SQLite.", "Aceptar");
        }
        else
        {
            await _databaseService.UpdateCycleAsync(cycle);
            await DisplayAlert("Ciclo actualizado", "El ciclo fue actualizado correctamente.", "Aceptar");
        }

        editingCycleId = 0;
        SaveCycleButton.Text = "💾 Guardar ciclo";

        await LoadCyclesAsync();

        NotesEditor.Text = string.Empty;
        CycleLengthEntry.Text = string.Empty;
        SymptomPicker.SelectedIndex = -1;
    }

    private void OnEditCycleClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.CommandParameter is not CycleItem selectedCycle)
            return;

        editingCycleId = selectedCycle.Id;

        StartDatePicker.Date = selectedCycle.StartDate;
        EndDatePicker.Date = selectedCycle.EndDate;

        CycleLengthEntry.Text = selectedCycle.CycleLength.ToString();

        NotesEditor.Text = selectedCycle.Notes;

        var symptomIndex = SymptomPicker.Items.IndexOf(selectedCycle.MainSymptom);

        if (symptomIndex >= 0)
        {
            SymptomPicker.SelectedIndex = symptomIndex;
        }

        SaveCycleButton.Text = "✏️ Actualizar ciclo";
    }

    private async void OnDeleteCycleClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.CommandParameter is not CycleItem selectedCycle)
            return;

        bool confirm = await DisplayAlert(
            "Eliminar ciclo",
            "¿Seguro que deseas eliminar este ciclo?",
            "Sí, eliminar",
            "Cancelar");

        if (!confirm)
            return;

        var cycleToDelete = new MenstrualCycleLocal
        {
            Id = selectedCycle.Id,
            StartDate = selectedCycle.StartDate,
            EndDate = selectedCycle.EndDate,
            CycleLength = selectedCycle.CycleLength,
            MainSymptom = selectedCycle.MainSymptom,
            Notes = selectedCycle.Notes,
            NextPeriodDate = selectedCycle.NextPeriodDate
        };

        await _databaseService.DeleteCycleAsync(cycleToDelete);

        await LoadCyclesAsync();

        await DisplayAlert("Eliminado", "El ciclo fue eliminado correctamente.", "Aceptar");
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

public class CycleItem
{
    public int Id { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int CycleLength { get; set; }

    public string MainSymptom { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public DateTime NextPeriodDate { get; set; }

    public string StartDateText { get; set; } = string.Empty;

    public string EndDateText { get; set; } = string.Empty;

    public string SymptomText { get; set; } = string.Empty;

    public string NextPeriodText { get; set; } = string.Empty;

    public string NotesText { get; set; } = string.Empty;
}