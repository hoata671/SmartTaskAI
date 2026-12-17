using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmartTaskAI.API.Configurations;
using SmartTaskAI.API.DTOs.AI;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Services;

public sealed class OpenAIClient : IOpenAIClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly OpenAISettings _settings;

    public OpenAIClient(HttpClient httpClient, IOptions<OpenAISettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task<OpenAITaskInsight> AnalyzeTasksAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey) ||
            _settings.ApiKey.Equals("%OPENAI_API_KEY%", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("OpenAI:ApiKey is required. Set the OPENAI_API_KEY environment variable.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        request.Content = JsonContent.Create(CreateRequestBody(prompt), options: JsonOptions);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI API request failed: {(int)response.StatusCode} {responseBody}");
        }

        var outputText = ExtractOutputText(responseBody);

        if (string.IsNullOrWhiteSpace(outputText))
        {
            return new OpenAITaskInsight();
        }

        return ParseInsight(outputText);
    }

    private object CreateRequestBody(string prompt)
    {
        return new
        {
            model = _settings.Model,
            instructions = "You are SmartTask AI. Analyze only the provided task data. Do not invent tasks, deadlines, or priorities. Return concise productivity advice.",
            input = prompt,
            max_output_tokens = 700,
            text = new
            {
                format = new
                {
                    type = "json_schema",
                    name = "task_ai_output",
                    strict = true,
                    schema = new
                    {
                        type = "object",
                        additionalProperties = false,
                        properties = new
                        {
                            recommendations = new
                            {
                                type = "array",
                                items = new { type = "string" }
                            },
                            reminders = new
                            {
                                type = "array",
                                items = new { type = "string" }
                            }
                        },
                        required = new[] { "recommendations", "reminders" }
                    }
                }
            }
        };
    }

    private static string ExtractOutputText(string responseBody)
    {
        using var document = JsonDocument.Parse(responseBody);
        var root = document.RootElement;

        if (root.TryGetProperty("output_text", out var outputTextElement) &&
            outputTextElement.ValueKind == JsonValueKind.String)
        {
            return outputTextElement.GetString() ?? string.Empty;
        }

        if (!root.TryGetProperty("output", out var outputElement) ||
            outputElement.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();

        foreach (var outputItem in outputElement.EnumerateArray())
        {
            if (!outputItem.TryGetProperty("content", out var contentElement) ||
                contentElement.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var contentItem in contentElement.EnumerateArray())
            {
                if (contentItem.TryGetProperty("text", out var textElement) &&
                    textElement.ValueKind == JsonValueKind.String)
                {
                    builder.Append(textElement.GetString());
                }
            }
        }

        return builder.ToString();
    }

    private static OpenAITaskInsight ParseInsight(string outputText)
    {
        using var document = JsonDocument.Parse(outputText);
        var root = document.RootElement;

        return new OpenAITaskInsight
        {
            Recommendations = ReadStringArray(root, "recommendations"),
            Reminders = ReadStringArray(root, "reminders")
        };
    }

    private static IReadOnlyCollection<string> ReadStringArray(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var arrayElement) ||
            arrayElement.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        return arrayElement
            .EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!.Trim())
            .Take(6)
            .ToList();
    }
}
