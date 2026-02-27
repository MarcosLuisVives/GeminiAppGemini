using CommunityToolkit.Maui.Media;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using GeminiApp.Services;
using GeminiApp.PageModels;
using GeminiApp.Pages;

namespace GeminiApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .UseMauiCommunityToolkit()
            .UseMauiCommunityToolkitMediaElement(true); 
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<ISettingsService, SettingsService>();
            builder.Services.AddSingleton<ITtsService, TtsService>();
            builder.Services.AddHttpClient<IGeminiService, GeminiService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            builder.Services.AddSingleton(SpeechToText.Default);
            builder.Services.AddTransient<ChatViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            
            builder.Services.AddTransient<ChatPage>();
            builder.Services.AddTransient<SettingsPage>();
            return builder.Build();
        }
    }
}