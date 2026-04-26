using System.Text;
using System.Text.Json;

public class SpeedrunBot
{
    private const string BaseUrl = "https://www.speedrun.com/api/v1";
    private readonly string _name;
    private readonly HttpClient _client;

    public SpeedrunBot(string name, string apiKey)
    {
        _name = name;
        _client = new HttpClient();
        _client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
    }

    private async Task<JsonElement?> SendAsync(HttpMethod method, string url, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        if (body != null)
            req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var res = await _client.SendAsync(req);
        var content = await res.Content.ReadAsStringAsync();
        if (!res.IsSuccessStatusCode)
        {
            Console.WriteLine($"[{_name}] Erro {(int)res.StatusCode}: {content}");
            return null;
        }
        return JsonDocument.Parse(content).RootElement;
    }

    public async Task<bool> Login()
    {
        var data = await SendAsync(HttpMethod.Get, $"{BaseUrl}/profile");
        if (data == null) return false;
        var username = data.Value.GetProperty("data").GetProperty("names").GetProperty("international").GetString();
        Console.WriteLine($"[{_name}] Logado como: {username}");
        return true;
    }

    public async Task CreateCategory(string gameId, string categoryName, string rules = "")
    {
        var data = await SendAsync(HttpMethod.Post, $"{BaseUrl}/games/{gameId}/categories", new
        {
            name = categoryName,
            type = "per-game",
            rules,
            miscellaneous = false
        });
        if (data == null) return;
        var cat = data.Value.GetProperty("data");
        Console.WriteLine($"[{_name}] Categoria criada: {cat.GetProperty("name").GetString()} (ID: {cat.GetProperty("id").GetString()})");
    }

    public async Task PostForum(string threadId, string message)
    {
        var data = await SendAsync(HttpMethod.Post, $"{BaseUrl}/threads/{threadId}/posts", new { text = message });
        if (data != null) Console.WriteLine($"[{_name}] Post feito no thread {threadId}");
    }

    public async Task PostAnnouncement(string gameId, string message)
    {
        var data = await SendAsync(HttpMethod.Post, $"{BaseUrl}/games/{gameId}/announcements", new { text = message });
        if (data != null) Console.WriteLine($"[{_name}] Anúncio feito no jogo {gameId}");
    }
}
