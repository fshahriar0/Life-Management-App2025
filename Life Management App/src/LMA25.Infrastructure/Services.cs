using System.Net.Http.Json;
using LMA25.Application;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

namespace LMA25.Infrastructure;
public class DevAiService:IAiService{
    private readonly IHttpClientFactory _http; private readonly IConfiguration _cfg; private readonly ILogger<DevAiService> _log;
    public DevAiService(IHttpClientFactory http, IConfiguration cfg, ILogger<DevAiService> log){_http=http; _cfg=cfg; _log=log;}
    public async Task<AiAnalysis> AnalyzeNoteAsync(string text, CancellationToken ct=default){
        var endpoint=_cfg["AI:Endpoint"]; var key=_cfg["AI:ApiKey"];
        if (string.IsNullOrWhiteSpace(endpoint)){
            var words=text.Split(' ', StringSplitOptions.RemoveEmptyEntries); 
            return new AiAnalysis(string.Join(' ', words.Take(12))+"...", words.Take(5).Select(w=>w.ToLowerInvariant()).Distinct().ToList());
        }
        try{
            var client=_http.CreateClient("ai"); client.DefaultRequestHeaders.Add("Authorization",$"Bearer {key}");
            var resp=await client.PostAsJsonAsync(endpoint, new{ text }, ct); resp.EnsureSuccessStatusCode();
            var obj=await resp.Content.ReadFromJsonAsync<AiAnalysis>(cancellationToken:ct); return obj ?? new AiAnalysis("No analysis", new());
        }catch(Exception ex){ _log.LogWarning(ex, "AI endpoint failed; stub used."); var words=text.Split(' ', StringSplitOptions.RemoveEmptyEntries); return new AiAnalysis(string.Join(' ', words.Take(12))+"...", words.Take(5).Distinct().ToList()); }
    }
}
public static class PhotoHelper{
    public static (string? camera, DateTime? taken) ExtractExif(string path){
        try{ var dirs=ImageMetadataReader.ReadMetadata(path); var sub=dirs.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            var model=dirs.OfType<ExifIfd0Directory>().FirstOrDefault()?.GetDescription(ExifIfd0Directory.TagModel);
            var date=sub?.GetDateTime(ExifDirectoryBase.TagDateTimeOriginal); return (model, date);
        }catch{ return (null, null); }
    }
}
