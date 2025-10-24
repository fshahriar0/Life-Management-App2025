namespace LMA25.Client.Maui;
public static class MauiProgram{
    public static MauiApp CreateMauiApp(){
        var builder=MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<NotesPage>();
        builder.Services.AddSingleton<WeatherPage>();
        builder.Services.AddSingleton<PhotosPage>();
        return builder.Build();
    }
}
