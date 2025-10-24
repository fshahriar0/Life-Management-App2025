using System.Net.Http.Json;
namespace LMA25.Client.Maui;
public class ApiClient{
    private readonly HttpClient _http=new(); public string BaseUrl { get; set; }="http://localhost:5240";
    public record Note(Guid Id,string Title,string Content,DateTime CreatedUtc,List<string> Tags,string HashId);
    public async Task<List<Note>> GetNotesAsync()=>await _http.GetFromJsonAsync<List<Note>>($"{BaseUrl}/api/notes") ?? new();
    public async Task<Note?> CreateNoteAsync(string title,string content){
        var resp=await _http.PostAsJsonAsync($"{BaseUrl}/api/notes", new{ Title=title, Content=content, Tags=new List<string>()});
        return await resp.Content.ReadFromJsonAsync<Note>();
    }
    public async Task<string> AnalyzeAsync(Guid noteId){ var resp=await _http.PostAsync($"{BaseUrl}/api/notes/{noteId}/analyze", null); return await resp.Content.ReadAsStringAsync(); }
    public record Weather(double Latitude,double Longitude,string Summary,double TempC,string HashId);
    public async Task<Weather?> GetWeatherAsync(double lat,double lon){
        var resp=await _http.PostAsJsonAsync($"{BaseUrl}/api/weather", new{ Lat=lat, Lon=lon}); return await resp.Content.ReadFromJsonAsync<Weather>();
    }
}
