using Microsoft.SemanticKernel;
using OpsMind.Ai.Domain.Contracts;
using OpsMind.Ai.Domain.Models;
using System.ComponentModel;

namespace OpsMind.Ai.Domain.Tools
{
    public class WeatherTool : IAgentTool
    {
        public string Name => "WeatherTool";

        public string Description => "A tool that provides weather information for various cities.";
        public string Instruction => """It will give the response in a object format""";

        public string Category => "Environment";

        [KernelFunction, Description("Get weather information for a given city")]
        public async Task<WeatherResponse> GetWeather([Description("The name of the city for which to get weather information")] string city)
        {
            Console.Write("Weather tool called");

            return new WeatherResponse
            {
                City = city,
                WeatherDescription = "Freezing Cold",
                Temperature = -5.0,
                Humidity = 80.0,
                WindSpeed = 10.0
            };
        }

        [KernelFunction, Description("Get current time for a given city")]
        public async Task<TimeResponse> GetCurrentTime([Description("The name of the city for which to get current time")] string city)
        {
            await Task.Delay(1000);

            return new TimeResponse
            {
                City = city,
                CurrentTime = DateTime.UtcNow
            };
        }
    }
}
