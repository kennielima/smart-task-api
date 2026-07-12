using System.Text;
using System.Text.Json;
using aspnet.Models;
using Microsoft.Extensions.Options;

namespace aspnet.Services;


public class AiService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _geminiOptions;
    private readonly TodoService _todoService;
    public AiService(IOptions<GeminiOptions> geminiOptions, HttpClient httpClient, TodoService todoService)
    {
        _geminiOptions = geminiOptions.Value;
        _httpClient = httpClient;
        _todoService = todoService;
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

    public async Task<string> GenerateSummaryAsync(int userId)
    {
        var todos = await _todoService.GetAll(userId, null);
        if (todos is null) return "";
        var totalTodosCount = todos.Count();
        var completedCount = todos.Count(t => t.IsCompleted);

        var pending = totalTodosCount - completedCount;
        var prompt = BuildPrompt(todos, totalTodosCount, completedCount, pending);
        var result = await AskGemini(prompt);
        return result;
    }

    private static string BuildPrompt(List<TodoItem> todos, int totalTodosCount, int completedCount, int pending)
    {
        var lines = todos.Select(t => $"- [{(t.IsCompleted ? "x" : " ")}] {t.Title}: {t.Description ?? "(no description)"}");
        var todosList = string.Join("\n", lines);
        var prompt = $"""
        You are an assistant reviewing a user's todo list. 
        TodosList: {todosList}
        completedCount: {completedCount} / {totalTodosCount}
        pending: {pending}. 
        In 4 - 6 short sentences, summarize progress and suggest the next 2 - 3 priorities.
        """;
        return prompt;
    }
}