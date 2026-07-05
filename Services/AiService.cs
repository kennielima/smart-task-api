using System.Text;
using System.Text.Json;
using aspnet.Models;
using Microsoft.Extensions.Options;

namespace aspnet.Services;



public class AiService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _geminiOptions;
    public AiService(IOptions<GeminiOptions> geminiOptions, HttpClient httpClient)
    {
        _geminiOptions = geminiOptions.Value;
        _httpClient = httpClient;
    }

    public async Task<string> AskGemini(string prompt)
    {
        var geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/interactions";

        var requestBody = new
        {
            model = _geminiOptions.Model,
            input = prompt
        };
        var jsonrequest = JsonSerializer.Serialize(requestBody);
        var request = new HttpRequestMessage(HttpMethod.Post, geminiUrl);
        request.Headers.Add("X-Goog-Api-Key", _geminiOptions.ApiKey);
        // request.Content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("application/json");
        request.Content = new StringContent(
            jsonrequest,
            Encoding.UTF8,
            "application/json"
        );

        var result = await _httpClient.SendAsync(request);
        var response = await result.Content.ReadAsStringAsync();
        var responseText = JsonSerializer.Deserialize<AiResponse>(response);
        // Console.WriteLine(responseText.Steps.Count);
        var text = responseText?.Steps[1].Content[0].Text;
        return text ?? "No response from Gemini API";
    }
}