using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;

namespace AI_Model
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", "Bearer Your_API_KEY");
            var requestBody = new
            {
                model = "gpt-4.1-mini",
                messages = new[]
                {
                    new {role = "user", Content = "Explain AI in one sentence" }
                }
            };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json,Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);

        }
    }
}
