using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var ollamaUrl = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434";
var defaultModel = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2:3b";

builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/hashtags", async (HashtagRequest request, IHttpClientFactory httpClientFactory) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
    {
        return Results.BadRequest(new { error = "Text is required and cannot be empty." });
    }

    var count = request.Count ?? 10;
    if (count < 1 || count > 30)
    {
        return Results.BadRequest(new { error = "Count must be between 1 and 30." });
    }

    var model = string.IsNullOrWhiteSpace(request.Model) ? defaultModel : request.Model;

    try
    {
        var httpClient = httpClientFactory.CreateClient();

        var prompt = $@"Gere exatamente {count} hashtags únicas para o texto abaixo.
Regras:
- Cada hashtag deve começar com '#'
- Sem espaços nas hashtags (use camelCase ou underscores)
- Sem duplicatas
- Retorne APENAS um objeto JSON com a propriedade 'hashtags' que é um array de strings
- Não inclua explicações ou texto adicional

Texto: {request.Text}";

        var ollamaRequest = new
        {
            model = model,
            prompt = prompt,
            stream = false,
            format = new
            {
                type = "object",
                properties = new
                {
                    hashtags = new
                    {
                        type = "array",
                        items = new { type = "string" }
                    }
                },
                required = new[] { "hashtags" }
            }
        };

        var jsonContent = JsonSerializer.Serialize(ollamaRequest);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

    var response = await httpClient.PostAsync($"{ollamaUrl.TrimEnd('/')}/api/generate", content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return Results.BadRequest(new { error = $"Ollama API error: {errorContent}" });
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseContent);

        if (ollamaResponse?.Response == null)
        {
            return Results.BadRequest(new { error = "Invalid response from Ollama." });
        }

        HashtagsOutput? hashtagsOutput = null;
        try
        {
            hashtagsOutput = JsonSerializer.Deserialize<HashtagsOutput>(ollamaResponse.Response);
        }
        catch
        {
            var lines = ollamaResponse.Response
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => line.StartsWith('#'))
                .ToList();

            hashtagsOutput = new HashtagsOutput { Hashtags = lines };
        }

        if (hashtagsOutput?.Hashtags == null || hashtagsOutput.Hashtags.Count == 0)
        {
            return Results.BadRequest(new { error = "No hashtags generated." });
        }

        var cleanedHashtags = hashtagsOutput.Hashtags
            .Select(h => h.Trim())
            .Where(h => h.StartsWith('#'))
            .Select(h => h.Replace(" ", ""))
            .Distinct()
            .Take(count)
            .ToList();

        if (cleanedHashtags.Count < count)
        {
            return Results.Ok(new HashtagResponse
            {
                Model = model,
                Count = cleanedHashtags.Count,
                Hashtags = cleanedHashtags,
                Warning = $"Only {cleanedHashtags.Count} unique hashtags could be generated."
            });
        }

        return Results.Ok(new HashtagResponse
        {
            Model = model,
            Count = count,
            Hashtags = cleanedHashtags
        });
    }
    catch (HttpRequestException ex)
    {
        return Results.BadRequest(new { error = $"Failed to connect to Ollama: {ex.Message}. Make sure Ollama is running on {ollamaUrl}" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = $"An error occurred: {ex.Message}" });
    }
})
.WithName("GenerateHashtags")
.WithOpenApi();

app.Logger.LogInformation("Ollama URL: {url}", ollamaUrl);
app.Logger.LogInformation("Default Ollama model: {model}", defaultModel);
Console.WriteLine($"Ollama URL: {ollamaUrl}");
Console.WriteLine($"Default Ollama model: {defaultModel}");

app.Run();

record HashtagRequest
{
    [JsonPropertyName("text")] public string Text { get; init; }
    [JsonPropertyName("count")] public int? Count { get; init; }
    [JsonPropertyName("model")] public string? Model { get; init; }
}

record HashtagResponse
{
    [JsonPropertyName("model")] public string Model { get; init; }
    [JsonPropertyName("count")] public int Count { get; init; }
    [JsonPropertyName("hashtags")] public List<string> Hashtags { get; init; }
    [JsonPropertyName("warning")] public string? Warning { get; init; }
}

record OllamaResponse
{
    [JsonPropertyName("model")] public string? Model { get; init; }
    [JsonPropertyName("response")] public string? Response { get; init; }
    [JsonPropertyName("done")] public bool Done { get; init; }
}

record HashtagsOutput
{
    [JsonPropertyName("hashtags")] public List<string> Hashtags { get; init; }
}
