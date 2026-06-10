using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Surveillance.Application.Features.Cases.Commands
{
    public class CreateCaseCommand : IRequest<int>
    {
        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, ErrorMessage = "Patient name cannot exceed 100 characters")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Enter valid 10-digit mobile number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime? DateOfBirth { get; set; }

     //   public int? Age { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a disease")]
        public int DiseaseId { get; set; }

        public string DiseaseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
        public string AddressOfPatient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Symptom start date is required")]
        public DateTime OnsetDate { get; set; }

        [Required(ErrorMessage = "Date reported is required")]
        public DateTime DateReported { get; set; }

        public string UserId { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Facility is required")]
        public int FacilityId { get; set; }

        [MinLength(1, ErrorMessage = "Select at least one symptom")]
        public List<int> SymptomIds { get; set; } = new();

        [MinLength(1, ErrorMessage = "Select at least one sample type")]
        public List<int> SampleTypeIds { get; set; } = new();

        [MinLength(1, ErrorMessage = "Select at least one lab test")]
        public List<int> LabTestIds { get; set; } = new();



        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "House / Street is required")]
        [StringLength(150, ErrorMessage = "House / Street cannot exceed 150 characters")]
        public string HouseNoOrStreet { get; set; } = string.Empty;

        [Required(ErrorMessage = "Locality is required")]
        [StringLength(100, ErrorMessage = "Locality cannot exceed 100 characters")]
        public string Locality { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Ward cannot exceed 50 characters")]
        public string? Ward { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required")]
        [StringLength(100, ErrorMessage = "District cannot exceed 100 characters")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter valid 6-digit pincode")]
        public string Pincode { get; set; } = string.Empty;

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }
    }
}






































//using System.ComponentModel.DataAnnotations;
//using MediatR;

//namespace Surveillance.Application.Features.Cases.Commands
//{
//    public class CreateCaseCommand : IRequest<int>
//    {
//        [Required(ErrorMessage = "Patient name is required")]
//        [StringLength(100)]
//        public string PatientName { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Phone number is required")]
//        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit mobile number")]
//        public string Phone { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Disease name is required")]
//        public string DiseaseName { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Address is required")]
//        public string AddressOfPatient { get; set; } = string.Empty;

//        [Required]
//        public DateTime OnsetDate { get; set; }

//        [Required]
//        public DateTime DateReported { get; set; }

//        public string UserId { get; set; } = string.Empty;

//        [Range(1, int.MaxValue, ErrorMessage = "Facility is required")]
//        public int FacilityId { get; set; }

//        [MinLength(1, ErrorMessage = "Select at least one symptom")]
//        public List<int> SymptomIds { get; set; } = new();

//        [MinLength(1, ErrorMessage = "Select at least one sample type")]
//        public List<int> SampleTypeIds { get; set; } = new();

//        [MinLength(1, ErrorMessage = "Select at least one lab test")]
//        public List<int> LabTestIds { get; set; } = new();
//    }
//}