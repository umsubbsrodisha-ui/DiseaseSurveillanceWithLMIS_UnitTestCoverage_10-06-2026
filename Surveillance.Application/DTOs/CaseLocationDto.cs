namespace Surveillance.Application.DTOs
{
    public class CaseLocationDto
    {
        public int CaseId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string DiseaseName { get; set; } = string.Empty;

        public string FacilityName { get; set; } = string.Empty;

        public string? Locality { get; set; }

        public string? Ward { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        public string? State { get; set; }

        public string? Pincode { get; set; }

        public string AddressOfPatient { get; set; } = string.Empty;

        public DateTime DateReported { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}