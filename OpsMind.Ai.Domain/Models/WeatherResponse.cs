namespace OpsMind.Ai.Domain.Models
{
    public class WeatherResponse
    {
        public string City { get; set; }
        public string WeatherDescription { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
    }
}
