using System.Text;
using System.Text.Json;

namespace DataInsightApp.Services
{
    public class OpenAIService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public OpenAIService(IConfiguration configuration)
        {
            _apiKey = configuration["OpenAI:ApiKey"]; // appsettings.json'dan API Key al
            _httpClient = new HttpClient(); // HTTP isteklerini göndermek için HttpClient kullan
        }

        public async Task<string> GetAIResponse(string dataSummary)
        {
            // OpenAI API'ye gönderilecek JSON veri
            var requestBody = new
            {
                model = "gpt-4o-mini", // güncel ve uygun model
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are a professional data analyst. Analyze the given data and provide clear, concise business insights. Focus on trends, anomalies, and actionable insights."
                    },
                    new
                    {
                        role = "user",
                        content = $"Analyze the following data and provide insights:\n{dataSummary}"
                    }
                },
                temperature = 0.7
            };

            var requestJson = JsonSerializer.Serialize(requestBody);
            var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");

            // API Key’i yetkilendirme başlığına ekle
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);

            // OpenAI API'ye POST isteği gönder
            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", requestContent);

            if (!response.IsSuccessStatusCode)
            {
                return "The AI service could not be reached.";
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            var aiResponse = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            return aiResponse ?? "No response was received from the AI.";
        }
    }
}
