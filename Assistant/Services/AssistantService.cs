using System.Net.Http.Json;
using System.Text.Json;
using Assistant.Consts;
using Assistant.Contracts.Services;
using Assistant.Options;
using Microsoft.Extensions.Options;

namespace Assistant.Services;

internal sealed class AssistantService(
    IOptions<AssistantOptions> options,
    IHttpClientFactory clientFactory) : IAssistantService
{
    public async Task<string> GetVisionCompletionAsync(string image, CancellationToken token)
    {
        var client = clientFactory.CreateClient();
        var url = options.Value.Url + Endpoints.Completions;
        
        var payload = new
        {
            model = options.Value.Model,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new
                        {
                            type = "text",
                            text = SystemPrompts.VisionPrompt
                        },
                        new
                        {
                            type = "image_url",
                            image_url = new
                            {
                                url = $"data:image/jpeg;base64,{image}"
                            }
                        }
                    }
                }
            }
        }; 
        
        var response = await client.PostAsJsonAsync(url, payload, token);
        
        response.EnsureSuccessStatusCode();
        
        using var doc = JsonDocument.Parse(response.Content.ReadAsStringAsync(token).Result);

        return doc.RootElement
                   .GetProperty("choices")[0]
                   .GetProperty("message")
                   .GetProperty("content")
                   .GetString()
               ?? string.Empty;
    }
}