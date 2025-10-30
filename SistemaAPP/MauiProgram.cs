using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Logging;
using SistemaAPP.Services;

namespace SistemaAPP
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

            // Configuração do HttpClient global (BaseAddress por plataforma)
#if ANDROID
            var baseUri = new Uri("http://10.0.2.2:7001/api/");
#else
            var baseUri = new Uri("https://localhost:7001/api/");
#endif

            builder.Services.AddHttpClient("API", client =>
            {
                client.BaseAddress = baseUri;
            });

            // Registro dos serviços
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<IApiClientService, ApiClientService>();

            // Registro dos ViewModels
            builder.Services.AddTransient<ViewModels.LoginViewModel>();
            builder.Services.AddTransient<ViewModels.DashboardViewModel>();
            builder.Services.AddTransient<ViewModels.ScheduleViewModel>();
            builder.Services.AddTransient<ViewModels.EarningsViewModel>();
            builder.Services.AddTransient<ViewModels.ProfileViewModel>();

            // Registro das Views
            builder.Services.AddTransient<Views.LoginPage>();
            builder.Services.AddTransient<Views.DashboardPage>();
            builder.Services.AddTransient<Views.SchedulePage>();
            builder.Services.AddTransient<Views.EarningsPage>();
            builder.Services.AddTransient<Views.ProfilePage>();

            // CommunityToolkit.Mvvm já está habilitado automaticamente

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
