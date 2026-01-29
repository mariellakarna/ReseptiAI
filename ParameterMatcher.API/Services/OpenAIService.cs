using ParameterMatcher.API.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ParameterMatcher.API.Services
{
    public class OpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;
        private readonly string _apiKey;

        public OpenAIService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = configuration["OpenAI:ApiKey"]
                ?? throw new InvalidOperationException("OpenAI API key is not configured.");
        }

        private async Task<string?> GetBestParameterMatchAsync(string rawParameter, List<string> parameterOptions)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            // propmti, jonka perusteella chatbot-malli suorittaa parametrien vertailun
            var systemPrompt = "You are an assistant that matches a raw parameter name (which may be in finnish or english) to the most semantically similar known parameter from a list. " +
                "Respond with the exact parameter name from the list. Do not guess or invent new names. If the raw parameter is a chemical element, match it to the correct symbol or name from the list.";

            var userPrompt = $"Raw parameter: \"{rawParameter}\"\nKnown parameters:\n- {string.Join("\n- ", parameterOptions)}";

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                max_tokens = 20,
                temperature = 0.0
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var responseObject = JsonDocument.Parse(responseString);
                var match = responseObject
                    .RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString()
                    ?.Trim();

                if (match != null && parameterOptions.Contains(match))
                    return match;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error: {Error}", error);
            }
            return null;
        }

        public async Task<string?> FindSimilarParameterAsync(List<Rawparameter> rawparameters, List<Parameter> parameters)
        {
            _logger.LogInformation("FindSimilarParameterAsync called with {RawCount} rawparameters and {ParamCount} parameters",
                rawparameters.Count, parameters.Count);

            try
            {
                var parameterNames = parameters.Select(p => p.Parametername).ToList();

                foreach (var raw in rawparameters)
                {
                    var bestMatch = await GetBestParameterMatchAsync(raw.ParameterName, parameterNames);

                    if (!string.IsNullOrEmpty(bestMatch))
                        return bestMatch;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while matching parameter using OpenAI chat model: {Message}", ex.Message);
            }

            return null;
        }
    }
}
