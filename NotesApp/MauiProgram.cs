using Microsoft.Extensions.Logging;
using NotesApp.Services;
using NotesApp.ViewModels;
using NotesApp.Views;

namespace NotesApp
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

            // Ensure the required package is installed: Microsoft.Extensions.Http
            /*builder.Services.AddHttpClient<ApiNotesService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7187");
            });*/
            builder.Services.AddSingleton<HttpClient>(sp =>
    //new HttpClient { BaseAddress = new Uri("https://172.17.31.61:7187") }
    new HttpClient { BaseAddress = new Uri("http://localhost:5123") }
);
            builder.Services.AddSingleton<ApiNotesService>();
            builder.Services.AddTransient<NotesViewModel>();
            builder.Services.AddTransient<NotesPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
