namespace LMA25.Client.Maui;
public partial class MainPage:ContentPage{
    private readonly NotesPage _notes; private readonly WeatherPage _weather; private readonly PhotosPage _photos;
    public MainPage(NotesPage notes, WeatherPage weather, PhotosPage photos){ InitializeComponent(); _notes=notes; _weather=weather; _photos=photos; }
    private async void Notes_Clicked(object s, EventArgs e)=>await Navigation.PushAsync(_notes);
    private async void Weather_Clicked(object s, EventArgs e)=>await Navigation.PushAsync(_weather);
    private async void Photos_Clicked(object s, EventArgs e)=>await Navigation.PushAsync(_photos);
}
