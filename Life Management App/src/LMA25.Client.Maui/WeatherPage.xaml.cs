namespace LMA25.Client.Maui;
public partial class WeatherPage:ContentPage{
    private readonly ApiClient _api; public WeatherPage(ApiClient api){ InitializeComponent(); _api=api; }
    private async void GetWeather_Clicked(object s, EventArgs e){
        try{
            var loc = await Geolocation.GetLastKnownLocationAsync() ?? await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));
            if(loc is null){ ResultLabel.Text="No GPS available."; return; }
            var w = await _api.GetWeatherAsync(loc.Latitude, loc.Longitude);
            ResultLabel.Text = w is null ? "No data" : $"Lat:{w.Latitude:F4} Lon:{w.Longitude:F4}\n{w.Summary}, {w.TempC:F1}°C\nHash: {w.HashId}";
        }catch(Exception ex){ ResultLabel.Text = ex.Message; }
    }
}
