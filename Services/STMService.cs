using SunBus.Classes;
using System.Text.Json;

public class STMService
{
    private readonly HttpClient _http;

    public STMService(HttpClient http)
    {
        _http = http;
    }

    private CacheQuerry? _currentQuerry = null;

    public async Task<string> GetRecorrido(string linea, string? variante = null)
    {
        var url = $"/api/lineas/{linea}/recorrido";

        if (!string.IsNullOrEmpty(variante))
            url += $"?variante={variante}";

        var res = await _http.GetAsync(url);

        var json = await res.Content.ReadAsStringAsync();

        _currentQuerry = new CacheQuerry(linea,json);

        return json;
    }

    public async Task<List<LineaInfo>> GetLineaInfo(string linea)
    {
        string? data = null;
        if (_currentQuerry == null || _currentQuerry.linea != linea)
        {
            data = await GetRecorrido(linea);
        }
        else
        {
            data = _currentQuerry?.jsonContent;
        }

        return JsonSerializer.Deserialize<List<LineaInfo>>(data) ?? new List<LineaInfo>();
    }
}