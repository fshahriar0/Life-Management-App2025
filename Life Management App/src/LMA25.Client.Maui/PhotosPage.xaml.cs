namespace LMA25.Client.Maui;
public partial class PhotosPage:ContentPage{
    private readonly ApiClient _api; public PhotosPage(ApiClient api){ InitializeComponent(); _api=api; }
    private async void Upload_Clicked(object s, EventArgs e){
        var file = await FilePicker.PickAsync(new PickOptions{ PickerTitle="Select a photo"}); if(file is null) return;
        using var content=new MultipartFormDataContent(); content.Add(new StreamContent(await file.OpenReadAsync()), "file", file.FileName);
        var http=new HttpClient(); var resp=await http.PostAsync($"{_api.BaseUrl}/api/photos/upload", content); Result.Text=await resp.Content.ReadAsStringAsync();
    }
}
