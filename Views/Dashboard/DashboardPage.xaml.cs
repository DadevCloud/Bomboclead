using Bomboclead.App.ViewModels.Dashboard;
using Bomboclead.App.Views.Calendar;
using Bomboclead.App.Views.Predictions;
using Bomboclead.App.Views.Settings;
using Bomboclead.App.Views.Statistics;
using Bomboclead.App.Views.AiAssistant;

namespace Bomboclead.App.Views.Dashboard;

public partial class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnCalendarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<CalendarPage>());
    }

    private async void OnPredictionsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<PredictionsPage>());
    }

    private async void OnStatisticsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<StatisticsPage>());
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<SettingsPage>());
    }
    private async void OnAiAssistantClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            App.Current.Handler.MauiContext.Services.GetService<AiAssistantPage>());
    }
}