using System.Text.Json.Serialization;

namespace aspnet.Models;

public class AiResponse
{
    [JsonPropertyName("steps")]
    public List<AiStep> Steps { get; set; } = [];
}
public class AiStep
{
    [JsonPropertyName("content")]
    public List<AiContent> Content { get; set; } = [];
}
public class AiContent
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}