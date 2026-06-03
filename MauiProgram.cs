using Microsoft.Extensions.Logging;
using Bomboclead.App.Views.Auth;
using Bomboclead.App.Views.Onboarding;
using Bomboclead.App.Views.Dashboard;
using Bomboclead.App.Views.Calendar;
using Bomboclead.App.Views.Tracking;
using Bomboclead.App.Views.Predictions;
using Bomboclead.App.Views.Statistics;
using Bomboclead.App.Views.Settings;
using Bomboclead.App.Services;
using Bomboclead.App.Services.AI;
using Bomboclead.App.Views.AiAssistant;
using Bomboclead.App.ViewModels.Auth;
using Bomboclead.App.ViewModels.Onboarding;
using Bomboclead.App.ViewModels.Dashboard;
using Bomboclead.App.ViewModels.Calendar;
using Bomboclead.App.ViewModels.Tracking;
using Bomboclead.App.ViewModels.Predictions;
using Bomboclead.App.ViewModels.Statistics;
using Bomboclead.App.ViewModels.Settings;
using Bomboclead.App.Services.Database;
using Bomboclead.App.Views.Splash;
using Bomboclead.App.Services.Connectivity;
//using Bomboclead.App.Services.Supabase;

namespace Bomboclead.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<OnboardingViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<CalendarViewModel>();
            builder.Services.AddTransient<DayDetailViewModel>();
            builder.Services.AddTransient<PredictionsViewModel>();
            builder.Services.AddTransient<StatisticsViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            // Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<OnboardingPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<CalendarPage>();
            builder.Services.AddTransient<DayDetailPage>();
            builder.Services.AddTransient<PredictionsPage>();
            builder.Services.AddTransient<StatisticsPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddSingleton<BiometricService>();
            builder.Services.AddSingleton<OpenAiService>();
           // builder.Services.AddSingleton<SupabaseService>();
           // builder.Services.AddSingleton<CycleService>();
            builder.Services.AddTransient<AiAssistantPage>();
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddSingleton<BiometricService>();
            builder.Services.AddSingleton<ConnectivityService>();


            return builder.Build();
        }
    }
}
