using Bomboclead.App.Helpers.Constants;

namespace Bomboclead.App.Views.Onboarding;

public partial class OnboardingPage : ContentPage
{
    public OnboardingPage()
    {
        InitializeComponent();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(RouteConstants.Dashboard);
    }
}