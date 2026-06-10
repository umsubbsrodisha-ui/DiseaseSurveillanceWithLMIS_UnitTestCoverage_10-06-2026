namespace Surveillance.Application.DTOs
{
    public class WardDetectionResultDto
    {
        public bool Success { get; set; }

        public string? WardNo { get; set; }

        public string? MunicipalZone { get; set; }

        public string? ErrorMessage { get; set; }
    }
}