namespace LMA25.Client.Maui;
public partial class NotesPage:ContentPage{
    private readonly ApiClient _api;
    public NotesPage(ApiClient api){ InitializeComponent(); _api=api; }
    protected override async void OnAppearing(){ base.OnAppearing(); await Load(); }
    private async Task Load()=>NotesView.ItemsSource=await _api.GetNotesAsync();
    private async void Save_Clicked(object s, EventArgs e){ if(string.IsNullOrWhiteSpace(TitleEntry.Text)) return; await _api.CreateNoteAsync(TitleEntry.Text!, ContentEditor.Text ?? ""); TitleEntry.Text=""; ContentEditor.Text=""; await Load(); }
    private async void Analyze_Clicked(object s, EventArgs e){ if(s is Button b && b.CommandParameter is Guid id){ var result=await _api.AnalyzeAsync(id); await DisplayAlert("AI Analysis", result, "OK"); await Load(); } }
}
