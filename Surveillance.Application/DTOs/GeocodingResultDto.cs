namespace Surveillance.Application.DTOs
{
    public class GeocodingResultDto
    {
        public bool Success { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? DisplayName { get; set; }

        public string? ErrorMessage { get; set; }
    }
}