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
            //Creates an HTTP client that will handle sending requests to the server.
            var client = new HttpClient();
            //Adds an authorization header to every request.
            client.DefaultRequestHeaders.Add("Authorization", "Bearer Your_API_KEY");
            //This object represent the body of the request we will send to the AI.
            var requestBody = new
            {
                model = "gpt-4.1-mini",
                messages = new[]
                {
                    new {role = "user", Content = "Explain AI in one sentence" }
                }
            };
            //Converts the C# object above into a JSON string
            var json = JsonSerializer.Serialize(requestBody);

            //Wraps the JSON string into HTTP content and specifies UTF8 encoding, and tells the server we are sending JSON
            var content = new StringContent(json,Encoding.UTF8, "application/json");

            //Sends a post request to the AI API endpoint with our JSON content
            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

            //Reads the response body (which comes back as JSON text)
            var result = await response.Content.ReadAsStringAsync();

            // Prints the raw Json response to the console
            Console.WriteLine(result);

        }
    }
}
