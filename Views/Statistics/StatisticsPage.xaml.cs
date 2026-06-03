using Bomboclead.App.Services.Database;
using Bomboclead.App.Views.AiAssistant;

namespace Bomboclead.App.Views.Statistics;

public partial class StatisticsPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public StatisticsPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    private async void OnGenerateStatsClicked(object sender, EventArgs e)
    {
        var cycles = await _databaseService.GetCyclesAsync();

        if (cycles.Count == 0)
        {
            await DisplayAlert("Sin datos", "Primero registra al menos un ciclo en el calendario.", "Aceptar");
            return;
        }

        int totalCycles = cycles.Count;

        int averageCycle = (int)Math.Round(cycles.Average(c => c.CycleLength));

        int averagePeriod = (int)Math.Round(
            cycles.Average(c => (c.EndDate - c.StartDate).TotalDays + 1)
        );

        string frequentSymptom = cycles
            .GroupBy(c => c.MainSymptom)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        CycleAverageLabel.Text = $"Duración promedio del ciclo: {averageCycle} días";
        PeriodAverageLabel.Text = $"Duración promedio del periodo: {averagePeriod} días";
        FrequentSymptomLabel.Text = $"Síntoma frecuente: {frequentSymptom}";
        TotalCyclesLabel.Text = $"Ciclos registrados: {totalCycles}";

        AnalysisLabel.Text =
            $"Análisis: Según tus {totalCycles} ciclo(s) registrados, tu duración promedio es de {averageCycle} días. " +
            "Mientras más ciclos registres, mejores serán las predicciones.";

        double fatiguePercent = GetSymptomPercentage(cycles, "Cansancio");
        double crampsPercent = GetSymptomPercentage(cycles, "Cólicos");
        double headachePercent = GetSymptomPercentage(cycles, "Dolor de cabeza");
        double moodPercent = GetSymptomPercentage(cycles, "Cambios de ánimo");

        await FatigueBar.ProgressTo(fatiguePercent, 700, Easing.CubicInOut);
        await CrampsBar.ProgressTo(crampsPercent, 700, Easing.CubicInOut);
        await HeadacheBar.ProgressTo(headachePercent, 700, Easing.CubicInOut);
        await MoodBar.ProgressTo(moodPercent, 700, Easing.CubicInOut);

        double regularity = CalculateRegularity(cycles);
        double prediction = totalCycles >= 3 ? 0.75 : 0.50;
        double tracking = Math.Min(totalCycles / 5.0, 1.0);

        await RegularityBar.ProgressTo(regularity, 700, Easing.CubicInOut);
        await PredictionBar.ProgressTo(prediction, 700, Easing.CubicInOut);
        await TrackingBar.ProgressTo(tracking, 700, Easing.CubicInOut);

        await DisplayAlert("Estadísticas generadas", "Los datos fueron leídos desde SQLite correctamente.", "Aceptar");
    }

    private double GetSymptomPercentage(List<MenstrualCycleLocal> cycles, string symptom)
    {
        if (cycles.Count == 0)
            return 0;

        int count = cycles.Count(c => c.MainSymptom == symptom);
        return count / (double)cycles.Count;
    }

    private double CalculateRegularity(List<MenstrualCycleLocal> cycles)
    {
        if (cycles.Count < 2)
            return 0.50;

        double average = cycles.Average(c => c.CycleLength);
        double variation = cycles.Average(c => Math.Abs(c.CycleLength - average));

        double regularity = 1.0 - (variation / 10.0);

        if (regularity < 0)
            regularity = 0;

        if (regularity > 1)
            regularity = 1;

        return regularity;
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